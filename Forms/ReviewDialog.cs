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
    public partial class ReviewDialog : Form
    {

        private readonly ReviewService _reviews;
        private readonly int _sessionId, _reviewerId, _revieweeId;

        public ReviewDialog(int sessionId, int reviewerId,
        int revieweeId, ReviewService reviews)
        {
            InitializeComponent();
            _sessionId = sessionId;
            _reviewerId = reviewerId;
            _revieweeId = revieweeId;
            _reviews = reviews;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            int stars = (int)numStars.Value;
            _reviews.SubmitReview(
                _sessionId, _reviewerId, _revieweeId,
                stars, txtComment.Text.Trim());

            MessageBox.Show("Review submitted!", "Done",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnSkip_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}