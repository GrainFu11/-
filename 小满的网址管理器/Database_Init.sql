-- =============================================
-- 小满的网址管理器 - 数据库初始化脚本
-- =============================================

-- 创建数据库
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'UrlManagerDB')
BEGIN
    CREATE DATABASE UrlManagerDB;
END
GO

USE UrlManagerDB;
GO

-- 创建浏览器表
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Browsers' AND xtype='U')
BEGIN
    CREATE TABLE Browsers (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        ExecutablePath NVARCHAR(500) NOT NULL,
        IsSystemDetected BIT DEFAULT 0,
        CreatedAt DATETIME DEFAULT GETDATE(),
        UpdatedAt DATETIME DEFAULT GETDATE()
    );

    PRINT '浏览器表创建成功';
END
GO

-- 创建网站表
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Websites' AND xtype='U')
BEGIN
    CREATE TABLE Websites (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(200) NOT NULL,
        Url NVARCHAR(500) NOT NULL,
        DefaultBrowserId INT,
        CreatedAt DATETIME DEFAULT GETDATE(),
        UpdatedAt DATETIME DEFAULT GETDATE(),
        FOREIGN KEY (DefaultBrowserId) REFERENCES Browsers(Id)
    );

    PRINT '网站表创建成功';
END
GO

-- 插入示例数据（可选）
-- 插入示例浏览器
IF NOT EXISTS (SELECT * FROM Browsers)
BEGIN
    -- 这里可以插入一些常见的浏览器路径作为示例
    INSERT INTO Browsers (Name, ExecutablePath, IsSystemDetected) VALUES
    ('Microsoft Edge', 'C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe', 1),
    ('Google Chrome', 'C:\Program Files\Google\Chrome\Application\chrome.exe', 1);

    PRINT '示例浏览器数据插入成功';
END
GO

-- 插入示例网站
IF NOT EXISTS (SELECT * FROM Websites)
BEGIN
    INSERT INTO Websites (Name, Url, DefaultBrowserId) VALUES
    ('百度', 'https://www.baidu.com', 1),
    ('谷歌', 'https://www.google.com', 2),
    ('GitHub', 'https://github.com', 2),
    ('Stack Overflow', 'https://stackoverflow.com', 1);

    PRINT '示例网站数据插入成功';
END
GO

-- 查询表结构
SELECT 'Browsers表结构' as TableName;
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Browsers';

SELECT 'Websites表结构' as TableName;
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Websites';

PRINT '数据库初始化完成';
GO