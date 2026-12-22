@echo off
rem Opens the management app and the customer website together, from the source code.
setlocal
cd /d "%~dp0"
title Galaxy Net
set "PATH=%PATH%;C:\Program Files\dotnet;C:\Program Files\nodejs"
where dotnet >nul 2>nul || (echo .NET 8 SDK bulunamadi. Once onu kurun. & pause & exit /b 1)
where npm >nul 2>nul || (echo Node.js bulunamadi. Once onu kurun. & pause & exit /b 1)

echo [1/3] Web servisi aciliyor...
call :up http://localhost:5000/api/computers || start "Galaxy Net - Web servisi" /min /d "%~dp0Galaxy.API" cmd /k dotnet run --urls http://localhost:5000
call :wait http://localhost:5000/api/computers || (echo Web servisi acilmadi. "Galaxy Net - Web servisi" penceresindeki hataya bakin. & pause & exit /b 1)

echo [2/3] Yonetim uygulamasi aciliyor...
rem The folder name starts with a Turkish letter, so it is found with a wildcard
for /d %%D in ("*nternetKafeOtomasyonu") do start "Galaxy Net - Yonetim" /min /d "%%~fD" cmd /c "dotnet run || pause"

echo [3/3] Musteri sitesi aciliyor...
if not exist "Galaxy.Web\node_modules" (
    echo Ilk acilis: site paketleri indiriliyor, birkac dakika surebilir...
    pushd Galaxy.Web
    call npm install
    popd
)
call :up http://localhost:5173 || start "Galaxy Net - Site" /min /d "%~dp0Galaxy.Web" cmd /k npm run dev -- --strictPort
call :wait http://localhost:5173 || (echo Site acilmadi. "Galaxy Net - Site" penceresindeki hataya bakin. & pause & exit /b 1)
start "" http://localhost:5173

echo.
echo Hazir. Kapatmak icin gorev cubugundaki "Galaxy Net" pencerelerini kapatin.
timeout /t 6 >nul
exit /b 0

:up
curl.exe -s -f -m 3 -o nul %1
exit /b %errorlevel%

:wait
for /l %%i in (1,1,90) do (
    curl.exe -s -f -m 3 -o nul %1 && exit /b 0
    timeout /t 1 >nul
)
exit /b 1
