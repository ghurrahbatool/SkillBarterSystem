using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

using SkillBarter.Models;
using SkillBarter.Services;
using SkillBarter.Helpers;

namespace SkillBarter.Forms
{
    public partial class BrowseForm : Form
    {
        private readonly MatchService _match = new MatchService(); //find compatible users
        private readonly SkillServices _skills = new SkillServices(); //getting skills, filtering, loading teach / learn skills
        private readonly SessionService _session = new SessionService();//sending session requests
        private List<MatchResult> _matches = new List<MatchResult>();
        private static readonly Skill _allSentinel = new Skill { Id = -1, Name = "All Skills" };//Used for filter dropdown.
        public BrowseForm()
        {
            InitializeComponent();
        }
         
        private void lstMatches_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();

            Graphics g = e.Graphics;

            g.SmoothingMode = SmoothingMode.AntiAlias;

            var match = _matches[e.Index];

            bool selected =
                (e.State & DrawItemState.Selected)
                == DrawItemState.Selected;

            // CARD COLORS
            Color cardBack = selected
                ? Color.FromArgb(230, 245, 242)
                : Color.White;

            Color borderColor = selected
                ? Color.FromArgb(45, 125, 110)
                : Color.FromArgb(220, 210, 195);

            // CARD RECTANGLE
            Rectangle card =
                new Rectangle(
                    e.Bounds.X + 5,
                    e.Bounds.Y + 5,
                    e.Bounds.Width - 10,
                    e.Bounds.Height - 10);

            // DRAW CARD
            using (SolidBrush b =
                new SolidBrush(cardBack))
            {
                g.FillRectangle(b, card);
            }

            using (Pen p =
                new Pen(borderColor, 2))
            {
                g.DrawRectangle(p, card);
            }

            // AVATAR CIRCLE
            Rectangle circle =
                new Rectangle(
                    card.X + 20,
                    card.Y + 22,
                    58,
                    58);

            using (SolidBrush b =
                new SolidBrush(
                    Color.FromArgb(45, 125, 110)))
            {
                g.FillEllipse(b, circle);
            }

            // INITIAL LETTER
            string initial =
                match.User.Name.Substring(0, 1)
                .ToUpper();

            using (Font f =
                new Font("Segoe UI", 18, FontStyle.Bold))
            {
                g.DrawString(
                    initial,
                    f,
                    Brushes.White,
                    circle.X + 16,
                    circle.Y + 12);
            }

            // NAME
            using (Font f =
                new Font("Segoe UI", 14, FontStyle.Bold))
            {
                g.DrawString(
                    match.User.Name,
                    f,
                    Brushes.Black,
                    card.X + 95,
                    card.Y + 20);
            }

            // MATCH %
            using (Font f =
                new Font("Consolas", 11))
            {
                Brush percentBrush =
                    new SolidBrush(
                        Color.FromArgb(45, 125, 110));

                g.DrawString(
                    $"{(int)match.Score}% match",
                    f,
                    percentBrush,
                    card.X + 95,
                    card.Y + 58);
            }

            // MUTUAL BADGE
            if (match.IsMutual)
            {
                Rectangle badge =
                    new Rectangle(
                        card.Right - 105,
                        card.Y + 18,
                        80,
                        28);

                using (SolidBrush b =
                    new SolidBrush(
                        Color.FromArgb(45, 125, 110)))
                {
                    g.FillRectangle(b, badge);
                }

                using (Font f =
                    new Font("Segoe UI", 9, FontStyle.Bold))
                {
                    g.DrawString(
                        "⇄ Mutual",
                        f,
                        Brushes.White,
                        badge.X + 8,
                        badge.Y + 5);
                }
            }

            // SKILL TAG
            if (match.SharedSkills.Any())
            {
                Rectangle skill =
                    new Rectangle(
                        card.X + 95,
                        card.Y + 95,
                        140,
                        30);

                using (SolidBrush b =
                    new SolidBrush(
                        Color.FromArgb(232, 248, 245)))
                {
                    g.FillRectangle(b, skill);
                }

                using (Pen p =
                    new Pen(
                        Color.FromArgb(45, 125, 110)))
                {
                    g.DrawRectangle(p, skill);
                }

                using (Font f =
                    new Font("Consolas", 10))
                {
                    g.DrawString(
                        "teaches " +
                        match.SharedSkills[0],
                        f,
                        new SolidBrush(
                            Color.FromArgb(45, 125, 110)),
                        skill.X + 8,
                        skill.Y + 7);
                }
            }

            e.DrawFocusRectangle();
        }

        private void BrowseForm_Load(object sender, EventArgs e)
        {
            LoadMatches();
            PopulateFilter();
            pnlDetail.Visible = false;
        }

