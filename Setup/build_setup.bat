@echo off
chcp 65001 >nul
echo ========================================
echo   小满的网址管理器 - 安装包生成工具
echo ========================================
echo.

:: 检查Inno Setup是否安装
set INNO_PATH=
if exist "C:\Program Files (x86)\Inno Setup 6\ISCC.exe" (
    set INNO_PATH=C:\Program Files (x86)\Inno Setup 6\ISCC.exe
) else if exist "C:\Program Files\Inno Setup 6\ISCC.exe" (
    set INNO_PATH=C:\Program Files\Inno Setup 6\ISCC.exe
) else if exist "C:\Program Files (x86)\Inno Setup 5\ISCC.exe" (
    set INNO_PATH=C:\Program Files (x86)\Inno Setup 5\ISCC.exe
) else if exist "C:\Program Files\Inno Setup 5\ISCC.exe" (
    set INNO_PATH=C:\Program Files\Inno Setup 5\ISCC.exe
)

if "%INNO_PATH%"=="" (
    echo [错误] 未找到 Inno Setup！
    echo.
    echo 请先下载安装 Inno Setup:
    echo https://jrsoftware.org/isdl.php
    echo.
    pause
    exit /b 1
)

echo [信息] 找到 Inno Setup: %INNO_PATH%
echo.

:: 先编译主程序
echo [步骤1] 编译主程序...
cd /d "%~dp0..\小满的网址管理器"
dotnet build -c Release
if errorlevel 1 (
    echo [错误] 主程序编译失败！
    pause
    exit /b 1
)
echo [成功] 主程序编译完成
echo.

:: 编译安装程序
echo [步骤2] 生成安装包...
cd /d "%~dp0"
"%INNO_PATH%" setup.iss
if errorlevel 1 (
    echo [错误] 安装包生成失败！
    pause
    exit /b 1
)

echo.
echo ========================================
echo   安装包生成成功！
echo   位置: %~dp0Output\
echo ========================================
echo.
pause
