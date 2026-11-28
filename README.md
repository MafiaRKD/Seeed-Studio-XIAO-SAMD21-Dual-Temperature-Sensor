# Coolant temperature monitoring with Fan Control and AIDA64

This repository is a modified fork of [gmoorec/Seeed-Studio-XIAO-SAMD21-Dual-Temperature-Sensor](https://github.com/gmoorec/Seeed-Studio-XIAO-SAMD21-Dual-Temperature-Sensor), which is itself based on [Naata/Trinket-M0-liquid-temperature-sensor](https://github.com/Naata/Trinket-M0-liquid-temperature-sensor).

The original project supports two thermistors (Ambient and Coolant) on a Seeed Studio XIAO SAMD21. This fork keeps the original Fan Control serial-plugin approach and its Windows Performance Counter output, but adapts the plugin for a single coolant sensor supplied by a Waveshare RP2350-One and adds a numeric AIDA64 registry export.

## What this fork changes

- Fan Control exposes only **Coolant** (`temp2`). The Ambient sensor is removed.
- Serial input remains 9600 baud and reads the firmware's JSON line, for example `{"temp2":25.34}`.
- The Windows Performance Counter `ArduinoSensors\Temp2` is retained for MSI Afterburner / RTSS compatibility. Its raw value is temperature × 100.
- The plugin writes the rounded whole-degree temperature to `HKCU\Software\FinalWire\AIDA64\ImportValues` as the `DW1` DWORD value.
- The obsolete AIDA64 `Str1` string value is deleted at plugin initialization so that an old text value is not left behind.

Fan Control retains the decimal temperature. AIDA64 receives a rounded integer by design, allowing SensorPanel thresholds such as 20 / 30 / 35 / 40 / 45 °C to be used directly.

## Repository contents

- `Sources/FanControl.CustomLoop.cs` – modified Fan Control plugin source.
- `Sources/CompilerScript.bat` – native Windows C# compilation script.
- `Sources/CreateCounters.ps1` – creates the single `Temp2` performance counter. **Warning:** it deletes and recreates the project-specific `ArduinoSensors` category after explicit confirmation; this removes every counter in that category.
- `Sources/README_BUILD_SK.md` – Slovak build and AIDA64 notes.
- `CONFIGURATION.md` – Windows-side Fan Control, RTSS and AIDA64 guide. The original hardware description and wiring diagram still refer to XIAO SAMD21; use the companion RP2350 project for actual RP2350 wiring and firmware.
- `LICENSE` – original MIT license notice retained from the upstream project.

A prebuilt `FanControl.CustomLoop.dll` is intentionally **not included** in this adaptation branch. The previous binary belonged to the older plugin version and must not be distributed as though it matched the updated source. Build the plugin locally using `FanControl.Plugins.dll` as a compile-time reference. The recommended source is the Fan Control installation where you intend to use the plugin. A copy from another installation can also be used if it exposes a compatible Fan Control plugin API; the installation/version does not have to be physically the same. This dependency is intentionally not redistributed because it is supplied by the user's Fan Control installation.

## Build

1. Copy `FanControl.Plugins.dll` into `Sources/`. Prefer the copy from the Fan Control installation where you intend to use the plugin. A copy from another installation is acceptable when its plugin API is compatible with the target Fan Control version. If the API differs, compilation may fail or the plugin may not load correctly at runtime.
2. Run `CompilerScript.bat` from the `Sources` directory.
3. The output is written to `FanControl.CustomLoop/FanControl.CustomLoop.dll`.
4. Close Fan Control completely, back up the installed plugin, replace it, then restart Fan Control.

See `Sources/README_BUILD_SK.md` for the Slovak build notes and AIDA64 setup.

The source was locally compiled and tested by the repository owner with Fan Control v286. The tested local DLL was 7,168 bytes (SHA-256: `e1a6d98eb489fd3042d952895b2f1e4b7a2ff830e7b5041ef4ba5de5866c0f21`). This hash identifies that particular local build; it is not a downloadable release binary or a guarantee of compatibility with other Fan Control versions.

## Related hardware project

The RP2350 board firmware, thermistor wiring, LED status behavior and hardware-specific setup are documented in the companion repository: [MafiaRKD/RP2350-Coolant-Sensor](https://github.com/MafiaRKD/RP2350-Coolant-Sensor).

## Attribution

This repository preserves the original MIT license and attribution. Original work is credited to Naata and the intervening fork to gmoorec. The RP2350 adaptation and AIDA64 numeric registry integration are additional modifications.