        private void LoadMatches() // load all possible compatible users
        {
            _matches = _match.GetMatches(SessionState.CurrentUser!.Id);
            lstMatches.Items.Clear();
            foreach (var m in _matches)
                lstMatches.Items.Add(m);  // uses MatchResult.ToString()

            if (!_matches.Any())
            {
                lblMatchName.Text = "No matches found yet.";
                lblMatchBio.Text = "Add skills to your Learn list in your profile.";
            }

            // Reset the request panel and request button on every reload
            btnRequest.Enabled = false;
            pnlRequest.Visible = false;
        }

        private void PopulateFilter()
        {
            // All skills the current user wants to learn
            var learnSkills = _skills.GetLearnSkills(SessionState.CurrentUser!.Id);

            var items = new List<Skill> { _allSentinel };
            items.AddRange(learnSkills);

            cmbFilter.DataSource = null;
            cmbFilter.DataSource = items;
            cmbFilter.DisplayMember = "Name";
            cmbFilter.SelectedIndex = 0;
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnRequest.Enabled = false;
            lblMatchName.Text = "";
            lblMatchBio.Text = "";

            // "All Skills" is a plain string, everything else is a Skill object
            if (!(cmbFilter.SelectedItem is Skill selected)) return;

            lstMatches.Items.Clear();

            if (selected.Id == -1)
            {
                // "All Skills" sentinel — show the full list
                foreach (var m in _matches)
                    lstMatches.Items.Add(m);
                return;
            }

            // Filter: only show matches that teach the selected skill
            var filtered = _matches
                .Where(m => m.SharedSkills.Contains(selected.Name))
                .ToList();

            foreach (var m in filtered)
                lstMatches.Items.Add(m);

            // Update the empty state message if nothing passes the filter
            if (!filtered.Any())
            {
                lblMatchName.Text = $"No matches teach {selected.Name}.";
                lblMatchBio.Text = "Try a different filter or add more learn skills in your profile.";
                btnRequest.Enabled = false;
            }
        }

        //when a match is clicked from lstMatches
        private void lstMatches_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstMatches.SelectedItem is not MatchResult match) return;

            pnlDetail.Visible = true;
            var u = match.User;

            lblMatchName.Text = u.Name;
            lblMatchScore.Text = $"Compatibility: {(int)match.Score}%{(match.IsMutual ? "  ⇄ Mutual Match" : "")}";
            lblMatchBio.Text = string.IsNullOrWhiteSpace(u.Bio) ? "(no bio)" : u.Bio;
            lblMatchTeach.Text = "Teaches: " + string.Join(", ", match.SharedSkills);

            var theirLearnSkills = _skills.GetLearnSkills(u.Id);
            lblMatchLearn.Text = "Wants to learn: " + (theirLearnSkills.Any()
                ? string.Join(", ", theirLearnSkills.Select(s => s.Name))
                : "Nothing listed yet");

            lblMatchRating.Text = u.ReviewCount > 0 ? $"★ {u.Rating:F1}" : "Not yet rated";
            lblMatchCredits.Text = $"{u.Credits} credits";
            btnRequest.Enabled = true;
        }

        private void btnRequest_Click(object sender, EventArgs e)
        {
            if (!(lstMatches.SelectedItem is MatchResult match)) return;

            var teachSkills = _skills.GetTeachSkills(match.User.Id);
            if (!teachSkills.Any())
            {
                MessageBox.Show("This user has no teach skills listed.",
                    "No Skills", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            pnlRequest.Visible = true;
            lblTarget.Text = $"REQUEST SESSION WITH {match.User.Name.ToUpper()}";
            cmbSkill.DataSource = null;
            cmbSkill.DataSource = teachSkills;
            cmbSkill.DisplayMember = "Name";
            btnSend.Enabled = true;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadMatches();
            PopulateFilter();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (!(lstMatches.SelectedItem is MatchResult match))
                return;

            if (!(cmbSkill.SelectedItem is Skill skill))
                return;

            if (string.IsNullOrWhiteSpace(txtNote.Text))
            {
                MessageBox.Show(
                    "Please enter your contact details and session note.",
                    "Required Field",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtNote.Focus();
                return;
            }

            var result = _session.RequestSession(
            SessionState.CurrentUser!.Id,
            match.User.Id,
            skill.Id,
            txtNote.Text);

            if (result == null) return; // error already shown inside RequestSession

            MessageBox.Show(
                "Session request sent!",
                "Done",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            pnlRequest.Visible = false;
            txtNote.Clear();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            pnlRequest.Visible = false;

            txtNote.Clear();
        }
    }
}
