using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using SkillBarter.Data;
using SkillBarter.Models;

//So this file is responsible for:
//Finding suitable users
//Comparing skills
//Calculating compatibility %
//Returning sorted matches

namespace SkillBarter.Services
{
    public class MatchResult //store one match result
    {
        public User User { get; set; } = new();//potential match user
        public double Score { get; set; }//match percentage
        public List<string> SharedSkills { get; set; } = new();//shared skills between users
        public bool IsMutual { get; set; }//whether the match is mutual

        public override string ToString()
            => $"{User.Name}  [{(int)Score}%]  {(IsMutual ? "⇄ Mutual" : "")}";
    }

    public class MatchService//find matches, calc compatibility, returning ranked users
    {
        private readonly SkillServices _skills = new();

        public List<MatchResult> GetMatches(int currentUserId)
        {
            var myLearnIds = GetSkillIds(currentUserId, SkillServices.Learn);
            if (myLearnIds.Count == 0) return new List<MatchResult>();//returns empty list

            var myTeachIds = GetSkillIds(currentUserId, SkillServices.Teach);

            // Users who teach at least one skill I want to learn
            var candidateIds = new List<int>(); // store ids of possible matches, that's why int is used
            using (var conn = DB.GetConnection())
            {
                var cmd = new SQLiteCommand(
                    "SELECT DISTINCT UserId FROM UserSkills " +
                    "WHERE Type=@t AND UserId!=@me AND SkillId IN (" +
                    string.Join(",", myLearnIds) + ")", conn);//selects users who teach skills I want to learn, excluding myself
                cmd.Parameters.AddWithValue("@t", SkillServices.Teach);
                cmd.Parameters.AddWithValue("@me", currentUserId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        candidateIds.Add(Convert.ToInt32(r["UserId"]));
            }

            var rawList = new List<(MatchResult result, double raw)>(); //store matchuser and raw score
            double maxRaw = 1;//highest score, later used for %

            foreach (var cid in candidateIds)
            {
                var candidate = AuthenticationService.GetById(cid); //get full user details
                if (candidate == null) continue;

                var theirTeach = GetSkillIds(cid, SkillServices.Teach);
                var theirLearn = GetSkillIds(cid, SkillServices.Learn);
                var overlapIds = myLearnIds.Intersect(theirTeach).ToList();
                bool isMutual = myTeachIds.Intersect(theirLearn).Any();


                //matching algorithm
                double raw = overlapIds.Count * 20.0;
                if (isMutual) raw += 30.0;
                raw += candidate.Rating * 8.0; //higher ratings incrz score
                if (candidate.Credits > 0) raw += 10.0; //active users incrz score
                if (raw > maxRaw) maxRaw = raw;

                //get skill names for display
                var sharedNames = GetSkillNames(overlapIds);
                //list of matches with their raw score, later converted to %
                rawList.Add((new MatchResult
                {
                    User = candidate,
                    IsMutual = isMutual,
                    SharedSkills = sharedNames
                }, raw));
            }
            //convert raw scores to percentages and sort
            var results = new List<MatchResult>();
            foreach (var (mr, raw) in rawList)
            {
                mr.Score = Math.Round(Math.Min(raw / maxRaw * 100.0, 100.0), 1);
                results.Add(mr);
            }
            return results.OrderByDescending(r => r.Score).ToList();
        }

        private List<int> GetSkillIds(int userId, string type)
        {
            var ids = new List<int>();
            using (var conn = DB.GetConnection())
            {
                var cmd = new SQLiteCommand(
                    "SELECT SkillId FROM UserSkills " +
                    "WHERE UserId=@uid AND Type=@t", conn);
                cmd.Parameters.AddWithValue("@uid", userId);
                cmd.Parameters.AddWithValue("@t", type);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        ids.Add(Convert.ToInt32(r["SkillId"]));
            }
            return ids;
        }

        private List<string> GetSkillNames(List<int> ids)
        {
            var names = new List<string>();
            if (ids.Count == 0) return names;
            using (var conn = DB.GetConnection())
            {
                var cmd = new SQLiteCommand(
                    "SELECT Name FROM Skills WHERE Id IN (" +
                    string.Join(",", ids) + ")", conn);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        names.Add(r["Name"].ToString()!);
            }
            return names;
        }
    }
}