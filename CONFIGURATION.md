# Fan Control, RTSS and AIDA64 configuration

This guide describes the Windows-side setup for the modified single-Coolant plugin. The original hardware guide and wiring diagram in this repository refer to the Seeed Studio XIAO SAMD21; for the RP2350-One hardware, thermistor wiring and firmware, use the companion `RP2350-Coolant-Sensor` project.

## 1. Set the serial COM port

The plugin reads the user or system environment variable `SENSOR_COM_PORT`.

1. Open **Edit the system environment variables** from the Windows Start menu.
2. Select **Environment Variables**.
3. Under **User variables**, create or update `SENSOR_COM_PORT`.
4. Set its value to the RP2350 USB serial port, for example `COM7`.
5. Restart Fan Control after changing the variable.

Only one application can own the serial COM port at a time. Close Arduino Serial Monitor or any other terminal that may have opened it before starting Fan Control.

## 2. Install the plugin

1. Build the plugin from source using section 5 below. Copy the generated `FanControl.CustomLoop.dll` from `FanControl.CustomLoop/` to the Fan Control `Plugins` directory (the exact location depends on the installation and plugin packaging).
2. Make sure the DLL is unblocked in Windows file Properties if it was downloaded from the Internet.
3. Start Fan Control and confirm that one temperature sensor named **Coolant** appears.

The serial protocol is 9600 baud and expects a JSON line such as:

```json
{"temp2":25.34}
```

## 3. Windows Performance Counter for MSI Afterburner / RTSS

The plugin retains the performance counter `ArduinoSensors\Temp2`. The raw value is temperature × 100, preserving two decimal places for consumers that apply a divider of 100.

Run `Sources/CreateCounters.ps1` in an elevated PowerShell window only when the category needs to be created or rebuilt. **Important:** the script explicitly asks for confirmation before deleting and recreating the entire `ArduinoSensors` category. Deletion removes all counters in that category, not only the old `Temp1` counter.

In MSI Afterburner, enable `PerfCounter.dll`, add `ArduinoSensors\Temp2`, set the display name to `Coolant`, unit to `°C`, and divider to `100` if you want the original decimal scaling. Enable **Show in On-Screen Display** as required by your RTSS layout.

## 4. AIDA64 SensorPanel numeric import

The plugin writes the current temperature to the current user's registry:

`HKEY_CURRENT_USER\Software\FinalWire\AIDA64\ImportValues\DW1`

The registry value type is `DWORD`. The value is rounded to a whole degree using midpoint-away-from-zero rounding. This is intentional: thresholds such as 20 / 30 / 35 / 40 / 45 °C can be configured directly in SensorPanel without a scaling factor.

In AIDA64 SensorPanel Manager, add a **Registry Value** item and select `DW1`. Use a label such as `Coolant` and unit `°C`. Keep the desired bar thresholds in whole degrees. The decimal value remains available in Fan Control and the performance counter; the AIDA64 `DW1` import is intentionally integer-valued.

At plugin initialization, the old `Str1` string value is deleted from the same AIDA64 import key so a stale text-based value is not left beside `DW1`.

## 5. Build from source

1. Copy `FanControl.Plugins.dll` into `Sources/`. The recommended source is the Fan Control installation where the plugin will run. You may also use a copy from another installation if it exposes a compatible plugin API. The build references this assembly to compile against Fan Control's plugin interfaces; if the API differs from the target installation, compilation may fail or the resulting plugin may not load.
2. Run `Sources/CompilerScript.bat`.
3. The compiled DLL is written to `FanControl.CustomLoop/FanControl.CustomLoop.dll`.
4. Close Fan Control completely, back up the installed DLL, replace it, and restart Fan Control.

For Slovak notes, see `Sources/README_BUILD_SK.md`.

## 6. Sensor fault and communication loss

The RP2350 firmware sends `{"temp2":100.0}` when it detects an invalid or disconnected thermistor. The plugin treats this as a numeric temperature and forwards it to Fan Control, the Performance Counter and AIDA64. It does not independently decide how fast the fans should run. Configure and verify a safe fan-control response to this high value.

A USB serial communication loss is different from a thermistor fault. The current plugin has no communication timeout that replaces a stale reading with a fault value; the last received sensor value may remain visible until communication resumes or Fan Control is restarted. Do not rely on the plugin alone as a hardware safety interlock.

## Troubleshooting

- **No sensor appears:** confirm `SENSOR_COM_PORT`, verify the COM port in Device Manager, and ensure no other program has opened it. Restart Fan Control after changing the environment variable.
- **Fan Control starts before the RP2350 COM port exists:** reconnect the board and restart Fan Control after Windows has enumerated the serial device.
- **RTSS shows 0 or N/A:** confirm the `ArduinoSensors\Temp2` category/counter exists and restart Fan Control after creating it.
- **AIDA64 does not update:** confirm SensorPanel reads the `DW1` registry value under the current Windows user account and that the plugin is receiving valid `temp2` lines.