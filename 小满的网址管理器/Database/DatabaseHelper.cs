using System;
using System.Collections.Generic;
using System.IO;
using System.Data.SQLite;
using 小满的网址管理器.Models;

namespace 小满的网址管理器.Database
{
    /// <summary>
    /// 数据库操作帮助类 - SQLite版本（无需安装数据库，嵌入式）
    /// </summary>
    public class DatabaseHelper
    {
        private readonly string _connectionString;
        private readonly string _dbPath;

        /// <summary>
        /// 构造函数
        /// </summary>
        public DatabaseHelper()
        {
            // 数据库文件放在程序目录下
            var appPath = AppDomain.CurrentDomain.BaseDirectory;
            _dbPath = Path.Combine(appPath, "UrlManager.db");
            _connectionString = $"Data Source={_dbPath};Version=3;New=True;Compress=True;";
        }

        /// <summary>
        /// 初始化数据库和表
        /// </summary>
        public void InitializeDatabase()
        {
            // SQLite 会自动创建文件
            CreateTablesIfNotExists();
        }

        /// <summary>
        /// 创建必要的表
        /// </summary>
        private void CreateTablesIfNotExists()
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();

                // 创建浏览器表
                string createBrowserTable = @"
                CREATE TABLE IF NOT EXISTS Browsers (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    ExecutablePath TEXT NOT NULL,
                    IsSystemDetected INTEGER DEFAULT 0,
                    CreatedAt TEXT DEFAULT (datetime('now','localtime')),
                    UpdatedAt TEXT DEFAULT (datetime('now','localtime'))
                )";

                // 创建分类表
                string createCategoryTable = @"
                CREATE TABLE IF NOT EXISTS Categories (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Description TEXT,
                    CreatedAt TEXT DEFAULT (datetime('now','localtime')),
                    UpdatedAt TEXT DEFAULT (datetime('now','localtime'))
                )";

                // 创建网站表
                string createWebsiteTable = @"
                CREATE TABLE IF NOT EXISTS Websites (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Url TEXT NOT NULL,
                    DefaultBrowserId INTEGER,
                    CategoryId INTEGER DEFAULT 1,
                    LogoUrl TEXT,
                    LogoData BLOB,
                    LogoContentType TEXT,
                    CreatedAt TEXT DEFAULT (datetime('now','localtime')),
                    UpdatedAt TEXT DEFAULT (datetime('now','localtime')),
                    FOREIGN KEY (DefaultBrowserId) REFERENCES Browsers(Id),
                    FOREIGN KEY (CategoryId) REFERENCES Categories(Id)
                )";

                using (var command = new SQLiteCommand(createBrowserTable, connection))
                    command.ExecuteNonQuery();

                using (var command = new SQLiteCommand(createCategoryTable, connection))
                    command.ExecuteNonQuery();

                using (var command = new SQLiteCommand(createWebsiteTable, connection))
                    command.ExecuteNonQuery();

