using System;
using System.Collections.Generic;
using System.Data.SQLite;
using SkillBarter.Data;
using SkillBarter.Models;

namespace SkillBarter.Services
{
    public class ReviewService
    {
        public void SubmitReview(int sessionId, int reviewerId,
            int revieweeId, int stars, string? comment)
        {
            DB.Execute(
                "INSERT INTO Reviews (SessionId,ReviewerId,RevieweeId,Stars,Comment,CreatedAt) " +
                "VALUES (@sid,@rid,@eid,@st,@c,@dt)",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@sid", sessionId);
                    cmd.Parameters.AddWithValue("@rid", reviewerId);
                    cmd.Parameters.AddWithValue("@eid", revieweeId);
                    cmd.Parameters.AddWithValue("@st", stars);
                    cmd.Parameters.AddWithValue("@c", comment ?? "");
                    cmd.Parameters.AddWithValue("@dt", DateTime.UtcNow.ToString("o"));
                });

            // Recalculate average rating for reviewee
            double avg = 0;
            int count = 0;
            using (var conn = DB.GetConnection())
            {
                var cmd = new SQLiteCommand(
                    "SELECT AVG(Stars)," +
                    " COUNT(*) FROM Reviews " +
                    "WHERE RevieweeId=@id", conn);
                cmd.Parameters.AddWithValue("@id", revieweeId);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        //check if the value is null before converting to avoid exceptions
                        avg = r.IsDBNull(0) ? 0 : Convert.ToDouble(r[0]);
                        count = r.IsDBNull(1) ? 0 : Convert.ToInt32(r[1]);
                    }
                }
            }


            //update the user's average rating and review count in user table
            DB.Execute(
                "UPDATE Users SET Rating=@r, ReviewCount=@c WHERE Id=@id",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@r", Math.Round(avg, 2));
                    cmd.Parameters.AddWithValue("@c", count);
                    cmd.Parameters.AddWithValue("@id", revieweeId);
                });
        }
    }
}