@echo off
echo 正在测试LocalDB连接...
echo.

echo 步骤1: 检查LocalDB服务状态
sc query MSSQLLocalDB
echo.

echo 步骤2: 列出所有LocalDB实例
sqllocaldb info
echo.

echo 步骤3: 测试MSSQLLocalDB实例
sqllocaldb info MSSQLLocalDB
echo.

echo 步骤4: 启动LocalDB实例（如果未运行）
sqllocaldb start MSSQLLocalDB 2>nul || echo LocalDB实例已在运行
echo.

echo 步骤5: 测试数据库连接
sqlcmd -S (localdb)\MSSQLLocalDB -E -Q "SELECT name FROM sys.databases WHERE name = 'UrlManager'" -b
if %ERRORLEVEL% EQU 0 (
    echo ✅ 数据库连接成功
) else (
    echo ❌ 数据库连接失败
)

echo.
echo 步骤6: 如果数据库不存在，创建它
sqlcmd -S (localdb)\MSSQLLocalDB -E -Q "IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'UrlManager') CREATE DATABASE UrlManager" -b
if %ERRORLEVEL% EQU 0 (
    echo ✅ 数据库创建成功或已存在
) else (
    echo ❌ 数据库创建失败
)

echo.
echo 按任意键退出...
pause >nul