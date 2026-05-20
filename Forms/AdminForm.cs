using SkillBarter.Data;
using SkillBarter.Helpers;
using SkillBarter.Models;
using SkillBarter.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SkillBarter.Forms
{
    public partial class AdminForm : Form
    {
        private readonly SkillServices _skills = new();
        private readonly CreditService _credits = new();

        public AdminForm()
        {
            InitializeComponent();
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            RefreshGrids();
        }

        // Re-run every time the admin returns to this window
        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            RefreshGrids();
        }

        // Null then reassign every DataSource 
        // Works for both List<T> and BindingList<T>
        private void RefreshGrids()
        {
            var sessionSvc = new SessionService();
            var skillSvc = new SkillServices();

            // Users grid
            var users = new List<object>();
            using (var conn = DB.GetConnection())
            {
                var cmd = new SQLiteCommand("SELECT * FROM Users", conn);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        users.Add(new
                        {
                            Id = Convert.ToInt32(r["Id"]),
                            Name = r["Name"].ToString(),
                            Email = r["Email"].ToString(),
                            Bio = r["Bio"]?.ToString() ?? "",
                            Credits = Convert.ToInt32(r["Credits"]),
                            Rating = Convert.ToDouble(r["Rating"]),
                            ReviewCount = Convert.ToInt32(r["ReviewCount"]),
                            IsAdmin = Convert.ToInt32(r["IsAdmin"]) == 1,
                            PasswordHash = r["PasswordHash"].ToString(),
                            CreatedAt = Convert.ToDateTime(r["CreatedAt"]).ToString("g")
                        });
                    }
                }
            }
            dgvUsers.DataSource = null;
            dgvUsers.DataSource = users;

            // Sessions grid
            dgvSessions.DataSource = null;
            dgvSessions.DataSource = sessionSvc.GetAllSessions()
                .Select(s => new
                {
                    s.Id,
                    Teacher = s.Teacher?.Name ?? "?",
                    Learner = s.Learner?.Name ?? "?",
                    Skill = s.Skill?.Name ?? "?",
                    s.Status,
                    Created = s.CreatedAt.ToString("g")
                }).ToList();

            // Skills list
            lstSkills.DataSource = null;
            lstSkills.DataSource = skillSvc.GetAllSkills();
            lstSkills.DisplayMember = "Name";
        }

        private void btnAdjustCredits_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Get selected user Id from the grid
            var row = dgvUsers.SelectedRows[0];
            int userId = Convert.ToInt32(row.Cells["Id"].Value);
            int amount = (int)numAdjust.Value;

            // Get current balance
            int currentCredits = 0;
            using (var conn = DB.GetConnection())
            {
                var cmd = new SQLiteCommand(
                    "SELECT Credits FROM Users WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", userId);
                currentCredits = Convert.ToInt32(cmd.ExecuteScalar());
            }

            // Enforce no credits below zero
            if (currentCredits + amount < 0)
            {
                MessageBox.Show(
                    $"Cannot apply adjustment. Current credits: {currentCredits}. " +
                    $"Adjustment of {amount} would result in a negative balance.",
                    "Invalid Adjustment",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _credits.Adjust(userId, amount);
            RefreshGrids();
        }

        private void btnAddSkill_Click(object sender, EventArgs e)
        {
            try
            {
                _skills.AddGlobalSkill(
                    txtSkillName.Text.Trim(),
                    txtCategory.Text.Trim());

                txtSkillName.Clear();
                txtCategory.Clear();
                RefreshGrids();
                MessageBox.Show("Skill added to global list.", "Done",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void btnDeleteSession_Click(object sender, EventArgs e)
        {
            // Ensure a row is selected
            if (dgvSessions.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a session first.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var row = dgvSessions.SelectedRows[0];
            int sessionId = Convert.ToInt32(row.Cells["Id"].Value);


            // Confirmation dialog
            var confirm = MessageBox.Show(
                "Are you sure you want to delete this session?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            //delete from the datbase too
            DB.Execute(
                "DELETE FROM Sessions WHERE Id=@id",
                cmd => cmd.Parameters.AddWithValue("@id", sessionId));

            RefreshGrids();

            // Show success message
            MessageBox.Show(
                "Session deleted successfully.",
                "Deleted",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        
    }
}