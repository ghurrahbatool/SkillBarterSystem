using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using SkillBarter.Helpers;
using SkillBarter.Services;

namespace SkillBarter.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthenticationService _auth = new();
        public LoginForm()
        {
            InitializeComponent();
            this.AcceptButton = btnLogin;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            // Basic empty check
            if (string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                ShowError("Please fill in all fields.");
                return;
            }

            // Try to log in
            var user = _auth.Login(txtEmail.Text.Trim(), txtPassword.Text);

            if (user == null)
            {
                ShowError("Wrong email or password.");
                txtPassword.Clear();
                return;
            }

            // Success — save logged-in user, open dashboard
            SessionState.CurrentUser = user;

            //LoginForm re-shows itself after logout
            var dash = new DashboardForm();
            dash.FormClosed += (s, _) => // when dashboard closes,run this code
            {
                if (!SessionState.IsLoggedIn)
                {
                    this.Show();
                    txtPassword.Clear();
                    lblError.Visible = false;
                }
            };
            dash.Show();
            this.Hide();
        }

        private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new RegisterForm().ShowDialog();//modal form
            // After registration dialog closes, clear fields so the user can log in fresh
            txtPassword.Clear();
            lblError.Visible = false;
        }

        private void ShowError(string msg)
        {
            lblError.Text = msg;
            lblError.Visible = true;
        }
    }
}