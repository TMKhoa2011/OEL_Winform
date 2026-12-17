using OEL_PMUD.BLL;
using OEL_PMUD.DTO;
using System;
using System.Linq;
using System.Windows.Forms;

namespace OEL_PMUD
{
    public partial class FormResult : Form
    {
        private readonly ResultBLL _resultBLL = new ResultBLL();

        public FormResult()
        {
            InitializeComponent();
            btnClose.Click += btnClose_Click;
            LoadStudentResults();
        }

        private void LoadStudentResults()
        {
            if (Session.CurrentUser == null)
            {
                MessageBox.Show("No active user session found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string currentUserId = (Session.CurrentUser.Id ?? string.Empty).Trim();
            string currentEmail = (Session.CurrentUser.Email ?? string.Empty).Trim();
            string currentFullName = (Session.CurrentUser.Fullname ?? string.Empty).Trim();

            this.Text = $"Exam Results - {Session.CurrentUser.Fullname}";

            try
            {
                var rawResults = _resultBLL.GetStudentResults(currentUserId, currentEmail, currentFullName);

                var results = rawResults
                    .Select((r, index) => new
                    {
                        No = index + 1,
                        ExamId = r.Examid,
                        Score = r.Score,
                        CorrectAnswers = r.Totalcorrect,
                        TimeSpent = FormatDuration(r.Timespentseconds),
                        SubmittedAt = r.Submittedat == default ? "" : r.Submittedat.ToString("dd/MM/yyyy HH:mm")
                    })
                    .ToList();

                dgvResults.DataSource = results;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading results: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string FormatDuration(int? seconds)
        {
            int totalSec = seconds ?? 0;
            int mins = totalSec / 60;
            int secs = totalSec % 60;
            return $"{mins:D2}:{secs:D2}";
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
