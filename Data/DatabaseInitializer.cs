using System;
using System.Data.SQLite;
using SkillBarter.Helpers;

namespace SkillBarter.Data
{
    public static class DatabaseInitializer
    {
        public static void Initialize()
        {
            string folder = System.IO.Path.Combine(
             System.Environment.GetFolderPath(
             System.Environment.SpecialFolder.ApplicationData),
             "SkillBarter");
            System.IO.Directory.CreateDirectory(folder);
            // Creates skillbarter.db if it doesn't exist
            SQLiteConnection.CreateFile("skillbarter.db");

            DB.Execute(@"CREATE TABLE IF NOT EXISTS Users (
                Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                Name        TEXT    NOT NULL,
                Email       TEXT    NOT NULL UNIQUE,
                PasswordHash TEXT   NOT NULL,
                Bio         TEXT,
                Credits     INTEGER DEFAULT 10,
                IsAdmin     INTEGER DEFAULT 0,
                Rating      REAL    DEFAULT 0,
                ReviewCount INTEGER DEFAULT 0,
                CreatedAt   TEXT    DEFAULT CURRENT_TIMESTAMP
            )");

            DB.Execute(@"CREATE TABLE IF NOT EXISTS Skills (
                Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                Name        TEXT    NOT NULL,
                Category    TEXT    NOT NULL,
                Description TEXT
            )");

            DB.Execute(@"CREATE TABLE IF NOT EXISTS UserSkills (
                Id      INTEGER PRIMARY KEY AUTOINCREMENT,
                UserId  INTEGER NOT NULL,
                SkillId INTEGER NOT NULL,
                Type    TEXT    NOT NULL,
                UNIQUE(UserId, SkillId, Type),
                FOREIGN KEY(UserId)  REFERENCES Users(Id),
                FOREIGN KEY(SkillId) REFERENCES Skills(Id)
            )");

            DB.Execute(@"CREATE TABLE IF NOT EXISTS Sessions (
                Id            INTEGER PRIMARY KEY AUTOINCREMENT,
                TeacherId     INTEGER NOT NULL,
                LearnerId     INTEGER NOT NULL,
                SkillId       INTEGER NOT NULL,
                Status        TEXT    DEFAULT 'Pending',
                Note          TEXT,
                ProposedTime  TEXT,
                TeacherMarked INTEGER DEFAULT 0,
                LearnerMarked INTEGER DEFAULT 0,
                CreatedAt     TEXT    DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY(TeacherId) REFERENCES Users(Id),
                FOREIGN KEY(LearnerId) REFERENCES Users(Id),
                FOREIGN KEY(SkillId)   REFERENCES Skills(Id)
            )");

            DB.Execute(@"CREATE TABLE IF NOT EXISTS Reviews (
                Id         INTEGER PRIMARY KEY AUTOINCREMENT,
                SessionId  INTEGER NOT NULL,
                ReviewerId INTEGER NOT NULL,
                RevieweeId INTEGER NOT NULL,
                Stars      INTEGER NOT NULL CHECK(Stars BETWEEN 1 AND 5),
                Comment    TEXT,
                CreatedAt  TEXT DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY(SessionId)  REFERENCES Sessions(Id),
                FOREIGN KEY(ReviewerId) REFERENCES Users(Id),
                FOREIGN KEY(RevieweeId) REFERENCES Users(Id)
            )");

            SeedAdmin();
            SeedSkills();
        }

        private static void SeedAdmin()
        {
            using (var conn = DB.GetConnection())
            {
                var cmd = new System.Data.SQLite.SQLiteCommand(
                    "SELECT COUNT(*) FROM Users", conn);
                long count = (long)cmd.ExecuteScalar();
                if (count > 0) return;
            }

            DB.Execute(
                "INSERT INTO Users (Name,Email,PasswordHash,IsAdmin,Credits) " +
                "VALUES (@n,@e,@p,1,10)",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@n", "Admin");
                    cmd.Parameters.AddWithValue("@e", "admin@skillbarter.com");
                    cmd.Parameters.AddWithValue("@p",
                        PasswordHelper.Hash("admin123"));
                });
        }

        private static void SeedSkills() //preloads default skills
        {
            using (var conn = DB.GetConnection())
            {
                var cmd = new System.Data.SQLite.SQLiteCommand(
                    "SELECT COUNT(*) FROM Skills", conn);
                long count = (long)cmd.ExecuteScalar();
                if (count > 0) return;
            }

            string[] names = {
                "Python","Guitar","Photography","Spanish",
                "Excel","Drawing","Public Speaking","Machine Learning"
            };
            string[] cats = {
                "Programming","Music","Design","Languages",
                "Productivity","Art","Soft Skills","Programming"
            };

            for (int i = 0; i < names.Length; i++)
            {
                int idx = i;
                DB.Execute(
                    "INSERT INTO Skills (Name,Category) VALUES (@n,@c)",
                    cmd =>
                    {
                        cmd.Parameters.AddWithValue("@n", names[idx]);
                        cmd.Parameters.AddWithValue("@c", cats[idx]);
                    });
            }
        }
    }
}