using SkillBarter.Helpers;
using SkillBarter.Models;
using SkillBarter.Services;
using SkillBarter.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SkillBarter.Forms
{
    public partial class SessionsForm : Form
    {
        private readonly SessionService _sessions = new();
        private readonly ReviewService _reviews = new();
        public SessionsForm()
        {
            InitializeComponent();
        }

        private void SessionsForm_Load(object sender, EventArgs e)
        {
            LoadAll();
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            LoadAll();
        }

        private void LoadAll()
        {
            int uid = SessionState.CurrentUser!.Id;
            //get incoming requests where current user
            var incoming = _sessions.GetIncoming(uid);
            lstIncoming.Items.Clear();
            foreach (var s in incoming)
                lstIncoming.Items.Add(s);
            //get list of all sessions
            var mine = _sessions.GetMySessions(uid);
            lstMySessions.Items.Clear();
            foreach (var s in mine)
                lstMySessions.Items.Add(s);

            btnComplete.Enabled = false;
            btnAccept.Enabled = false;
            btnDecline.Enabled = false;
            lblInDetail.Text = "";
            lblMyDetail.Text = "";
        }

        private void lstIncoming_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstIncoming.SelectedItem is not Session s)
            {
                btnAccept.Enabled = false;
                btnDecline.Enabled = false;
                lblInDetail.Text = "";
                return;
            }

            string learner = s.Learner?.Name ?? $"User#{s.LearnerId}";
            string skill = s.Skill?.Name ?? $"Skill#{s.SkillId}";
            string note = s.Note;

            lblInDetail.Text = $"{learner} wants to learn {skill}\nNote: {note}";
            btnAccept.Enabled = true;
            btnDecline.Enabled = true;
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            if (lstIncoming.SelectedItem is not Session s) return;
            _sessions.Accept(s.Id);
            MessageBox.Show("Session accepted!", "Done",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadAll();
        }

        private void btnDecline_Click(object sender, EventArgs e)
        {
            if (lstIncoming.SelectedItem is not Session s) return;
            var confirm = MessageBox.Show(
                "Decline this request?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                _sessions.Decline(s.Id);
                LoadAll();
            }
        }

        private void lstMySessions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstMySessions.SelectedItem is not Session s)
            {
                btnComplete.Enabled = false;
                lblMyDetail.Text = "";
                return;
            }

            int myId = SessionState.CurrentUser!.Id;

            string teacher = s.Teacher?.Name ?? $"User#{s.TeacherId}";
            string learner = s.Learner?.Name ?? $"User#{s.LearnerId}";
            string skill = s.Skill?.Name ?? $"Skill#{s.SkillId}";

            lblMyDetail.Text =
                $"{skill} | Teacher: {teacher} | Learner: {learner}\n" +
                $"Status: {s.Status}";

            // Both teacher and learner can click Mark Complete when status is Accepted
            btnComplete.Enabled = (s.Status == "Accepted");
        }

        private void btnComplete_Click(object sender, EventArgs e)
        {
            if (lstMySessions.SelectedItem is not Session s) return;

            int myId = SessionState.CurrentUser!.Id;

            // Check if current user already marked it complete
            bool iTeacherMarked = false;
            bool iLearnerMarked = false;

            using (var conn = DB.GetConnection())
            {
                // Check if teacher has marked complete
                var cmd1 = new System.Data.SQLite.SQLiteCommand(
                    "SELECT TeacherMarked, LearnerMarked FROM Sessions WHERE Id=@id", conn);
                cmd1.Parameters.AddWithValue("@id", s.Id);
                using (var r = cmd1.ExecuteReader())
                {
                    if (r.Read())
                    {
                        iTeacherMarked = Convert.ToInt32(r["TeacherMarked"]) == 1;
                        iLearnerMarked = Convert.ToInt32(r["LearnerMarked"]) == 1;
                    }
                }
            }

            // Mark the current user's side as complete
            if (myId == s.TeacherId)
            {
                DB.Execute(
                    "UPDATE Sessions SET TeacherMarked=1 WHERE Id=@id",
                    cmd => cmd.Parameters.AddWithValue("@id", s.Id));
                iTeacherMarked = true;
            }
            else if (myId == s.LearnerId)
            {
                DB.Execute(
                    "UPDATE Sessions SET LearnerMarked=1 WHERE Id=@id",
                    cmd => cmd.Parameters.AddWithValue("@id", s.Id));
                iLearnerMarked = true;
            }

            // Only fully complete when BOTH have marked it
            if (iTeacherMarked && iLearnerMarked)
            {
                var (ok, err) = _sessions.Complete(s.Id);
                if (!ok)
                {
                    MessageBox.Show(err, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(
                    "Session completed! 1 credit transferred.",
                    "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Only learner reviews the teacher
                if (myId == s.LearnerId)
                {
                    using (var dlg = new ReviewDialog(s.Id, myId, s.TeacherId, _reviews))
                    {
                        dlg.ShowDialog();
                    }
                }
            }
            else
            {
                // Tell the user they have marked it but waiting for the other party
                string waitingFor = myId == s.TeacherId ? "learner" : "teacher";
                MessageBox.Show(
                    $"You have marked this session as complete.\n" +
                    $"Waiting for the {waitingFor} to also mark it complete.\n" +
                    $"Credits will transfer once both parties confirm.",
                    "Waiting for Confirmation",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            LoadAll();
        }
    }
}