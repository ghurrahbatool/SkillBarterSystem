using System;
using System.Data.SQLite;
using SkillBarter.Data;
using SkillBarter.Helpers;
using SkillBarter.Models;

namespace SkillBarter.Services
{
    public class AuthenticationService
    {
        //login service: validations, password hashing, user retrieval
        public User? Login(string email, string password)
        {
            using (var conn = DB.GetConnection())
            {
                var cmd = new SQLiteCommand(
                    "SELECT * FROM Users WHERE LOWER(Email)=LOWER(@e)", conn);
                cmd.Parameters.AddWithValue("@e", email.Trim());

                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    var user = ReadUser(r);
                    if (!PasswordHelper.Verify(password, user.PasswordHash))
                        return null;
                    return user;
                }
            }
        }

        //registration service: validations, password hashing, user creation
        public (bool Success, string Error) Register(
            string name, string email, string password)
        {
            if (string.IsNullOrWhiteSpace(name))
                return (false, "Name is required.");
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                return (false, "Valid email is required.");
            if (password.Length < 6)
                return (false, "Password must be at least 6 characters.");

            using (var conn = DB.GetConnection())
            {
                var check = new SQLiteCommand(
                    "SELECT COUNT(*) FROM Users WHERE LOWER(Email)=LOWER(@e)", conn);
                check.Parameters.AddWithValue("@e", email.Trim());
                if ((long)check.ExecuteScalar() > 0)
                    return (false, "Email already registered.");

                var cmd = new SQLiteCommand(
                    "INSERT INTO Users (Name,Email,PasswordHash,Credits) " +
                    "VALUES (@n,@e,@p,10)", conn);
                cmd.Parameters.AddWithValue("@n", name.Trim());
                cmd.Parameters.AddWithValue("@e", email.Trim().ToLower());
                cmd.Parameters.AddWithValue("@p", PasswordHelper.Hash(password));
                cmd.ExecuteNonQuery();
            }
            return (true, "");
        }

        //profile update service: validations, user update
        public bool UpdateProfile(int userId, string name, string? bio)
        {
            DB.Execute(
                "UPDATE Users SET Name=@n, Bio=@b WHERE Id=@id",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@b", bio ?? "");
                    cmd.Parameters.AddWithValue("@id", userId);
                });
            return true;
        }

        //helper to read user from data reader
        public static User ReadUser(SQLiteDataReader r)
        {
            return new User
            {
                Id = Convert.ToInt32(r["Id"]),
                Name = r["Name"].ToString()!,
                Email = r["Email"].ToString()!,
                PasswordHash = r["PasswordHash"].ToString()!,
                Bio = r["Bio"]?.ToString(),
                Credits = Convert.ToInt32(r["Credits"]),
                IsAdmin = Convert.ToInt32(r["IsAdmin"]) == 1,
                Rating = Convert.ToDouble(r["Rating"]),
                ReviewCount = Convert.ToInt32(r["ReviewCount"])
            };
        }

        //helper to get user by id
        public static User? GetById(int id)
        {
            using (var conn = DB.GetConnection())
            {
                var cmd = new SQLiteCommand(
                    "SELECT * FROM Users WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                using (var r = cmd.ExecuteReader())
                {
                    return r.Read() ? ReadUser(r) : null;
                }
            }
        }
    }
}