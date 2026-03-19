-- 数据库修复脚本
-- 解决CategoryId字段缺失和拼写错误问题

USE UrlManagerDB;
GO

-- 1. 确保Categories表存在并包含默认分类
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Categories' AND xtype='U')
BEGIN
    CREATE TABLE Categories (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Description NVARCHAR(300),
        CreatedAt DATETIME DEFAULT GETDATE(),
        UpdatedAt DATETIME DEFAULT GETDATE()
    );

    -- 添加默认分类
    INSERT INTO Categories (Name, Description) VALUES ('其他网站', '未分类的其他网站');
    INSERT INTO Categories (Name, Description) VALUES ('搜索引擎', '各类搜索引擎');
    INSERT INTO Categories (Name, Description) VALUES ('开发工具', '开发相关工具');
    INSERT INTO Categories (Name, Description) VALUES ('AI工具', '人工智能相关工具');

    PRINT 'Categories表创建成功，已添加默认分类';
END
ELSE
BEGIN
    -- 确保默认分类存在
    IF NOT EXISTS (SELECT * FROM Categories WHERE Name = '其他网站')
    BEGIN
        INSERT INTO Categories (Name, Description) VALUES ('其他网站', '未分类的其他网站');
    END
    PRINT 'Categories表已存在，已验证默认分类';
END
GO

-- 2. 确保Browsers表存在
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

    -- 添加默认浏览器
    INSERT INTO Browsers (Name, ExecutablePath, IsSystemDetected) VALUES ('Chrome', 'chrome.exe', 1);
    INSERT INTO Browsers (Name, ExecutablePath, IsSystemDetected) VALUES ('Edge', 'msedge.exe', 1);
    INSERT INTO Browsers (Name, ExecutablePath, IsSystemDetected) VALUES ('Firefox', 'firefox.exe', 1);

    PRINT 'Browsers表创建成功，已添加默认浏览器';
END
ELSE
BEGIN
    PRINT 'Browsers表已存在';
END
GO

-- 3. 修复Websites表的CategoryId字段问题
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Websites' AND xtype='U')
BEGIN
    CREATE TABLE Websites (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(200) NOT NULL,
        Url NVARCHAR(500) NOT NULL,
        DefaultBrowserId INT,
        CategoryId INT DEFAULT 1,
        CreatedAt DATETIME DEFAULT GETDATE(),
        UpdatedAt DATETIME DEFAULT GETDATE(),
        FOREIGN KEY (DefaultBrowserId) REFERENCES Browsers(Id),
        FOREIGN KEY (CategoryId) REFERENCES Categories(Id)
    );

    PRINT 'Websites表创建成功';
END
ELSE
BEGIN
    -- 修复已存在的Websites表

    -- 3.1 检查并修复Categoryld拼写错误
    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Websites') AND name = 'Categoryld')
    BEGIN
        EXEC sp_rename 'Websites.Categoryld', 'CategoryId', 'COLUMN';
        PRINT '已修复Categoryld字段名拼写错误';
    END

    -- 3.2 确保CategoryId字段存在
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Websites') AND name = 'CategoryId')
    BEGIN
        ALTER TABLE Websites ADD CategoryId INT DEFAULT 1;
        PRINT '已添加缺失的CategoryId字段';
    END

    -- 3.3 确保CategoryId字段类型正确
    DECLARE @ColumnType NVARCHAR(50);
    SELECT @ColumnType = TYPE_NAME(system_type_id)
    FROM sys.columns
    WHERE object_id = OBJECT_ID('Websites') AND name = 'CategoryId';

    IF @ColumnType != 'int'
    BEGIN
        -- 创建临时列
        ALTER TABLE Websites ADD CategoryId_Temp INT;

        -- 复制数据
        EXEC('UPDATE Websites SET CategoryId_Temp = TRY_CAST(CategoryId AS INT)');

        -- 删除原列
        ALTER TABLE Websites DROP COLUMN CategoryId;

        -- 重命名临时列
        EXEC sp_rename 'Websites.CategoryId_Temp', 'CategoryId', 'COLUMN';

        PRINT '已修复CategoryId字段类型';
    END

    -- 3.4 添加外键约束
    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID('Websites') AND name = 'FK_Websites_Categories')
    BEGIN
        ALTER TABLE Websites ADD CONSTRAINT FK_Websites_Categories FOREIGN KEY (CategoryId) REFERENCES Categories(Id);
        PRINT '已添加CategoryId外键约束';
    END

    PRINT 'Websites表修复完成';
END
GO

PRINT '数据库修复完成!';
GO