# RP2350 Coolant – Fan Control + AIDA64 (SK)

## Čo robí upravený plugin

- Prijíma JSON `temp2` z RP2350 cez sériový port nastavený premennou prostredia `SENSOR_COM_PORT` (napr. `COM7`).
- Vo Fan Control zobrazuje iba senzor **Coolant**; Ambient je odstránený.
- Zachováva Windows Performance Counter `ArduinoSensors\Temp2` pre MSI Afterburner / RTSS. Hodnota čítača je teplota × 100.
- Exportuje číselnú teplotu do AIDA64 cez `HKCU\Software\FinalWire\AIDA64\ImportValues\DW1`.
- Starý textový export `Str1` pri štarte odstráni, aby nezostal zastaraný údaj.

## Dôležité k AIDA64

AIDA64 importuje `DW1` ako 32-bitové celé číslo. Preto sa hodnota zaokrúhľuje na celé °C pomocou `Math.Round(..., MidpointRounding.AwayFromZero)`. Je to zámerné: prahy SensorPanelu 20 / 30 / 35 / 40 / 45 °C potom zodpovedajú priamo teplote. Desatinná časť zostáva dostupná vo Fan Control a vo Windows Performance Counter, ale nie v tomto AIDA64 importe.

V SensorPanel Manageri vyber **Registry Value DW1**. Nastav napríklad:
- Label: `Coolant`
- Unit: `°C`
- Bar thresholds: 20 / 30 / 35 / 40 / 45 °C podľa vlastného panelu.

## Kompilácia

V tejto vetve nie je pribalená predkompilovaná DLL. Pôvodný binárny súbor patril staršej verzii pluginu, preto bol z adaptačnej vetvy odstránený. Nepoužívaj ho ako hotový RP2350 plugin.

1. Skopíruj `FanControl.Plugins.dll` do priečinka `Sources`. Najlepšie je použiť súbor z inštalácie Fan Control, v ktorej budeš plugin používať. Možno použiť aj kópiu z inej inštalácie, pokiaľ poskytuje kompatibilné pluginové API. Pri nekompatibilnom API môže kompilácia zlyhať alebo sa plugin nemusí správne načítať.
2. Spusti `CompilerScript.bat` z priečinka `Sources`.
3. Výsledná DLL bude v `..\FanControl.CustomLoop\FanControl.CustomLoop.dll`.
4. Pred výmenou pluginu úplne ukonči Fan Control a zazálohuj pôvodnú DLL.

`FanControl.Plugins.dll` nie je pribalená, pretože závisí od konkrétnej verzie Fan Control. Výslednú DLL je potrebné zostaviť a overiť na cieľovej inštalácii Fan Control.

## Bezpečná výmena

- Úplne ukonči Fan Control vrátane ikony v systémovej oblasti.
- Zálohuj existujúcu `FanControl.CustomLoop.dll`.
- Nahraď ju novou DLL v priečinku pluginov Fan Control.
- Spusti Fan Control a over Coolant. Potom otvor AIDA64 a vyber `Registry Value DW1`. Pri odpojení NTC firmware odošle `temp2 = 100.0`; over, že tvoja krivka Fan Control na túto hodnotu reaguje bezpečne. Pri strate USB sériovej komunikácie plugin zatiaľ nemá timeout a posledná prijatá hodnota môže zostať zobrazená.

Očakávaný sériový údaj je napr. `{"temp2":25.34}` pri rýchlosti 9600 baud.


## Overenie zostavenia (28. 11. 2026)

Autor projektu zostavil plugin zo zdrojového kódu v tomto repozitári pomocou lokálnej závislosti `FanControl.Plugins.dll` z Fan Control v286 a overil jeho funkčnosť vo Fan Control aj v AIDA64.

Overená lokálna zostava:
- Názov: `FanControl.CustomLoop.dll`
- Veľkosť: 7 168 bajtov
- SHA-256: `e1a6d98eb489fd3042d952895b2f1e4b7a2ff830e7b5041ef4ba5de5866c0f21`

DLL nie je pribalená v repozitári. Každý používateľ si ju má zostaviť proti svojej nainštalovanej verzii Fan Control. `FanControl.Plugins.dll` slúži pri kompilácii ako referencia na rozhrania Fan Control (napríklad `IPlugin` a `IPluginSensor`). Preto odporúčame použiť knižnicu z cieľovej inštalácie. Rozhodujúca je kompatibilita API, nie to, či bola DLL skopírovaná fyzicky z toho istého priečinka. Uvedený hash slúži na identifikáciu zostavy overenej autorom, nie ako univerzálne kompatibilný binárny balík.

## Súvisiaci hardvérový projekt

Zapojenie Waveshare RP2350-One, Barrow 10k NTC, firmware a LED signalizácia budú zdokumentované v samostatnom repozitári `MafiaRKD/RP2350-Coolant-Sensor`.