@echo off
echo 正在修复数据库...
echo.

echo 步骤1: 检查SQL Server连接
sqlcmd -S GRAINBUDS -E -Q "SELECT GETDATE()" -b
if %ERRORLEVEL% NEQ 0 (
    echo ❌ 无法连接到SQL Server
    echo 请确保SQL Server服务正在运行
    pause
    exit /b 1
)
echo ✅ SQL Server连接正常

echo.
echo 步骤2: 检查UrlManagerDB数据库
sqlcmd -S GRAINBUDS -E -Q "SELECT name FROM sys.databases WHERE name = 'UrlManagerDB'" -b | findstr "UrlManagerDB" >nul
if %ERRORLEVEL% NEQ 0 (
    echo 数据库UrlManagerDB不存在，正在创建...
    sqlcmd -S GRAINBUDS -E -Q "CREATE DATABASE UrlManagerDB"
    if %ERRORLEVEL% EQU 0 (
        echo ✅ 数据库创建成功
    ) else (
        echo ❌ 数据库创建失败
        pause
        exit /b 1
    )
) else (
    echo ✅ 数据库UrlManagerDB已存在
)

echo.
echo 步骤3: 执行数据库修复脚本
sqlcmd -S GRAINBUDS -E -d UrlManagerDB -i "FixDatabase.sql" -b
if %ERRORLEVEL% EQU 0 (
    echo ✅ 数据库修复成功
) else (
    echo ❌ 数据库修复失败
    pause
    exit /b 1
)

echo.
echo 步骤4: 验证修复结果
sqlcmd -S GRAINBUDS -E -d UrlManagerDB -Q "SELECT COUNT(*) AS CategoriesCount FROM Categories; SELECT COUNT(*) AS BrowsersCount FROM Browsers; SELECT COUNT(*) AS WebsitesCount FROM Websites;" -b
if %ERRORLEVEL% EQU 0 (
    echo ✅ 数据库验证成功
) else (
    echo ❌ 数据库验证失败
)

echo.
echo 🎉 数据库修复完成！
echo 现在可以启动网址管理器应用程序了。

pause