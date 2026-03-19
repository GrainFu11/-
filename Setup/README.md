# 小满的网址管理器 - 安装包制作说明

## 快速使用

1. **安装 Inno Setup**（如果没有）
   - 下载地址: https://jrsoftware.org/isdl.php
   - 选择 `innosetup-6.x.x.exe` 下载安装

2. **生成安装包**
   - 双击运行 `build_setup.bat`
   - 等待编译完成
   - 安装包位于 `Output\小满的网址管理器_Setup.exe`

## 手动生成

如果批处理脚本无法运行，可以手动操作：

1. 用 Visual Studio 或命令行编译主程序:
   ```
   cd 小满的网址管理器
   dotnet build -c Release
   ```

2. 打开 Inno Setup Compiler

3. 打开 `setup.iss` 文件

4. 点击菜单 `Build` -> `Compile`

## 自定义图标

1. 准备一个 `.ico` 格式的图标文件（推荐 256x256 像素）
2. 命名为 `cat.ico` 放到 `小满的网址管理器` 目录
3. 编辑 `setup.iss`，取消 `SetupIconFile` 行的注释

## 目录结构

```
小满的网址管理器/
├── 小满的网址管理器/          # 主程序源码
│   └── bin/Release/          # 编译输出
├── Setup/                    # 安装程序
│   ├── setup.iss             # Inno Setup 脚本
│   ├── build_setup.bat       # 一键生成脚本
│   └── Output/               # 安装包输出目录
│       └── 小满的网址管理器_Setup.exe
└── README.md
```

## 分发给他人

将 `Output\小满的网址管理器_Setup.exe` 发给他人即可：
- 无需安装 .NET Framework（Windows 10/11 自带）
- 无需安装数据库（SQLite 嵌入式）
- 双击安装即可使用
