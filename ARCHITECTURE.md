# 网址管理器 - Logo自动捕获与行内操作按钮架构设计

## 一、需求概述

### 1.1 目标功能
1. **Logo自动捕获**：添加网址时自动获取网站Logo/Favicon，存储到数据库
2. **行内操作按钮**：在每行末尾添加操作按钮（打开、编辑、删除）

### 1.2 预期效果
```
┌────────────────────────────────────────────────────────────────────────────┐
│ 🔍 搜索...                                                                 │
├──────┬──────────────┬─────────────────────────────┬────────┬────────┬──────┤
│ Logo │ 名称         │ 网址                        │ 分类   │ 浏览器 │ 操作 │
├──────┼──────────────┼─────────────────────────────┼────────┼────────┼──────┤
│ [G]  │ Google       │ https://www.google.com      │ 搜索   │ Chrome │ ⋮    │
│ [G]  │ GitHub       │ https://github.com          │ 开发   │ Edge   │ ⋮    │
│ [B]  │ Baidu        │ https://www.baidu.com       │ 搜索   | 默认   │ ⋮    │
└──────┴──────────────┴─────────────────────────────┴────────┴────────┴──────┘
```

---

## 二、数据库层改造

### 2.1 Websites表结构扩展

```sql
-- 在Websites表添加Logo相关字段
ALTER TABLE Websites ADD LogoUrl NVARCHAR(500) NULL;        -- Logo外部URL
ALTER TABLE Websites ADD LogoData VARBINARY(MAX) NULL;      -- Logo二进制数据（本地存储）
ALTER TABLE Websites ADD LogoContentType NVARCHAR(100) NULL; -- 图片类型（image/png, image/x-icon等）
```

### 2.2 推荐方案：混合存储策略
- **优先存储URL**：节省数据库空间，适合稳定的Logo源
- **备选存储二进制**：当URL不可用时，下载并存储图片数据
- **默认占位图**：无法获取Logo时使用默认图标

### 2.3 DatabaseHelper.cs 新增方法

```csharp
// 需要新增的方法：
public void UpdateWebsiteLogo(int websiteId, string logoUrl, byte[] logoData, string contentType);
public byte[] GetWebsiteLogo(int websiteId);
```

---

## 三、Logo获取服务设计

### 3.1 新建服务类：Services/LogoFetcherService.cs

```
Services/
└── LogoFetcherService.cs   // Logo获取核心服务
```

### 3.2 Logo获取策略（优先级从高到低）

```
1. Google Favicon API（最快最稳定）
   https://www.google.com/s2/favicons?domain=example.com&sz=64

2. DuckDuckGo Favicon API（备选）
   https://icons.duckduckgo.com/ip3/example.com.ico

3. 直接请求网站favicon（需处理重定向）
   https://example.com/favicon.ico

4. 解析HTML获取（最复杂）
   - <link rel="icon">
   - <link rel="apple-touch-icon">
   - <link rel="manifest"> 中的 icons
```

### 3.3 LogoFetcherService 核心接口

```csharp
namespace 小满的网址管理器.Services
{
    public class LogoFetcherService
    {
        // 主入口：获取Logo
        public async Task<LogoResult> FetchLogoAsync(string url);

        // 从URL提取域名
        private string ExtractDomain(string url);

        // 尝试多种来源获取
        private async Task<byte[]> TryFetchFromMultipleSources(string domain);

        // 下载图片并转换为标准格式
        private byte[] NormalizeImage(byte[] rawData, int targetSize = 32);
    }

    public class LogoResult
    {
        public bool Success { get; set; }
        public byte[] ImageData { get; set; }      // 图片二进制数据
        public string ContentType { get; set; }     // MIME类型
        public string SourceUrl { get; set; }       // 来源URL
        public string ErrorMessage { get; set; }    // 错误信息
    }
}
```

### 3.4 实现要点

```csharp
// 使用 HttpClient 获取Logo
private static readonly HttpClient _httpClient = new HttpClient
{
    Timeout = TimeSpan.FromSeconds(10)
};

// 关键实现细节：
// 1. 设置User-Agent避免被拒绝
// 2. 处理ICO格式转换为PNG
// 3. 统一缩放到32x32或64x64
// 4. 异步获取，不阻塞UI
```

