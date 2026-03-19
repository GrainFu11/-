using System;

namespace 小满的网址管理器.Models
{
    /// <summary>
    /// 浏览器实体类
    /// </summary>
    public class Browser
    {
        /// <summary>
        /// 浏览器ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 浏览器名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 浏览器可执行文件路径
        /// </summary>
        public string ExecutablePath { get; set; }

        /// <summary>
        /// 是否为系统自动检测的浏览器
        /// </summary>
        public bool IsSystemDetected { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdatedAt { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public Browser()
        {
            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
        }

        /// <summary>
        /// 重写ToString方法，用于在ComboBox中显示浏览器名称
        /// </summary>
        public override string ToString()
        {
            return Name;
        }
    }
}