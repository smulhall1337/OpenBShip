@echo off
setlocal
if not exist "%~dp0..\..\build\current\BattleshipLab.exe" (
    echo Run Setup.ps1 first. See docs\reconstruction\README.md.
    pause
    exit /b 1
)
if not exist "%~dp0..\..\build\current\Assets\Graphics\ISLAND.COL" (
    echo Original game assets are missing. Run Setup.ps1 with your extracted game folder.
    pause
    exit /b 1
)
start "" "%~dp0..\..\build\current\BattleshipLab.exe"
exit /b 0
