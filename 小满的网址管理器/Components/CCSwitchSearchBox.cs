using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using 小满的网址管理器.Themes;

namespace 小满的网址管理器.Components
{
    /// <summary>
    /// CC-Switch风格搜索框组件
    /// 极简设计，卡片式外观，轻微交互效果
    /// </summary>
    public class CCSwitchSearchBox : UserControl
    {
        private TextBox _textBox;
        private string _placeholderText = "搜索...";
        private bool _isPlaceholderVisible = true;
        private bool _isClearingPlaceholder = false; // 标记正在清除占位符
        private const int CornerRadius = 6;
        private const int TextPadding = 12;

        public event EventHandler SearchTextChanged;

        public CCSwitchSearchBox()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // 设置控件样式
            BackColor = CCSwitchTheme.SurfaceWhite;
            ForeColor = CCSwitchTheme.TextPrimary;
            Height = 36;
            Cursor = Cursors.IBeam;

            // 启用双缓冲
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.DoubleBuffer, true);
            SetStyle(ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);

            // 创建内部文本框
            _textBox = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 10F),
                BackColor = CCSwitchTheme.SurfaceWhite,
                ForeColor = CCSwitchTheme.TextTertiary,
                Text = _placeholderText,
                Dock = DockStyle.Fill,
                Margin = new Padding(TextPadding + 20, 0, TextPadding, 0),
                TabStop = true
            };

            // 文本框事件
            _textBox.Enter += (s, e) =>
            {
                if (_isPlaceholderVisible)
                {
                    _isClearingPlaceholder = true;
                    _textBox.Text = "";
                    _textBox.ForeColor = CCSwitchTheme.TextPrimary;
                    _isPlaceholderVisible = false;
                    _isClearingPlaceholder = false;
                }
                Invalidate();
            };

            _textBox.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(_textBox.Text))
                {
                    _isClearingPlaceholder = true;
                    _textBox.Text = _placeholderText;
                    _textBox.ForeColor = CCSwitchTheme.TextTertiary;
                    _isPlaceholderVisible = true;
                    _isClearingPlaceholder = false;
                }
                Invalidate();
            };

            _textBox.TextChanged += (s, e) =>
            {
                if (!_isPlaceholderVisible && !_isClearingPlaceholder)
                {
                    SearchTextChanged?.Invoke(this, EventArgs.Empty);
                }
            };

            // 设置布局
            var layoutPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(TextPadding + 20, 6, TextPadding, 6),
                BackColor = Color.Transparent
            };

            layoutPanel.Controls.Add(_textBox);
            Controls.Add(layoutPanel);
        }

        /// <summary>
        /// 占位符文本
        /// </summary>
        [Category("外观")]
        [Description("搜索框占位符文本")]
        public string PlaceholderText
        {
            get => _placeholderText;
            set
            {
                _placeholderText = value;
                if (_isPlaceholderVisible)
                {
                    _textBox.Text = value;
                }
            }
        }

        /// <summary>
        /// 获取实际输入的文本
        /// </summary>
        public new string Text
        {
            get => _isPlaceholderVisible ? "" : _textBox.Text;
            set
            {
                _isClearingPlaceholder = true;
                if (string.IsNullOrWhiteSpace(value))
                {
                    _textBox.Text = _placeholderText;
                    _textBox.ForeColor = CCSwitchTheme.TextTertiary;
                    _isPlaceholderVisible = true;
                }
                else
                {
                    _textBox.Text = value;
                    _textBox.ForeColor = CCSwitchTheme.TextPrimary;
                    _isPlaceholderVisible = false;
                }
                _isClearingPlaceholder = false;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // 绘制圆角背景
            GraphicsPath path = CreateRoundedRectanglePath(ClientRectangle, CornerRadius);
            using (SolidBrush backgroundBrush = new SolidBrush(CCSwitchTheme.SurfaceWhite))
            {
                e.Graphics.FillPath(backgroundBrush, path);
            }

            // 绘制边框
            bool isFocused = _textBox.Focused;
            Color borderColor = isFocused ? CCSwitchTheme.AccentBlue : Color.FromArgb(200, 200, 200);
            using (Pen borderPen = new Pen(borderColor, 1.5f))
            {
                e.Graphics.DrawPath(borderPen, path);
            }

            // 绘制搜索图标
            DrawSearchIcon(e.Graphics);
        }

        /// <summary>
        /// 绘制搜索图标
        /// </summary>
        private void DrawSearchIcon(Graphics g)
        {
            using (Pen iconPen = new Pen(CCSwitchTheme.TextTertiary, 1.5f))
            {
                int iconSize = 12;
                int iconX = TextPadding;
                int iconY = (Height - iconSize) / 2;

                // 绘制圆形搜索图标
                g.DrawEllipse(iconPen, iconX, iconY, iconSize, iconSize);

                // 绘制手柄
                g.DrawLine(iconPen,
                    iconX + iconSize - 2, iconY + iconSize - 2,
                    iconX + iconSize + 2, iconY + iconSize + 2);
            }
        }

        /// <summary>
        /// 创建圆角矩形路径
        /// </summary>
        private GraphicsPath CreateRoundedRectanglePath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();

            if (radius <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }

            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.X + rect.Width - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.X + rect.Width - radius, rect.Y + rect.Height - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Y + rect.Height - radius, radius, radius, 90, 90);
            path.CloseFigure();

            return path;
        }
    }
}
