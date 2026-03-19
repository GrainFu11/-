using System;
using System.Data.SqlClient;

class TestDbConnection
{
    static void Main()
    {
        Console.WriteLine("测试数据库连接...");

        string[] connectionStrings = {
            "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=UrlManager;Integrated Security=True;Connect Timeout=30;",
            "Data Source=(localdb)\\v11.0;Initial Catalog=UrlManager;Integrated Security=True;Connect Timeout=30;",
            "Data Source=.\\SQLEXPRESS;Initial Catalog=UrlManager;Integrated Security=True;Connect Timeout=30;",
            "Data Source=localhost;Initial Catalog=UrlManager;Integrated Security=True;Connect Timeout=30;"
        };

        foreach (string connStr in connectionStrings)
        {
            Console.WriteLine($"\n尝试连接: {connStr.Split(';')[0]}");
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    Console.WriteLine("✅ 连接成功!");

                    // 检查数据库是否存在
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_CATALOG = 'UrlManager'", conn))
                    {
                        int tableCount = (int)cmd.ExecuteScalar();
                        Console.WriteLine($"数据库表数量: {tableCount}");
                    }

                    conn.Close();
                    break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ 连接失败: {ex.Message}");
            }
        }

        Console.WriteLine("\n按任意键退出...");
        Console.ReadKey();
    }
}