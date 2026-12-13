@echo off
chcp 65001 >nul
setlocal

REM ============================================================
REM install-vs.cmd
REM Cài Visual Studio 2022 Community với workload .NET desktop và Office/SharePoint
REM (cần cho VSTO add-in Word). Cài qua winget.
REM
REM Cách dùng (cmd chạy bằng "Run as administrator"):
REM   install-vs.cmd
REM
REM Lưu ý: cần kết nối internet. Cài mất khoảng 30-60 phút và cần vài GB đĩa.
REM Word 2016/2019 không được cài tự động. Phải cài Office riêng và có bản quyền.
REM ============================================================

net session >nul 2>&1
if errorlevel 1 (
    echo [LOI] Can chay cmd voi quyen Administrator.
    exit /b 1
)

where winget >nul 2>&1
if errorlevel 1 (
    echo [LOI] Khong tim thay winget. Cai "App Installer" tu Microsoft Store roi thu lai.
    exit /b 1
)

echo [1/2] Cai Visual Studio 2022 Community va workload...
winget install --id Microsoft.VisualStudio.2022.Community -e --accept-package-agreements --accept-source-agreements --override "--quiet --norestart --wait --add Microsoft.VisualStudio.Workload.ManagedDesktop --add Microsoft.VisualStudio.Workload.Office --includeRecommended"
if errorlevel 1 (
    echo [LOI] Cai Visual Studio that bai. Xem log trong %TEMP%.
    exit /b 1
)

echo [2/2] Kiem tra workload Office da co...
set "VSWHERE=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe"
if not exist "%VSWHERE%" (
    echo [CANH BAO] Khong tim thay vswhere.exe, bo qua buoc kiem tra.
    goto :done
)
"%VSWHERE%" -latest -products * -requires Microsoft.VisualStudio.Workload.Office -property displayName
if errorlevel 1 (
    echo [CANH BAO] Chua thay workload Office. Mo Visual Studio Installer de kiem tra.
) else (
    echo [OK] Da cai workload Office.
)

:done
echo.
echo Tiep theo: cai Microsoft Office 2016 hoac 2019 de test add-in (can ban quyen).
endlocal