---

## 四、Models层扩展

### 4.1 Website.cs 扩展

```csharp
public class Website
{
    // 现有字段...
    public int Id { get; set; }
    public string Name { get; set; }
    public string Url { get; set; }
    public int CategoryId { get; set; }
    public int DefaultBrowserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // 新增字段
    public string LogoUrl { get; set; }           // Logo外部URL
    public byte[] LogoData { get; set; }          // Logo二进制数据
    public string LogoContentType { get; set; }   // 图片类型

    // 非数据库字段，运行时使用
    [Ignore]
    public Image LogoImage { get; set; }          // 显示用的Image对象
    public string CategoryName { get; set; }      // 分类名称（关联查询）
    public string BrowserName { get; set; }       // 浏览器名称（关联查询）
}
```

---

## 五、UI层改造

### 5.1 DataGridView 列结构调整

```
现有列：
[名称] [网址] [分类] [浏览器]

新增列：
[Logo] [名称] [网址] [分类] [浏览器] [操作]
  ↑                                      ↑
图像列                               按钮列/下拉菜单
```

### 5.2 CCSwitchMainForm.cs 改造要点

#### 5.2.1 新增Logo列（DataGridViewImageColumn）

```csharp
private DataGridViewImageColumn _colLogo;

private void BuildCCSwitchDataGrid()
{
    // ... 现有代码 ...

    // Logo列 - 放在最前面
    _colLogo = new DataGridViewImageColumn
    {
        Name = "colLogo",
        HeaderText = "",
        Width = 48,
        ImageLayout = DataGridViewImageCellLayout.Zoom,
        DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = CCSwitchTheme.SurfaceWhite,
            SelectionBackColor = CCSwitchTheme.StateActive,
            Padding = new Padding(8, 8, 8, 8)
        }
    };

    // 操作列 - 放在最后
    var colActions = new DataGridViewButtonColumn
    {
        Name = "colActions",
        HeaderText = "操作",
        Width = 80,
        Text = "⋮",
        UseColumnTextForButtonValue = false
    };

    // 列顺序：Logo → 名称 → 网址 → 分类 → 浏览器 → 操作
}
```

#### 5.2.2 操作按钮实现方案

**方案A：单按钮下拉菜单（推荐）**
```
点击 ⋮ 按钮弹出上下文菜单：
┌──────────┐
│ ▶ 打开   │
│ ✏ 编辑   │
│ 🗑 删除   │
└──────────┘
```

**方案B：多按钮列**
```
每行显示多个小按钮：[▶] [✏] [🗑]
```

**推荐方案A**，更简洁美观。

#### 5.2.3 数据绑定改造

```csharp
private void LoadData()
{
    var websites = _dbHelper.GetWebsitesWithDetails(); // 新方法：关联查询

    foreach (var website in websites)
    {
        // 加载Logo图片
        if (website.LogoData != null && website.LogoData.Length > 0)
        {
            using (var ms = new MemoryStream(website.LogoData))
            {
                website.LogoImage = Image.FromStream(ms);
            }
        }
        else
        {
            website.LogoImage = GetDefaultLogo(); // 默认图标
        }
    }

    _dgvWebsites.DataSource = websites;
}
```

---

## 六、添加网址流程改造

### 6.1 AddEditWebsiteForm.cs 改造

```
现有流程：
用户输入URL → 保存到数据库

新流程：
用户输入URL → 自动获取Logo → 预览Logo → 用户确认 → 保存到数据库
```

### 6.2 Logo获取时机

```
1. 用户输入URL后失去焦点时（自动预览）
2. 用户点击"获取Logo"按钮时（手动触发）
3. 保存时自动获取（后台异步）
```

### 6.3 异步获取实现

