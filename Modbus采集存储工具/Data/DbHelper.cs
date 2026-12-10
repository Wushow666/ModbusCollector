using System;
using System.Collections.Generic;
using System.IO;
using ModbusCollector.Models;
using System.Data.SQLite;

namespace ModbusCollector.Data
{
    public class DbHelper : IDisposable
    {
        private readonly string _dbPath;

        public DbHelper(string dbPath)
        {
            _dbPath = dbPath;
            string dir = Path.GetDirectoryName(dbPath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            EnsureTable();
        }

        /// <summary>
        /// 每次数据库操作都新建并关闭连接（短连接）。
        /// 采集线程写库与 UI 线程查询可能并发，SQLiteConnection 不是线程安全的，
        /// 不能共用同一个长连接；Busy Timeout 让多连接写冲突时等待而不是立刻报 locked。
        /// </summary>
        private SQLiteConnection CreateConnection()
        {
            var conn = new SQLiteConnection(
                "Data Source=" + _dbPath + ";Version=3;Busy Timeout=5000;");
            conn.Open();
            return conn;
        }

        private void EnsureTable()
        {
            using (SQLiteConnection conn = CreateConnection())
            using (SQLiteCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS DataRecord (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    CollectTime TEXT NOT NULL,
                    SlaveAddr   INTEGER NOT NULL,
                    RegAddr     INTEGER NOT NULL,
                    RegValue    INTEGER NOT NULL,
                    Status      INTEGER NOT NULL
                );";
                cmd.ExecuteNonQuery();

                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS VisionRecord (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    DetectTime  TEXT NOT NULL,
                    ImageName   TEXT,
                    TargetCount INTEGER NOT NULL,
                    IsOk        INTEGER NOT NULL,
                    ImagePath   TEXT,
                    Message     TEXT
                );";
                cmd.ExecuteNonQuery();
            }
        }

        public void InsertVision(VisionRecord r)
        {
            using (SQLiteConnection conn = CreateConnection())
            using (SQLiteCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"INSERT INTO VisionRecord
                    (DetectTime, ImageName, TargetCount, IsOk, ImagePath, Message)
                    VALUES (@time, @name, @count, @ok, @path, @msg);";
                cmd.Parameters.AddWithValue("@time", r.DetectTime);
                cmd.Parameters.AddWithValue("@name", (object)r.ImageName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@count", r.TargetCount);
                cmd.Parameters.AddWithValue("@ok", r.IsOk);
                cmd.Parameters.AddWithValue("@path", (object)r.ImagePath ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@msg", (object)r.Message ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public List<VisionRecord> QueryVision(string startTime, string endTime, int? isOk)
        {
            var list = new List<VisionRecord>();
            using (SQLiteConnection conn = CreateConnection())
            using (SQLiteCommand cmd = conn.CreateCommand())
            {
                string sql = "SELECT Id, DetectTime, ImageName, TargetCount, IsOk, ImagePath, Message " +
                             "FROM VisionRecord WHERE 1=1";

                if (!string.IsNullOrEmpty(startTime))
                {
                    sql += " AND DetectTime >= @start";
                    cmd.Parameters.AddWithValue("@start", startTime);
                }
                if (!string.IsNullOrEmpty(endTime))
                {
                    sql += " AND DetectTime <= @end";
                    cmd.Parameters.AddWithValue("@end", endTime);
                }
                if (isOk.HasValue)
                {
                    sql += " AND IsOk = @ok";
                    cmd.Parameters.AddWithValue("@ok", isOk.Value);
                }
                sql += " ORDER BY DetectTime DESC, Id DESC LIMIT 2000;";
                cmd.CommandText = sql;

                using (SQLiteDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new VisionRecord
                        {
                            Id = rd.GetInt32(0),
                            DetectTime = rd.GetString(1),
                            ImageName = rd.IsDBNull(2) ? "" : rd.GetString(2),
                            TargetCount = rd.GetInt32(3),
                            IsOk = rd.GetInt32(4),
                            ImagePath = rd.IsDBNull(5) ? "" : rd.GetString(5),
                            Message = rd.IsDBNull(6) ? "" : rd.GetString(6)
                        });
                    }
                }
            }
            return list;
        }

        public void InsertBatch(IEnumerable<CollectRecord> records)
        {
            using (SQLiteConnection conn = CreateConnection())
            using (SQLiteTransaction tx = conn.BeginTransaction())
            {
                foreach (CollectRecord r in records)
                {
                    using (SQLiteCommand cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = @"INSERT INTO DataRecord
                            (CollectTime, SlaveAddr, RegAddr, RegValue, Status)
                            VALUES (@time, @slave, @reg, @value, @status);";
                        cmd.Parameters.AddWithValue("@time", r.CollectTime);
                        cmd.Parameters.AddWithValue("@slave", r.SlaveAddr);
                        cmd.Parameters.AddWithValue("@reg", r.RegAddr);
                        cmd.Parameters.AddWithValue("@value", r.RegValue);
                        cmd.Parameters.AddWithValue("@status", r.Status);
                        cmd.ExecuteNonQuery();
                    }
                }
                tx.Commit();
            }
        }

        public List<CollectRecord> Query(string startTime, string endTime, int? slave, int? reg, int? status)
        {
            var list = new List<CollectRecord>();
            using (SQLiteConnection conn = CreateConnection())
            using (SQLiteCommand cmd = conn.CreateCommand())
            {
                string sql = "SELECT Id, CollectTime, SlaveAddr, RegAddr, RegValue, Status FROM DataRecord WHERE 1=1";

                if (!string.IsNullOrEmpty(startTime))
                {
                    sql += " AND CollectTime >= @start";
                    cmd.Parameters.AddWithValue("@start", startTime);
                }
                if (!string.IsNullOrEmpty(endTime))
                {
                    sql += " AND CollectTime <= @end";
                    cmd.Parameters.AddWithValue("@end", endTime);
                }
                if (slave.HasValue)
                {
                    sql += " AND SlaveAddr = @slave";
                    cmd.Parameters.AddWithValue("@slave", slave.Value);
                }
                if (reg.HasValue)
                {
                    sql += " AND RegAddr = @reg";
                    cmd.Parameters.AddWithValue("@reg", reg.Value);
                }
                if (status.HasValue)
                {
                    sql += " AND Status = @status";
                    cmd.Parameters.AddWithValue("@status", status.Value);
                }
                sql += " ORDER BY CollectTime DESC, Id DESC LIMIT 2000;";
                cmd.CommandText = sql;

                using (SQLiteDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new CollectRecord
                        {
                            Id = rd.GetInt32(0),
                            CollectTime = rd.GetString(1),
                            SlaveAddr = rd.GetInt32(2),
                            RegAddr = rd.GetInt32(3),
                            RegValue = rd.GetInt32(4),
                            Status = rd.GetInt32(5)
                        });
                    }
                }
            }
            return list;
        }

        public void Dispose()
        {
            // 改为短连接后没有需要长期持有的连接，保留方法以兼容调用方
        }
    }
}
