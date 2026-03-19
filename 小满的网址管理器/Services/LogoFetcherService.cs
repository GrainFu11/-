using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace 小满的网址管理器.Services
{
    /// <summary>
    /// Logo获取结果
    /// </summary>
    public class LogoResult
    {
        public bool Success { get; set; }
        public byte[] ImageData { get; set; }
        public string ContentType { get; set; }
        public string SourceUrl { get; set; }
        public string ErrorMessage { get; set; }
    }

    /// <summary>
    /// Logo获取服务
    /// 爬虫式获取网站Logo/Favicon，支持多种来源
    /// </summary>
    public class LogoFetcherService : IDisposable
    {
        private static readonly HttpClient _httpClient;
        private bool _disposed;

        static LogoFetcherService()
        {
            // 确保支持HTTPS
            System.Net.ServicePointManager.SecurityProtocol =
                System.Net.SecurityProtocolType.Tls12 | System.Net.SecurityProtocolType.Tls13;

            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(15)
            };
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
            _httpClient.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/webp,image/apng,*/*;q=0.8");
            _httpClient.DefaultRequestHeaders.Add("Accept-Language", "zh-CN,zh;q=0.9,en;q=0.8");
        }

        /// <summary>
        /// 获取网站Logo
        /// </summary>
        /// <param name="url">网站URL</param>
        /// <param name="targetSize">目标尺寸（像素）</param>
        /// <returns>Logo获取结果</returns>
        public async Task<LogoResult> FetchLogoAsync(string url, int targetSize = 32)
        {
            var result = new LogoResult();

            try
            {
                var domain = ExtractDomain(url);
                if (string.IsNullOrEmpty(domain))
                {
                    result.ErrorMessage = "无效的URL";
                    return result;
                }

                // 尝试多种来源获取
                byte[] imageData = await TryFetchFromMultipleSources(domain);

                if (imageData != null && imageData.Length > 0)
                {
                    // 标准化图片尺寸和格式
                    var normalizedData = NormalizeImage(imageData, targetSize);

                    if (normalizedData != null && normalizedData.Length > 0)
                    {
                        result.Success = true;
                        result.ImageData = normalizedData;
                        result.ContentType = "image/png";
                        result.SourceUrl = $"https://{domain}";
                    }
                    else
                    {
                        result.ErrorMessage = "图片格式无效";
                    }
                }
                else
                {
                    result.ErrorMessage = "无法获取Logo";
                }
            }
            catch (Exception ex)
            {
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 从URL提取域名
        /// </summary>
        private string ExtractDomain(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return null;

            // 添加协议前缀
            if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                url = "https://" + url;
            }

            try
            {
                var uri = new Uri(url);
                return uri.Host;
            }
            catch
            {
                // 尝试正则匹配
                var match = Regex.Match(url, @"(?:https?://)?([^/]+)");
                return match.Success ? match.Groups[1].Value : null;
            }
        }

        /// <summary>
        /// 尝试从多个来源获取Logo（爬虫式）
        /// </summary>
        private async Task<byte[]> TryFetchFromMultipleSources(string domain)
        {
            byte[] imageData;

            // 1. 国内可访问的Favicon服务（优先）
            imageData = await TryFetchFromFaviconIm(domain);
            if (imageData != null) return imageData;

            // 2. Splitbee Favicon API（国内可访问）
            imageData = await TryFetchFromSplitbee(domain);
            if (imageData != null) return imageData;

            // 3. 爬取网页HTML，解析图标链接
            imageData = await TryFetchFromHtmlParsing(domain);
            if (imageData != null) return imageData;

            // 4. Google Favicon API
            imageData = await TryFetchFromGoogleFavicon(domain);
            if (imageData != null) return imageData;

            // 5. DuckDuckGo Favicon API
            imageData = await TryFetchFromDuckDuckGo(domain);
            if (imageData != null) return imageData;

            // 6. 直接请求网站favicon
            imageData = await TryFetchFromDirectUrl(domain);
            if (imageData != null) return imageData;

            // 7. 知名网站内置Logo映射（最终备选）
            imageData = GetBuiltInLogo(domain);
            if (imageData != null) return imageData;

            return null;
        }

        /// <summary>
        /// 从Favicon.im获取（国内可访问）
        /// </summary>
        private async Task<byte[]> TryFetchFromFaviconIm(string domain)
        {
            try
            {
                var url = $"https://favicon.im/{domain}?larger=true";
                return await _httpClient.GetByteArrayAsync(url);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 从Splitbee Favicon API获取（国内可访问）
        /// </summary>
        private async Task<byte[]> TryFetchFromSplitbee(string domain)
        {
            try
            {
                var url = $"https://favicon.splitbee.io/?url={domain}";
                return await _httpClient.GetByteArrayAsync(url);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 知名网站内置Logo映射（使用公开CDN）
        /// </summary>
        private byte[] GetBuiltInLogo(string domain)
        {
            // 知名网站Logo CDN映射
            var logoUrls = new System.Collections.Generic.Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                // 搜索引擎
                { "google.com", "https://www.gstatic.com/favicon/brand/brand_favicon_192.png" },
                { "www.google.com", "https://www.gstatic.com/favicon/brand/brand_favicon_192.png" },
                { "bing.com", "https://www.bing.com/favicon.ico" },
                { "www.bing.com", "https://www.bing.com/favicon.ico" },
                { "baidu.com", "https://www.baidu.com/favicon.ico" },
                { "www.baidu.com", "https://www.baidu.com/favicon.ico" },
                { "duckduckgo.com", "https://duckduckgo.com/favicon.ico" },

                // 开发工具
                { "github.com", "https://github.githubassets.com/favicons/favicon.svg" },
                { "www.github.com", "https://github.githubassets.com/favicons/favicon.svg" },
                { "gitlab.com", "https://gitlab.com/favicon.ico" },
                { "stackoverflow.com", "https://cdn.sstatic.net/Sites/stackoverflow/Img/favicon.ico" },
                { "visualstudio.com", "https://visualstudio.microsoft.com/favicon.ico" },
                { "code.visualstudio.com", "https://code.visualstudio.com/favicon.ico" },
                { "npmjs.com", "https://static.npmjs.com/da3ab40fb0861d15c82554d2d8b58e53.png" },
                { "www.npmjs.com", "https://static.npmjs.com/da3ab40fb0861d15c82554d2d8b58e53.png" },

                // AI工具
                { "openai.com", "https://openai.com/favicon.ico" },
                { "chat.openai.com", "https://chat.openai.com/favicon.ico" },
                { "claude.ai", "https://claude.ai/favicon.ico" },
                { "anthropic.com", "https://www.anthropic.com/images/icons/apple-touch-icon.png" },
                { "midjourney.com", "https://www.midjourney.com/favicon.ico" },
                { "huggingface.co", "https://huggingface.co/front/assets/favicon.ico" },

                // 社交媒体
                { "twitter.com", "https://abs.twimg.com/favicons/twitter.ico" },
                { "x.com", "https://abs.twimg.com/favicons/twitter.ico" },
                { "facebook.com", "https://www.facebook.com/favicon.ico" },
                { "www.facebook.com", "https://www.facebook.com/favicon.ico" },
                { "youtube.com", "https://www.youtube.com/favicon.ico" },
                { "www.youtube.com", "https://www.youtube.com/favicon.ico" },
                { "linkedin.com", "https://www.linkedin.com/favicon.ico" },
                { "www.linkedin.com", "https://www.linkedin.com/favicon.ico" },
                { "reddit.com", "https://www.reddit.com/favicon.ico" },
                { "weibo.com", "https://weibo.com/favicon.ico" },
                { "www.weibo.com", "https://weibo.com/favicon.ico" },
                { "zhihu.com", "https://static.zhihu.com/heifetz/favicon.ico" },
                { "www.zhihu.com", "https://static.zhihu.com/heifetz/favicon.ico" },

                // 国内常用
                { "taobao.com", "https://www.taobao.com/favicon.ico" },
                { "www.taobao.com", "https://www.taobao.com/favicon.ico" },
                { "jd.com", "https://www.jd.com/favicon.ico" },
                { "www.jd.com", "https://www.jd.com/favicon.ico" },
                { "tmall.com", "https://www.tmall.com/favicon.ico" },
                { "www.tmall.com", "https://www.tmall.com/favicon.ico" },
                { "bilibili.com", "https://www.bilibili.com/favicon.ico" },
                { "www.bilibili.com", "https://www.bilibili.com/favicon.ico" },
                { "qq.com", "https://www.qq.com/favicon.ico" },
                { "www.qq.com", "https://www.qq.com/favicon.ico" },
                { "weixin.qq.com", "https://res.wx.qq.com/a/wx_fed/assets/res/NTI4MWU5.ico" },
                { "mp.weixin.qq.com", "https://res.wx.qq.com/a/wx_fed/assets/res/NTI4MWU5.ico" },
                { "douyin.com", "https://www.douyin.com/favicon.ico" },
                { "www.douyin.com", "https://www.douyin.com/favicon.ico" },

                // 浏览器
                { "chrome.com", "https://www.google.com/chrome/static/images/chrome-logo.svg" },
                { "www.chrome.com", "https://www.google.com/chrome/static/images/chrome-logo.svg" },
                { "mozilla.org", "https://www.mozilla.org/favicon.ico" },
                { "www.mozilla.org", "https://www.mozilla.org/favicon.ico" },
                { "firefox.com", "https://www.mozilla.org/favicon.ico" },
                { "edge.com", "https://www.microsoft.com/favicon.ico" },
                { "microsoft.com", "https://www.microsoft.com/favicon.ico" },
                { "www.microsoft.com", "https://www.microsoft.com/favicon.ico" },

                // 其他常用
                { "wikipedia.org", "https://www.wikipedia.org/favicon.ico" },
                { "www.wikipedia.org", "https://www.wikipedia.org/favicon.ico" },
                { "amazon.com", "https://www.amazon.com/favicon.ico" },
                { "www.amazon.com", "https://www.amazon.com/favicon.ico" },
                { "netflix.com", "https://www.netflix.com/favicon.ico" },
                { "www.netflix.com", "https://www.netflix.com/favicon.ico" },
                { "spotify.com", "https://www.spotify.com/favicon.ico" },
                { "www.spotify.com", "https://www.spotify.com/favicon.ico" },
                { "notion.so", "https://www.notion.so/favicon.ico" },
                { "www.notion.so", "https://www.notion.so/favicon.ico" },
                { "figma.com", "https://www.figma.com/favicon.ico" },
                { "www.figma.com", "https://www.figma.com/favicon.ico" },
                { "canva.com", "https://www.canva.com/favicon.ico" },
                { "www.canva.com", "https://www.canva.com/favicon.ico" }
            };

            if (logoUrls.TryGetValue(domain, out var logoUrl))
            {
                try
                {
                    // 同步获取（使用.Result，因为这是最终备选）
                    var data = _httpClient.GetByteArrayAsync(logoUrl).Result;
                    if (data != null && IsValidImageData(data))
                    {
                        return data;
                    }
                }
                catch
                {
                    // 忽略错误
                }
            }

            return null;
        }

        /// <summary>
        /// 爬取网页HTML，解析图标链接
        /// </summary>
        private async Task<byte[]> TryFetchFromHtmlParsing(string domain)
        {
            try
            {
                // 获取网页HTML
                var htmlUrl = $"https://{domain}";
                var html = await _httpClient.GetStringAsync(htmlUrl);

                // 解析HTML中的图标链接
                var iconUrls = ParseIconUrlsFromHtml(html, domain);

                // 按优先级尝试获取图标
                foreach (var iconUrl in iconUrls)
                {
                    var data = await FetchImageFromUrl(iconUrl);
                    if (data != null) return data;
                }
            }
            catch
            {
                // HTML解析失败，继续尝试其他方式
            }

            return null;
        }

        /// <summary>
        /// 从HTML中解析图标URL（支持多种格式）
        /// </summary>
        private System.Collections.Generic.List<string> ParseIconUrlsFromHtml(string html, string domain)
        {
            var iconUrls = new System.Collections.Generic.List<string>();

            // 1. 优先查找 apple-touch-icon（通常是高质量图标）
            var appleTouchMatch = Regex.Match(html, @"<link[^>]+rel=[""']apple-touch-icon[""'][^>]+href=[""']([^""']+)[""']", RegexOptions.IgnoreCase);
            if (appleTouchMatch.Success)
            {
                iconUrls.Add(NormalizeUrl(appleTouchMatch.Groups[1].Value, domain));
            }

            // 2. 查找带有sizes属性的icon link（选择最大的）
            var iconMatches = Regex.Matches(html, @"<link[^>]+rel=[""'](?:icon|shortcut icon)[""'][^>]+href=[""']([^""']+)[""'][^>]*sizes=[""'](\d+)x\d{2}[""']", RegexOptions.IgnoreCase);
            var sizedIcons = iconMatches.Cast<Match>()
                .Select(m => new { Url = NormalizeUrl(m.Groups[1].Value, domain), Size = int.Parse(m.Groups[2].Value) })
                .OrderByDescending(x => x.Size)
                .ToList();
            foreach (var icon in sizedIcons)
            {
                iconUrls.Add(icon.Url);
            }

            // 3. 查找普通icon link
            var iconMatch = Regex.Match(html, @"<link[^>]+rel=[""'](?:icon|shortcut icon)[""'][^>]+href=[""']([^""']+)[""']", RegexOptions.IgnoreCase);
            if (iconMatch.Success)
            {
                var url = NormalizeUrl(iconMatch.Groups[1].Value, domain);
                if (!iconUrls.Contains(url))
                {
                    iconUrls.Add(url);
                }
            }

            // 4. 查找 og:image（社交媒体图标）
            var ogImageMatch = Regex.Match(html, @"<meta[^>]+property=[""']og:image[""'][^>]+content=[""']([^""']+)[""']", RegexOptions.IgnoreCase);
            if (ogImageMatch.Success)
            {
                iconUrls.Add(NormalizeUrl(ogImageMatch.Groups[1].Value, domain));
            }

            // 5. 添加默认favicon.ico路径
            iconUrls.Add($"https://{domain}/favicon.ico");

            return iconUrls;
        }

        /// <summary>
        /// 标准化URL
        /// </summary>
        private string NormalizeUrl(string url, string domain)
        {
            if (string.IsNullOrEmpty(url)) return null;

            // 已经是完整URL
            if (url.StartsWith("http://") || url.StartsWith("https://"))
            {
                return url;
            }

            // 协议相对URL
            if (url.StartsWith("//"))
            {
                return "https:" + url;
            }

            // 相对路径
            if (url.StartsWith("/"))
            {
                return $"https://{domain}{url}";
            }

            // 相对于当前页面
            return $"https://{domain}/{url}";
        }

        /// <summary>
        /// 从URL获取图片数据（带验证）
        /// </summary>
        private async Task<byte[]> FetchImageFromUrl(string url)
        {
            try
            {
                var data = await _httpClient.GetByteArrayAsync(url);

                // 验证是否为有效图片数据
                if (data == null || data.Length < 8)
                    return null;

                // 检查图片魔数（文件头）
                if (!IsValidImageData(data))
                    return null;

                // 验证图片尺寸，排除过大的社交分享图
                if (!IsValidIconSize(data))
                    return null;

                return data;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 检查是否为有效图片格式（通过文件头判断）
        /// </summary>
        private bool IsValidImageData(byte[] data)
        {
            if (data == null || data.Length < 8)
                return false;

            // PNG: 89 50 4E 47
            if (data[0] == 0x89 && data[1] == 0x50 && data[2] == 0x4E && data[3] == 0x47)
                return true;

            // GIF: 47 49 46 38
            if (data[0] == 0x47 && data[1] == 0x49 && data[2] == 0x46 && data[3] == 0x38)
                return true;

            // JPEG: FF D8 FF
            if (data[0] == 0xFF && data[1] == 0xD8 && data[2] == 0xFF)
                return true;

            // ICO: 00 00 01 00
            if (data[0] == 0x00 && data[1] == 0x00 && data[2] == 0x01 && data[3] == 0x00)
                return true;

            // BMP: 42 4D
            if (data[0] == 0x42 && data[1] == 0x4D)
                return true;

            // WebP: 52 49 46 46 ... 57 45 42 50
            if (data[0] == 0x52 && data[1] == 0x49 && data[2] == 0x46 && data[3] == 0x46 &&
                data.Length > 11 && data[8] == 0x57 && data[9] == 0x45 && data[10] == 0x42 && data[11] == 0x50)
                return true;

            return false;
        }

        /// <summary>
        /// 验证图片尺寸是否适合作为图标（排除过大的社交分享图）
        /// </summary>
        private bool IsValidIconSize(byte[] data)
        {
            try
            {
                using (var ms = new MemoryStream(data))
                {
                    // 尝试ICO格式
                    try
                    {
                        var icon = new Icon(ms);
                        // ICO图标通常尺寸合理
                        return icon.Width <= 512 && icon.Height <= 512;
                    }
                    catch
                    {
                        ms.Position = 0;
                        using (var img = Image.FromStream(ms))
                        {
                            // 限制最大尺寸为512x512，排除社交分享大图
                            return img.Width <= 512 && img.Height <= 512;
                        }
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 从Google Favicon API获取
        /// </summary>
        private async Task<byte[]> TryFetchFromGoogleFavicon(string domain)
        {
            try
            {
                // 使用sz=128获取高质量PNG格式图标
                var url = $"https://www.google.com/s2/favicons?domain={domain}&sz=128&type=png";
                return await _httpClient.GetByteArrayAsync(url);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 从DuckDuckGo Favicon API获取
        /// </summary>
        private async Task<byte[]> TryFetchFromDuckDuckGo(string domain)
        {
            try
            {
                var url = $"https://icons.duckduckgo.com/ip3/{domain}.ico";
                return await _httpClient.GetByteArrayAsync(url);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 直接从网站获取favicon
        /// </summary>
        private async Task<byte[]> TryFetchFromDirectUrl(string domain)
        {
            try
            {
                var url = $"https://{domain}/favicon.ico";
                return await _httpClient.GetByteArrayAsync(url);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 标准化图片（统一尺寸和格式）
        /// </summary>
        private byte[] NormalizeImage(byte[] rawData, int targetSize)
        {
            try
            {
                using (var ms = new MemoryStream(rawData))
                {
                    Image image = null;

                    // 尝试作为ICO格式处理
                    try
                    {
                        var icon = new Icon(ms);
                        image = icon.ToBitmap();
                    }
                    catch
                    {
                        // 不是ICO格式，尝试作为普通图片
                        ms.Position = 0;
                        try
                        {
                            image = Image.FromStream(ms);
                        }
                        catch
                        {
                            // 图片格式无效，返回null
                            return null;
                        }
                    }

                    if (image == null)
                        return null;

                    // 缩放到目标尺寸
                    using (image)
                    {
                        var resized = ResizeImage(image, targetSize);

                        // 转换为PNG格式
                        using (var outputMs = new MemoryStream())
                        {
                            resized.Save(outputMs, ImageFormat.Png);
                            return outputMs.ToArray();
                        }
                    }
                }
            }
            catch
            {
                // 处理失败返回null，不返回无效原始数据
                return null;
            }
        }

        /// <summary>
        /// 缩放图片
        /// </summary>
        private Bitmap ResizeImage(Image original, int size)
        {
            var resized = new Bitmap(size, size);
            using (var g = Graphics.FromImage(resized))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.Clear(Color.Transparent);
                g.DrawImage(original, 0, 0, size, size);
            }
            return resized;
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _httpClient?.Dispose();
                _disposed = true;
            }
        }
    }
}
