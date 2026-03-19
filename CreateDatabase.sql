-- 网址管理器数据库创建脚本
-- 如果LocalDB连接失败，可以使用此脚本手动创建数据库

-- 创建数据库
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'UrlManager')
BEGIN
    CREATE DATABASE UrlManager;
END
GO

USE UrlManager;
GO

-- 创建分类表
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Category')
BEGIN
    CREATE TABLE Category (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Description NVARCHAR(300) NULL,
        Color NVARCHAR(7) NULL,
        IsSystem BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME NOT NULL,
        UpdatedAt DATETIME NOT NULL
    );

    -- 创建唯一索引
    CREATE UNIQUE INDEX IX_Category_Name ON Category(Name);
END
GO

-- 创建浏览器表
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Browser')
BEGIN
    CREATE TABLE Browser (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        ExecutablePath NVARCHAR(300) NULL,
        IconPath NVARCHAR(300) NULL,
        IsDefault BIT NOT NULL DEFAULT 0,
        IsSystemDetected BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME NOT NULL,
        UpdatedAt DATETIME NOT NULL
    );

    -- 创建唯一索引
    CREATE UNIQUE INDEX IX_Browser_Name ON Browser(Name);
END
GO

-- 创建网站表
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Website')
BEGIN
    CREATE TABLE Website (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(200) NOT NULL,
        Url NVARCHAR(500) NOT NULL,
        CategoryId INT NOT NULL,
        BrowserId INT NULL,
        Tags NVARCHAR(200) NULL,
        IsFavorite BIT NOT NULL DEFAULT 0,
        AccessCount INT NOT NULL DEFAULT 0,
        LastAccessed DATETIME NULL,
        CreatedAt DATETIME NOT NULL,
        UpdatedAt DATETIME NOT NULL,

        -- 外键约束
        FOREIGN KEY (CategoryId) REFERENCES Category(Id),
        FOREIGN KEY (BrowserId) REFERENCES Browser(Id)
    );
END
GO

-- 插入默认数据
-- 插入默认分类
IF NOT EXISTS (SELECT * FROM Category WHERE Name = '其他网站')
BEGIN
    INSERT INTO Category (Name, Description, Color, IsSystem, CreatedAt, UpdatedAt) VALUES
    ('其他网站', '未分类的网站', '#007ACC', 1, GETDATE(), GETDATE()),
    ('搜索引擎', '各类搜索引擎', '#4285F4', 1, GETDATE(), GETDATE()),
    ('开发工具', '开发相关工具', '#00D2FF', 1, GETDATE(), GETDATE()),
    ('AI工具', '人工智能相关工具', '#FF6B6B', 1, GETDATE(), GETDATE());
END
GO

-- 插入默认浏览器
IF NOT EXISTS (SELECT * FROM Browser WHERE Name = 'Chrome')
BEGIN
    INSERT INTO Browser (Name, ExecutablePath, IsDefault, IsSystemDetected, CreatedAt, UpdatedAt) VALUES
    ('Chrome', 'chrome.exe', 1, 1, GETDATE(), GETDATE()),
    ('Edge', 'msedge.exe', 0, 1, GETDATE(), GETDATE()),
    ('Firefox', 'firefox.exe', 0, 1, GETDATE(), GETDATE());
END
GO

PRINT '数据库创建和初始化完成!';
GO