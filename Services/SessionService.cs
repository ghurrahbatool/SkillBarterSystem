using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Windows.Forms;
using SkillBarter.Data;
using SkillBarter.Models;

namespace SkillBarter.Services
{
    public class SessionService
    {
        private readonly CreditService _credits = new(); //SESSION SERVICE INCLUDES CREDITSERVICE, SO OBJECT IS CREATED TO USE THE CLASS'S FUNCTIONS EASILY

        public Session? RequestSession(
            int learnerId, int teacherId, int skillId, string? note)
        {
            if (learnerId == 0 || teacherId == 0 || skillId == 0)
            {
                MessageBox.Show("Invalid data. Please re-select the match and try again.",
                    "Session Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            if (string.IsNullOrWhiteSpace(note))
            {
                MessageBox.Show(
                    "Please provide contact details.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return null;
            }

            DB.Execute(
                "INSERT INTO Sessions (LearnerId,TeacherId,SkillId,Note,Status,CreatedAt) " +
                "VALUES (@l,@t,@s,@n,'Pending',@c)",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@l", learnerId);
                    cmd.Parameters.AddWithValue("@t", teacherId);
                    cmd.Parameters.AddWithValue("@s", skillId);
                    cmd.Parameters.AddWithValue("@n", note ?? "");
                    cmd.Parameters.AddWithValue("@c", DateTime.UtcNow.ToString("o"));
                });
            return new Session
            {
                LearnerId = learnerId,
                TeacherId = teacherId,
                SkillId = skillId,
                Note = note,
                Status = "Pending"
            };
        }


        public List<Session> GetIncoming(int teacherId)
        {
            return QuerySessions(
                "WHERE s.TeacherId=@id AND s.Status='Pending'",
                cmd => cmd.Parameters.AddWithValue("@id", teacherId));
        }

        public List<Session> GetMySessions(int userId)
        {
            return QuerySessions(
                "WHERE (s.TeacherId=@id OR s.LearnerId=@id) AND s.Status!='Declined'",
                cmd => cmd.Parameters.AddWithValue("@id", userId));
        }

        public List<Session> GetAllSessions()
        {
            return QuerySessions("", cmd => { });
        }

        public Session? GetById(int sessionId)
        {
            var list = QuerySessions(
                "WHERE s.Id=@id",
                cmd => cmd.Parameters.AddWithValue("@id", sessionId));
            return list.Count > 0 ? list[0] : null;
        }

        public void Accept(int sessionId) => SetStatus(sessionId, "Accepted");
        public void Decline(int sessionId) => SetStatus(sessionId, "Declined");

        public (bool ok, string err) Complete(int sessionId)
        {
            var s = GetById(sessionId);
            //VALIDATIONS
            if (s == null) return (false, "Session not found.");
            if (s.Status == "Completed") return (false, "Already completed.");
            if (s.Status != "Accepted") return (false, "Session must be Accepted first.");

            bool transferred = _credits.Transfer(s.LearnerId, s.TeacherId);
            if (!transferred) return (false, "Learner has no credits.");

            SetStatus(sessionId, "Completed");
            return (true, "");
        }

        private void SetStatus(int id, string status)
        {
            DB.Execute(
                "UPDATE Sessions SET Status=@s WHERE Id=@id",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@s", status);
                    cmd.Parameters.AddWithValue("@id", id);
                });
        }

        private List<Session> QuerySessions(string where, Action<SQLiteCommand> setup)//WHERE IS EXTRA SQL CONDITION
        {
            var list = new List<Session>();
            using (var conn = DB.GetConnection())
            {
                var sql =
                    "SELECT s.*, " +
                    "t.Id tId, t.Name tName, t.Email tEmail, t.Credits tCredits, " +
                    "t.Rating tRating, t.ReviewCount tRC, t.IsAdmin tAdmin, t.Bio tBio, " +
                    "l.Id lId, l.Name lName, l.Email lEmail, l.Credits lCredits, " +
                    "l.Rating lRating, l.ReviewCount lRC, l.IsAdmin lAdmin, l.Bio lBio, " +
                    "sk.Id skId, sk.Name skName, sk.Category skCat " +
                    "FROM Sessions s " +
                    "LEFT JOIN Users t  ON s.TeacherId=t.Id " +
                    "LEFT JOIN Users l  ON s.LearnerId=l.Id " +
                    "LEFT JOIN Skills sk ON s.SkillId=sk.Id " +
                    where +
                    " ORDER BY s.CreatedAt DESC";

                var cmd = new SQLiteCommand(sql, conn);
                setup(cmd);

                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Session
                        {
                            Id = Convert.ToInt32(r["Id"]),
                            TeacherId = Convert.ToInt32(r["TeacherId"]),
                            LearnerId = Convert.ToInt32(r["LearnerId"]),
                            SkillId = Convert.ToInt32(r["SkillId"]),
                            Status = r["Status"].ToString()!,
                            Note = r["Note"]?.ToString(),
                            CreatedAt = DateTime.TryParse(
                                r["CreatedAt"]?.ToString(), out var dt) ? dt : DateTime.MinValue,
                            Teacher = new Models.User
                            {
                                Id = Convert.ToInt32(r["tId"]),
                                Name = r["tName"].ToString()!,
                                Email = r["tEmail"].ToString()!,
                                Credits = Convert.ToInt32(r["tCredits"]),
                                Rating = Convert.ToDouble(r["tRating"]),
                                ReviewCount = Convert.ToInt32(r["tRC"]),
                                IsAdmin = Convert.ToInt32(r["tAdmin"]) == 1,
                                Bio = r["tBio"]?.ToString()
                            },
                            Learner = new Models.User
                            {
                                Id = Convert.ToInt32(r["lId"]),
                                Name = r["lName"].ToString()!,
                                Email = r["lEmail"].ToString()!,
                                Credits = Convert.ToInt32(r["lCredits"]),
                                Rating = Convert.ToDouble(r["lRating"]),
                                ReviewCount = Convert.ToInt32(r["lRC"]),
                                IsAdmin = Convert.ToInt32(r["lAdmin"]) == 1,
                                Bio = r["lBio"]?.ToString()
                            },
                            Skill = new Models.Skill
                            {
                                Id = Convert.ToInt32(r["skId"]),
                                Name = r["skName"].ToString()!,
                                Category = r["skCat"].ToString()!
                            }
                        });
                    }
                }
            }
            return list;
        }
    }
}