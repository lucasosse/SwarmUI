@echo off
set "source=E:\AI\SwarmUI\Output\local\raw"
set "destination=D:\Pics\SwarmUI"

:: /E      : Copy subdirectories, including empty ones.
:: /MOVE   : Move files and dirs (deletes from source after copying).
:: /R:3    : Retry 3 times on failure.
:: /W:5    : Wait 5 seconds between retries.
:: /MT:32  : Multithreaded (faster for many small files).

robocopy "%source%" "%destination%" /E /MOVE /R:3 /W:5 /MT:32

echo Done!
pause