$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot 'IPTVChecker22\IPTVChecker22.csproj'

Write-Host 'Публикация IPTV Checker 2.2 в один автономный EXE (Windows x64)...' -ForegroundColor Cyan

dotnet --info | Out-Host
dotnet restore $project -r win-x64
dotnet publish $project -c Release -r win-x64 --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:EnableCompressionInSingleFile=true `
    -p:PublishTrimmed=false `
    -p:DebugType=none `
    -p:DebugSymbols=false

if ($LASTEXITCODE -ne 0) { throw 'Публикация завершилась с ошибкой.' }

$exe = Join-Path $PSScriptRoot 'IPTVChecker22\bin\Release\net8.0-windows\win-x64\publish\IPTVChecker22.exe'
if (-not (Test-Path $exe)) { throw "EXE не найден: $exe" }
Write-Host "Готово: $exe" -ForegroundColor Green
Write-Host 'Проверьте запуск на Windows 10/11 x64.'
