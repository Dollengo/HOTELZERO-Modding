#!/usr/bin/env bash
# HOTELZERO Modding Toolkit (hzmod) - Linux & macOS Launcher
DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" >/dev/null 2>&1 && pwd)"

if [ -f "$DIR/hzmod" ]; then
    chmod +x "$DIR/hzmod" 2>/dev/null
    exec "$DIR/hzmod" "$@"
elif [ -f "$DIR/bin/linux-x64/hzmod" ]; then
    chmod +x "$DIR/bin/linux-x64/hzmod" 2>/dev/null
    exec "$DIR/bin/linux-x64/hzmod" "$@"
elif [ -f "$DIR/HOTELZERO-Modding-Toolkit/HotelZero.Modding.Toolkit.csproj" ]; then
    exec dotnet run --project "$DIR/HOTELZERO-Modding-Toolkit/HotelZero.Modding.Toolkit.csproj" -- "$@"
else
    echo "Error: Could not locate hzmod binary or project."
    exit 1
fi
