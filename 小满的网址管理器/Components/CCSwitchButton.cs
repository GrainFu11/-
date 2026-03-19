using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;
using 小满的网址管理器.Themes;

namespace 小满的网址管理器.Components
{
    /// <summary>
    /// CC-Switch风格按钮组件
    /// 极简设计，轻微悬停效果，卡片式外观
    /// </summary>
    public class CCSwitchButton : Button
    {
        private Color _normalColor = CCSwitchTheme.AccentBlue;
        private Color _hoverColor;
        private Color _pressedColor;
        private bool _isHovered = false;
        private bool _isPressed = false;
        private const int CornerRadius = 6; // CC-Switch风格使用6px圆角
        private const int ShadowOffset = 2;
        private bool _isAnimating = false; // 动画状态标记

        public CCSwitchButton()
        {
            InitializeComponent();
            UpdateDerivedColors();
        }

        private void InitializeComponent()
        {
            // 基础样式设置 - CC-Switch极简风格
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            Cursor = Cursors.Hand;
            Size = new Size(100, 36); // 稍微紧凑的尺寸

            // 启用双缓冲避免闪烁
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.DoubleBuffer, true);
            SetStyle(ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Selectable, false); // 禁止获取焦点，避免焦点框

            // 鼠标事件处理 - 添加平滑动画
            MouseEnter += async (s, e) =>
            {
                if (!_isAnimating)
                {
                    _isHovered = true;
                    await AnimateColorTransition(_normalColor, _hoverColor);
                }
            };
            MouseLeave += async (s, e) =>
            {
                if (!_isAnimating)
                {
                    _isHovered = false;
                    _isPressed = false;
                    await AnimateColorTransition(_hoverColor, _normalColor);
                }
            };
            MouseDown += async (s, e) =>
            {
                if (!_isAnimating)
                {
                    _isPressed = true;
                    await AnimateColorTransition(_isHovered ? _hoverColor : _normalColor, _pressedColor);
                }
            };
            MouseUp += async (s, e) =>
            {
                if (!_isAnimating)
                {
                    _isPressed = false;
                    await AnimateColorTransition(_pressedColor, _isHovered ? _hoverColor : _normalColor);
                }
            };
        }

        private void UpdateDerivedColors()
        {
            _hoverColor = CCSwitchTheme.GetButtonHoverColor(_normalColor);
            _pressedColor = CCSwitchTheme.GetButtonPressedColor(_normalColor);
        }

        /// <summary>
        /// 按钮背景颜色
        /// </summary>
        public new Color BackColor
        {
            get => _normalColor;
            set
            {
                _normalColor = value;
                UpdateDerivedColors();
                if (!_isHovered && !_isPressed)
                {
                    base.BackColor = value;
                    Invalidate();
                }
            }
        }

        /// <summary>
        /// 获取当前应该显示的颜色
        /// </summary>
        private Color GetCurrentColor()
        {
            if (_isPressed)
                return _pressedColor;
            if (_isHovered)
                return _hoverColor;
            return _normalColor;
        }

        /// <summary>
        /// 颜色过渡动画
        /// </summary>
        private async Task AnimateColorTransition(Color fromColor, Color toColor)
        {
            if (_isAnimating) return;

            _isAnimating = true;

            try
            {
                const int steps = 12; // 动画步数
                const int delayMs = 16; // 约60fps

                for (int i = 0; i <= steps; i++)
                {
                    double ratio = (double)i / steps;

                    // 使用缓动函数让动画更自然
                    double easedRatio = EaseInOutQuad(ratio);

                    Color currentColor = Color.FromArgb(
                        (int)(fromColor.R + (toColor.R - fromColor.R) * easedRatio),
                        (int)(fromColor.G + (toColor.G - fromColor.G) * easedRatio),
                        (int)(fromColor.B + (toColor.B - fromColor.B) * easedRatio)
                    );

                    // 更新当前显示颜色
                    if (_isPressed && toColor == _pressedColor)
                        base.BackColor = currentColor;
                    else if (_isHovered && toColor == _hoverColor)
                        base.BackColor = currentColor;
                    else if (!_isHovered && !_isPressed)
                        base.BackColor = currentColor;

                    Invalidate();
                    await Task.Delay(delayMs);
                }
            }
            finally
            {
                _isAnimating = false;
            }
        }

        /// <summary>
        /// 缓动函数 - 二次缓入缓出
        /// </summary>
        private double EaseInOutQuad(double t)
        {
            return t < 0.5 ? 2 * t * t : -1 + (4 - 2 * t) * t;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // 清除背景
            e.Graphics.Clear(Parent?.BackColor ?? CCSwitchTheme.BackgroundPrimary);

            // 创建圆角路径
            GraphicsPath path = CreateRoundedRectanglePath(ClientRectangle, CornerRadius);

            try
            {
                // 获取当前颜色并绘制背景
                Color currentColor = base.BackColor; // 使用动画中的颜色
                SolidBrush brush = new SolidBrush(currentColor);
                e.Graphics.FillPath(brush, path);

                // CC-Switch风格：悬停时添加轻微阴影效果
                if (_isHovered && !_isPressed)
                {
                    GraphicsPath shadowPath = CreateRoundedRectanglePath(
                        new Rectangle(ShadowOffset, ShadowOffset, Width, Height), CornerRadius);
                    SolidBrush shadowBrush = new SolidBrush(CCSwitchTheme.GetCardShadow(true));
                    e.Graphics.FillPath(shadowBrush, shadowPath);

                    // 重新绘制前景
                    SolidBrush foregroundBrush = new SolidBrush(currentColor);
                    e.Graphics.FillPath(foregroundBrush, path);
                }

                // 绘制文字 - CC-Switch风格居中，无额外效果
                TextRenderer.DrawText(
                    e.Graphics,
                    Text,
                    Font,
                    ClientRectangle,
                    ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                );
            }
            finally
            {
                if (path != null)
                    path.Dispose();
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

            // CC-Switch风格：6px圆角
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.X + rect.Width - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.X + rect.Width - radius, rect.Y + rect.Height - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Y + rect.Height - radius, radius, radius, 90, 90);
            path.CloseFigure();

            return path;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // 清理资源
            }
            base.Dispose(disposing);
        }
    }
}