using System;
using System.IO.Ports;
using System.Diagnostics;
using System.Globalization;
using Microsoft.Win32;
using FanControl.Plugins;

namespace FanControl.CustomLoop
{
    public class ArduinoLoopPlugin : IPlugin, IDisposable
    {
        private const string AidaRegistryPath = @"Software\FinalWire\AIDA64\ImportValues";
        private const string AidaValueName = "DW1";
        private const string OldAidaStringValueName = "Str1";

        private SerialPort _port;
        private TempSensor _coolantSensor;
        private PerformanceCounter _pcTemp2;

        public string Name { get { return "Arduino Loop"; } }

        public void Initialize()
        {
            string com = Environment.GetEnvironmentVariable("SENSOR_COM_PORT");
            if (string.IsNullOrEmpty(com))
                throw new Exception("SENSOR_COM_PORT environment variable is not set!");

            _coolantSensor = new TempSensor("temp2", "Coolant");

            try { _pcTemp2 = new PerformanceCounter("ArduinoSensors", "Temp2", false); }
            catch { _pcTemp2 = null; }

            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(AidaRegistryPath))
                {
                    if (key != null) key.DeleteValue(OldAidaStringValueName, false);
                }
            }
            catch { }

            InitializeSerialPort(com);
        }

        private void InitializeSerialPort(string com)
        {
            _port = new SerialPort(com, 9600, Parity.None, 8, StopBits.One);
            _port.DtrEnable = true;
            _port.DataReceived += DataReceived;
            _port.Open();
        }

        private void DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (_port == null || !_port.IsOpen) return;
            try
            {
                string line = _port.ReadLine();
                if (!string.IsNullOrEmpty(line)) ParseAndUpdateData(line.Trim());
            }
            catch { }
        }

        private void ParseAndUpdateData(string data)
        {
            if (string.IsNullOrEmpty(data)) return;
            string cleanData = data.Replace("{", "").Replace("}", "").Replace("\"", "");
            string[] parts = cleanData.Split(',');

            for (int i = 0; i < parts.Length; i++)
            {
                string[] kvp = parts[i].Split(':');
                if (kvp.Length != 2 || kvp[0].Trim() != "temp2") continue;

                float temperature;
                if (!float.TryParse(kvp[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out temperature)) return;
                if (float.IsNaN(temperature) || float.IsInfinity(temperature)) return;

                _coolantSensor.SetValue(temperature);
                if (_pcTemp2 != null)
                {
                    try { _pcTemp2.RawValue = (long)(temperature * 100.0f); }
                    catch { }
                }
                WriteAida64Value(temperature);
                return;
            }
        }

        private void WriteAida64Value(float temperature)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(AidaRegistryPath))
                {
                    if (key != null)
                    {
                        int value = checked((int)Math.Round(temperature, MidpointRounding.AwayFromZero));
                        key.SetValue(AidaValueName, value, RegistryValueKind.DWord);
                    }
                }
            }
            catch { }
        }

        public void Load(IPluginSensorsContainer container)
        {
            container.TempSensors.Add(_coolantSensor);
        }

        public void Close() { Dispose(); }

        public void Dispose()
        {
            if (_port != null)
            {
                try
                {
                    _port.DataReceived -= DataReceived;
                    if (_port.IsOpen) _port.Close();
                    _port.Dispose();
                }
                catch { }
                _port = null;
            }
            if (_pcTemp2 != null)
            {
                try { _pcTemp2.Dispose(); }
                catch { }
                _pcTemp2 = null;
            }
        }
    }

    public class TempSensor : IPluginSensor
    {
        public string Id { get; private set; }
        public string Name { get; private set; }
        public float? Value { get; private set; }

        public TempSensor(string id, string displayName)
        {
            Id = id;
            Name = displayName;
        }

        public void SetValue(float value) { Value = value; }
        public void Update() { }
    }
}