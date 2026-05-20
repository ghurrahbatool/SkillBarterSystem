namespace SkillBarter.Forms
{
    partial class SessionsForm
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
            pnlTop = new Panel();
            lblTitle = new Label();
            tabSessions = new TabControl();
            tabIncoming = new TabPage();
            btnDecline = new Button();
            btnAccept = new Button();
            pnlIncomingDetail = new Panel();
            lblInDetail = new Label();
            lblSelectedRequest = new Label();
            lblPendingRequests = new Label();
            lstIncoming = new ListBox();
            tabMySessions = new TabPage();
            btnComplete = new Button();
            pnlMySessionDetail = new Panel();
            lblMyDetail = new Label();
            lblSessionDetail = new Label();
            lstMySessions = new ListBox();
            lblMySessionsHeading = new Label();
            pnlTop.SuspendLayout();
            tabSessions.SuspendLayout();
            tabIncoming.SuspendLayout();
            pnlIncomingDetail.SuspendLayout();
            tabMySessions.SuspendLayout();
            pnlMySessionDetail.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlTop.BackColor = Color.FromArgb(218, 210, 194);
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Location = new Point(0, -3);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(700, 93);
            pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Georgia", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Teal;
            lblTitle.Location = new Point(97, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(500, 50);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Session Management";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tabSessions
            // 
            tabSessions.Controls.Add(tabIncoming);
            tabSessions.Controls.Add(tabMySessions);
            tabSessions.Font = new Font("Segoe UI", 11F);
            tabSessions.ItemSize = new Size(220, 45);
            tabSessions.Location = new Point(40, 120);
            tabSessions.Name = "tabSessions";
            tabSessions.Padding = new Point(15, 5);
            tabSessions.SelectedIndex = 0;
            tabSessions.Size = new Size(630, 720);
            tabSessions.SizeMode = TabSizeMode.Fixed;
            tabSessions.TabIndex = 2;
            // 
            // tabIncoming
            // 
            tabIncoming.AccessibleName = "";
            tabIncoming.BackColor = Color.FromArgb(242, 237, 228);
            tabIncoming.Controls.Add(btnDecline);
            tabIncoming.Controls.Add(btnAccept);
            tabIncoming.Controls.Add(pnlIncomingDetail);
            tabIncoming.Controls.Add(lblSelectedRequest);
            tabIncoming.Controls.Add(lblPendingRequests);
            tabIncoming.Controls.Add(lstIncoming);
            tabIncoming.Location = new Point(4, 49);
            tabIncoming.Name = "tabIncoming";
            tabIncoming.Padding = new Padding(3);
            tabIncoming.Size = new Size(622, 667);
            tabIncoming.TabIndex = 0;
            tabIncoming.Text = "Incoming Requests";
            // 
            // btnDecline
            // 
            btnDecline.BackColor = Color.FromArgb(190, 70, 70);
            btnDecline.Cursor = Cursors.Hand;
            btnDecline.FlatAppearance.BorderSize = 0;
            btnDecline.FlatAppearance.MouseDownBackColor = Color.FromArgb(190, 70, 70);
            btnDecline.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 90, 90);
            btnDecline.FlatStyle = FlatStyle.Flat;
            btnDecline.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDecline.ForeColor = Color.White;
            btnDecline.Location = new Point(240, 600);
            btnDecline.Name = "btnDecline";
            btnDecline.Size = new Size(180, 55);
            btnDecline.TabIndex = 9;
            btnDecline.Text = "✕   Decline";
            btnDecline.UseVisualStyleBackColor = false;
            btnDecline.Click += btnDecline_Click;
            // 
            // btnAccept
            // 
            btnAccept.BackColor = Color.FromArgb(45, 125, 110);
            btnAccept.Cursor = Cursors.Hand;
            btnAccept.FlatAppearance.BorderSize = 0;
            btnAccept.FlatAppearance.MouseDownBackColor = Color.FromArgb(45, 125, 110);
            btnAccept.FlatAppearance.MouseOverBackColor = Color.FromArgb(74, 170, 150);
            btnAccept.FlatStyle = FlatStyle.Flat;
            btnAccept.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAccept.ForeColor = Color.White;
            btnAccept.Location = new Point(35, 600);
            btnAccept.Name = "btnAccept";
            btnAccept.Size = new Size(180, 55);
            btnAccept.TabIndex = 8;
            btnAccept.Text = "✓   Accept";
            btnAccept.UseVisualStyleBackColor = false;
            btnAccept.Click += btnAccept_Click;
            // 
            // pnlIncomingDetail
            // 
            pnlIncomingDetail.BackColor = Color.White;
            pnlIncomingDetail.BorderStyle = BorderStyle.FixedSingle;
            pnlIncomingDetail.Controls.Add(lblInDetail);
            pnlIncomingDetail.Location = new Point(35, 425);
            pnlIncomingDetail.Name = "pnlIncomingDetail";
            pnlIncomingDetail.Size = new Size(540, 145);
            pnlIncomingDetail.TabIndex = 6;
            // 
            // lblInDetail
            // 
            lblInDetail.BackColor = Color.Transparent;
            lblInDetail.ForeColor = Color.FromArgb(90, 80, 70);
            lblInDetail.Location = new Point(12, 12);
            lblInDetail.Name = "lblInDetail";
            lblInDetail.Padding = new Padding(5);
            lblInDetail.Size = new Size(500, 110);
            lblInDetail.TabIndex = 7;
            // 
            // lblSelectedRequest
            // 
            lblSelectedRequest.AutoSize = true;
            lblSelectedRequest.BackColor = Color.Transparent;
            lblSelectedRequest.Font = new Font("Consolas", 12F, FontStyle.Bold);
            lblSelectedRequest.ForeColor = Color.Gray;
            lblSelectedRequest.Location = new Point(35, 392);
            lblSelectedRequest.Name = "lblSelectedRequest";
            lblSelectedRequest.Size = new Size(324, 28);
            lblSelectedRequest.TabIndex = 5;
            lblSelectedRequest.Text = "Selected Request Details";
            lblSelectedRequest.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPendingRequests
            // 
            lblPendingRequests.AutoSize = true;
            lblPendingRequests.BackColor = Color.Transparent;
            lblPendingRequests.Font = new Font("Consolas", 12F, FontStyle.Bold);
            lblPendingRequests.ForeColor = Color.Gray;
            lblPendingRequests.Location = new Point(35, 8);
            lblPendingRequests.Name = "lblPendingRequests";
            lblPendingRequests.Size = new Size(220, 28);
            lblPendingRequests.TabIndex = 3;
            lblPendingRequests.Text = "Pending Requests";
            lblPendingRequests.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lstIncoming
            // 
            lstIncoming.BackColor = Color.White;
            lstIncoming.BorderStyle = BorderStyle.FixedSingle;
            lstIncoming.FormattingEnabled = true;
            lstIncoming.IntegralHeight = false;
            lstIncoming.Location = new Point(35, 40);
            lstIncoming.Name = "lstIncoming";
            lstIncoming.Size = new Size(520, 350);
            lstIncoming.TabIndex = 4;
            lstIncoming.SelectedIndexChanged += lstIncoming_SelectedIndexChanged;
            // 
            // tabMySessions
            // 
            tabMySessions.AccessibleName = "";
            tabMySessions.BackColor = Color.FromArgb(242, 237, 228);
            tabMySessions.Controls.Add(btnComplete);
            tabMySessions.Controls.Add(pnlMySessionDetail);
            tabMySessions.Controls.Add(lblSessionDetail);
            tabMySessions.Controls.Add(lstMySessions);
            tabMySessions.Controls.Add(lblMySessionsHeading);
            tabMySessions.Location = new Point(4, 49);
            tabMySessions.Name = "tabMySessions";
            tabMySessions.Padding = new Padding(3);
            tabMySessions.Size = new Size(622, 667);
            tabMySessions.TabIndex = 1;
            tabMySessions.Text = "My Sessions";
            // 
            // btnComplete
            // 
            btnComplete.BackColor = Color.FromArgb(45, 125, 110);
            btnComplete.Cursor = Cursors.Hand;
            btnComplete.Enabled = false;
            btnComplete.FlatAppearance.BorderSize = 0;
            btnComplete.FlatAppearance.MouseDownBackColor = Color.FromArgb(45, 125, 110);
            btnComplete.FlatAppearance.MouseOverBackColor = Color.FromArgb(74, 170, 150);
            btnComplete.FlatStyle = FlatStyle.Flat;
            btnComplete.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnComplete.ForeColor = Color.White;
            btnComplete.Location = new Point(148, 592);
            btnComplete.Name = "btnComplete";
            btnComplete.Size = new Size(240, 60);
            btnComplete.TabIndex = 15;
            btnComplete.Text = "Complete Session";
            btnComplete.UseVisualStyleBackColor = false;
            btnComplete.Click += btnComplete_Click;
            // 
            // pnlMySessionDetail
            // 
            pnlMySessionDetail.BackColor = Color.White;
            pnlMySessionDetail.BorderStyle = BorderStyle.FixedSingle;
            pnlMySessionDetail.Controls.Add(lblMyDetail);
            pnlMySessionDetail.Location = new Point(35, 425);
            pnlMySessionDetail.Name = "pnlMySessionDetail";
            pnlMySessionDetail.Size = new Size(520, 145);
            pnlMySessionDetail.TabIndex = 13;
            // 
            // lblMyDetail
            // 
            lblMyDetail.BackColor = Color.Transparent;
            lblMyDetail.ForeColor = Color.FromArgb(90, 80, 70);
            lblMyDetail.Location = new Point(12, 12);
            lblMyDetail.Name = "lblMyDetail";
            lblMyDetail.Padding = new Padding(5);
            lblMyDetail.Size = new Size(500, 110);
            lblMyDetail.TabIndex = 14;
            // 
            // lblSessionDetail
            // 
            lblSessionDetail.AutoSize = true;
            lblSessionDetail.BackColor = Color.Transparent;
            lblSessionDetail.Font = new Font("Consolas", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSessionDetail.ForeColor = Color.Gray;
            lblSessionDetail.Location = new Point(35, 392);
            lblSessionDetail.Name = "lblSessionDetail";
            lblSessionDetail.Size = new Size(324, 28);
            lblSessionDetail.TabIndex = 12;
            lblSessionDetail.Text = "Selected Session Details";
            // 
            // lstMySessions
            // 
            lstMySessions.BorderStyle = BorderStyle.FixedSingle;
            lstMySessions.FormattingEnabled = true;
            lstMySessions.IntegralHeight = false;
            lstMySessions.Location = new Point(35, 40);
            lstMySessions.Name = "lstMySessions";
            lstMySessions.Size = new Size(520, 350);
            lstMySessions.TabIndex = 11;
            lstMySessions.SelectedIndexChanged += lstMySessions_SelectedIndexChanged;
            // 
            // lblMySessionsHeading
            // 
            lblMySessionsHeading.AutoSize = true;
            lblMySessionsHeading.BackColor = Color.Transparent;
            lblMySessionsHeading.Font = new Font("Consolas", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMySessionsHeading.ForeColor = Color.Gray;
            lblMySessionsHeading.Location = new Point(35, 8);
            lblMySessionsHeading.Name = "lblMySessionsHeading";
            lblMySessionsHeading.Size = new Size(155, 28);
            lblMySessionsHeading.TabIndex = 10;
            lblMySessionsHeading.Text = "My Sessions";
            lblMySessionsHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // SessionsForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 237, 228);
            ClientSize = new Size(700, 900);
            Controls.Add(tabSessions);
            Controls.Add(pnlTop);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(26, 22, 18);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MaximumSize = new Size(700, 900);
            MinimumSize = new Size(700, 900);
            Name = "SessionsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SkillBarter - Sessions";
            Load += SessionsForm_Load;
            pnlTop.ResumeLayout(false);
            tabSessions.ResumeLayout(false);
            tabIncoming.ResumeLayout(false);
            tabIncoming.PerformLayout();
            pnlIncomingDetail.ResumeLayout(false);
            tabMySessions.ResumeLayout(false);
            tabMySessions.PerformLayout();
            pnlMySessionDetail.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Label lblTitle;
        private TabControl tabSessions;
        private TabPage tabIncoming;
        private TabPage tabMySessions;
        private ListBox lstIncoming;
        private Label lblPendingRequests;
        private Label lblSelectedRequest;
        private Panel pnlIncomingDetail;
        private Label lblInDetail;
        private Button btnDecline;
        private Button btnAccept;
        private ListBox lstMySessions;
        private Label lblMySessionsHeading;
        private Label lblSessionDetail;
        private Panel pnlMySessionDetail;
        private Button btnComplete;
        private Label lblMyDetail;
    }
}