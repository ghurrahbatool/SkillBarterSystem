using System;
using System.Data.SQLite;
using SkillBarter.Data;

namespace SkillBarter.Services
{
    public class CreditService
    {
        public bool Transfer(int fromUserId, int toUserId)
        {
            using (var conn = DB.GetConnection())
            using (var tx = conn.BeginTransaction())
            {
                try//IF SMH CRASHES IN TRY, CATCH THE ERROR INSTEAD OF KILLING THE ENTIRE APPLICATION
                {
                    var chk = new SQLiteCommand(
                        "SELECT Credits FROM Users WHERE Id=@id", conn, tx);
                    chk.Parameters.AddWithValue("@id", fromUserId);
                    int bal = Convert.ToInt32(chk.ExecuteScalar());
                    if (bal < 1) return false;//CAN'T TRANSFER CREDIT

                    var dec = new SQLiteCommand(
                        "UPDATE Users SET Credits=Credits-1 WHERE Id=@id",
                        conn, tx);
                    dec.Parameters.AddWithValue("@id", fromUserId);
                    dec.ExecuteNonQuery();
                    //DEDUCT CREDIT
                    var inc = new SQLiteCommand(
                        "UPDATE Users SET Credits=Credits+1 WHERE Id=@id",
                        conn, tx);
                    inc.Parameters.AddWithValue("@id", toUserId);
                    inc.ExecuteNonQuery();
                    //INCRZ CREDIT
                    tx.Commit();
                    return true;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public int GetBalance(int userId)
        {
            using (var conn = DB.GetConnection())
            {
                var cmd = new SQLiteCommand(
                    "SELECT Credits FROM Users WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", userId);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void Adjust(int userId, int amount)
        {
            int current = GetBalance(userId);
            if (current + amount < 0)
            {
                System.Windows.Forms.MessageBox.Show(
                    "Credit balance cannot go below 0.",
                    "Invalid Adjustment",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Warning);
                return;
            }//CAN'T BELOW 0
            DB.Execute(
                "UPDATE Users SET Credits=Credits+@a WHERE Id=@id",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@a", amount);
                    cmd.Parameters.AddWithValue("@id", userId);
                });
        }
    }
}