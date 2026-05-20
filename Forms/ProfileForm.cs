using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using SkillBarter.Helpers;
using SkillBarter.Models;
using SkillBarter.Services;


namespace SkillBarter.Forms
{
    public partial class ProfileForm : Form
    {
        private readonly SkillServices _skills = new();
        private readonly AuthenticationService _auth = new();

        public ProfileForm()
        {
            InitializeComponent();
        }

        private void ProfileForm_Load(object sender, EventArgs e)
        {
            var user = SessionState.CurrentUser!;

            // Fill profile fields
            txtName.Text = user.Name;
            txtBio.Text = user.Bio;

            // Load all skills into both combo boxes
            var allSkills = _skills.GetAllSkills();
            cmbAddTeach.DataSource = new List<Skill>(allSkills);
            cmbAddTeach.DisplayMember = "Name";
            cmbAddLearn.DataSource = new List<Skill>(allSkills);
            cmbAddLearn.DisplayMember = "Name";

            RefreshLists();
        }

        private void RefreshLists()
        {
            var user = SessionState.CurrentUser!;

            // always null DataSource before reassigning - clears old binding
            lstTeach.DataSource = null;
            lstTeach.DataSource = _skills.GetTeachSkills(user.Id);
            lstTeach.DisplayMember = "Name";

            lstLearn.DataSource = null;
            lstLearn.DataSource = _skills.GetLearnSkills(user.Id);
            lstLearn.DisplayMember = "Name";
        }

        private void btnAddTeach_Click(object sender, EventArgs e)
        {
            if (cmbAddTeach.SelectedItem is not Skill skill) return;
            bool added = _skills.AddSkill(SessionState.CurrentUser!.Id, skill.Id, SkillServices.Teach);
            if (!added) MessageBox.Show("Already in your teach list.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else RefreshLists();
        }

        private void btnAddLearn_Click(object sender, EventArgs e)
        {
            if (cmbAddLearn.SelectedItem is not Skill skill) return;
            bool added = _skills.AddSkill(SessionState.CurrentUser!.Id, skill.Id, SkillServices.Learn);
            if (!added) MessageBox.Show("Already in your learn list.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else RefreshLists();
        }

        private void btnRemTeach_Click(object sender, EventArgs e)
        {
            if (lstTeach.SelectedItem is not Skill skill) return;
            _skills.RemoveSkill(SessionState.CurrentUser!.Id, skill.Id, SkillServices.Teach);
            RefreshLists();
        }

        private void btnRemLearn_Click(object sender, EventArgs e)
        {
            if (lstLearn.SelectedItem is not Skill skill) return;
            _skills.RemoveSkill(SessionState.CurrentUser!.Id, skill.Id, SkillServices.Learn);
            RefreshLists();
        }

        private void btnSaveProfile_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name cannot be empty.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _auth.UpdateProfile(
                SessionState.CurrentUser!.Id,
                txtName.Text.Trim(),
                txtBio.Text.Trim());

            // Refresh the in-memory user so Dashboard shows updated name
            SessionState.Reload();

            MessageBox.Show("Profile saved!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshLists();
        }
    }
}
