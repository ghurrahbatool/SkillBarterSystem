using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using System.Data.SQLite;

using SkillBarter.Helpers;
using SkillBarter.Services;
using SkillBarter.Data;

namespace SkillBarter.Forms
{
    public partial class DashboardForm : Form
    {
        private static readonly SessionService sessionService = new SessionService();
        private readonly SessionService _sessions = sessionService;

        public DashboardForm()
        {
            InitializeComponent();
        }

        // Runs every time this form becomes visible (including after returning from other forms)
        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            RefreshDashboard();
        }

        private void RefreshDashboard()
        {
            SessionState.Reload();
            var user = SessionState.CurrentUser!; //!is null-forgiving op(this is not null), st. gets loggedin user
            //welcome card
            lblWelcome.Text = $"Welcome back, {user.Name}!";
            lblCredits.Text = user.Credits.ToString();
            lblRating.Text = user.ReviewCount > 0
                ? $"★ {user.Rating:F1}"
                : "No ratings yet";
            
            // Pending incoming requests
            var pending = _sessions.GetIncoming(user.Id);
            lstPending.Items.Clear();//remove old items first
            foreach (var s in pending)
            {
                string learner = s.Learner?.Name ?? $"User#{s.LearnerId}";
                string skill = s.Skill?.Name ?? $"Skill#{s.SkillId}";
                lstPending.Items.Add($"{learner} wants to learn {skill}");
            }

            // Session count
            lblSessionsNumber.Text = _sessions.GetMySessions(user.Id).Count.ToString();
            //skill count
            using (var conn = SkillBarter.Data.DB.GetConnection())
            {
                var cmd = new System.Data.SQLite.SQLiteCommand(
                    "SELECT COUNT(*) FROM UserSkills WHERE UserId=@id", conn);
                cmd.Parameters.AddWithValue("@id", user.Id);
                lblSkillsNumber.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString();
            }
            //if user = admin, show admin button
            btnAdmin.Visible = user.IsAdmin;
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            new BrowseForm().Show();
        }

        private void btnSessions_Click(object sender, EventArgs e)
        {
            new SessionsForm().Show();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            new ProfileForm().Show();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            new AdminForm().Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
            "Log out?", "Confirm",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                SessionState.Logout();
                new LoginForm().Show();
                this.Close();
            }
        }
    }
}
