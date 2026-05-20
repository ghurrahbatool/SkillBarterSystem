namespace SkillBarter.Forms
{
    partial class AdminForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlTop = new Panel();
            lblTitle = new Label();
            tabAdmin = new TabControl();
            tabUsers = new TabPage();
            btnAdjustCredits = new Button();
            numAdjust = new NumericUpDown();
            lblAdjust = new Label();
            dgvUsers = new DataGridView();
            lblUsers = new Label();
            tabSkills = new TabPage();
            pnlAddSkill = new Panel();
            btnAddSkill = new Button();
            txtCategory = new TextBox();
            lblCategory = new Label();
            txtSkillName = new TextBox();
            lblSkillName = new Label();
            lblMainSkills = new Label();
            lstSkills = new ListBox();
            lblSkills = new Label();
            tabSessions = new TabPage();
            btnDeleteSession = new Button();
            dgvSessions = new DataGridView();
            lblSessions = new Label();
            pnlTop.SuspendLayout();
            tabAdmin.SuspendLayout();
            tabUsers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAdjust).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            tabSkills.SuspendLayout();
            pnlAddSkill.SuspendLayout();
            tabSessions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSessions).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlTop.BackColor = Color.FromArgb(218, 210, 194);
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1379, 90);
            pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Georgia", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(35, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(550, 50);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Admin Control Panel";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tabAdmin
            // 
            tabAdmin.Controls.Add(tabUsers);
            tabAdmin.Controls.Add(tabSkills);
            tabAdmin.Controls.Add(tabSessions);
            tabAdmin.Font = new Font("Segoe UI", 11F);
            tabAdmin.ItemSize = new Size(200, 45);
            tabAdmin.Location = new Point(40, 120);
            tabAdmin.Name = "tabAdmin";
            tabAdmin.Padding = new Point(15, 5);
            tabAdmin.SelectedIndex = 0;
            tabAdmin.Size = new Size(1280, 740);
            tabAdmin.SizeMode = TabSizeMode.Fixed;
            tabAdmin.TabIndex = 2;
            // 
            // tabUsers
            // 
            tabUsers.BackColor = Color.FromArgb(242, 237, 228);
            tabUsers.Controls.Add(btnAdjustCredits);
            tabUsers.Controls.Add(numAdjust);
            tabUsers.Controls.Add(lblAdjust);
            tabUsers.Controls.Add(dgvUsers);
            tabUsers.Controls.Add(lblUsers);
            tabUsers.Location = new Point(4, 49);
            tabUsers.Name = "tabUsers";
            tabUsers.Padding = new Padding(3);
            tabUsers.Size = new Size(1272, 687);
            tabUsers.TabIndex = 0;
            tabUsers.Text = "Users";
            // 
            // btnAdjustCredits
            // 
            btnAdjustCredits.BackColor = Color.FromArgb(45, 125, 110);
            btnAdjustCredits.Cursor = Cursors.Hand;
            btnAdjustCredits.FlatAppearance.BorderSize = 0;
            btnAdjustCredits.FlatAppearance.MouseDownBackColor = Color.FromArgb(45, 125, 110);
            btnAdjustCredits.FlatAppearance.MouseOverBackColor = Color.FromArgb(74, 170, 150);
            btnAdjustCredits.FlatStyle = FlatStyle.Flat;
            btnAdjustCredits.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdjustCredits.ForeColor = Color.White;
            btnAdjustCredits.Location = new Point(606, 576);
            btnAdjustCredits.Name = "btnAdjustCredits";
            btnAdjustCredits.Size = new Size(190, 50);
            btnAdjustCredits.TabIndex = 7;
            btnAdjustCredits.Text = "Adjust Credits";
            btnAdjustCredits.UseVisualStyleBackColor = false;
            btnAdjustCredits.Click += btnAdjustCredits_Click;
            // 
            // numAdjust
            // 
            numAdjust.BorderStyle = BorderStyle.FixedSingle;
            numAdjust.Font = new Font("Segoe UI", 12F);
            numAdjust.Location = new Point(361, 581);
            numAdjust.Minimum = new decimal(new int[] { 100, 0, 0, int.MinValue });
            numAdjust.Name = "numAdjust";
            numAdjust.Size = new Size(180, 39);
            numAdjust.TabIndex = 6;
            numAdjust.TextAlign = HorizontalAlignment.Center;
            // 
            // lblAdjust
            // 
            lblAdjust.AutoSize = true;
            lblAdjust.BackColor = Color.Transparent;
            lblAdjust.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAdjust.ForeColor = Color.FromArgb(45, 125, 110);
            lblAdjust.Location = new Point(35, 576);
            lblAdjust.Name = "lblAdjust";
            lblAdjust.Size = new Size(289, 41);
            lblAdjust.TabIndex = 5;
            lblAdjust.Text = "Adjust User Credits";
            lblAdjust.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AllowUserToResizeRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.ColumnHeadersHeight = 40;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 11F);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(26, 22, 18);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(45, 125, 110);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvUsers.DefaultCellStyle = dataGridViewCellStyle1;
            dgvUsers.GridColor = Color.Gainsboro;
            dgvUsers.Location = new Point(35, 60);
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.RowHeadersWidth = 62;
            dgvUsers.RowTemplate.Height = 35;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(1180, 460);
            dgvUsers.TabIndex = 4;
            // 
            // lblUsers
            // 
            lblUsers.AutoSize = true;
            lblUsers.BackColor = Color.Transparent;
            lblUsers.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsers.Location = new Point(35, 15);
            lblUsers.Name = "lblUsers";
            lblUsers.Size = new Size(269, 45);
            lblUsers.TabIndex = 3;
            lblUsers.Text = "Registered Users";
            lblUsers.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tabSkills
            // 
            tabSkills.BackColor = Color.FromArgb(242, 237, 228);
            tabSkills.Controls.Add(pnlAddSkill);
            tabSkills.Controls.Add(lstSkills);
            tabSkills.Controls.Add(lblSkills);
            tabSkills.Location = new Point(4, 49);
            tabSkills.Name = "tabSkills";
            tabSkills.Padding = new Padding(3);
            tabSkills.Size = new Size(1272, 687);
            tabSkills.TabIndex = 1;
            tabSkills.Text = "Skills";
            // 
            // pnlAddSkill
            // 
            pnlAddSkill.BackColor = Color.FromArgb(44, 49, 57);
            pnlAddSkill.BorderStyle = BorderStyle.FixedSingle;
            pnlAddSkill.Controls.Add(btnAddSkill);
            pnlAddSkill.Controls.Add(txtCategory);
            pnlAddSkill.Controls.Add(lblCategory);
            pnlAddSkill.Controls.Add(txtSkillName);
            pnlAddSkill.Controls.Add(lblSkillName);
            pnlAddSkill.Controls.Add(lblMainSkills);
            pnlAddSkill.ForeColor = Color.White;
            pnlAddSkill.Location = new Point(723, 92);
            pnlAddSkill.Name = "pnlAddSkill";
            pnlAddSkill.Size = new Size(420, 420);
            pnlAddSkill.TabIndex = 13;
            // 
            // btnAddSkill
            // 
            btnAddSkill.BackColor = Color.Gray;
            btnAddSkill.Cursor = Cursors.Hand;
            btnAddSkill.FlatAppearance.BorderSize = 0;
            btnAddSkill.FlatAppearance.MouseDownBackColor = Color.Gray;
            btnAddSkill.FlatAppearance.MouseOverBackColor = Color.Silver;
            btnAddSkill.FlatStyle = FlatStyle.Flat;
            btnAddSkill.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddSkill.Location = new Point(35, 299);
            btnAddSkill.Name = "btnAddSkill";
            btnAddSkill.Size = new Size(340, 52);
            btnAddSkill.TabIndex = 5;
            btnAddSkill.Text = "Add Skill";
            btnAddSkill.UseVisualStyleBackColor = false;
            btnAddSkill.Click += btnAddSkill_Click;
            // 
            // txtCategory
            // 
            txtCategory.BackColor = Color.FromArgb(33, 38, 45);
            txtCategory.ForeColor = Color.White;
            txtCategory.Location = new Point(35, 240);
            txtCategory.MaxLength = 100;
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(340, 37);
            txtCategory.TabIndex = 4;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.BackColor = Color.Transparent;
            lblCategory.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCategory.ForeColor = Color.Gainsboro;
            lblCategory.Location = new Point(35, 205);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(109, 30);
            lblCategory.TabIndex = 3;
            lblCategory.Text = "Category";
            lblCategory.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtSkillName
            // 
            txtSkillName.BackColor = Color.FromArgb(33, 38, 45);
            txtSkillName.ForeColor = Color.White;
            txtSkillName.Location = new Point(35, 130);
            txtSkillName.MaxLength = 100;
            txtSkillName.Name = "txtSkillName";
            txtSkillName.Size = new Size(340, 37);
            txtSkillName.TabIndex = 2;
            // 
            // lblSkillName
            // 
            lblSkillName.AutoSize = true;
            lblSkillName.BackColor = Color.Transparent;
            lblSkillName.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSkillName.ForeColor = Color.Gainsboro;
            lblSkillName.Location = new Point(35, 95);
            lblSkillName.Name = "lblSkillName";
            lblSkillName.Size = new Size(122, 30);
            lblSkillName.TabIndex = 1;
            lblSkillName.Text = "Skill Name";
            lblSkillName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblMainSkills
            // 
            lblMainSkills.AutoSize = true;
            lblMainSkills.BackColor = Color.Transparent;
            lblMainSkills.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMainSkills.Location = new Point(35, 25);
            lblMainSkills.Name = "lblMainSkills";
            lblMainSkills.Size = new Size(339, 45);
            lblMainSkills.TabIndex = 0;
            lblMainSkills.Text = "Add New Global Skill";
            // 
            // lstSkills
            // 
            lstSkills.BorderStyle = BorderStyle.FixedSingle;
            lstSkills.FormattingEnabled = true;
            lstSkills.IntegralHeight = false;
            lstSkills.Location = new Point(35, 92);
            lstSkills.Name = "lstSkills";
            lstSkills.Size = new Size(568, 562);
            lstSkills.TabIndex = 12;
            // 
            // lblSkills
            // 
            lblSkills.AutoSize = true;
            lblSkills.BackColor = Color.Transparent;
            lblSkills.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSkills.Location = new Point(35, 26);
            lblSkills.Name = "lblSkills";
            lblSkills.Size = new Size(204, 45);
            lblSkills.TabIndex = 11;
            lblSkills.Text = "Global Skills";
            lblSkills.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tabSessions
            // 
            tabSessions.BackColor = Color.FromArgb(242, 237, 228);
            tabSessions.Controls.Add(btnDeleteSession);
            tabSessions.Controls.Add(dgvSessions);
            tabSessions.Controls.Add(lblSessions);
            tabSessions.Location = new Point(4, 49);
            tabSessions.Name = "tabSessions";
            tabSessions.Padding = new Padding(3);
            tabSessions.Size = new Size(1272, 687);
            tabSessions.TabIndex = 2;
            tabSessions.Text = "Sessions";
            // 
            // btnDeleteSession
            // 
            btnDeleteSession.BackColor = Color.FromArgb(180, 50, 50);
            btnDeleteSession.Cursor = Cursors.Hand;
            btnDeleteSession.FlatAppearance.BorderSize = 0;
            btnDeleteSession.FlatAppearance.MouseDownBackColor = Color.FromArgb(180, 50, 50);
            btnDeleteSession.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 90, 90);
            btnDeleteSession.FlatStyle = FlatStyle.Flat;
            btnDeleteSession.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteSession.ForeColor = Color.White;
            btnDeleteSession.Location = new Point(955, 639);
            btnDeleteSession.Name = "btnDeleteSession";
            btnDeleteSession.Size = new Size(260, 48);
            btnDeleteSession.TabIndex = 10;
            btnDeleteSession.Text = "Delete Session";
            btnDeleteSession.UseVisualStyleBackColor = false;
            btnDeleteSession.Click += btnDeleteSession_Click;
            // 
            // dgvSessions
            // 
            dgvSessions.AllowUserToAddRows = false;
            dgvSessions.AllowUserToDeleteRows = false;
            dgvSessions.AllowUserToResizeRows = false;
            dgvSessions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSessions.ColumnHeadersHeight = 40;
            dgvSessions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 11F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(26, 22, 18);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(45, 125, 110);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvSessions.DefaultCellStyle = dataGridViewCellStyle2;
            dgvSessions.GridColor = Color.Gainsboro;
            dgvSessions.Location = new Point(35, 60);
            dgvSessions.MultiSelect = false;
            dgvSessions.Name = "dgvSessions";
            dgvSessions.ReadOnly = true;
            dgvSessions.RowHeadersVisible = false;
            dgvSessions.RowHeadersWidth = 62;
            dgvSessions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSessions.Size = new Size(1180, 580);
            dgvSessions.TabIndex = 9;
            // 
            // lblSessions
            // 
            lblSessions.AutoSize = true;
            lblSessions.BackColor = Color.Transparent;
            lblSessions.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSessions.Location = new Point(35, 15);
            lblSessions.Name = "lblSessions";
            lblSessions.Size = new Size(336, 45);
            lblSessions.TabIndex = 8;
            lblSessions.Text = "All Platform Sessions";
            lblSessions.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 237, 228);
            ClientSize = new Size(1358, 884);
            Controls.Add(tabAdmin);
            Controls.Add(pnlTop);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(26, 22, 18);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MaximumSize = new Size(1380, 940);
            MinimumSize = new Size(1380, 940);
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SkillBarter - Admin Panel";
            Load += AdminForm_Load;
            pnlTop.ResumeLayout(false);
            tabAdmin.ResumeLayout(false);
            tabUsers.ResumeLayout(false);
            tabUsers.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAdjust).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            tabSkills.ResumeLayout(false);
            tabSkills.PerformLayout();
            pnlAddSkill.ResumeLayout(false);
            pnlAddSkill.PerformLayout();
            tabSessions.ResumeLayout(false);
            tabSessions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSessions).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Label lblTitle;
        private TabControl tabAdmin;
        private TabPage tabUsers;
        private TabPage tabSkills;
        private TabPage tabSessions;
        private DataGridView dgvUsers;
        private Label lblUsers;
        private Label lblSessions;
        private Button btnDeleteSession;
        private DataGridView dgvSessions;
        private ListBox lstSkills;
        private Label lblSkills;
        private Label lblAdjust;
        private Button btnAdjustCredits;
        private NumericUpDown numAdjust;
        private Panel pnlAddSkill;
        private Label lblSkillName;
        private Label lblMainSkills;
        private TextBox txtCategory;
        private Label lblCategory;
        private TextBox txtSkillName;
        private Button btnAddSkill;
    }
}