```csharp
// 在AddEditWebsiteForm中
private async void txtUrl_Leave(object sender, EventArgs e)
{
    string url = txtUrl.Text.Trim();
    if (!string.IsNullOrEmpty(url) && Uri.TryCreate(url, UriKind.Absolute, out _))
    {
        picLogoPreview.Image = Properties.Resources.loading; // 显示加载动画

        var result = await _logoFetcher.FetchLogoAsync(url);

        if (result.Success)
        {
            _currentLogoData = result.ImageData;
            using (var ms = new MemoryStream(result.ImageData))
            {
                picLogoPreview.Image = Image.FromStream(ms);
            }
        }
        else
        {
            picLogoPreview.Image = Properties.Resources.default_logo;
        }
    }
}
```

---

## 七、文件结构总览

```
小满的网址管理器/
├── Models/
│   └── Website.cs              [修改] 添加Logo字段
├── Services/
│   └── LogoFetcherService.cs   [新增] Logo获取服务
├── Database/
│   └── DatabaseHelper.cs       [修改] 添加Logo相关方法
├── Forms/
│   ├── CCSwitchMainForm.cs     [修改] DataGridView改造
│   └── AddEditWebsiteForm.cs   [修改] 添加Logo预览
└── Components/
    └── CCSwitchActionButton.cs [可选] 自定义操作按钮控件
```

---

## 八、实现步骤（推荐顺序）

### 第一阶段：数据库与模型
1. [ ] 修改DatabaseHelper.cs，添加Logo字段到建表SQL
2. [ ] 扩展Website.cs模型，添加Logo属性
3. [ ] 添加UpdateWebsiteLogo/GetWebsiteLogo方法

### 第二阶段：Logo获取服务
4. [ ] 创建LogoFetcherService.cs
5. [ ] 实现Google Favicon API获取
6. [ ] 实现DuckDuckGo备选方案
7. [ ] 实现图片格式转换（ICO→PNG）

### 第三阶段：UI改造
8. [ ] 修改CCSwitchMainForm.cs，添加Logo列
9. [ ] 添加操作按钮列
10. [ ] 实现操作菜单（打开/编辑/删除）
11. [ ] 修改LoadData方法，加载Logo图片

### 第四阶段：添加网址流程
12. [ ] 修改AddEditWebsiteForm.cs，添加Logo预览
13. [ ] 实现URL输入后自动获取Logo
14. [ ] 保存时存储Logo数据

### 第五阶段：优化与测试
15. [ ] 添加Logo缓存机制
16. [ ] 处理异常情况（网络失败、无效图片等）
17. [ ] 测试各种网站的Logo获取

---

## 九、关键技术点

### 9.1 ICO格式处理
```csharp
// ICO可能包含多帧，需要提取最大帧
// 使用 System.Drawing.Icon 类处理
using (var icon = new Icon(new MemoryStream(icoData)))
{
    var bmp = icon.ToBitmap();
    // 转换为PNG格式存储
}
```

### 9.2 图片尺寸统一
```csharp
// 统一缩放到32x32或64x64
private Bitmap ResizeImage(Image original, int size)
{
    var resized = new Bitmap(size, size);
    using (var g = Graphics.FromImage(resized))
    {
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.DrawImage(original, 0, 0, size, size);
    }
    return resized;
}
```

### 9.3 异步不阻塞UI
```csharp
// 使用Task.Run在后台线程获取
await Task.Run(() => _logoFetcher.FetchLogoAsync(url));
```

---

## 十、注意事项

1. **网络超时**：设置合理的超时时间（建议10秒）
2. **异常处理**：获取失败时使用默认图标，不影响主流程
3. **数据库大小**：Logo数据建议限制在32KB以内
4. **缓存策略**：已获取的Logo可缓存，避免重复请求
5. **HTTPS处理**：处理HTTPS证书问题
6. **性能优化**：批量获取时使用并行请求

---

## 十一、后续扩展

1. **Logo手动上传**：允许用户上传自定义Logo
2. **Logo编辑**：提供简单的图片编辑功能
3. **批量刷新**：重新获取所有网站的Logo
4. **云同步**：Logo上传到云存储

---

**文档版本**：v1.0
**创建日期**：2026-03-17
**适用项目**：小满的网址管理器
