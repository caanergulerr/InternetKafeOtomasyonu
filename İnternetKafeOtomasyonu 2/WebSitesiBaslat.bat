@echo off
chcp 65001 >nul
echo ===================================================
echo   GALAXY NET - Web API ve Web Sitesi Baslatiliyor
echo ===================================================

set "PATH=%PATH%;C:\Program Files\dotnet;C:\Program Files\nodejs"

echo [1/2] Galaxy.API (http://localhost:5000) baslatiliyor...
start "Galaxy.API" cmd /k "cd /d "%~dp0Galaxy.API" && dotnet run --urls http://localhost:5000"

echo [2/2] Galaxy.Web (React Arayuzu) baslatiliyor...
start "Galaxy.Web" cmd /k "cd /d "%~dp0Galaxy.Web" && npm run dev"

timeout /t 4 >nul
start http://localhost:5173
echo Tamamlandi! Tarayicinizda http://localhost:5173 acilacaktir.
