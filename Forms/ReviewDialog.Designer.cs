namespace SkillBarter.Forms
{
    partial class ReviewDialog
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
            lblPrompt = new Label();
            lblStars = new Label();
            numStars = new NumericUpDown();
            lblComment = new Label();
            txtComment = new TextBox();
            btnSubmit = new Button();
            btnSkip = new Button();
            ((System.ComponentModel.ISupportInitialize)numStars).BeginInit();
            SuspendLayout();
            // 
            // lblPrompt
            // 
            lblPrompt.AutoSize = true;
            lblPrompt.BackColor = Color.Transparent;
            lblPrompt.Font = new Font("Georgia", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPrompt.Location = new Point(0, 30);
            lblPrompt.Name = "lblPrompt";
            lblPrompt.Size = new Size(547, 41);
            lblPrompt.TabIndex = 0;
            lblPrompt.Text = "Rate your completed session";
            lblPrompt.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblStars
            // 
            lblStars.BackColor = Color.Transparent;
            lblStars.Font = new Font("Consolas", 11F, FontStyle.Bold);
            lblStars.ForeColor = Color.FromArgb(90, 80, 70);
            lblStars.Location = new Point(1, 95);
            lblStars.Name = "lblStars";
            lblStars.Size = new Size(546, 30);
            lblStars.TabIndex = 1;
            lblStars.Text = "Rating (1-5)";
            lblStars.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // numStars
            // 
            numStars.BackColor = Color.White;
            numStars.BorderStyle = BorderStyle.FixedSingle;
            numStars.Font = new Font("Segoe UI", 12F);
            numStars.ForeColor = Color.FromArgb(26, 22, 18);
            numStars.Location = new Point(200, 134);
            numStars.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            numStars.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numStars.Name = "numStars";
            numStars.Size = new Size(140, 39);
            numStars.TabIndex = 2;
            numStars.TextAlign = HorizontalAlignment.Center;
            numStars.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // lblComment
            // 
            lblComment.AutoSize = true;
            lblComment.BackColor = Color.Transparent;
            lblComment.Font = new Font("Consolas", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblComment.ForeColor = Color.FromArgb(90, 80, 70);
            lblComment.Location = new Point(40, 190);
            lblComment.Name = "lblComment";
            lblComment.Size = new Size(312, 26);
            lblComment.TabIndex = 3;
            lblComment.Text = "Review Comment (Optional)";
            // 
            // txtComment
            // 
            txtComment.AcceptsReturn = true;
            txtComment.BorderStyle = BorderStyle.FixedSingle;
            txtComment.Font = new Font("Segoe UI", 11F);
            txtComment.Location = new Point(40, 225);
            txtComment.Multiline = true;
            txtComment.Name = "txtComment";
            txtComment.ScrollBars = ScrollBars.Vertical;
            txtComment.Size = new Size(474, 90);
            txtComment.TabIndex = 4;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.FromArgb(45, 125, 110);
            btnSubmit.Cursor = Cursors.Hand;
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.FlatAppearance.MouseDownBackColor = Color.FromArgb(45, 125, 110);
            btnSubmit.FlatAppearance.MouseOverBackColor = Color.FromArgb(74, 170, 150);
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSubmit.ForeColor = Color.White;
            btnSubmit.Location = new Point(260, 340);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(180, 50);
            btnSubmit.TabIndex = 5;
            btnSubmit.Text = "Submit Review";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // btnSkip
            // 
            btnSkip.Cursor = Cursors.Hand;
            btnSkip.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 235, 235);
            btnSkip.FlatStyle = FlatStyle.Flat;
            btnSkip.Font = new Font("Segoe UI", 11F);
            btnSkip.Location = new Point(140, 340);
            btnSkip.Name = "btnSkip";
            btnSkip.Size = new Size(100, 50);
            btnSkip.TabIndex = 6;
            btnSkip.Text = "Skip";
            btnSkip.UseVisualStyleBackColor = true;
            btnSkip.Click += btnSkip_Click;
            // 
            // ReviewDialog
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 248, 243);
            ClientSize = new Size(548, 419);
            Controls.Add(btnSkip);
            Controls.Add(btnSubmit);
            Controls.Add(txtComment);
            Controls.Add(lblComment);
            Controls.Add(numStars);
            Controls.Add(lblStars);
            Controls.Add(lblPrompt);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(26, 22, 18);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ReviewDialog";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Leave a Review";
            ((System.ComponentModel.ISupportInitialize)numStars).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPrompt;
        private Label lblStars;
        private NumericUpDown numStars;
        private Label lblComment;
        private TextBox txtComment;
        private Button btnSubmit;
        private Button btnSkip;
    }
}