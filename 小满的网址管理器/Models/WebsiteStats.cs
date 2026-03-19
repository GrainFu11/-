using System;
using System.Collections.Generic;

namespace 小满的网址管理器.Models
{
    /// <summary>
    /// 网站统计信息 - 值对象
    /// </summary>
    public class WebsiteStats : IValueObject
    {
        public int TotalWebsites { get; set; }
        public int TotalCategories { get; set; }
        public int TotalBrowsers { get; set; }
        public int FavoriteWebsites { get; set; }
        public int TotalAccessCount { get; set; }
        public DateTime? LastAccessTime { get; set; }
        public IDictionary<string, int> WebsitesByCategory { get; set; } = new Dictionary<string, int>();
        public IDictionary<string, int> AccessByBrowser { get; set; } = new Dictionary<string, int>();
        public IDictionary<string, int> WebsitesByTags { get; set; } = new Dictionary<string, int>();
    }

    /// <summary>
    /// 值对象接口
    /// </summary>
    public interface IValueObject { }
}