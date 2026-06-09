@echo off
title SwarmUI AutoRun
echo Starting SwarmUI in a separate window...
echo You can safely close or Ctrl+C the SwarmUI window when done!

:: Change to the directory to ensure SwarmUI loads its relative paths correctly
cd /d "E:\AI\SwarmUI"

:: 'start /wait' opens SwarmUI in a new window and pauses THIS script until it closes
start /WAIT "" "launch-windows.bat"

echo.
echo SwarmUI has closed. Sweeping generated files...
robocopy "E:\AI\SwarmUI\Output\local\raw" "D:\Pics\SwarmUI" /E /MOVE /R:3 /W:5 /MT:32

echo.
echo Cleanup complete! Closing in 3 seconds...
timeout /t 3 >nul
