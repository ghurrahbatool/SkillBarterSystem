namespace SkillBarter.Forms
{
    partial class BrowseForm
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
            pnlTopBar = new Panel();
            btnRefresh = new Button();
            cmbFilter = new ComboBox();
            lblFilter = new Label();
            pnlLeft = new Panel();
            lstMatches = new ListBox();
            pnlDetail = new Panel();
            pnlRequest = new Panel();
            btnSend = new Button();
            btnCancel = new Button();
            txtNote = new TextBox();
            lblNote = new Label();
            lblLearn = new Label();
            cmbSkill = new ComboBox();
            lblTarget = new Label();
            btnRequest = new Button();
            pnlProfileCard = new Panel();
            lblMatchCredits = new Label();
            lblCreditsTitle = new Label();
            lblMatchLearn = new Label();
            lblLearnTitle = new Label();
            lblMatchTeach = new Label();
            lblTeachTitle = new Label();
            lblMatchBio = new Label();
            lblMatchScore = new Label();
            lblMatchRating = new Label();
            lblMatchName = new Label();
            pnlTopBar.SuspendLayout();
            pnlLeft.SuspendLayout();
            pnlDetail.SuspendLayout();
            pnlRequest.SuspendLayout();
            pnlProfileCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTopBar
            // 
            pnlTopBar.BackColor = Color.FromArgb(218, 210, 194);
            pnlTopBar.Controls.Add(btnRefresh);
            pnlTopBar.Controls.Add(cmbFilter);
            pnlTopBar.Controls.Add(lblFilter);
            pnlTopBar.Location = new Point(0, 0);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Size = new Size(1429, 90);
            pnlTopBar.TabIndex = 0;
            // 
            // btnRefresh
            // 
            btnRefresh.AutoSize = true;
            btnRefresh.BackColor = Color.FromArgb(235, 228, 216);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(210, 200, 185);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.ForeColor = Color.FromArgb(120, 110, 100);
            btnRefresh.Location = new Point(1129, 22);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(140, 42);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "↺   Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // cmbFilter
            // 
            cmbFilter.BackColor = Color.White;
            cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilter.FlatStyle = FlatStyle.Flat;
            cmbFilter.Font = new Font("Segoe UI", 12F);
            cmbFilter.ForeColor = Color.FromArgb(26, 22, 18);
            cmbFilter.FormattingEnabled = true;
            cmbFilter.Location = new Point(247, 24);
            cmbFilter.Name = "cmbFilter";
            cmbFilter.Size = new Size(402, 40);
            cmbFilter.TabIndex = 1;
            cmbFilter.SelectedIndexChanged += cmbFilter_SelectedIndexChanged;
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.BackColor = Color.Transparent;
            lblFilter.Font = new Font("Consolas", 12F);
            lblFilter.ForeColor = Color.FromArgb(130, 115, 95);
            lblFilter.Location = new Point(30, 28);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(207, 28);
            lblFilter.TabIndex = 0;
            lblFilter.Text = "FILTER BY SKILL";
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.FromArgb(245, 240, 232);
            pnlLeft.BorderStyle = BorderStyle.FixedSingle;
            pnlLeft.Controls.Add(lstMatches);
            pnlLeft.Location = new Point(0, 90);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(450, 880);
            pnlLeft.TabIndex = 1;
            // 
            // lstMatches
            // 
            lstMatches.BackColor = Color.DimGray;
            lstMatches.BorderStyle = BorderStyle.None;
            lstMatches.DrawMode = DrawMode.OwnerDrawFixed;
            lstMatches.Font = new Font("Segoe UI", 11F);
            lstMatches.ForeColor = Color.FromArgb(26, 22, 18);
            lstMatches.FormattingEnabled = true;
            lstMatches.IntegralHeight = false;
            lstMatches.ItemHeight = 145;
            lstMatches.Location = new Point(20, 20);
            lstMatches.Name = "lstMatches";
            lstMatches.Size = new Size(410, 869);
            lstMatches.TabIndex = 0;
            lstMatches.DrawItem += lstMatches_DrawItem;
            lstMatches.SelectedIndexChanged += lstMatches_SelectedIndexChanged;
            // 
            // pnlDetail
            // 
            pnlDetail.Controls.Add(pnlRequest);
            pnlDetail.Controls.Add(btnRequest);
            pnlDetail.Controls.Add(pnlProfileCard);
            pnlDetail.Location = new Point(450, 90);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Size = new Size(850, 880);
            pnlDetail.TabIndex = 2;
            // 
            // pnlRequest
            // 
            pnlRequest.BackColor = Color.FromArgb(224, 224, 224);
            pnlRequest.BorderStyle = BorderStyle.FixedSingle;
            pnlRequest.Controls.Add(btnSend);
            pnlRequest.Controls.Add(btnCancel);
            pnlRequest.Controls.Add(txtNote);
            pnlRequest.Controls.Add(lblNote);
            pnlRequest.Controls.Add(lblLearn);
            pnlRequest.Controls.Add(cmbSkill);
            pnlRequest.Controls.Add(lblTarget);
            pnlRequest.Location = new Point(30, 628);
            pnlRequest.Name = "pnlRequest";
            pnlRequest.Size = new Size(780, 243);
            pnlRequest.TabIndex = 2;
            pnlRequest.Visible = false;
            // 
            // btnSend
            // 
            btnSend.BackColor = Color.FromArgb(45, 125, 110);
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSend.ForeColor = Color.White;
            btnSend.Location = new Point(558, 190);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(170, 45);
            btnSend.TabIndex = 6;
            btnSend.Text = "Send Request";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += btnSend_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.Location = new Point(448, 188);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(95, 45);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // txtNote
            // 
            txtNote.BorderStyle = BorderStyle.FixedSingle;
            txtNote.Font = new Font("Segoe UI", 11F);
            txtNote.Location = new Point(224, 102);
            txtNote.Multiline = true;
            txtNote.Name = "txtNote";
            txtNote.PlaceholderText = "WhatsApp details and any session details";
            txtNote.Size = new Size(508, 79);
            txtNote.TabIndex = 4;
            // 
            // lblNote
            // 
            lblNote.AutoSize = true;
            lblNote.Font = new Font("Consolas", 10F);
            lblNote.ForeColor = Color.FromArgb(130, 115, 95);
            lblNote.Location = new Point(32, 111);
            lblNote.Name = "lblNote";
            lblNote.Size = new Size(197, 23);
            lblNote.TabIndex = 3;
            lblNote.Text = "Note+Contact Info";
            // 
            // lblLearn
            // 
            lblLearn.AutoSize = true;
            lblLearn.Font = new Font("Consolas", 10F);
            lblLearn.ForeColor = Color.FromArgb(130, 115, 95);
            lblLearn.Location = new Point(31, 60);
            lblLearn.Name = "lblLearn";
            lblLearn.Size = new Size(164, 23);
            lblLearn.TabIndex = 2;
            lblLearn.Text = "Skill to Learn";
            // 
            // cmbSkill
            // 
            cmbSkill.BackColor = Color.White;
            cmbSkill.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSkill.FlatStyle = FlatStyle.Flat;
            cmbSkill.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbSkill.FormattingEnabled = true;
            cmbSkill.Location = new Point(224, 58);
            cmbSkill.Name = "cmbSkill";
            cmbSkill.Size = new Size(508, 36);
            cmbSkill.TabIndex = 1;
            // 
            // lblTarget
            // 
            lblTarget.AutoSize = true;
            lblTarget.Font = new Font("Consolas", 12F);
            lblTarget.ForeColor = Color.FromArgb(45, 125, 110);
            lblTarget.Location = new Point(30, 19);
            lblTarget.Name = "lblTarget";
            lblTarget.Size = new Size(324, 28);
            lblTarget.TabIndex = 0;
            lblTarget.Text = "REQUEST SESSION WITH BOB";
            // 
            // btnRequest
            // 
            btnRequest.AutoSize = true;
            btnRequest.BackColor = Color.FromArgb(45, 125, 110);
            btnRequest.Cursor = Cursors.Hand;
            btnRequest.Enabled = false;
            btnRequest.FlatAppearance.BorderSize = 0;
            btnRequest.FlatStyle = FlatStyle.Flat;
            btnRequest.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnRequest.ForeColor = Color.White;
            btnRequest.Location = new Point(545, 538);
            btnRequest.Name = "btnRequest";
            btnRequest.Size = new Size(263, 60);
            btnRequest.TabIndex = 1;
            btnRequest.Text = "Request Session   ⟶";
            btnRequest.UseVisualStyleBackColor = false;
            btnRequest.Click += btnRequest_Click;
            // 
            // pnlProfileCard
            // 
            pnlProfileCard.BackColor = Color.FromArgb(250, 248, 243);
            pnlProfileCard.BorderStyle = BorderStyle.FixedSingle;
            pnlProfileCard.Controls.Add(lblMatchCredits);
            pnlProfileCard.Controls.Add(lblCreditsTitle);
            pnlProfileCard.Controls.Add(lblMatchLearn);
            pnlProfileCard.Controls.Add(lblLearnTitle);
            pnlProfileCard.Controls.Add(lblMatchTeach);
            pnlProfileCard.Controls.Add(lblTeachTitle);
            pnlProfileCard.Controls.Add(lblMatchBio);
            pnlProfileCard.Controls.Add(lblMatchScore);
            pnlProfileCard.Controls.Add(lblMatchRating);
            pnlProfileCard.Controls.Add(lblMatchName);
            pnlProfileCard.Location = new Point(30, 30);
            pnlProfileCard.Name = "pnlProfileCard";
            pnlProfileCard.Size = new Size(780, 500);
            pnlProfileCard.TabIndex = 0;
            // 
            // lblMatchCredits
            // 
            lblMatchCredits.AutoSize = true;
            lblMatchCredits.Font = new Font("Consolas", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMatchCredits.ForeColor = Color.FromArgb(45, 125, 110);
            lblMatchCredits.Location = new Point(30, 550);
            lblMatchCredits.Name = "lblMatchCredits";
            lblMatchCredits.Size = new Size(0, 23);
            lblMatchCredits.TabIndex = 10;
            // 
            // lblCreditsTitle
            // 
            lblCreditsTitle.Font = new Font("Consolas", 10F);
            lblCreditsTitle.ForeColor = Color.FromArgb(130, 115, 95);
            lblCreditsTitle.Location = new Point(30, 510);
            lblCreditsTitle.Name = "lblCreditsTitle";
            lblCreditsTitle.Size = new Size(150, 30);
            lblCreditsTitle.TabIndex = 9;
            lblCreditsTitle.Text = "CREDITS";
            // 
            // lblMatchLearn
            // 
            lblMatchLearn.AutoSize = true;
            lblMatchLearn.BackColor = Color.FromArgb(255, 248, 235);
            lblMatchLearn.BorderStyle = BorderStyle.FixedSingle;
            lblMatchLearn.Font = new Font("Consolas", 10F);
            lblMatchLearn.ForeColor = Color.FromArgb(220, 130, 20);
            lblMatchLearn.Location = new Point(30, 435);
            lblMatchLearn.Name = "lblMatchLearn";
            lblMatchLearn.Size = new Size(2, 25);
            lblMatchLearn.TabIndex = 8;
            lblMatchLearn.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLearnTitle
            // 
            lblLearnTitle.AutoSize = true;
            lblLearnTitle.Font = new Font("Consolas", 10F);
            lblLearnTitle.ForeColor = Color.FromArgb(130, 115, 95);
            lblLearnTitle.Location = new Point(30, 390);
            lblLearnTitle.Name = "lblLearnTitle";
            lblLearnTitle.Size = new Size(164, 23);
            lblLearnTitle.TabIndex = 7;
            lblLearnTitle.Text = "WANTS TO LEARN";
            // 
            // lblMatchTeach
            // 
            lblMatchTeach.AutoSize = true;
            lblMatchTeach.BackColor = Color.FromArgb(232, 248, 245);
            lblMatchTeach.BorderStyle = BorderStyle.FixedSingle;
            lblMatchTeach.Font = new Font("Consolas", 10F);
            lblMatchTeach.ForeColor = Color.FromArgb(45, 125, 110);
            lblMatchTeach.Location = new Point(30, 315);
            lblMatchTeach.Name = "lblMatchTeach";
            lblMatchTeach.Size = new Size(2, 25);
            lblMatchTeach.TabIndex = 6;
            lblMatchTeach.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTeachTitle
            // 
            lblTeachTitle.Font = new Font("Consolas", 10F);
            lblTeachTitle.ForeColor = Color.FromArgb(130, 115, 95);
            lblTeachTitle.Location = new Point(30, 270);
            lblTeachTitle.Name = "lblTeachTitle";
            lblTeachTitle.Size = new Size(500, 30);
            lblTeachTitle.TabIndex = 5;
            lblTeachTitle.Text = "TEACHES (MATCH WITH YOUR LEARN LIST)";
            // 
            // lblMatchBio
            // 
            lblMatchBio.BackColor = Color.Transparent;
            lblMatchBio.Font = new Font("Segoe UI", 12F);
            lblMatchBio.ForeColor = Color.FromArgb(120, 110, 100);
            lblMatchBio.Location = new Point(30, 160);
            lblMatchBio.Name = "lblMatchBio";
            lblMatchBio.Size = new Size(650, 90);
            lblMatchBio.TabIndex = 4;
            // 
            // lblMatchScore
            // 
            lblMatchScore.AutoSize = true;
            lblMatchScore.BackColor = Color.Transparent;
            lblMatchScore.Font = new Font("Georgia", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMatchScore.ForeColor = Color.FromArgb(45, 125, 110);
            lblMatchScore.Location = new Point(590, 56);
            lblMatchScore.Name = "lblMatchScore";
            lblMatchScore.Size = new Size(0, 21);
            lblMatchScore.TabIndex = 2;
            lblMatchScore.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblMatchRating
            // 
            lblMatchRating.AutoSize = true;
            lblMatchRating.BackColor = Color.Transparent;
            lblMatchRating.Font = new Font("Segoe UI", 12F);
            lblMatchRating.ForeColor = Color.FromArgb(200, 120, 20);
            lblMatchRating.Location = new Point(30, 95);
            lblMatchRating.Name = "lblMatchRating";
            lblMatchRating.Size = new Size(0, 32);
            lblMatchRating.TabIndex = 1;
            // 
            // lblMatchName
            // 
            lblMatchName.AutoSize = true;
            lblMatchName.BackColor = Color.Transparent;
            lblMatchName.Font = new Font("Georgia", 28F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMatchName.Location = new Point(30, 35);
            lblMatchName.Name = "lblMatchName";
            lblMatchName.Size = new Size(0, 65);
            lblMatchName.TabIndex = 0;
            // 
            // BrowseForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 237, 228);
            ClientSize = new Size(1428, 968);
            Controls.Add(pnlDetail);
            Controls.Add(pnlLeft);
            Controls.Add(pnlTopBar);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(26, 22, 18);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MaximumSize = new Size(1450, 1024);
            MinimumSize = new Size(1450, 1024);
            Name = "BrowseForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SkkillBarter - Browse Matches";
            Load += BrowseForm_Load;
            pnlTopBar.ResumeLayout(false);
            pnlTopBar.PerformLayout();
            pnlLeft.ResumeLayout(false);
            pnlDetail.ResumeLayout(false);
            pnlDetail.PerformLayout();
            pnlRequest.ResumeLayout(false);
            pnlRequest.PerformLayout();
            pnlProfileCard.ResumeLayout(false);
            pnlProfileCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTopBar;
        private Label lblFilter;
        private ComboBox cmbFilter;
        private Button btnRefresh;
        private Panel pnlLeft;
        private ListBox lstMatches;
        private Panel pnlDetail;
        private Panel pnlProfileCard;
        private Label lblMatchName;
        private Label lblMatchScore;
        private Label lblMatchRating;
        private Label lblTeachTitle;
        private Label lblMatchBio;
        private Label lblCreditsTitle;
        private Label lblMatchLearn;
        private Label lblLearnTitle;
        private Label lblMatchTeach;
        private Label lblMatchCredits;
        private Button btnRequest;
        private Panel pnlRequest;
        private Label lblTarget;
        private ComboBox cmbSkill;
        private Label lblNote;
        private Label lblLearn;
        private Button btnCancel;
        private TextBox txtNote;
        private Button btnSend;
    }
}