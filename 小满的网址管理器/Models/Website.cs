using System;
using System.Drawing;

namespace 小满的网址管理器.Models
{
    /// <summary>
    /// 网址实体类
    /// </summary>
    public class Website
    {
        /// <summary>
        /// 网址ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 网站名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 网址
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 分类ID
        /// </summary>
        public int CategoryId { get; set; }

        /// <summary>
        /// 默认浏览器ID
        /// </summary>
        public int DefaultBrowserId { get; set; }

        /// <summary>
        /// Logo外部URL
        /// </summary>
        public string LogoUrl { get; set; }

        /// <summary>
        /// Logo二进制数据
        /// </summary>
        public byte[] LogoData { get; set; }

        /// <summary>
        /// 图片类型（image/png, image/x-icon等）
        /// </summary>
        public string LogoContentType { get; set; }

        /// <summary>
        /// 显示用的Image对象（非数据库字段）
        /// </summary>
        public Image LogoImage { get; set; }

        /// <summary>
        /// 分类名称（关联查询）
        /// </summary>
        public string CategoryName { get; set; }

        /// <summary>
        /// 浏览器名称（关联查询）
        /// </summary>
        public string BrowserName { get; set; }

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
        public Website()
        {
            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
        }

        /// <summary>
        /// 重写ToString方法
        /// </summary>
        public override string ToString()
        {
            return Name;
        }
    }
}