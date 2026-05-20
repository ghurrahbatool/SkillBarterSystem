namespace SkillBarter.Forms
{
    partial class RegisterForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblName = new Label();
            txtName = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblConfirm = new Label();
            txtConfirm = new TextBox();
            lblBio = new Label();
            txtBio = new TextBox();
            btnRegister = new Button();
            lblError = new Label();
            lnkLogin = new LinkLabel();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Black;
            lblTitle.Location = new Point(22, 34);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(420, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Create your account";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.BackColor = Color.Transparent;
            lblName.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.ForeColor = Color.FromArgb(138, 128, 112);
            lblName.Location = new Point(63, 105);
            lblName.Name = "lblName";
            lblName.Size = new Size(108, 28);
            lblName.TabIndex = 1;
            lblName.Text = "Full Name";
            // 
            // txtName
            // 
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Location = new Point(69, 138);
            txtName.Name = "txtName";
            txtName.Size = new Size(320, 34);
            txtName.TabIndex = 0;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.ForeColor = Color.FromArgb(138, 128, 112);
            lblEmail.Location = new Point(63, 185);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(145, 28);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email Address";
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Location = new Point(69, 218);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(320, 34);
            txtEmail.TabIndex = 0;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.BackColor = Color.Transparent;
            lblPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.ForeColor = Color.FromArgb(138, 128, 112);
            lblPassword.Location = new Point(63, 265);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(101, 28);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Location = new Point(69, 298);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(320, 34);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirm
            // 
            lblConfirm.AutoSize = true;
            lblConfirm.BackColor = Color.Transparent;
            lblConfirm.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConfirm.ForeColor = Color.FromArgb(138, 128, 112);
            lblConfirm.Location = new Point(63, 345);
            lblConfirm.Name = "lblConfirm";
            lblConfirm.Size = new Size(183, 28);
            lblConfirm.TabIndex = 4;
            lblConfirm.Text = "Confirm Password";
            // 
            // txtConfirm
            // 
            txtConfirm.BorderStyle = BorderStyle.FixedSingle;
            txtConfirm.Location = new Point(69, 378);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.Size = new Size(320, 34);
            txtConfirm.TabIndex = 1;
            txtConfirm.UseSystemPasswordChar = true;
            // 
            // lblBio
            // 
            lblBio.AutoSize = true;
            lblBio.BackColor = Color.Transparent;
            lblBio.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBio.ForeColor = Color.FromArgb(138, 128, 112);
            lblBio.Location = new Point(63, 425);
            lblBio.Name = "lblBio";
            lblBio.Size = new Size(145, 28);
            lblBio.TabIndex = 5;
            lblBio.Text = "Bio (Optional)";
            // 
            // txtBio
            // 
            txtBio.BorderStyle = BorderStyle.FixedSingle;
            txtBio.Location = new Point(69, 458);
            txtBio.Multiline = true;
            txtBio.Name = "txtBio";
            txtBio.ScrollBars = ScrollBars.Vertical;
            txtBio.Size = new Size(320, 130);
            txtBio.TabIndex = 6;
            // 
            // btnRegister
            // 
            btnRegister.AutoSize = true;
            btnRegister.BackColor = Color.FromArgb(45, 125, 110);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatAppearance.MouseDownBackColor = Color.FromArgb(45, 125, 110);
            btnRegister.FlatAppearance.MouseOverBackColor = Color.FromArgb(74, 170, 150);
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(69, 615);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(320, 40);
            btnRegister.TabIndex = 2;
            btnRegister.Text = "Create Account";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblError.ForeColor = Color.FromArgb(184, 48, 48);
            lblError.Location = new Point(69, 662);
            lblError.Name = "lblError";
            lblError.Size = new Size(320, 34);
            lblError.TabIndex = 7;
            lblError.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lnkLogin
            // 
            lnkLogin.ActiveLinkColor = Color.FromArgb(45, 125, 110);
            lnkLogin.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lnkLogin.LinkColor = Color.FromArgb(45, 125, 110);
            lnkLogin.Location = new Point(88, 709);
            lnkLogin.Name = "lnkLogin";
            lnkLogin.Size = new Size(320, 34);
            lnkLogin.TabIndex = 8;
            lnkLogin.TabStop = true;
            lnkLogin.Text = "Already have an account? Sign in";
            lnkLogin.VisitedLinkColor = Color.FromArgb(45, 125, 110);
            lnkLogin.LinkClicked += lnkLogin_LinkClicked;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 237, 228);
            ClientSize = new Size(471, 744);
            Controls.Add(lnkLogin);
            Controls.Add(lblError);
            Controls.Add(btnRegister);
            Controls.Add(txtBio);
            Controls.Add(lblBio);
            Controls.Add(txtConfirm);
            Controls.Add(lblConfirm);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.FromArgb(26, 22, 18);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimumSize = new Size(493, 643);
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SkillBarter - Create Account";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblName;
        private TextBox txtName;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblConfirm;
        private TextBox txtConfirm;
        private Label lblBio;
        private TextBox txtBio;
        private Button btnRegister;
        private Label lblError;
        private LinkLabel lnkLogin;
    }
}