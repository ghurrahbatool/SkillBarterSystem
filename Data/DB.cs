using System;
using System.Data.SQLite;

namespace SkillBarter.Data
{
    public static class DB
    {
        private static readonly string _connStr =
            $"Data Source={System.IO.Path.Combine(
            System.Environment.GetFolderPath(
            System.Environment.SpecialFolder.ApplicationData),
            "SkillBarter", "skillbarter.db")};Version=3;";

        public static SQLiteConnection GetConnection()
        {
            var conn = new SQLiteConnection(_connStr);
            conn.Open();
            return conn;
        }

        public static void Execute(string sql, Action<SQLiteCommand> setup = null) //helper for insert,update,delete,tablecreate
        {
            using (var conn = GetConnection())
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                setup?.Invoke(cmd);
                cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string sql, Action<SQLiteCommand> setup = null) //returns single value
        {
            using (var conn = GetConnection())
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                setup?.Invoke(cmd);
                return cmd.ExecuteScalar();
            }
        }
    }
}