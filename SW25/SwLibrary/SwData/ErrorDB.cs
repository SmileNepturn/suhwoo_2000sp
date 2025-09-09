using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;

namespace SwData
{ 
    public class ErrorDB
    {
        private const string DATE_FORMAT = "yyyy-MM-dd";
        private const string TIME_FORMAT = "yyyy-MM-dd HH:mm:ss";
        private const string TABLE = "ErrorHistory";
        private string _connStr;

        Dictionary<string, string> columns = new Dictionary<string, string>
        {
            { "Id", "INTEGER PRIMARY KEY AUTOINCREMENT" },
            { "Time", "TEXT NOT NULL" },
            { "Code", "TEXT NOT NULL" },
            { "Name", "TEXT NOT NULL" },
            { "Message", "TEXT NOT NULL" },
        };

        public ErrorDB(string path)
        {
            _connStr = $"Data Source={path};Version=3;";

            using (var conn = new SQLiteConnection(_connStr))
            {
                conn.Open();
                string createSql = @"CREATE TABLE IF NOT EXISTS ErrorHistory (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Time TEXT NOT NULL,
                                    Code TEXT NOT NULL,
                                    Name TEXT NOT NULL,
                                    Message TEXT NOT NULL
                                );";
                using (var cmd = new SQLiteCommand(createSql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }

            _EnsureAllColumnsExist();
        }

        /// <summary>
        /// 초기 이니셜 이후 컬럼 추가시 자동으로 항목추가
        /// 항목을 추가하고싶으면 columns 딕셔너리에 내용추가
        /// </summary>
        private void _EnsureAllColumnsExist()
        {
            using (var conn = new SQLiteConnection(_connStr))
            {
                conn.Open();

                // ① 현재 테이블의 컬럼 목록 읽기
                HashSet<string> existingCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (var cmd = new SQLiteCommand($"PRAGMA table_info({TABLE});", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        existingCols.Add(reader["name"].ToString());
                    }
                }

                // ② Enum 기반으로 누락 컬럼 추가
                foreach (var col in columns)
                {
                    if (!existingCols.Contains(col.Key))
                    {
                        // 기본적으로 TEXT 타입으로 추가
                        using (var alterCmd = new SQLiteCommand($"ALTER TABLE {TABLE} ADD COLUMN {col.Key} {col.Value};", conn))
                        {
                            alterCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        public void Insert(string code, string name, string message)
        {
            using (var conn = new SQLiteConnection(_connStr))
            {
                conn.Open();
                string insertSql = @"INSERT INTO ErrorHistory (Time, Code, Name, Message)
                                 VALUES (@Time, @Code, @Name, @Message)";
                using (var cmd = new SQLiteCommand(insertSql, conn))
                {
                    cmd.Parameters.AddWithValue("@Time", DateTime.Now.ToString(TIME_FORMAT));
                    cmd.Parameters.AddWithValue("@Code", code);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Message", message);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable GetTableAll()
        {
            using (var conn = new SQLiteConnection(_connStr))
            {
                conn.Open();
                string selectSql = "SELECT * FROM ErrorHistory ORDER BY Time DESC";
                using (var cmd = new SQLiteCommand(selectSql, conn))
                using (var adapter = new SQLiteDataAdapter(cmd))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        /// <summary>
        /// 날짜별 데이터 조회
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <returns></returns>
        public DataTable GetTableDate(DateTime start, DateTime end)
        {
            using (var conn = new SQLiteConnection(_connStr))
            {
                conn.Open();
                string sql = @"SELECT * FROM ErrorHistory 
                       WHERE substr(Time, 1, 10) BETWEEN @Start AND @End
                       ORDER BY Time DESC";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Start", start.ToString(DATE_FORMAT));
                    cmd.Parameters.AddWithValue("@End", end.ToString(DATE_FORMAT));

                    using (var adapter = new SQLiteDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }

        /// <summary>
        /// 전체중에 특정 코드만 조회
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public DataTable GetTableByCode(string code)
        {
            using (var conn = new SQLiteConnection(_connStr))
            {
                conn.Open();
                string sql = @"SELECT * FROM ErrorHistory WHERE Code LIKE @Code ORDER BY Time DESC";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Code", $"%{code}%");
                    using (var adapter = new SQLiteDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }

        /// <summary>
        /// 특정 코드만 조회하여 전달, 시작과 엔드날짜 조회
        /// </summary>
        /// <param name="code"></param>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <returns></returns>
        public DataTable GetTableByCodeAndDate(string code, DateTime start, DateTime end)
        {
            using (var conn = new SQLiteConnection(_connStr))
            {
                conn.Open();
                string sql = @"SELECT * FROM ErrorHistory 
                       WHERE substr(Time, 1, 10) BETWEEN @Start AND @End
                         AND Code LIKE @Code
                       ORDER BY Time DESC";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Start", start.ToString(DATE_FORMAT));
                    cmd.Parameters.AddWithValue("@End", end.ToString(DATE_FORMAT));
                    cmd.Parameters.AddWithValue("@Code", $"%{code}%");

                    using (var adapter = new SQLiteDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }

        /// <summary>
        /// 데이터 테이블에서 코드별 카운트 추출
        /// </summary>
        /// <param name="table"></param>
        /// <returns></returns>
        public Dictionary<string, int> CalcCodeCountList(DataTable table)
        {
            var codeCounts = table.AsEnumerable()
                            .GroupBy(row => row.Field<string>("Code"))
                            .Select(g => new
                                {
                                    Code = g.Key,
                                    Count = g.Count()
                                })
                            .OrderByDescending(x => x.Count)
                            .ToList();
            return codeCounts.ToDictionary(x => x.Code, x => x.Count);
        }
    }
}
