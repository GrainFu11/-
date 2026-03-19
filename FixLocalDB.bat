@echo off
echo 正在修复LocalDB连接问题...
echo.

echo 步骤1: 检查LocalDB实例...
sqlLocalDB info

echo.
echo 步骤2: 检查MSSQLLocalDB实例...
sqlLocalDB info MSSQLLocalDB

echo.
echo 步骤3: 启动MSSQLLocalDB实例...
sqlLocalDB start MSSQLLocalDB

echo.
echo 步骤4: 创建数据库连接测试...
echo 正在创建测试连接...

pause