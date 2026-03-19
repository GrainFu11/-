using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using 小满的网址管理器.Components;
using 小满的网址管理器.Themes;
using 小满的网址管理器.Database;
using 小满的网址管理器.Models;
using 小满的网址管理器.Services;

namespace 小满的网址管理器.Forms
{
    /// <summary>
    /// CC-Switch风格主窗体
    /// 极简主义设计，卡片式布局，现代化交互
    /// </summary>
    public partial class CCSwitchMainForm : Form
    {
        private readonly DatabaseHelper _dbHelper;
        private readonly LogoFetcherService _logoFetcher;
        private TableLayoutPanel _mainLayout;
        private Panel _headerCard;
        private Panel _toolbarCard;
        private Panel _searchCard;
        private Panel _contentCard;

        private CCSwitchSearchBox _searchBox;
        private DataGridView _dgvWebsites;
        private DataGridViewImageColumn _colLogo;
        private ContextMenuStrip _actionMenu;
        private List<Website> _websites;
        private List<Browser> _browsers;
        private List<Category> _categories;
        private List<Website> _filteredWebsites;
        private Image _defaultLogo;

        public CCSwitchMainForm()
        {
            _dbHelper = new DatabaseHelper();
            _logoFetcher = new LogoFetcherService();
            InitializeDefaultLogo();
            InitializeCCSwitchComponent();
            SetupCCSwitchLayout();
            ApplyCCSwitchTheme();
            InitializeDatabase();
            InitializeActionMenu();
            LoadData();
        }

        private void InitializeDefaultLogo()
        {
            // 创建默认Logo（一个简单的地球图标）
            _defaultLogo = CreateDefaultLogo(32);
        }

        /// <summary>
        /// 创建可爱的小猫图标
        /// </summary>
        private Icon CreateCatIcon()
        {
            var size = 32;
            var bmp = new Bitmap(size, size);

            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // 猫脸背景 - 橙色
                using (var faceBrush = new SolidBrush(Color.FromArgb(255, 180, 100)))
                {
                    // 圆形脸
                    g.FillEllipse(faceBrush, 4, 6, 24, 22);
                }

                // 左耳朵
                using (var earBrush = new SolidBrush(Color.FromArgb(255, 180, 100)))
                {
                    var leftEar = new Point[] {
                        new Point(6, 10),
                        new Point(2, 0),
                        new Point(12, 6)
                    };
                    g.FillPolygon(earBrush, leftEar);
                }

                // 右耳朵
                using (var earBrush = new SolidBrush(Color.FromArgb(255, 180, 100)))
                {
                    var rightEar = new Point[] {
                        new Point(26, 10),
                        new Point(30, 0),
                        new Point(20, 6)
                    };
                    g.FillPolygon(earBrush, rightEar);
                }

                // 内耳 - 粉色
                using (var innerEarBrush = new SolidBrush(Color.FromArgb(255, 180, 180)))
                {
                    var leftInnerEar = new Point[] {
                        new Point(7, 8),
                        new Point(5, 2),
                        new Point(11, 6)
                    };
                    g.FillPolygon(innerEarBrush, leftInnerEar);

                    var rightInnerEar = new Point[] {
                        new Point(25, 8),
                        new Point(27, 2),
                        new Point(21, 6)
                    };
                    g.FillPolygon(innerEarBrush, rightInnerEar);
                }

                // 眼睛 - 大眼睛
                using (var eyeBrush = new SolidBrush(Color.FromArgb(40, 40, 40)))
                {
                    // 左眼
                    g.FillEllipse(eyeBrush, 8, 12, 5, 6);
                    // 右眼
                    g.FillEllipse(eyeBrush, 19, 12, 5, 6);
                }

                // 眼睛高光
                using (var highlightBrush = new SolidBrush(Color.White))
                {
                    g.FillEllipse(highlightBrush, 9, 13, 2, 2);
                    g.FillEllipse(highlightBrush, 20, 13, 2, 2);
                }

                // 鼻子 - 粉色三角形
                using (var noseBrush = new SolidBrush(Color.FromArgb(255, 150, 150)))
                {
                    var nose = new Point[] {
                        new Point(16, 18),
                        new Point(14, 21),
                        new Point(18, 21)
                    };
                    g.FillPolygon(noseBrush, nose);
                }

                // 嘴巴 - 微笑
                using (var mouthPen = new Pen(Color.FromArgb(80, 80, 80), 1.5f))
                {
                    // 左边嘴巴
                    g.DrawArc(mouthPen, 10, 19, 6, 6, 0, 180);
                    // 右边嘴巴
                    g.DrawArc(mouthPen, 16, 19, 6, 6, 0, 180);
                }

                // 胡须
                using (var whiskerPen = new Pen(Color.FromArgb(80, 80, 80), 1f))
                {
                    // 左边胡须
                    g.DrawLine(whiskerPen, 4, 17, 10, 18);
                    g.DrawLine(whiskerPen, 4, 20, 10, 20);
                    g.DrawLine(whiskerPen, 4, 23, 10, 22);
                    // 右边胡须
                    g.DrawLine(whiskerPen, 28, 17, 22, 18);
                    g.DrawLine(whiskerPen, 28, 20, 22, 20);
                    g.DrawLine(whiskerPen, 28, 23, 22, 22);
                }
            }

