using System;
using System.Collections.Generic;
using System.Data.SQLite;
using SkillBarter.Data;
using SkillBarter.Models;

namespace SkillBarter.Services
{
    public class SkillServices
    {
        public const string Teach = "Teach";
        public const string Learn = "Learn";

        public List<Skill> GetAllSkills()
        {
            var list = new List<Skill>();
            using (var conn = DB.GetConnection())
            {
                var cmd = new SQLiteCommand(
                    "SELECT * FROM Skills ORDER BY Category, Name", conn);
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(ReadSkill(r));
            }
            return list;
        }

        public List<Skill> GetTeachSkills(int userId)
            => GetUserSkills(userId, Teach);

        public List<Skill> GetLearnSkills(int userId)
            => GetUserSkills(userId, Learn);

        private List<Skill> GetUserSkills(int userId, string type)
        {
            var list = new List<Skill>();
            using (var conn = DB.GetConnection())
            {
                var cmd = new SQLiteCommand(
                    "SELECT s.* FROM Skills s " +
                    "JOIN UserSkills us ON s.Id=us.SkillId " +
                    "WHERE us.UserId=@uid AND us.Type=@t " +
                    "ORDER BY s.Name", conn);
                cmd.Parameters.AddWithValue("@uid", userId);
                cmd.Parameters.AddWithValue("@t", type);
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(ReadSkill(r));
            }
            return list;
        }

        public bool AddSkill(int userId, int skillId, string type)
        {
            using (var conn = DB.GetConnection())
            {
                var chk = new SQLiteCommand(
                    "SELECT COUNT(*) FROM UserSkills " +
                    "WHERE UserId=@uid AND SkillId=@sid AND Type=@t", conn);
                chk.Parameters.AddWithValue("@uid", userId);
                chk.Parameters.AddWithValue("@sid", skillId);
                chk.Parameters.AddWithValue("@t", type);
                if ((long)chk.ExecuteScalar() > 0) return false;

                var cmd = new SQLiteCommand(
                    "INSERT INTO UserSkills (UserId,SkillId,Type) " +
                    "VALUES (@uid,@sid,@t)", conn);
                cmd.Parameters.AddWithValue("@uid", userId);
                cmd.Parameters.AddWithValue("@sid", skillId);
                cmd.Parameters.AddWithValue("@t", type);
                cmd.ExecuteNonQuery();
            }
            return true;
        }

        public void RemoveSkill(int userId, int skillId, string type)
        {
            DB.Execute(
                "DELETE FROM UserSkills " +
                "WHERE UserId=@uid AND SkillId=@sid AND Type=@t",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@sid", skillId);
                    cmd.Parameters.AddWithValue("@t", type);
                });
        }

        public void AddGlobalSkill(string name, string category)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Skill name cannot be empty.");

            using (var conn = DB.GetConnection())
            {
                var chk = new SQLiteCommand(
                    "SELECT COUNT(*) FROM Skills WHERE LOWER(Name)=LOWER(@n)",
                    conn);
                chk.Parameters.AddWithValue("@n", name.Trim());
                if ((long)chk.ExecuteScalar() > 0)
                    throw new InvalidOperationException(
                        "Skill already exists in the catalogue.");

                var cmd = new SQLiteCommand(
                    "INSERT INTO Skills (Name,Category) VALUES (@n,@c)", conn);
                cmd.Parameters.AddWithValue("@n", name.Trim());
                cmd.Parameters.AddWithValue("@c",
                    string.IsNullOrWhiteSpace(category) ? "General" : category.Trim());
                //TERNARY OPERATOR: If category is empty, use "General", else use trimmed category
                cmd.ExecuteNonQuery();
            }
        }

        public static Skill ReadSkill(SQLiteDataReader r)
        {
            return new Skill
            {
                Id = Convert.ToInt32(r["Id"]),
                Name = r["Name"].ToString()!,
                Category = r["Category"].ToString()!,
                Description = r["Description"]?.ToString()
            };
        }
    }
}