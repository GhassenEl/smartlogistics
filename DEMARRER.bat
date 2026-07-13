@echo off
title SmartLogistics - Demarrer API + Next.js
cd /d "%~dp0"

start "SmartLogistics API" cmd /k "cd /d \"%~dp0backend\" && dotnet run --urls http://localhost:5015"
timeout /t 4 /nobreak >nul
start "SmartLogistics Web" cmd /k "cd /d \"%~dp0frontend\" && npm run dev -- -p 3015"
timeout /t 6 /nobreak >nul
start http://localhost:3015
start http://localhost:5015/swagger
echo.
echo  Frontend : http://localhost:3015
echo  API      : http://localhost:5015
echo.
pause