                // 添加默认分类
                string checkOtherCategory = "SELECT COUNT(*) FROM Categories WHERE Name = '其他网站'";
                using (var command = new SQLiteCommand(checkOtherCategory, connection))
                {
                    long count = (long)command.ExecuteScalar();
                    if (count == 0)
                    {
                        string insertOtherCategory = "INSERT INTO Categories (Name, Description) VALUES ('其他网站', '未分类的其他网站')";
                        using (var insertCommand = new SQLiteCommand(insertOtherCategory, connection))
                            insertCommand.ExecuteNonQuery();
                    }
                }
            }
        }

        /// <summary>
        /// 获取所有浏览器
        /// </summary>
        public List<Browser> GetBrowsers()
        {
            var browsers = new List<Browser>();
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Browsers ORDER BY IsSystemDetected DESC, Name";
                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        browsers.Add(new Browser
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString(),
                            ExecutablePath = reader["ExecutablePath"].ToString(),
                            IsSystemDetected = Convert.ToBoolean(reader["IsSystemDetected"]),
                            CreatedAt = DateTime.Parse(reader["CreatedAt"].ToString()),
                            UpdatedAt = DateTime.Parse(reader["UpdatedAt"].ToString())
                        });
                    }
                }
            }
            return browsers;
        }

        /// <summary>
        /// 添加浏览器
        /// </summary>
        public int AddBrowser(Browser browser)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = @"
                INSERT INTO Browsers (Name, ExecutablePath, IsSystemDetected, CreatedAt, UpdatedAt)
                VALUES (@Name, @ExecutablePath, @IsSystemDetected, @CreatedAt, @UpdatedAt);
                SELECT last_insert_rowid();";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", browser.Name);
                    command.Parameters.AddWithValue("@ExecutablePath", browser.ExecutablePath);
                    command.Parameters.AddWithValue("@IsSystemDetected", browser.IsSystemDetected);
                    command.Parameters.AddWithValue("@CreatedAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    command.Parameters.AddWithValue("@UpdatedAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// 更新浏览器
        /// </summary>
        public void UpdateBrowser(Browser browser)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = @"UPDATE Browsers SET Name = @Name, ExecutablePath = @ExecutablePath, UpdatedAt = @UpdatedAt WHERE Id = @Id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", browser.Id);
                    command.Parameters.AddWithValue("@Name", browser.Name);
                    command.Parameters.AddWithValue("@ExecutablePath", browser.ExecutablePath);
                    command.Parameters.AddWithValue("@UpdatedAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// 删除浏览器
        /// </summary>
        public void DeleteBrowser(int browserId)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = "DELETE FROM Browsers WHERE Id = @Id AND IsSystemDetected = 0";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", browserId);
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// 获取所有网站
        /// </summary>
        public List<Website> GetWebsites()
        {
            var websites = new List<Website>();
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = @"SELECT w.*, c.Name as CategoryName, b.Name as BrowserName
                    FROM Websites w
                    LEFT JOIN Categories c ON w.CategoryId = c.Id
                    LEFT JOIN Browsers b ON w.DefaultBrowserId = b.Id
                    ORDER BY w.Name";
                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        websites.Add(new Website
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString(),
                            Url = reader["Url"].ToString(),
                            DefaultBrowserId = reader["DefaultBrowserId"] != DBNull.Value ? Convert.ToInt32(reader["DefaultBrowserId"]) : 0,
                            CategoryId = reader["CategoryId"] != DBNull.Value ? Convert.ToInt32(reader["CategoryId"]) : 1,
                            LogoUrl = reader["LogoUrl"] != DBNull.Value ? reader["LogoUrl"].ToString() : null,
                            LogoData = reader["LogoData"] != DBNull.Value ? (byte[])reader["LogoData"] : null,
                            LogoContentType = reader["LogoContentType"] != DBNull.Value ? reader["LogoContentType"].ToString() : null,
                            CategoryName = reader["CategoryName"]?.ToString(),
                            BrowserName = reader["BrowserName"]?.ToString(),
                            CreatedAt = DateTime.Parse(reader["CreatedAt"].ToString()),
                            UpdatedAt = DateTime.Parse(reader["UpdatedAt"].ToString())
                        });
                    }
                }
            }
            return websites;
        }

        /// <summary>
        /// 添加网站
        /// </summary>
        public int AddWebsite(Website website)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = @"
                INSERT INTO Websites (Name, Url, DefaultBrowserId, CategoryId, LogoUrl, LogoData, LogoContentType, CreatedAt, UpdatedAt)
                VALUES (@Name, @Url, @DefaultBrowserId, @CategoryId, @LogoUrl, @LogoData, @LogoContentType, @CreatedAt, @UpdatedAt);
                SELECT last_insert_rowid();";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", website.Name);
                    command.Parameters.AddWithValue("@Url", website.Url);
                    command.Parameters.AddWithValue("@DefaultBrowserId", website.DefaultBrowserId > 0 ? (object)website.DefaultBrowserId : DBNull.Value);
                    command.Parameters.AddWithValue("@CategoryId", website.CategoryId > 0 ? (object)website.CategoryId : 1);
                    command.Parameters.AddWithValue("@LogoUrl", (object)website.LogoUrl ?? DBNull.Value);
                    command.Parameters.AddWithValue("@LogoData", (object)website.LogoData ?? DBNull.Value);
                    command.Parameters.AddWithValue("@LogoContentType", (object)website.LogoContentType ?? DBNull.Value);
                    command.Parameters.AddWithValue("@CreatedAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    command.Parameters.AddWithValue("@UpdatedAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// 更新网站
        /// </summary>
        public void UpdateWebsite(Website website)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = @"UPDATE Websites SET Name = @Name, Url = @Url, DefaultBrowserId = @DefaultBrowserId, CategoryId = @CategoryId,
                    LogoUrl = @LogoUrl, LogoData = @LogoData, LogoContentType = @LogoContentType, UpdatedAt = @UpdatedAt WHERE Id = @Id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", website.Id);
                    command.Parameters.AddWithValue("@Name", website.Name);
                    command.Parameters.AddWithValue("@Url", website.Url);
                    command.Parameters.AddWithValue("@DefaultBrowserId", website.DefaultBrowserId > 0 ? (object)website.DefaultBrowserId : DBNull.Value);
                    command.Parameters.AddWithValue("@CategoryId", website.CategoryId > 0 ? (object)website.CategoryId : 1);
                    command.Parameters.AddWithValue("@LogoUrl", (object)website.LogoUrl ?? DBNull.Value);
                    command.Parameters.AddWithValue("@LogoData", (object)website.LogoData ?? DBNull.Value);
                    command.Parameters.AddWithValue("@LogoContentType", (object)website.LogoContentType ?? DBNull.Value);
                    command.Parameters.AddWithValue("@UpdatedAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// 删除网站
        /// </summary>
        public void DeleteWebsite(int websiteId)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = "DELETE FROM Websites WHERE Id = @Id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", websiteId);
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// 搜索网站（支持搜索名称、URL、分类名）
        /// </summary>
        public List<Website> SearchWebsites(string keyword)
        {
            var websites = new List<Website>();
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                // 同时搜索网站名称、URL和分类名称
                string query = @"SELECT w.*, c.Name as CategoryName, b.Name as BrowserName
                    FROM Websites w
                    LEFT JOIN Categories c ON w.CategoryId = c.Id
                    LEFT JOIN Browsers b ON w.DefaultBrowserId = b.Id
                    WHERE w.Name LIKE @Keyword OR w.Url LIKE @Keyword OR c.Name LIKE @Keyword
                    ORDER BY w.Name";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            websites.Add(new Website
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Name = reader["Name"].ToString(),
                                Url = reader["Url"].ToString(),
                                DefaultBrowserId = reader["DefaultBrowserId"] != DBNull.Value ? Convert.ToInt32(reader["DefaultBrowserId"]) : 0,
                                CategoryId = reader["CategoryId"] != DBNull.Value ? Convert.ToInt32(reader["CategoryId"]) : 1,
                                LogoUrl = reader["LogoUrl"] != DBNull.Value ? reader["LogoUrl"].ToString() : null,
                                LogoData = reader["LogoData"] != DBNull.Value ? (byte[])reader["LogoData"] : null,
                                LogoContentType = reader["LogoContentType"] != DBNull.Value ? reader["LogoContentType"].ToString() : null,
                                CategoryName = reader["CategoryName"]?.ToString(),
                                BrowserName = reader["BrowserName"]?.ToString(),
                                CreatedAt = DateTime.Parse(reader["CreatedAt"].ToString()),
                                UpdatedAt = DateTime.Parse(reader["UpdatedAt"].ToString())
                            });
                        }
                    }
                }
            }
            return websites;
        }

        /// <summary>
        /// 获取所有分类
        /// </summary>
        public List<Category> GetCategories()
        {
            var categories = new List<Category>();
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Categories ORDER BY Id";
                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categories.Add(new Category
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString(),
                            Description = reader["Description"]?.ToString(),
                            CreatedAt = DateTime.Parse(reader["CreatedAt"].ToString()),
                            UpdatedAt = DateTime.Parse(reader["UpdatedAt"].ToString())
                        });
                    }
                }
            }
            return categories;
        }

        /// <summary>
        /// 添加分类
        /// </summary>
        public int AddCategory(Category category)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = @"INSERT INTO Categories (Name, Description, CreatedAt, UpdatedAt)
                    VALUES (@Name, @Description, @CreatedAt, @UpdatedAt);
                    SELECT last_insert_rowid();";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", category.Name);
                    command.Parameters.AddWithValue("@Description", category.Description ?? "");
                    command.Parameters.AddWithValue("@CreatedAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    command.Parameters.AddWithValue("@UpdatedAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// 获取指定分类的网站
        /// </summary>
        public List<Website> GetWebsitesByCategory(int categoryId)
        {
            var websites = new List<Website>();
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = @"SELECT w.*, c.Name as CategoryName, b.Name as BrowserName
                    FROM Websites w
                    LEFT JOIN Categories c ON w.CategoryId = c.Id
                    LEFT JOIN Browsers b ON w.DefaultBrowserId = b.Id
                    WHERE w.CategoryId = @CategoryId
                    ORDER BY w.Name";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CategoryId", categoryId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            websites.Add(new Website
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Name = reader["Name"].ToString(),
                                Url = reader["Url"].ToString(),
                                DefaultBrowserId = reader["DefaultBrowserId"] == DBNull.Value ? 0 : Convert.ToInt32(reader["DefaultBrowserId"]),
                                CategoryId = Convert.ToInt32(reader["CategoryId"]),
                                LogoUrl = reader["LogoUrl"] != DBNull.Value ? reader["LogoUrl"].ToString() : null,
                                LogoData = reader["LogoData"] != DBNull.Value ? (byte[])reader["LogoData"] : null,
                                LogoContentType = reader["LogoContentType"] != DBNull.Value ? reader["LogoContentType"].ToString() : null,
                                CategoryName = reader["CategoryName"]?.ToString(),
                                BrowserName = reader["BrowserName"]?.ToString(),
                                CreatedAt = DateTime.Parse(reader["CreatedAt"].ToString()),
                                UpdatedAt = DateTime.Parse(reader["UpdatedAt"].ToString())
                            });
                        }
                    }
                }
            }
            return websites;
        }
    }
}
