using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace AnalaizerClassLibrary.Tests
{
    /// <summary>Тестовий випадок для IsOperator(string s).</summary>
    internal sealed class OperatorCase
    {
        public int Id;
        public string TestCase;
        public string Input;
        public bool Expected;
    }

    /// <summary>Тестовий випадок для InsertSymbol(string input, char symbol, int position).</summary>
    internal sealed class InsertSymbolCase
    {
        public int Id;
        public string TestCase;
        public string Input;
        public char Symbol;
        public int Position;
        public string Expected;
    }

    /// <summary>
    /// Робота з базою даних MS SQL Server із тестовими даними:
    /// створення БД зі скрипта Database\CreateTestDb.sql та читання тестових випадків.
    /// За замовчуванням використовується LocalDB. Щоб використати інший сервер,
    /// задайте змінну середовища CALC_TESTS_CONNECTION, наприклад:
    ///   Server=.\SQLEXPRESS;Integrated Security=true
    /// (без Initial Catalog — його підставляє код).
    /// </summary>
    internal static class TestDatabase
    {
        public const string DbName = "CalcTestsDb";
        private const string DefaultConnection = @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Connect Timeout=30";
        private static readonly object Sync = new object();
        private static bool _ready;

        private static string BaseConnectionString
        {
            get
            {
                string fromEnv = Environment.GetEnvironmentVariable("CALC_TESTS_CONNECTION");
                return string.IsNullOrWhiteSpace(fromEnv) ? DefaultConnection : fromEnv;
            }
        }

        private static string ConnectionStringFor(string catalog)
        {
            var builder = new SqlConnectionStringBuilder(BaseConnectionString);
            builder.InitialCatalog = catalog;
            return builder.ConnectionString;
        }

        private static string FindScript()
        {
            string relative = Path.Combine("Database", "CreateTestDb.sql");
            string p1 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relative);
            if (File.Exists(p1)) return p1;

            string dir = Path.GetDirectoryName(typeof(TestDatabase).Assembly.Location);
            string p2 = Path.Combine(dir ?? "", relative);
            if (File.Exists(p2)) return p2;

            throw new FileNotFoundException("Не знайдено SQL-скрипт з тестовими даними: " + relative);
        }

        /// <summary>Створює БД і наповнює її даними (один раз за запуск тестів).</summary>
        public static void EnsureCreated()
        {
            lock (Sync)
            {
                if (_ready) return;

                string script = File.ReadAllText(FindScript(), Encoding.UTF8);
                string[] batches = Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

                using (var conn = new SqlConnection(ConnectionStringFor("master")))
                {
                    conn.Open();
                    foreach (string batch in batches)
                    {
                        if (string.IsNullOrWhiteSpace(batch)) continue;
                        using (var cmd = new SqlCommand(batch, conn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                _ready = true;
            }
        }

        public static List<OperatorCase> LoadOperatorCases()
        {
            EnsureCreated();
            var list = new List<OperatorCase>();
            using (var conn = new SqlConnection(ConnectionStringFor(DbName)))
            {
                conn.Open();
                const string sql = "SELECT Id, TestCase, Input, Expected FROM dbo.IsOperatorTestData ORDER BY Id";
                using (var cmd = new SqlCommand(sql, conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new OperatorCase
                        {
                            Id = r.GetInt32(0),
                            TestCase = r.GetString(1),
                            Input = r.GetString(2),
                            Expected = r.GetBoolean(3)
                        });
                    }
                }
            }
            return list;
        }

        public static List<InsertSymbolCase> LoadInsertSymbolCases()
        {
            EnsureCreated();
            var list = new List<InsertSymbolCase>();
            using (var conn = new SqlConnection(ConnectionStringFor(DbName)))
            {
                conn.Open();
                const string sql = "SELECT Id, TestCase, Input, Symbol, Position, Expected FROM dbo.InsertSymbolTestData ORDER BY Id";
                using (var cmd = new SqlCommand(sql, conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new InsertSymbolCase
                        {
                            Id = r.GetInt32(0),
                            TestCase = r.GetString(1),
                            Input = r.GetString(2),
                            Symbol = r.GetString(3)[0],
                            Position = r.GetInt32(4),
                            Expected = r.GetString(5)
                        });
                    }
                }
            }
            return list;
        }
    }
}
