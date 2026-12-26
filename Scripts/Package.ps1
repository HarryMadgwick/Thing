param([switch]$SkipUnity)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
Push-Location $root
try {
    if (!$SkipUnity) { & "$PSScriptRoot/Unity.ps1" -Build }
    $out=Join-Path $root ("Data/Release-"+(Get-Date -Format 'yyyyMMdd-HHmmss'))
    New-Item -ItemType Directory -Path "$out/Everling" -ErrorAction Stop | Out-Null
    $env:PYINSTALLER_CONFIG_DIR="$root/Data/PyInstaller"
    python -m PyInstaller --noconfirm --clean --onedir --name Server --paths $root --specpath "$out" --distpath "$out/Everling" --workpath "$out/work" --add-data "$root/Assets/Everling/Resources/MeadowMap.json;Assets/Everling/Resources" --exclude-module matplotlib --exclude-module scipy --exclude-module pandas --exclude-module torch --exclude-module tkinter --exclude-module IPython --exclude-module pytest --exclude-module PIL.ImageQt --hidden-import uvicorn.lifespan.off --hidden-import uvicorn.lifespan.on --hidden-import uvicorn.protocols.http.h11_impl --hidden-import uvicorn.protocols.websockets.websockets_impl --hidden-import uvicorn.loops.asyncio --hidden-import sqlalchemy.dialects.sqlite Backend/portable.py 2> "$out/pack.log"
    if ($LASTEXITCODE) { throw "Check $out/pack.log" }
    Get-ChildItem Builds | Where-Object { $_.Name -notmatch 'DontShip|DoNotShip|^Server$|\.zip$' } | ForEach-Object { Copy-Item -LiteralPath $_.FullName -Destination "$out/Everling" -Recurse }
    Copy-Item Documentation/Portable.md "$out/Everling/README.md"
    Compress-Archive -Path "$out/Everling" -DestinationPath "$out/Everling-Windows.zip"
    Write-Output $out
} finally { Pop-Location }
