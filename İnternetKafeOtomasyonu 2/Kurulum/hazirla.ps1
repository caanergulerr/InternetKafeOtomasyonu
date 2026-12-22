# Projeyi yayınlar ve cikti\GalaxyNet-Setup.exe dosyasını oluşturur.
# Gerekenler: .NET SDK, Node.js, Inno Setup 6
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$root = Split-Path $PSScriptRoot
$out = Join-Path $PSScriptRoot 'yayin'
if (Test-Path $out) { Remove-Item $out -Recurse -Force }

function Run($exe, $arguments) {
    & $exe @arguments
    if ($LASTEXITCODE -ne 0) { throw "$exe hata verdi ($LASTEXITCODE)" }
}

$desktop = Get-ChildItem $root -Directory | Where-Object Name -like '*nternetKafeOtomasyonu' | Select-Object -First 1
$csproj = Get-ChildItem $desktop.FullName -Filter *.csproj | Select-Object -First 1
Run dotnet @('publish', $csproj.FullName, '-c', 'Release', '-r', 'win-x64', '--self-contained', 'true', '-p:AssemblyName=GalaxyNet.Yonetim', '-o', "$out\Yonetim", '-nologo', '-v', 'q')
Run dotnet @('publish', "$root\Galaxy.API\Galaxy.API.csproj", '-c', 'Release', '-r', 'win-x64', '--self-contained', 'true', '-o', "$out\Web", '-nologo', '-v', 'q')

Push-Location "$root\Galaxy.Web"
try { Run npx @('vite', 'build', '--outDir', "$out\Web\wwwroot", '--emptyOutDir') } finally { Pop-Location }

@'
@echo off
cd /d "%~dp0"
start "Galaxy Net Web" /min Galaxy.API.exe --urls http://localhost:5000
timeout /t 3 >nul
start http://localhost:5000
'@ | Set-Content "$out\Web\WebSitesiniAc.cmd" -Encoding ascii

# Opens the website service first (it creates the database), then the management app and the site
@'
@echo off
cd /d "%~dp0"
curl.exe -s -f -m 3 -o nul http://localhost:5000/api/computers || start "Galaxy Net Web" /min /d "%~dp0Web" "%~dp0Web\Galaxy.API.exe" --urls http://localhost:5000
for /l %%i in (1,1,60) do (
    curl.exe -s -f -m 3 -o nul http://localhost:5000/api/computers && goto ready
    timeout /t 1 >nul
)
echo Web sitesi acilamadi. Yalnizca yonetim uygulamasi aciliyor.
start "" "%~dp0Yonetim\GalaxyNet.Yonetim.exe"
pause
exit /b 1
:ready
start "" "%~dp0Yonetim\GalaxyNet.Yonetim.exe"
start "" http://localhost:5000
'@ | Set-Content "$out\GalaxyNet.cmd" -Encoding ascii

$iscc = @("$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe", "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe") | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $iscc) { throw 'Inno Setup 6 bulunamadı.' }
Run $iscc @('/Qp', 'setup.iss')
