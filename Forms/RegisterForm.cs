using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using SkillBarter.Services;

namespace SkillBarter.Forms
{
    public partial class RegisterForm : Form
    {
        private readonly AuthenticationService _auth = new();

        public RegisterForm()
        {
            InitializeComponent();
            this.AcceptButton = btnRegister;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            // Password confirmation check
            if (txtPassword.Text != txtConfirm.Text)
            {
                ShowError("Passwords do not match.");
                return;
            }

            var (success, error) = _auth.Register(
                txtName.Text, txtEmail.Text, txtPassword.Text);

            if (!success)
            {
                ShowError(error);
                return;
            }

            MessageBox.Show(
                "Account created! You can now log in.",
                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Close(); // go back to LoginForm
        }

        private void lnkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
            => this.Close();

        private void ShowError(string msg)
        {
            lblError.Text = msg;
            lblError.Visible = true;
        }
    }
}
