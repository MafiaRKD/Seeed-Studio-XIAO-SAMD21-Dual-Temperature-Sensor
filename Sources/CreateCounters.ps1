$categoryName = "ArduinoSensors"

# Performance Counter categories cannot remove a single counter. Recreate this
# project-specific category so the obsolete Temp1/Ambient counter disappears.
if ([System.Diagnostics.PerformanceCounterCategory]::Exists($categoryName)) {
    Write-Warning "The existing ArduinoSensors category will be deleted and recreated."
    Write-Warning "This removes Temp1, Temp2, and every other counter in that category."
    $confirmation = Read-Host "Type DELETE to continue"
    if ($confirmation -cne "DELETE") {
        Write-Host "Cancelled. No changes were made."
        exit
    }
    [System.Diagnostics.PerformanceCounterCategory]::Delete($categoryName)
}

Write-Host "Creating the Coolant Performance Counter for RTSS..."
$counterData = New-Object System.Diagnostics.CounterCreationDataCollection
$temp2 = New-Object System.Diagnostics.CounterCreationData "Temp2", "Coolant temperature x100", "NumberOfItems32"
$counterData.Add($temp2) | Out-Null

[System.Diagnostics.PerformanceCounterCategory]::Create(
    $categoryName,
    "RP2350 Coolant Sensor",
    [System.Diagnostics.PerformanceCounterCategoryType]::SingleInstance,
    $counterData
) | Out-Null

Write-Host "Success! Only the Coolant (Temp2) counter is installed."
Write-Host "Run this script from an elevated PowerShell window."
Read-Host "Press Enter to close"