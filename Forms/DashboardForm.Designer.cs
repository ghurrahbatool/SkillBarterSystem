namespace SkillBarter.Forms
{
    partial class DashboardForm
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
            pnlSidebar = new Panel();
            btnLogout = new Button();
            btnAdmin = new Button();
            btnProfile = new Button();
            btnSessions = new Button();
            btnBrowse = new Button();
            btnDashboard = new Button();
            lblDivider = new Label();
            pnlMain = new Panel();
            lstPending = new ListBox();
            lblPendingTitle = new Label();
            pnlSkills = new Panel();
            lblSkillsText = new Label();
            lblSkillsNumber = new Label();
            pnlRating = new Panel();
            lblRatingText = new Label();
            lblRating = new Label();
            pnlSessionsDone = new Panel();
            lblSessionsText = new Label();
            lblSessionsNumber = new Label();
            lblWelcome = new Label();
            pnlCredits = new Panel();
            lblCreditSubtitle = new Label();
            lblCreditTitle = new Label();
            lblCredits = new Label();
            pnlSidebar.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlSkills.SuspendLayout();
            pnlRating.SuspendLayout();
            pnlSessionsDone.SuspendLayout();
            pnlCredits.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(31, 27, 24);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnAdmin);
            pnlSidebar.Controls.Add(btnProfile);
            pnlSidebar.Controls.Add(btnSessions);
            pnlSidebar.Controls.Add(btnBrowse);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(300, 850);
            pnlSidebar.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(41, 45, 40);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 11F);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(20, 708);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(250, 50);
            btnLogout.TabIndex = 5;
            btnLogout.Text = "↩       Logout";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnAdmin
            // 
            btnAdmin.BackColor = Color.FromArgb(41, 45, 40);
            btnAdmin.Cursor = Cursors.Hand;
            btnAdmin.FlatAppearance.BorderSize = 0;
            btnAdmin.FlatStyle = FlatStyle.Flat;
            btnAdmin.Font = new Font("Segoe UI", 11F);
            btnAdmin.ForeColor = Color.White;
            btnAdmin.Location = new Point(20, 558);
            btnAdmin.Name = "btnAdmin";
            btnAdmin.Size = new Size(250, 50);
            btnAdmin.TabIndex = 4;
            btnAdmin.Text = "⚙       Admin";
            btnAdmin.TextAlign = ContentAlignment.MiddleLeft;
            btnAdmin.UseVisualStyleBackColor = false;
            btnAdmin.Click += btnAdmin_Click;
            // 
            // btnProfile
            // 
            btnProfile.BackColor = Color.FromArgb(41, 45, 40);
            btnProfile.Cursor = Cursors.Hand;
            btnProfile.FlatAppearance.BorderSize = 0;
            btnProfile.FlatStyle = FlatStyle.Flat;
            btnProfile.Font = new Font("Segoe UI", 11F);
            btnProfile.ForeColor = Color.White;
            btnProfile.Location = new Point(20, 458);
            btnProfile.Name = "btnProfile";
            btnProfile.Size = new Size(250, 50);
            btnProfile.TabIndex = 3;
            btnProfile.Text = "👤       Profile";
            btnProfile.TextAlign = ContentAlignment.MiddleLeft;
            btnProfile.UseVisualStyleBackColor = false;
            btnProfile.Click += btnProfile_Click;
            // 
            // btnSessions
            // 
            btnSessions.BackColor = Color.FromArgb(41, 45, 40);
            btnSessions.Cursor = Cursors.Hand;
            btnSessions.FlatAppearance.BorderSize = 0;
            btnSessions.FlatStyle = FlatStyle.Flat;
            btnSessions.Font = new Font("Segoe UI", 11F);
            btnSessions.ForeColor = Color.White;
            btnSessions.Location = new Point(20, 358);
            btnSessions.Name = "btnSessions";
            btnSessions.Size = new Size(250, 50);
            btnSessions.TabIndex = 2;
            btnSessions.Text = "📅       Sessions";
            btnSessions.TextAlign = ContentAlignment.MiddleLeft;
            btnSessions.UseVisualStyleBackColor = false;
            btnSessions.Click += btnSessions_Click;
            // 
            // btnBrowse
            // 
            btnBrowse.BackColor = Color.FromArgb(41, 45, 40);
            btnBrowse.Cursor = Cursors.Hand;
            btnBrowse.FlatAppearance.BorderSize = 0;
            btnBrowse.FlatStyle = FlatStyle.Flat;
            btnBrowse.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBrowse.ForeColor = Color.White;
            btnBrowse.Location = new Point(20, 258);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(250, 50);
            btnBrowse.TabIndex = 1;
            btnBrowse.Text = "🔍       Browse";
            btnBrowse.TextAlign = ContentAlignment.MiddleLeft;
            btnBrowse.UseVisualStyleBackColor = false;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(41, 45, 40);
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(20, 158);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(250, 50);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "▦        Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            // 
            // lblDivider
            // 
            lblDivider.BackColor = Color.FromArgb(216, 208, 192);
            lblDivider.Location = new Point(0, 660);
            lblDivider.Name = "lblDivider";
            lblDivider.Size = new Size(300, 1);
            lblDivider.TabIndex = 1;
            // 
            // pnlMain
            // 
            pnlMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlMain.AutoScroll = true;
            pnlMain.Controls.Add(lstPending);
            pnlMain.Controls.Add(lblPendingTitle);
            pnlMain.Controls.Add(pnlSkills);
            pnlMain.Controls.Add(pnlRating);
            pnlMain.Controls.Add(pnlSessionsDone);
            pnlMain.Controls.Add(lblWelcome);
            pnlMain.Location = new Point(300, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(851, 758);
            pnlMain.TabIndex = 2;
            // 
            // lstPending
            // 
            lstPending.BackColor = Color.FromArgb(245, 235, 215);
            lstPending.BorderStyle = BorderStyle.FixedSingle;
            lstPending.Font = new Font("Segoe UI", 12F);
            lstPending.ForeColor = Color.FromArgb(120, 70, 10);
            lstPending.FormattingEnabled = true;
            lstPending.IntegralHeight = false;
            lstPending.Location = new Point(50, 530);
            lstPending.Name = "lstPending";
            lstPending.Size = new Size(780, 205);
            lstPending.TabIndex = 5;
            // 
            // lblPendingTitle
            // 
            lblPendingTitle.BackColor = Color.Transparent;
            lblPendingTitle.Font = new Font("Consolas", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPendingTitle.ForeColor = Color.FromArgb(120, 110, 100);
            lblPendingTitle.Location = new Point(50, 480);
            lblPendingTitle.Name = "lblPendingTitle";
            lblPendingTitle.Size = new Size(350, 30);
            lblPendingTitle.TabIndex = 4;
            lblPendingTitle.Text = "Pending Requests";
            // 
            // pnlSkills
            // 
            pnlSkills.BackColor = Color.FromArgb(248, 245, 240);
            pnlSkills.BorderStyle = BorderStyle.FixedSingle;
            pnlSkills.Controls.Add(lblSkillsText);
            pnlSkills.Controls.Add(lblSkillsNumber);
            pnlSkills.Location = new Point(570, 320);
            pnlSkills.Name = "pnlSkills";
            pnlSkills.Size = new Size(220, 120);
            pnlSkills.TabIndex = 3;
            // 
            // lblSkillsText
            // 
            lblSkillsText.BackColor = Color.Transparent;
            lblSkillsText.Font = new Font("Consolas", 12F);
            lblSkillsText.ForeColor = Color.FromArgb(120, 110, 100);
            lblSkillsText.Location = new Point(43, 80);
            lblSkillsText.Name = "lblSkillsText";
            lblSkillsText.Size = new Size(170, 30);
            lblSkillsText.TabIndex = 1;
            lblSkillsText.Text = "Skills Teaching";
            // 
            // lblSkillsNumber
            // 
            lblSkillsNumber.AutoSize = true;
            lblSkillsNumber.Font = new Font("Georgia", 32F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSkillsNumber.ForeColor = Color.FromArgb(50, 90, 180);
            lblSkillsNumber.Location = new Point(32, 4);
            lblSkillsNumber.Name = "lblSkillsNumber";
            lblSkillsNumber.Size = new Size(70, 72);
            lblSkillsNumber.TabIndex = 0;
            lblSkillsNumber.Text = "3";
            // 
            // pnlRating
            // 
            pnlRating.BackColor = Color.FromArgb(248, 245, 240);
            pnlRating.BorderStyle = BorderStyle.FixedSingle;
            pnlRating.Controls.Add(lblRatingText);
            pnlRating.Controls.Add(lblRating);
            pnlRating.Location = new Point(310, 320);
            pnlRating.Name = "pnlRating";
            pnlRating.Size = new Size(220, 120);
            pnlRating.TabIndex = 2;
            // 
            // lblRatingText
            // 
            lblRatingText.BackColor = Color.Transparent;
            lblRatingText.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRatingText.ForeColor = Color.FromArgb(120, 110, 100);
            lblRatingText.Location = new Point(26, 80);
            lblRatingText.Name = "lblRatingText";
            lblRatingText.Size = new Size(170, 30);
            lblRatingText.TabIndex = 1;
            lblRatingText.Text = "Your Rating";
            // 
            // lblRating
            // 
            lblRating.BackColor = Color.Transparent;
            lblRating.Font = new Font("Georgia", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRating.ForeColor = Color.FromArgb(210, 130, 20);
            lblRating.Location = new Point(14, 25);
            lblRating.Name = "lblRating";
            lblRating.Size = new Size(200, 70);
            lblRating.TabIndex = 0;
            lblRating.Text = "★ 4.5";
            // 
            // pnlSessionsDone
            // 
            pnlSessionsDone.BackColor = Color.FromArgb(248, 245, 240);
            pnlSessionsDone.BorderStyle = BorderStyle.FixedSingle;
            pnlSessionsDone.Controls.Add(lblSessionsText);
            pnlSessionsDone.Controls.Add(lblSessionsNumber);
            pnlSessionsDone.Location = new Point(50, 320);
            pnlSessionsDone.Name = "pnlSessionsDone";
            pnlSessionsDone.Size = new Size(220, 120);
            pnlSessionsDone.TabIndex = 1;
            // 
            // lblSessionsText
            // 
            lblSessionsText.AutoSize = true;
            lblSessionsText.BackColor = Color.Transparent;
            lblSessionsText.Font = new Font("Consolas", 12F);
            lblSessionsText.ForeColor = Color.FromArgb(120, 110, 100);
            lblSessionsText.Location = new Point(25, 80);
            lblSessionsText.Name = "lblSessionsText";
            lblSessionsText.Size = new Size(181, 28);
            lblSessionsText.TabIndex = 1;
            lblSessionsText.Text = "Sessions Done";
            // 
            // lblSessionsNumber
            // 
            lblSessionsNumber.AutoSize = true;
            lblSessionsNumber.BackColor = Color.Transparent;
            lblSessionsNumber.Font = new Font("Georgia", 32F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSessionsNumber.ForeColor = Color.FromArgb(45, 125, 110);
            lblSessionsNumber.Location = new Point(25, 20);
            lblSessionsNumber.Name = "lblSessionsNumber";
            lblSessionsNumber.Size = new Size(73, 72);
            lblSessionsNumber.TabIndex = 0;
            lblSessionsNumber.Text = "8";
            // 
            // lblWelcome
            // 
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Georgia", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(26, 22, 18);
            lblWelcome.Location = new Point(50, 40);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(800, 50);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome back, Alice!";
            lblWelcome.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlCredits
            // 
            pnlCredits.BackColor = Color.FromArgb(220, 245, 240);
            pnlCredits.BorderStyle = BorderStyle.FixedSingle;
            pnlCredits.Controls.Add(lblCreditSubtitle);
            pnlCredits.Controls.Add(lblCreditTitle);
            pnlCredits.Controls.Add(lblCredits);
            pnlCredits.Location = new Point(367, 130);
            pnlCredits.Name = "pnlCredits";
            pnlCredits.Size = new Size(780, 120);
            pnlCredits.TabIndex = 3;
            // 
            // lblCreditSubtitle
            // 
            lblCreditSubtitle.AutoSize = true;
            lblCreditSubtitle.BackColor = Color.Transparent;
            lblCreditSubtitle.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCreditSubtitle.ForeColor = Color.FromArgb(70, 120, 110);
            lblCreditSubtitle.Location = new Point(135, 70);
            lblCreditSubtitle.Name = "lblCreditSubtitle";
            lblCreditSubtitle.Size = new Size(389, 28);
            lblCreditSubtitle.TabIndex = 2;
            lblCreditSubtitle.Text = "1 credit = 1 hour of learning";
            // 
            // lblCreditTitle
            // 
            lblCreditTitle.AutoSize = true;
            lblCreditTitle.BackColor = Color.Transparent;
            lblCreditTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCreditTitle.ForeColor = Color.FromArgb(45, 125, 110);
            lblCreditTitle.Location = new Point(130, 28);
            lblCreditTitle.Name = "lblCreditTitle";
            lblCreditTitle.Size = new Size(354, 45);
            lblCreditTitle.TabIndex = 1;
            lblCreditTitle.Text = "Time Credits Available";
            lblCreditTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCredits
            // 
            lblCredits.AutoSize = true;
            lblCredits.BackColor = Color.Transparent;
            lblCredits.Font = new Font("Georgia", 42F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCredits.ForeColor = Color.FromArgb(45, 125, 110);
            lblCredits.Location = new Point(25, 0);
            lblCredits.Name = "lblCredits";
            lblCredits.Size = new Size(90, 96);
            lblCredits.TabIndex = 0;
            lblCredits.Text = "5";
            lblCredits.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 237, 228);
            ClientSize = new Size(1247, 797);
            Controls.Add(pnlCredits);
            Controls.Add(pnlMain);
            Controls.Add(lblDivider);
            Controls.Add(pnlSidebar);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SkillBarter - Dashboard";
            pnlSidebar.ResumeLayout(false);
            pnlMain.ResumeLayout(false);
            pnlSkills.ResumeLayout(false);
            pnlSkills.PerformLayout();
            pnlRating.ResumeLayout(false);
            pnlSessionsDone.ResumeLayout(false);
            pnlSessionsDone.PerformLayout();
            pnlCredits.ResumeLayout(false);
            pnlCredits.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Button btnDashboard;
        private Button btnSessions;
        private Button btnBrowse;
        private Button btnLogout;
        private Button btnAdmin;
        private Button btnProfile;
        private Label lblDivider;
        private Panel pnlMain;
        private Label lblWelcome;
        private Panel pnlCredits;
        private Label lblCreditTitle;
        private Label lblCredits;
        private Label lblCreditSubtitle;
        private Panel pnlSessionsDone;
        private Label lblSessionsText;
        private Label lblSessionsNumber;
        private Panel pnlRating;
        private Label lblRating;
        private Label lblRatingText;
        private Panel pnlSkills;
        private Label lblSkillsText;
        private Label lblSkillsNumber;
        private ListBox lstPending;
        private Label lblPendingTitle;
    }
}