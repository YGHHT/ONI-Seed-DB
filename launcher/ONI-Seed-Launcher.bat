@echo off
setlocal EnableExtensions
chcp 65001 >nul
title ONI 种子库启动器

rem ==== 数据源配置（改这里即可换库） ====
set "REPO=YGHHT/ONI-Seed-DB"
set "BRANCH=main"

set "CFG_DIR=%APPDATA%\ONITrainer"
set "CFG=%CFG_DIR%\settings.ini"
set "EXE=%~dp0ONI-Trainer.exe"

if /I "%~1"=="--write-config" goto :cli_write
if /I "%~1"=="--check" goto :cli_check
if not "%~1"=="" set "EXE=%~1"

:menu
cls
echo =========================================
echo    ONI 种子库启动器（最简版）
echo    数据源: %REPO%  [%BRANCH%]
echo =========================================
echo    [1] 写入数据源并启动 ONI-Trainer
echo    [2] 只写入数据源配置
echo    [3] 检查数据源连通性
echo    [4] 打开种子缓存目录
echo    [5] 打开数据源仓库页面
echo    [0] 退出
echo.
choice /c 123450 /n /m "请选择: "
if errorlevel 6 goto :eof
if errorlevel 5 goto :openrepo
if errorlevel 4 goto :opencache
if errorlevel 3 goto :testnet
if errorlevel 2 goto :writeonly
if errorlevel 1 goto :launch
goto :menu

:writecfg
if not exist "%CFG_DIR%" mkdir "%CFG_DIR%" >nul 2>nul
if exist "%CFG%" (
  copy /Y "%CFG%" "%CFG%.bak" >nul 2>nul
  >"%CFG%.tmp" findstr /V /B /I "SeedDbRepo= SeedDbBranch= SeedDbAutoPull=" "%CFG%"
  move /Y "%CFG%.tmp" "%CFG%" >nul 2>nul
)
>>"%CFG%" echo SeedDbRepo=%REPO%
>>"%CFG%" echo SeedDbBranch=%BRANCH%
>>"%CFG%" echo SeedDbAutoPull=1
exit /b 0

:checknet
powershell -NoProfile -ExecutionPolicy Bypass -Command "[Net.ServicePointManager]::SecurityProtocol=[Net.SecurityProtocolType]::Tls12; $urls=@('https://raw.githubusercontent.com/%REPO%/%BRANCH%/manifest.json','https://cdn.jsdelivr.net/gh/%REPO%@%BRANCH%/manifest.json'); foreach($u in $urls){ try { $r=Invoke-WebRequest -UseBasicParsing -TimeoutSec 12 $u; Write-Host ('OK  ' + $r.StatusCode + '  ' + $r.RawContentLength + ' bytes  ' + $u); exit 0 } catch { Write-Host ('FAIL  ' + $_.Exception.Message + '  ' + $u) } }; exit 1"
exit /b %errorlevel%

:launch
call :writecfg
if not exist "%EXE%" (
  echo.
  echo [错误] 没有找到 ONI-Trainer.exe
  echo 请把本脚本放到 ONI-Trainer.exe 同目录，或把 exe 拖到本脚本上运行。
  echo.
  pause
  goto :menu
)
echo 正在启动 ONI-Trainer...
start "" "%EXE%"
timeout /t 2 >nul
goto :eof

:writeonly
call :writecfg
echo.
echo 已写入: %CFG%
echo   SeedDbRepo=%REPO%
echo   SeedDbBranch=%BRANCH%
echo   SeedDbAutoPull=1
echo.
pause
goto :menu

:testnet
echo.
call :checknet
if errorlevel 1 (
  echo.
  echo 提示: 检查失败通常是网络受限；客户端里可以配置镜像源再同步。
)
echo.
pause
goto :menu

:opencache
if not exist "%CFG_DIR%\seed-db" mkdir "%CFG_DIR%\seed-db" >nul 2>nul
start "" "%CFG_DIR%\seed-db"
goto :menu

:openrepo
start "" "https://github.com/%REPO%"
goto :menu

:cli_write
call :writecfg
echo OK
exit /b 0

:cli_check
call :checknet
exit /b %errorlevel%
