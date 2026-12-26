param([switch]$Build)
$ErrorActionPreference='Stop'
$root = Split-Path $PSScriptRoot
$version = ((Get-Content "$root/ProjectSettings/ProjectVersion.txt")[0] -split ' ')[1]
$editor = "$env:ProgramFiles\Unity\Hub\Editor\$version\Editor\Unity.exe"
if (!(Test-Path $editor)) { throw "Missing $editor" }
$method = if ($Build) {'Build'} else {'Setup'}
$process = Start-Process $editor -WindowStyle Hidden -Wait -PassThru -ArgumentList "-batchmode -quit -projectPath `"$root`" -executeMethod EverlingSetup.$method -logFile `"$root\everling-unity.log`""
if ($process.ExitCode) { throw "Unity failed. See everling-unity.log" }
