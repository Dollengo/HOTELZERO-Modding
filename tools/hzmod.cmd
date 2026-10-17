@echo off
setlocal
set "DIR=%~dp0"
if exist "%DIR%hzmod.exe" (
    "%DIR%hzmod.exe" %*
) else if exist "%DIR%bin\win-x64\hzmod.exe" (
    "%DIR%bin\win-x64\hzmod.exe" %*
) else if exist "%DIR%HOTELZERO-Modding-Toolkit\HotelZero.Modding.Toolkit.csproj" (
    dotnet run --project "%DIR%HOTELZERO-Modding-Toolkit\HotelZero.Modding.Toolkit.csproj" -- %*
) else (
    echo Error: Could not find hzmod executable.
    exit /b 1
)