            // 转换为Icon
            var hIcon = bmp.GetHicon();
            return Icon.FromHandle(hIcon);
        }

        private Bitmap CreateDefaultLogo(int size)
        {
            var bmp = new Bitmap(size, size);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // 绘制圆形背景
                using (var brush = new SolidBrush(CCSwitchTheme.TextTertiary))
                {
                    g.FillEllipse(brush, 2, 2, size - 4, size - 4);
                }

                // 绘制简单的地球图标
                using (var pen = new Pen(Color.White, 2))
                {
                    // 外圈
                    g.DrawEllipse(pen, 6, 6, size - 12, size - 12);
                    // 横线
                    g.DrawLine(pen, 6, size / 2, size - 6, size / 2);
                    // 竖线
                    g.DrawLine(pen, size / 2, 6, size / 2, size - 6);
                }
            }
            return bmp;
        }

        private void InitializeCCSwitchComponent()
        {
            // CC-Switch风格窗体设置 (优化尺寸和响应式)
            Text = "网址管理器";
            Size = new Size(1000, 700); // 稍微紧凑的尺寸
            MinimumSize = new Size(800, 600);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font(new FontFamily("Segoe UI"), 10F, FontStyle.Regular);
            BackColor = CCSwitchTheme.BackgroundPrimary;

            // 设置可爱的小猫图标
            try
            {
                Icon = CreateCatIcon();
            }
            catch
            {
                // 如果创建图标失败，使用默认图标
            }

            // 启用双缓冲
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw, true);
        }

        private void SetupCCSwitchLayout()
        {
            // 主布局 - CC-Switch风格的响应式布局 (优化间距)
            _mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(12), // 减少内边距
                RowStyles = {
                    new RowStyle(SizeType.Absolute, 70F),   // 标题卡片 (减少高度)
                    new RowStyle(SizeType.AutoSize),        // 工具栏卡片 (自适应高度)
                    new RowStyle(SizeType.Absolute, 50F),   // 搜索卡片 (减少高度)
                    new RowStyle(SizeType.Percent, 100F)    // 内容卡片
                },
                BackColor = CCSwitchTheme.BackgroundPrimary,
                CellBorderStyle = TableLayoutPanelCellBorderStyle.None
            };

            // 构建各个卡片区域
            BuildCCSwitchHeaderCard();
            BuildCCSwitchToolbarCard();
            BuildCCSwitchSearchCard();
            BuildCCSwitchContentCard();

            Controls.Add(_mainLayout);
        }

        private void BuildCCSwitchHeaderCard()
        {
            _headerCard = CreateCard(70); // 与主布局行高一致

            var headerLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(20, 6, 20, 8), // 上下均衡padding
                Margin = new Padding(0),
                RowStyles = {
                    new RowStyle(SizeType.Percent, 60F), // 主标题占60%
                    new RowStyle(SizeType.Percent, 40F)  // 副标题占40%
                }
            };

            var titleLabel = new Label
            {
                Text = "🐱 网址管理器",
                Font = new Font(new FontFamily("Segoe UI"), 16F, FontStyle.Bold),
                ForeColor = CCSwitchTheme.TextPrimary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = false,
                Margin = new Padding(0)
            };

            var subtitleLabel = new Label
            {
                Text = "高效管理您的常用网站",
                Font = new Font(new FontFamily("Segoe UI"), 9F),
                ForeColor = CCSwitchTheme.TextSecondary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = false,
                Margin = new Padding(0)
            };

            headerLayout.Controls.Add(titleLabel, 0, 0);
            headerLayout.Controls.Add(subtitleLabel, 0, 1);
            _headerCard.Controls.Add(headerLayout);
            _mainLayout.Controls.Add(_headerCard, 0, 0);
        }

        private void BuildCCSwitchToolbarCard()
        {
            _toolbarCard = CreateCard(0); // 使用AutoSize
            _toolbarCard.AutoSize = true;

            var toolbarLayout = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                WrapContents = true, // 允许换行
                Padding = new Padding(16, 8, 0, 8) // 减少内边距
            };

            // CC-Switch风格按钮 (添加图标，统一风格)
            var buttons = new[]
            {
                new { Text = "➕ 添加网站", Color = CCSwitchTheme.AccentBlue, IsPrimary = true, Tooltip = "添加新网站" },
                new { Text = "✏️ 编辑网站", Color = CCSwitchTheme.TextSecondary, IsPrimary = false, Tooltip = "编辑选中网站" },
                new { Text = "🗑️ 删除网站", Color = CCSwitchTheme.AccentRed, IsPrimary = false, Tooltip = "删除选中网站" },
                new { Text = "🔗 打开网站", Color = CCSwitchTheme.AccentGreen, IsPrimary = false, Tooltip = "使用默认浏览器打开" },
                new { Text = "📁 管理分类", Color = CCSwitchTheme.TextSecondary, IsPrimary = false, Tooltip = "管理网站分类" },
                new { Text = "⚙️ 浏览器设置", Color = CCSwitchTheme.TextSecondary, IsPrimary = false, Tooltip = "设置默认浏览器" }
            };

            foreach (var btn in buttons)
            {
                var button = new CCSwitchButton
                {
                    Text = btn.Text,
                    Size = new Size(110, 32), // 统一按钮宽度
                    Margin = new Padding(0, 0, 12, 4), // 统一按钮间距12px
                    TabStop = false
                };

                // 统一按钮颜色方案
                if (btn.IsPrimary)
                {
                    button.BackColor = btn.Color; // 主按钮使用强调色
                    button.ForeColor = Color.White;
                }
                else
                {
                    button.BackColor = CCSwitchTheme.SurfaceWhite; // 次要按钮使用白色背景
                    button.ForeColor = btn.Color; // 文字使用对应颜色
                }

                // 添加按钮点击事件
                button.Click += (s, e) => HandleButtonClick(btn.Text);

                // 添加工具提示
                var toolTip = new ToolTip
                {
                    ToolTipTitle = btn.Tooltip,
                    IsBalloon = false,
                    ToolTipIcon = ToolTipIcon.Info
                };
                toolTip.SetToolTip(button, btn.Tooltip);

                toolbarLayout.Controls.Add(button);
            }

            _toolbarCard.Controls.Add(toolbarLayout);
            _mainLayout.Controls.Add(_toolbarCard, 0, 1);
        }

        private void BuildCCSwitchSearchCard()
        {
            _searchCard = CreateCard(50); // 减少高度

            var searchLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 1,
                Padding = new Padding(16, 8, 16, 8) // 减少内边距
            };

            _searchBox = new CCSwitchSearchBox
            {
                PlaceholderText = "搜索网站名称或网址...",
                Size = new Size(400, 36), // 增加搜索框宽度
                Dock = DockStyle.Fill, // 填充可用空间
                Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Bottom
            };

            // 绑定搜索事件
            _searchBox.SearchTextChanged += (s, e) => FilterWebsites();

            searchLayout.Controls.Add(_searchBox, 0, 0);
            _searchCard.Controls.Add(searchLayout);
            _mainLayout.Controls.Add(_searchCard, 0, 2);
        }

        private void BuildCCSwitchContentCard()
        {
            _contentCard = CreateCard(0); // 高度由布局控制

            // 创建CC-Switch风格的数据网格
            BuildCCSwitchDataGrid();

            // 使用Panel包装DataGridView以优化填充
            var contentWrapper = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(8), // 内部间距
                BackColor = CCSwitchTheme.SurfaceWhite
            };
            contentWrapper.Controls.Add(_dgvWebsites);

            _contentCard.Controls.Add(contentWrapper);
            _mainLayout.Controls.Add(_contentCard, 0, 3);
        }

        /// <summary>
        /// 创建CC-Switch风格的卡片
        /// </summary>
        private Panel CreateCard(int height)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = CCSwitchTheme.SurfaceWhite,
                Padding = new Padding(0)
            };

            if (height > 0)
            {
                card.Height = height;
            }

            // 添加轻微阴影效果
            card.Paint += (s, e) =>
            {
                Pen shadowPen = new Pen(CCSwitchTheme.ShadowColor, 1);
                e.Graphics.DrawRectangle(shadowPen, 0, 0, card.Width - 1, card.Height - 1);
            };

            return card;
        }

        private void BuildCCSwitchDataGrid()
        {
            _dgvWebsites = new DataGridView
            {
                // 基础设置
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false, // 隐藏行头列，消除冗余空白列
                MultiSelect = false,

                // CC-Switch风格样式
                BackgroundColor = CCSwitchTheme.SurfaceWhite,
                BorderStyle = BorderStyle.None,
                GridColor = CCSwitchTheme.DividerColor,

                // 字体和行高 - CC-Switch风格 (优化行高)
                Font = new Font(new FontFamily("Segoe UI"), 10F),
                ColumnHeadersHeight = 48, // 增加标题高度
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,

                // 启用双缓冲
                // DoubleBuffered = true; // DataGridView不支持直接设置DoubleBuffered
            };

            // 单独设置RowTemplate.Height（不能在对象初始化器中设置）
            _dgvWebsites.RowTemplate.Height = 56;

            // Logo列 - 放在最前面
            _colLogo = new DataGridViewImageColumn
            {
                Name = "colLogo",
                HeaderText = "",
                Width = 48,
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = CCSwitchTheme.BackgroundSecondary,
                    SelectionBackColor = CCSwitchTheme.StateActive,
                    Padding = new Padding(8, 8, 8, 8),
                    NullValue = _defaultLogo
                }
            };

            // 操作列 - 放在最后（增加宽度避免截断）
            var colActions = new DataGridViewTextBoxColumn
            {
                Name = "colActions",
                HeaderText = "更多",
                Width = 70,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = CCSwitchTheme.BackgroundSecondary,
                    SelectionBackColor = CCSwitchTheme.StateActive,
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };

            // 列定义 - CC-Switch风格 (自适应列宽，左对齐)
            _dgvWebsites.Columns.AddRange(new DataGridViewColumn[]
            {
                _colLogo,
                new DataGridViewTextBoxColumn
                {
                    Name = "colName",
                    HeaderText = "名称",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    FillWeight = 25F, // 25%宽度
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Font = new Font(new FontFamily("Segoe UI"), 10F, FontStyle.Regular),
                        ForeColor = CCSwitchTheme.TextPrimary,
                        Padding = new Padding(8, 0, 8, 0),
                        Alignment = DataGridViewContentAlignment.MiddleLeft
                    }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "colUrl",
                    HeaderText = "网址",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    FillWeight = 40F, // 40%宽度
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Font = new Font(new FontFamily("Segoe UI"), 10F),
                        ForeColor = CCSwitchTheme.TextSecondary,
                        Padding = new Padding(8, 0, 8, 0),
                        Alignment = DataGridViewContentAlignment.MiddleLeft
                    }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "colCategory",
                    HeaderText = "分类",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    FillWeight = 15F, // 15%宽度
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Font = new Font(new FontFamily("Segoe UI"), 10F),
                        ForeColor = CCSwitchTheme.TextSecondary,
                        Padding = new Padding(8, 0, 8, 0),
                        Alignment = DataGridViewContentAlignment.MiddleLeft
                    }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "colBrowser",
                    HeaderText = "浏览器",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    FillWeight = 20F, // 20%宽度
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Font = new Font(new FontFamily("Segoe UI"), 10F),
                        ForeColor = CCSwitchTheme.TextSecondary,
                        Padding = new Padding(8, 0, 8, 0),
                        Alignment = DataGridViewContentAlignment.MiddleLeft
                    }
                },
                colActions
            });

            // 应用CC-Switch风格
            ApplyCCSwitchDataGridStyle();

            // 事件处理
            _dgvWebsites.CellDoubleClick += DgvWebsites_CellDoubleClick;
            _dgvWebsites.SelectionChanged += DgvWebsites_SelectionChanged;
            _dgvWebsites.CellClick += DgvWebsites_CellClick;
            _dgvWebsites.CellMouseEnter += DgvWebsites_CellMouseEnter;
            _dgvWebsites.CellMouseLeave += DgvWebsites_CellMouseLeave;
            _dgvWebsites.CellClick += DgvWebsites_CategoryCellClick;
            _dgvWebsites.CellPainting += DgvWebsites_CellPainting;
        }

        private void DgvWebsites_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var column = _dgvWebsites.Columns[e.ColumnIndex];
                if (column.Name == "colActions")
                {
                    // 绘制背景
                    var backColor = _dgvWebsites.Rows[e.RowIndex].Selected
                        ? CCSwitchTheme.StateActive
                        : CCSwitchTheme.BackgroundSecondary;
                    using (var brush = new SolidBrush(backColor))
                    {
                        e.Graphics.FillRectangle(brush, e.CellBounds);
                    }

                    // 绘制居中的三点图标
                    var dotColor = _dgvWebsites.Rows[e.RowIndex].Selected
                        ? CCSwitchTheme.TextPrimary
                        : CCSwitchTheme.TextSecondary;
                    using (var brush = new SolidBrush(dotColor))
                    {
                        int dotSize = 4;
                        int spacing = 6;
                        int centerX = e.CellBounds.Left + e.CellBounds.Width / 2;
                        int centerY = e.CellBounds.Top + e.CellBounds.Height / 2;

                        // 绘制三个垂直居中的圆点
                        for (int i = -1; i <= 1; i++)
                        {
                            int x = centerX - dotSize / 2;
                            int y = centerY + i * spacing - dotSize / 2;
                            e.Graphics.FillEllipse(brush, x, y, dotSize, dotSize);
                        }
                    }

                    e.Handled = true;
                }
            }
        }

        private void DgvWebsites_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var column = _dgvWebsites.Columns[e.ColumnIndex];
                if (column.Name == "colActions")
                {
                    // 操作列悬停效果：改变背景色
                    var cell = _dgvWebsites.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    cell.Style.BackColor = CCSwitchTheme.StateHover;
                    _dgvWebsites.Cursor = Cursors.Hand;
                }
                else if (column.Name == "colCategory")
                {
                    // 分类列悬停效果：添加下划线样式
                    var cell = _dgvWebsites.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    cell.Style.Font = new Font(new FontFamily("Segoe UI"), 10F, FontStyle.Underline);
                    _dgvWebsites.Cursor = Cursors.Hand;
                }
            }
        }

        private void DgvWebsites_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var column = _dgvWebsites.Columns[e.ColumnIndex];
                if (column.Name == "colActions")
                {
                    // 恢复正常背景色
                    var cell = _dgvWebsites.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    cell.Style.BackColor = CCSwitchTheme.BackgroundSecondary;
                    _dgvWebsites.Cursor = Cursors.Default;
                }
                else if (column.Name == "colCategory")
                {
                    // 恢复正常样式
                    var cell = _dgvWebsites.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    cell.Style.Font = new Font(new FontFamily("Segoe UI"), 10F, FontStyle.Regular);
                    _dgvWebsites.Cursor = Cursors.Default;
                }
            }
        }

        private void DgvWebsites_CategoryCellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var column = _dgvWebsites.Columns[e.ColumnIndex];
                if (column.Name == "colCategory")
                {
                    // 点击分类列：筛选该分类的网站
                    var categoryName = _dgvWebsites.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString();
                    if (!string.IsNullOrEmpty(categoryName) && categoryName != "未分类")
                    {
                        _searchBox.Text = categoryName;
                        FilterWebsites();
                    }
                }
            }
        }

        private void InitializeActionMenu()
        {
            _actionMenu = new ContextMenuStrip();

            var openItem = new ToolStripMenuItem("▶ 打开");
            openItem.Click += (s, e) => OpenSelectedWebsite();
            _actionMenu.Items.Add(openItem);

            var editItem = new ToolStripMenuItem("✏ 编辑");
            editItem.Click += (s, e) => ShowEditWebsiteForm();
            _actionMenu.Items.Add(editItem);

            var deleteItem = new ToolStripMenuItem("🗑 删除");
            deleteItem.Click += (s, e) => DeleteSelectedWebsite();
            _actionMenu.Items.Add(deleteItem);
        }

        private void DgvWebsites_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var column = _dgvWebsites.Columns[e.ColumnIndex];
                if (column.Name == "colActions")
                {
                    // 选中当前行
                    _dgvWebsites.CurrentCell = _dgvWebsites.Rows[e.RowIndex].Cells[0];

                    // 显示操作菜单
                    var cellRect = _dgvWebsites.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);
                    _actionMenu.Show(_dgvWebsites, cellRect.Left, cellRect.Bottom);
                }
            }
        }


        private void ApplyCCSwitchDataGridStyle()
        {
            // CC-Switch风格标题栏 (左对齐，优化内边距)
            _dgvWebsites.EnableHeadersVisualStyles = false;
            _dgvWebsites.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = CCSwitchTheme.SurfaceWhite,
                ForeColor = CCSwitchTheme.TextPrimary,
                Font = new Font(new FontFamily("Segoe UI"), 10F, FontStyle.Regular),
                SelectionBackColor = CCSwitchTheme.SurfaceWhite,
                SelectionForeColor = CCSwitchTheme.TextPrimary,
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0)
            };

            // CC-Switch风格单元格 (左对齐，优化内边距)
            _dgvWebsites.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = CCSwitchTheme.BackgroundSecondary,
                ForeColor = CCSwitchTheme.TextPrimary,
                SelectionBackColor = CCSwitchTheme.StateActive,
                SelectionForeColor = CCSwitchTheme.TextPrimary,
                Padding = new Padding(8, 12, 8, 12),
                WrapMode = DataGridViewTriState.False,
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };

            // 交替行样式 - 统一灰色背景
            _dgvWebsites.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = CCSwitchTheme.BackgroundSecondary,
                ForeColor = CCSwitchTheme.TextPrimary,
                SelectionBackColor = CCSwitchTheme.StateActive,
                SelectionForeColor = CCSwitchTheme.TextPrimary,
                Padding = new Padding(8, 12, 8, 12),
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };

            // 边框样式
            _dgvWebsites.CellBorderStyle = DataGridViewCellBorderStyle.None;
            _dgvWebsites.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        }

        private void ApplyCCSwitchTheme()
        {
            // 应用主题到所有控件
            ApplyThemeToControl(this);
        }

        private void ApplyThemeToControl(Control control)
        {
            control.BackColor = CCSwitchTheme.BackgroundPrimary;
            control.ForeColor = CCSwitchTheme.TextPrimary;

            foreach (Control child in control.Controls)
            {
                ApplyThemeToControl(child);
            }
        }

        private void HandleButtonClick(string buttonText)
        {
            try
            {
                // 支持带图标前缀的按钮文本匹配
                if (buttonText.Contains("添加网站"))
                {
                    ShowAddWebsiteForm();
                }
                else if (buttonText.Contains("编辑网站"))
                {
                    ShowEditWebsiteForm();
                }
                else if (buttonText.Contains("删除网站"))
                {
                    DeleteSelectedWebsite();
                }
                else if (buttonText.Contains("打开网站"))
                {
                    OpenSelectedWebsite();
                }
                else if (buttonText.Contains("管理分类"))
                {
                    ShowCategoryManager();
                }
                else if (buttonText.Contains("浏览器设置"))
                {
                    ShowBrowserSettings();
                }
                else
                {
                    MessageBox.Show($"功能 '{buttonText}' 待实现", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"操作失败: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeDatabase()
        {
            try
            {
                _dbHelper.InitializeDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"数据库初始化失败: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(1);
            }
        }

        private void ShowAddWebsiteForm()
        {
            var addForm = new AddEditWebsiteForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadData(); // 重新加载数据
            }
        }

        private void ShowEditWebsiteForm()
        {
            if (_dgvWebsites.SelectedRows.Count == 0)
            {
                MessageBox.Show("请先选择一个网站", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedWebsite = _dgvWebsites.SelectedRows[0].Tag as Website;
            if (selectedWebsite != null)
            {
                var editForm = new AddEditWebsiteForm(selectedWebsite);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadData(); // 重新加载数据
                }
            }
        }

        private void DeleteSelectedWebsite()
        {
            if (_dgvWebsites.SelectedRows.Count == 0)
            {
                MessageBox.Show("请先选择一个网站", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("确定要删除选中的网站吗？", "确认删除",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                var selectedWebsite = _dgvWebsites.SelectedRows[0].Tag as Website;
                if (selectedWebsite != null)
                {
                    try
                    {
                        _dbHelper.DeleteWebsite(selectedWebsite.Id);
                        LoadData(); // 重新加载数据
                        MessageBox.Show("网站删除成功", "成功",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"删除失败: {ex.Message}", "错误",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void OpenSelectedWebsite()
        {
            if (_dgvWebsites.SelectedRows.Count == 0)
            {
                MessageBox.Show("请先选择一个网站", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedWebsite = _dgvWebsites.SelectedRows[0].Tag as Website;
            if (selectedWebsite != null)
            {
                try
                {
                    System.Diagnostics.Process.Start(selectedWebsite.Url);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"打开网站失败: {ex.Message}", "错误",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ShowCategoryManager()
        {
            var categoryForm = new CategoryManagerForm();
            if (categoryForm.ShowDialog() == DialogResult.OK)
            {
                LoadData(); // 重新加载数据
            }
        }

        private void ShowBrowserSettings()
        {
            var browserForm = new BrowserManagerForm();
            if (browserForm.ShowDialog() == DialogResult.OK)
            {
                LoadData(); // 重新加载数据
            }
        }

        private void LoadData()
        {
            try
            {
                _browsers = _dbHelper.GetBrowsers();
                _categories = _dbHelper.GetCategories();
                _websites = _dbHelper.GetWebsites();
                _filteredWebsites = new List<Website>(_websites);
                RefreshWebsiteGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载数据失败: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshWebsiteGrid()
        {
            _dgvWebsites.Rows.Clear();

            foreach (var website in _filteredWebsites)
            {
                var browser = _browsers.FirstOrDefault(b => b.Id == website.DefaultBrowserId);
                var browserName = browser != null ? browser.Name : "默认";
                var category = _categories.FirstOrDefault(c => c.Id == website.CategoryId);
                var categoryName = category != null ? category.Name : "未分类";

                // 添加分类颜色标识
                var categoryColor = CCSwitchTheme.GetCategoryColor(categoryName);

                // 加载Logo图片
                Image logoImage = _defaultLogo;
                if (website.LogoData != null && website.LogoData.Length > 0)
                {
                    try
                    {
                        using (var ms = new MemoryStream(website.LogoData))
                        {
                            logoImage = new Bitmap(ms);
                        }
                    }
                    catch
                    {
                        logoImage = _defaultLogo;
                    }
                }

                var rowIndex = _dgvWebsites.Rows.Add();
                var row = _dgvWebsites.Rows[rowIndex];
                row.Tag = website;
                row.Cells["colLogo"].Value = logoImage;
                row.Cells["colName"].Value = website.Name;
                row.Cells["colUrl"].Value = website.Url;
                row.Cells["colCategory"].Value = categoryName;
                row.Cells["colBrowser"].Value = browserName;

                // 应用分类颜色到分类列
                row.Cells["colCategory"].Style.ForeColor = categoryColor;
            }
        }

        private void FilterWebsites()
        {
            var searchText = _searchBox.Text.ToLower();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                _filteredWebsites = new List<Website>(_websites);
            }
            else
            {
                _filteredWebsites = _websites
                    .Where(w => w.Name.ToLower().Contains(searchText) ||
                                w.Url.ToLower().Contains(searchText) ||
                                (w.CategoryName != null && w.CategoryName.ToLower().Contains(searchText)) ||
                                (w.BrowserName != null && w.BrowserName.ToLower().Contains(searchText)))
                    .ToList();
            }
            RefreshWebsiteGrid();
        }

        private void DgvWebsites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var selectedWebsite = (Website)_dgvWebsites.Rows[e.RowIndex].Tag;
                OpenWebsite(selectedWebsite);
            }
        }

        private void DgvWebsites_SelectionChanged(object sender, EventArgs e)
        {
            // CC-Switch风格：简洁的选择变化处理
        }

        private void OpenWebsite(Website website)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(website.Url)
                {
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打开网址失败: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CCSwitchMainForm));
            this.SuspendLayout();
            // 
            // CCSwitchMainForm
            // 
            this.ClientSize = new System.Drawing.Size(278, 244);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "CCSwitchMainForm";
            this.ResumeLayout(false);

        }
    }
}