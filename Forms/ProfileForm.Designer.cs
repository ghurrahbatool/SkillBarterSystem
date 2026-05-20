namespace SkillBarter.Forms
{
    partial class ProfileForm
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
            lblProfileTitle = new Label();
            pnlUserInfo = new Panel();
            txtBio = new TextBox();
            lblBioTitle = new Label();
            txtName = new TextBox();
            lblNameTitle = new Label();
            lblAvatar = new Label();
            pnlTeachSkills = new Panel();
            btnRemTeach = new Button();
            lstTeach = new ListBox();
            lblTeachTitle = new Label();
            pnlLearnSkills = new Panel();
            btnRemLearn = new Button();
            lstLearn = new ListBox();
            lblLearnTitle = new Label();
            pnlAddSkills = new Panel();
            btnAddLearn = new Button();
            cmbAddLearn = new ComboBox();
            lblAddLearn = new Label();
            btnAddTeach = new Button();
            cmbAddTeach = new ComboBox();
            lblAddTeach = new Label();
            btnSaveProfile = new Button();
            label1 = new Label();
            pnlUserInfo.SuspendLayout();
            pnlTeachSkills.SuspendLayout();
            pnlLearnSkills.SuspendLayout();
            pnlAddSkills.SuspendLayout();
            SuspendLayout();
            // 
            // lblProfileTitle
            // 
            lblProfileTitle.AutoSize = true;
            lblProfileTitle.BackColor = Color.Transparent;
            lblProfileTitle.Font = new Font("Georgia", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProfileTitle.Location = new Point(40, 25);
            lblProfileTitle.Name = "lblProfileTitle";
            lblProfileTitle.Size = new Size(544, 56);
            lblProfileTitle.TabIndex = 0;
            lblProfileTitle.Text = "Profile Settings       👤";
            lblProfileTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlUserInfo
            // 
            pnlUserInfo.BackColor = Color.FromArgb(250, 248, 243);
            pnlUserInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlUserInfo.Controls.Add(txtBio);
            pnlUserInfo.Controls.Add(lblBioTitle);
            pnlUserInfo.Controls.Add(txtName);
            pnlUserInfo.Controls.Add(lblNameTitle);
            pnlUserInfo.Controls.Add(lblAvatar);
            pnlUserInfo.Location = new Point(40, 90);
            pnlUserInfo.Name = "pnlUserInfo";
            pnlUserInfo.Size = new Size(500, 250);
            pnlUserInfo.TabIndex = 1;
            // 
            // txtBio
            // 
            txtBio.BackColor = Color.White;
            txtBio.BorderStyle = BorderStyle.FixedSingle;
            txtBio.Font = new Font("Segoe UI", 11F);
            txtBio.ForeColor = Color.FromArgb(26, 22, 18);
            txtBio.Location = new Point(30, 145);
            txtBio.Multiline = true;
            txtBio.Name = "txtBio";
            txtBio.ScrollBars = ScrollBars.Vertical;
            txtBio.Size = new Size(420, 95);
            txtBio.TabIndex = 1;
            // 
            // lblBioTitle
            // 
            lblBioTitle.BackColor = Color.Transparent;
            lblBioTitle.Font = new Font("Consolas", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBioTitle.ForeColor = Color.FromArgb(120, 110, 100);
            lblBioTitle.Location = new Point(30, 115);
            lblBioTitle.Name = "lblBioTitle";
            lblBioTitle.Size = new Size(120, 25);
            lblBioTitle.TabIndex = 2;
            lblBioTitle.Text = "BIO";
            // 
            // txtName
            // 
            txtName.BackColor = Color.White;
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 12F);
            txtName.ForeColor = Color.FromArgb(26, 22, 18);
            txtName.Location = new Point(140, 65);
            txtName.Name = "txtName";
            txtName.Size = new Size(300, 39);
            txtName.TabIndex = 0;
            // 
            // lblNameTitle
            // 
            lblNameTitle.BackColor = Color.Transparent;
            lblNameTitle.Font = new Font("Consolas", 10F, FontStyle.Bold);
            lblNameTitle.ForeColor = Color.FromArgb(120, 110, 100);
            lblNameTitle.Location = new Point(140, 35);
            lblNameTitle.Name = "lblNameTitle";
            lblNameTitle.Size = new Size(150, 25);
            lblNameTitle.TabIndex = 1;
            lblNameTitle.Text = "Full Name";
            // 
            // lblAvatar
            // 
            lblAvatar.BackColor = Color.FromArgb(45, 125, 110);
            lblAvatar.Font = new Font("Segoe UI", 28F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAvatar.ForeColor = Color.White;
            lblAvatar.Location = new Point(30, 30);
            lblAvatar.Name = "lblAvatar";
            lblAvatar.Size = new Size(80, 77);
            lblAvatar.TabIndex = 0;
            lblAvatar.Text = "👤";
            lblAvatar.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlTeachSkills
            // 
            pnlTeachSkills.BackColor = Color.FromArgb(250, 248, 243);
            pnlTeachSkills.BorderStyle = BorderStyle.FixedSingle;
            pnlTeachSkills.Controls.Add(btnRemTeach);
            pnlTeachSkills.Controls.Add(lstTeach);
            pnlTeachSkills.Controls.Add(lblTeachTitle);
            pnlTeachSkills.Location = new Point(40, 420);
            pnlTeachSkills.Name = "pnlTeachSkills";
            pnlTeachSkills.Size = new Size(520, 300);
            pnlTeachSkills.TabIndex = 2;
            // 
            // btnRemTeach
            // 
            btnRemTeach.BackColor = Color.FromArgb(184, 48, 48);
            btnRemTeach.Cursor = Cursors.Hand;
            btnRemTeach.FlatAppearance.BorderSize = 0;
            btnRemTeach.FlatStyle = FlatStyle.Flat;
            btnRemTeach.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRemTeach.ForeColor = Color.White;
            btnRemTeach.Location = new Point(300, 245);
            btnRemTeach.Name = "btnRemTeach";
            btnRemTeach.Size = new Size(180, 40);
            btnRemTeach.TabIndex = 2;
            btnRemTeach.Text = "Remove";
            btnRemTeach.UseVisualStyleBackColor = false;
            btnRemTeach.Click += btnRemTeach_Click;
            // 
            // lstTeach
            // 
            lstTeach.BackColor = Color.White;
            lstTeach.BorderStyle = BorderStyle.FixedSingle;
            lstTeach.Font = new Font("Segoe UI", 11F);
            lstTeach.ForeColor = Color.FromArgb(26, 22, 18);
            lstTeach.FormattingEnabled = true;
            lstTeach.IntegralHeight = false;
            lstTeach.Location = new Point(20, 60);
            lstTeach.Name = "lstTeach";
            lstTeach.Size = new Size(470, 170);
            lstTeach.TabIndex = 1;
            // 
            // lblTeachTitle
            // 
            lblTeachTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTeachTitle.ForeColor = Color.Teal;
            lblTeachTitle.Location = new Point(20, 15);
            lblTeachTitle.Name = "lblTeachTitle";
            lblTeachTitle.Size = new Size(250, 35);
            lblTeachTitle.TabIndex = 0;
            lblTeachTitle.Text = "✦ Skills I Can Teach";
            // 
            // pnlLearnSkills
            // 
            pnlLearnSkills.BackColor = Color.FromArgb(250, 248, 243);
            pnlLearnSkills.BorderStyle = BorderStyle.FixedSingle;
            pnlLearnSkills.Controls.Add(btnRemLearn);
            pnlLearnSkills.Controls.Add(lstLearn);
            pnlLearnSkills.Controls.Add(lblLearnTitle);
            pnlLearnSkills.Location = new Point(620, 420);
            pnlLearnSkills.Name = "pnlLearnSkills";
            pnlLearnSkills.Size = new Size(520, 300);
            pnlLearnSkills.TabIndex = 3;
            // 
            // btnRemLearn
            // 
            btnRemLearn.BackColor = Color.FromArgb(184, 48, 48);
            btnRemLearn.Cursor = Cursors.Hand;
            btnRemLearn.FlatAppearance.BorderSize = 0;
            btnRemLearn.FlatStyle = FlatStyle.Flat;
            btnRemLearn.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRemLearn.ForeColor = Color.White;
            btnRemLearn.Location = new Point(300, 245);
            btnRemLearn.Name = "btnRemLearn";
            btnRemLearn.Size = new Size(180, 40);
            btnRemLearn.TabIndex = 2;
            btnRemLearn.Text = "Remove";
            btnRemLearn.UseVisualStyleBackColor = false;
            btnRemLearn.Click += btnRemLearn_Click;
            // 
            // lstLearn
            // 
            lstLearn.BackColor = Color.White;
            lstLearn.BorderStyle = BorderStyle.FixedSingle;
            lstLearn.Font = new Font("Segoe UI", 11F);
            lstLearn.FormattingEnabled = true;
            lstLearn.IntegralHeight = false;
            lstLearn.Location = new Point(20, 60);
            lstLearn.Name = "lstLearn";
            lstLearn.Size = new Size(470, 170);
            lstLearn.TabIndex = 1;
            // 
            // lblLearnTitle
            // 
            lblLearnTitle.AutoSize = true;
            lblLearnTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblLearnTitle.ForeColor = Color.FromArgb(192, 64, 0);
            lblLearnTitle.Location = new Point(20, 15);
            lblLearnTitle.Name = "lblLearnTitle";
            lblLearnTitle.Size = new Size(300, 36);
            lblLearnTitle.TabIndex = 0;
            lblLearnTitle.Text = "✧ Skills I Want to Learn";
            // 
            // pnlAddSkills
            // 
            pnlAddSkills.BackColor = Color.Silver;
            pnlAddSkills.BorderStyle = BorderStyle.FixedSingle;
            pnlAddSkills.Controls.Add(btnAddLearn);
            pnlAddSkills.Controls.Add(cmbAddLearn);
            pnlAddSkills.Controls.Add(lblAddLearn);
            pnlAddSkills.Controls.Add(btnAddTeach);
            pnlAddSkills.Controls.Add(cmbAddTeach);
            pnlAddSkills.Controls.Add(lblAddTeach);
            pnlAddSkills.Location = new Point(620, 90);
            pnlAddSkills.Name = "pnlAddSkills";
            pnlAddSkills.Size = new Size(520, 300);
            pnlAddSkills.TabIndex = 4;
            // 
            // btnAddLearn
            // 
            btnAddLearn.BackColor = Color.FromArgb(192, 64, 0);
            btnAddLearn.Cursor = Cursors.Hand;
            btnAddLearn.FlatAppearance.BorderSize = 0;
            btnAddLearn.FlatStyle = FlatStyle.Flat;
            btnAddLearn.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddLearn.ForeColor = Color.White;
            btnAddLearn.Location = new Point(120, 248);
            btnAddLearn.Name = "btnAddLearn";
            btnAddLearn.Size = new Size(220, 45);
            btnAddLearn.TabIndex = 5;
            btnAddLearn.Text = "+   Add";
            btnAddLearn.UseVisualStyleBackColor = false;
            btnAddLearn.Click += btnAddLearn_Click;
            // 
            // cmbAddLearn
            // 
            cmbAddLearn.BackColor = Color.White;
            cmbAddLearn.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAddLearn.FlatStyle = FlatStyle.Flat;
            cmbAddLearn.Font = new Font("Segoe UI", 11F);
            cmbAddLearn.FormattingEnabled = true;
            cmbAddLearn.Location = new Point(30, 203);
            cmbAddLearn.Name = "cmbAddLearn";
            cmbAddLearn.Size = new Size(420, 38);
            cmbAddLearn.TabIndex = 4;
            // 
            // lblAddLearn
            // 
            lblAddLearn.AutoSize = true;
            lblAddLearn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAddLearn.Location = new Point(30, 163);
            lblAddLearn.Name = "lblAddLearn";
            lblAddLearn.Size = new Size(222, 32);
            lblAddLearn.TabIndex = 3;
            lblAddLearn.Text = "Add Learning Skill";
            // 
            // btnAddTeach
            // 
            btnAddTeach.BackColor = Color.FromArgb(45, 125, 110);
            btnAddTeach.Cursor = Cursors.Hand;
            btnAddTeach.FlatAppearance.BorderSize = 0;
            btnAddTeach.FlatStyle = FlatStyle.Flat;
            btnAddTeach.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddTeach.ForeColor = Color.White;
            btnAddTeach.Location = new Point(120, 99);
            btnAddTeach.Name = "btnAddTeach";
            btnAddTeach.Size = new Size(220, 45);
            btnAddTeach.TabIndex = 2;
            btnAddTeach.Text = "+   Add";
            btnAddTeach.UseVisualStyleBackColor = false;
            btnAddTeach.Click += btnAddTeach_Click;
            // 
            // cmbAddTeach
            // 
            cmbAddTeach.BackColor = Color.White;
            cmbAddTeach.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAddTeach.FlatStyle = FlatStyle.Flat;
            cmbAddTeach.Font = new Font("Segoe UI", 11F);
            cmbAddTeach.ForeColor = Color.FromArgb(26, 22, 18);
            cmbAddTeach.FormattingEnabled = true;
            cmbAddTeach.Location = new Point(30, 49);
            cmbAddTeach.Name = "cmbAddTeach";
            cmbAddTeach.Size = new Size(420, 38);
            cmbAddTeach.TabIndex = 1;
            // 
            // lblAddTeach
            // 
            lblAddTeach.AutoSize = true;
            lblAddTeach.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAddTeach.Location = new Point(30, 9);
            lblAddTeach.Name = "lblAddTeach";
            lblAddTeach.Size = new Size(223, 32);
            lblAddTeach.TabIndex = 0;
            lblAddTeach.Text = "Add Teaching Skill";
            // 
            // btnSaveProfile
            // 
            btnSaveProfile.BackColor = Color.FromArgb(45, 125, 110);
            btnSaveProfile.Cursor = Cursors.Hand;
            btnSaveProfile.FlatAppearance.BorderSize = 0;
            btnSaveProfile.FlatStyle = FlatStyle.Flat;
            btnSaveProfile.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveProfile.ForeColor = Color.White;
            btnSaveProfile.Location = new Point(473, 732);
            btnSaveProfile.Name = "btnSaveProfile";
            btnSaveProfile.Size = new Size(220, 55);
            btnSaveProfile.TabIndex = 6;
            btnSaveProfile.Text = "Save Changes";
            btnSaveProfile.UseVisualStyleBackColor = false;
            btnSaveProfile.Click += btnSaveProfile_Click;
            // 
            // label1
            // 
            label1.BackColor = Color.Teal;
            label1.Location = new Point(0, 400);
            label1.Name = "label1";
            label1.Size = new Size(1200, 4);
            label1.TabIndex = 7;
            // 
            // ProfileForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 237, 228);
            ClientSize = new Size(1178, 794);
            Controls.Add(label1);
            Controls.Add(btnSaveProfile);
            Controls.Add(pnlAddSkills);
            Controls.Add(pnlLearnSkills);
            Controls.Add(pnlTeachSkills);
            Controls.Add(pnlUserInfo);
            Controls.Add(lblProfileTitle);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(26, 22, 18);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MaximumSize = new Size(1200, 850);
            MinimizeBox = false;
            MinimumSize = new Size(1200, 850);
            Name = "ProfileForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SkillBarter - My Profile";
            Load += ProfileForm_Load;
            pnlUserInfo.ResumeLayout(false);
            pnlUserInfo.PerformLayout();
            pnlTeachSkills.ResumeLayout(false);
            pnlLearnSkills.ResumeLayout(false);
            pnlLearnSkills.PerformLayout();
            pnlAddSkills.ResumeLayout(false);
            pnlAddSkills.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblProfileTitle;
        private Panel pnlUserInfo;
        private Label lblNameTitle;
        private Label lblAvatar;
        private Label lblBioTitle;
        private TextBox txtName;
        private TextBox txtBio;
        private Panel pnlTeachSkills;
        private Label lblTeachTitle;
        private Button btnRemTeach;
        private ListBox lstTeach;
        private Panel pnlLearnSkills;
        private Label lblLearnTitle;
        private Button btnRemLearn;
        private ListBox lstLearn;
        private Panel pnlAddSkills;
        private Label lblAddTeach;
        private Label lblAddLearn;
        private Button btnAddTeach;
        private ComboBox cmbAddTeach;
        private Button btnAddLearn;
        private ComboBox cmbAddLearn;
        private Button btnSaveProfile;
        private Label label1;
    }
}