@echo off
chcp 65001 >nul
setlocal

REM ============================================================
REM install-runner.cmd
REM Cài GitHub Actions self-hosted runner (Windows x64) và chạy như service.
REM
REM Cách dùng (cmd chạy bằng "Run as administrator"):
REM   install-runner.cmd <REGISTRATION_TOKEN>
REM
REM Lấy token: repo > Settings > Actions > Runners > New self-hosted runner.
REM Token chỉ có hiệu lực khoảng 1 giờ.
REM ============================================================

set "REPO_URL=https://github.com/githubduy/build-vsto-addin-msword"
set "RUNNER_DIR=C:\actions-runner"
set "RUNNER_NAME=%COMPUTERNAME%-vsto"
set "RUNNER_LABELS=vsto,word2016,word2019"

if "%~1"=="" (
    echo [LOI] Thieu REGISTRATION_TOKEN.
    echo Cach dung: install-runner.cmd ^<TOKEN^>
    exit /b 1
)
set "TOKEN=%~1"

net session >nul 2>&1
if errorlevel 1 (
    echo [LOI] Can chay cmd voi quyen Administrator.
    exit /b 1
)

if not exist "%RUNNER_DIR%" mkdir "%RUNNER_DIR%"
cd /d "%RUNNER_DIR%" || exit /b 1

echo [1/4] Lay phien ban runner moi nhat tu GitHub...
for /f "delims=" %%v in ('powershell -NoProfile -ExecutionPolicy Bypass -Command "(Invoke-RestMethod https://api.github.com/repos/actions/runner/releases/latest).tag_name.TrimStart('v')"') do set "RUNNER_VERSION=%%v"
if "%RUNNER_VERSION%"=="" (
    echo [LOI] Khong lay duoc phien ban runner.
    exit /b 1
)
echo       Phien ban: %RUNNER_VERSION%

echo [2/4] Tai va giai nen runner...
powershell -NoProfile -ExecutionPolicy Bypass -Command "Invoke-WebRequest -Uri 'https://github.com/actions/runner/releases/download/v%RUNNER_VERSION%/actions-runner-win-x64-%RUNNER_VERSION%.zip' -OutFile 'runner.zip'"
if errorlevel 1 exit /b 1
powershell -NoProfile -ExecutionPolicy Bypass -Command "Expand-Archive -Path 'runner.zip' -DestinationPath '.' -Force"
if errorlevel 1 exit /b 1
del /q runner.zip

echo [3/4] Dang ky runner voi repo...
call config.cmd --unattended --url %REPO_URL% --token %TOKEN% --name %RUNNER_NAME% --labels %RUNNER_LABELS% --replace
if errorlevel 1 (
    echo [LOI] Dang ky that bai. Kiem tra token con han va dung repo.
    exit /b 1
)

echo [4/4] Cai va chay service...
call svc.cmd install
if errorlevel 1 exit /b 1
call svc.cmd start
if errorlevel 1 exit /b 1

echo.
echo [OK] Runner "%RUNNER_NAME%" da chay. Kiem tra tai:
echo      %REPO_URL%/settings/actions/runners
echo Nhan cua runner: self-hosted, Windows, X64, %RUNNER_LABELS%
endlocal
