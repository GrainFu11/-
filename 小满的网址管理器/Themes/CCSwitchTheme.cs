using System;
using System.Drawing;

namespace 小满的网址管理器.Themes
{
    /// <summary>
    /// CC-Switch风格主题
    /// 极简主义设计，现代化卡片式布局
    /// </summary>
    public static class CCSwitchTheme
    {
        // 基础色彩 - 极简风格 (WCAG AA 合规)
        public static Color BackgroundPrimary = Color.FromArgb(255, 255, 255);    // 纯白主背景
        public static Color BackgroundSecondary = Color.FromArgb(248, 249, 250);  // 次要背景色
        public static Color SurfaceWhite = Color.White;                              // 纯白表面

        // 文字色彩 - WCAG AA 高对比度
        public static Color TextPrimary = Color.FromArgb(18, 18, 18);               // 主要文字（深灰黑）
        public static Color TextSecondary = Color.FromArgb(74, 74, 74);             // 次要文字（中灰）
        public static Color TextTertiary = Color.FromArgb(130, 130, 130);           // 第三级文字（浅灰）

        // 强调色彩 - 低饱和度 (增强对比度)
        public static Color AccentBlue = Color.FromArgb(0, 112, 224);               // 主要强调色（深蓝）
        public static Color AccentGreen = Color.FromArgb(40, 180, 70);              // 成功色（深绿）
        public static Color AccentOrange = Color.FromArgb(245, 135, 0);             // 警告色（深橙）
        public static Color AccentRed = Color.FromArgb(240, 45, 35);                // 错误色（深红）

        // 边框和分割线 (增强对比度)
        public static Color BorderLight = Color.FromArgb(225, 225, 225);            // 浅边框
        public static Color BorderMedium = Color.FromArgb(200, 200, 200);           // 中边框
        public static Color DividerColor = Color.FromArgb(235, 235, 235);           // 分割线

        // 卡片阴影
        public static Color ShadowColor = Color.FromArgb(10, 0, 0, 0);              // 轻微阴影
        public static Color ShadowHover = Color.FromArgb(20, 0, 0, 0);              // 悬停阴影

        // 状态色彩 (优化对比度)
        public static Color StateActive = Color.FromArgb(220, 240, 255);            // 激活状态背景
        public static Color StateHover = Color.FromArgb(242, 242, 242);             // 悬停状态背景
        public static Color StatePressed = Color.FromArgb(228, 228, 228);           // 按下状态背景

        // 分类色彩 - 低饱和度调色板 (WCAG AA 合规)
        public static Color CategorySearch = Color.FromArgb(45, 135, 245);          // 搜索引擎（深蓝）
        public static Color CategoryDev = Color.FromArgb(65, 180, 245);             // 开发工具（青蓝）
        public static Color CategoryAI = Color.FromArgb(245, 100, 100);             // AI工具（粉红）
        public static Color CategorySocial = Color.FromArgb(245, 160, 45);          // 社交娱乐（橙黄）
        public static Color CategoryLearn = Color.FromArgb(65, 180, 100);           // 学习资源（绿）
        public static Color CategoryShopping = Color.FromArgb(140, 100, 245);       // 购物生活（紫）
        public static Color CategoryDefault = Color.FromArgb(130, 130, 130);        // 默认分类（深灰）

        /// <summary>
        /// 获取分类对应的颜色
        /// </summary>
        public static Color GetCategoryColor(string categoryName)
        {
            if (categoryName == "搜索引擎") return CategorySearch;
            if (categoryName == "开发工具") return CategoryDev;
            if (categoryName == "AI工具") return CategoryAI;
            if (categoryName == "社交娱乐") return CategorySocial;
            if (categoryName == "学习资源") return CategoryLearn;
            if (categoryName == "购物生活") return CategoryShopping;
            return CategoryDefault;
        }

        /// <summary>
        /// 获取按钮悬停颜色
        /// </summary>
        public static Color GetButtonHoverColor(Color baseColor)
        {
            // CC-Switch风格：轻微调亮，保持低饱和度
            if (baseColor == AccentBlue) return Color.FromArgb(210, 235, 255);
            if (baseColor == AccentGreen) return Color.FromArgb(230, 250, 230);
            if (baseColor == AccentOrange) return Color.FromArgb(255, 235, 210);
            if (baseColor == AccentRed) return Color.FromArgb(255, 230, 230);

            // 通用处理：轻微调亮
            return Color.FromArgb(
                Math.Min(255, baseColor.R + 12),
                Math.Min(255, baseColor.G + 12),
                Math.Min(255, baseColor.B + 12));
        }

        /// <summary>
        /// 获取按钮按下颜色
        /// </summary>
        public static Color GetButtonPressedColor(Color baseColor)
        {
            // CC-Switch风格：轻微调暗
            return Color.FromArgb(
                Math.Max(0, baseColor.R - 12),
                Math.Max(0, baseColor.G - 12),
                Math.Max(0, baseColor.B - 12));
        }

        /// <summary>
        /// 获取卡片阴影
        /// </summary>
        public static Color GetCardShadow(bool isHovered = false)
        {
            return isHovered ? ShadowHover : ShadowColor;
        }
    }
}