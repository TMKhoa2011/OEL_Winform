using OEL_PMUD.Models.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace OEL_PMUD
{
    public partial class FormResult : Form
    {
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
                using (var db = new Appdbcontext())
                {
                    // Đảm bảo dữ liệu 20 học sinh mẫu STU01-STU20 đã được seed nếu bảng còn trống
                    OelSampleData.EnsureSeededToDatabase(db);

                    // Tìm mọi Studentid tương ứng với tài khoản đang đăng nhập (khớp Id, Email hoặc Fullname)
                    var matchedStudentIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    if (!string.IsNullOrWhiteSpace(currentUserId))
                    {
                        matchedStudentIds.Add(currentUserId);
                    }

                    var matchedUsers = db.Users
                        .Where(u =>
                            (!string.IsNullOrWhiteSpace(currentUserId) && u.Id == currentUserId) ||
                            (!string.IsNullOrWhiteSpace(currentEmail) && u.Email == currentEmail) ||
                            (!string.IsNullOrWhiteSpace(currentFullName) && u.Fullname == currentFullName))
                        .Select(u => u.Id)
                        .ToList();

                    foreach (var id in matchedUsers)
                    {
                        if (!string.IsNullOrWhiteSpace(id))
                        {
                            matchedStudentIds.Add(id.Trim());
                        }
                    }

                    var results = db.StudentResults
                        .Where(r => r.Studentid != null && matchedStudentIds.Contains(r.Studentid.Trim()))
                        .OrderByDescending(r => r.Submittedat)
                        .ToList()
                        .Select((r, index) => new
                        {
                            No = index + 1,
                            ExamId = r.Examid,
                            Score = r.Score,
                            CorrectAnswers = r.Totalcorrect,
                            TimeSpent = FormatDuration(r.Timespentseconds),
                            SubmittedAt = r.Submittedat.ToString("dd/MM/yyyy HH:mm") ?? ""
                        })
                        .ToList();

                    dgvResults.DataSource = results;
                }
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}