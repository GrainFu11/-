# 小满的网址管理器

一个简洁高效的网址管理工具，支持多浏览器快速打开，替代浏览器书签管理功能。

## 功能特性

### 🌟 核心功能
- **网址管理**：添加、编辑、删除自定义网址
- **浏览器管理**：自动检测系统浏览器，支持添加自定义浏览器
- **快速打开**：支持为每个网址指定默认浏览器，一键快速打开
- **智能搜索**：支持按网站名称或网址关键字搜索
- **现代化界面**：参考 OpenAI 网站设计，简洁美观

### 🎯 技术特点
- **技术栈**：C# + .NET Framework 4.8 + WinForms
- **数据存储**：SQL Server 数据库，自动建表
- **浏览器支持**：自动检测 Edge、Chrome、Firefox、IE
- **用户体验**：现代化 UI 设计，操作直观便捷

## 项目结构

```
小满的网址管理器/
├── Program.cs                    # 应用程序入口
├── MainForm.cs                   # 主窗体 - 网址列表和管理
├── MainForm.Designer.cs          # 主窗体设计器代码
├── App.config                    # 配置文件（数据库连接）
├── 小满的网址管理器.csproj      # 项目文件
├── Properties/
│   └── AssemblyInfo.cs          # 程序集信息
├── Models/
│   ├── Website.cs               # 网站实体类
│   └── Browser.cs               # 浏览器实体类
├── Database/
│   └── DatabaseHelper.cs        # 数据库操作类
├── Forms/
│   ├── AddEditWebsiteForm.cs    # 添加/编辑网站窗体
│   ├── AddEditWebsiteForm.Designer.cs
│   ├── BrowserManagerForm.cs    # 浏览器管理窗体
│   ├── BrowserManagerForm.Designer.cs
│   ├── BrowserSelectionForm.cs  # 浏览器选择窗体
│   └── BrowserSelectionForm.Designer.cs
├── Utils/
│   └── BrowserDetector.cs       # 浏览器检测工具
└── README.md                     # 说明文档
```

## 数据库设计

### 浏览器表 (Browsers)
```sql
CREATE TABLE Browsers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,           -- 浏览器名称
    ExecutablePath NVARCHAR(500) NOT NULL, -- 可执行文件路径
    IsSystemDetected BIT DEFAULT 0,        -- 是否为系统检测
    CreatedAt DATETIME DEFAULT GETDATE(),   -- 创建时间
    UpdatedAt DATETIME DEFAULT GETDATE()    -- 更新时间
)
```

### 网站表 (Websites)
```sql
CREATE TABLE Websites (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,           -- 网站名称
    Url NVARCHAR(500) NOT NULL,            -- 网址
    DefaultBrowserId INT,                  -- 默认浏览器ID
    CreatedAt DATETIME DEFAULT GETDATE(),   -- 创建时间
    UpdatedAt DATETIME DEFAULT GETDATE(),   -- 更新时间
    FOREIGN KEY (DefaultBrowserId) REFERENCES Browsers(Id)
)
```

## 快速开始

### 环境要求
- Windows 7 或更高版本
- .NET Framework 4.8
- SQL Server 2012 或更高版本

### 安装步骤

1. **数据库配置**
   - 修改 `App.config` 中的连接字符串：
   ```xml
   <connectionStrings>
       <add name="DefaultConnection"
            connectionString="Server=(local);Database=UrlManagerDB;Integrated Security=true;"
            providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```

2. **编译运行**
   - 使用 Visual Studio 2019 或更高版本打开项目
   - 编译并运行程序
   - 程序首次启动时会自动创建数据库表并检测系统浏览器

### 使用说明

#### 1. 添加网址
- 点击"添加网址"按钮
- 输入网站名称和网址
- 选择默认浏览器（可选）
- 点击保存

#### 2. 管理浏览器
- 点击"浏览器管理"按钮
- 程序会自动检测已安装的浏览器
- 可添加自定义浏览器
- 可编辑或删除用户添加的浏览器

#### 3. 快速打开网址
- 双击网址列表中的任意网站
- 或选中网站后点击"打开选中网站"
- 在弹出的浏览器选择窗口中选择浏览器
- 支持使用默认浏览器直接打开

#### 4. 搜索功能
- 在顶部搜索框输入关键词
- 实时筛选匹配的网站名称或网址

## 界面设计

### 主界面
![主界面设计]
- **顶部**：标题、搜索框、功能按钮
- **中部**：网址列表（DataGridView）
- **底部**：操作按钮
- **样式**：现代化扁平设计，白底蓝色调

### 特色设计
- **字体**：Segoe UI，清晰现代
- **颜色**：白色背景，蓝色点缀，浅灰分隔
- **布局**：合理留白，控件间距舒适
- **交互**：鼠标悬停效果，直观操作反馈

## 核心类说明

### DatabaseHelper
数据库操作的核心类，提供：
- 数据库初始化
- 表创建
- 增删改查操作
- 搜索功能

### BrowserDetector
浏览器检测工具，支持：
- 自动检测 Edge、Chrome、Firefox、IE
- 从注册表和文件系统查找
- 异常处理和错误恢复

### MainForm
主窗体，包含：
- 网址列表显示
- 搜索功能
- 操作按钮
- 右键菜单
- 现代化样式

## 配置选项

### 数据库连接
```xml
<!-- 使用 Windows 身份验证 -->
<add name="DefaultConnection"
     connectionString="Server=localhost;Database=UrlManagerDB;Integrated Security=true;"
     providerName="System.Data.SqlClient" />

<!-- 使用 SQL Server 身份验证 -->
<add name="DefaultConnection"
     connectionString="Server=localhost;Database=UrlManagerDB;User Id=username;Password=password;"
     providerName="System.Data.SqlClient" />
```

## 常见问题

### Q: 程序启动时报数据库连接错误？
A: 检查 SQL Server 服务是否启动，连接字符串配置是否正确。

### Q: 无法检测到浏览器？
A: 确认浏览器已正确安装，或手动添加浏览器可执行文件路径。

### Q: 如何修改界面样式？
A: 在 `MainForm.cs` 的 `ApplyModernStyle()` 方法中调整颜色和字体。

## 版本历史

### v1.0.0 (2024-01)
- 首次发布
- 完整的网址管理功能
- 浏览器自动检测
- 现代化界面设计

## 许可证

MIT License

## 作者

小满工作室

---

**小满的网址管理器** - 让网址管理更简单，让上网更高效！ 🚀
