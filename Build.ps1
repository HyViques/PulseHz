param([string]$MakeAppx="makeappx.exe")
$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
$stage=Join-Path $env:TEMP ("PulseHz-"+[guid]::NewGuid())
foreach($project in "App","Dock"){
 dotnet publish $project -c Release -r win-x64 --self-contained true -p:DebugType=None -o $stage
 if($LASTEXITCODE){throw "Publish failed"}
}
Copy-Item Assets\* $stage
& $MakeAppx pack /d $stage /p PulseHz.msix /o
if($LASTEXITCODE){throw "Packaging failed"}
