using OEL_PMUD.BLL;
using OEL_PMUD.DTO;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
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

            UiTheme.OptOutButtonTheme(btnClose);
            UiTheme.Apply(this);

            ConfigureTheme();
            ConfigureGrid();

            btnClose.Click -= btnClose_Click;
            btnClose.Click += btnClose_Click;
            LoadStudentResults();
        }

        private void ConfigureTheme()
        {
            this.BackColor = Color.FromArgb(249, 243, 243);

            pnlBanner.BackColor = Color.Transparent;
            pnlBanner.Paint -= Banner_Paint;
            pnlBanner.Paint += Banner_Paint;

            pnlGridCard.BackColor = Color.White;
            pnlGridCard.Paint -= GridCard_Paint;
            pnlGridCard.Paint += GridCard_Paint;

            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.BackColor = UiTheme.PrimaryDark;
            btnClose.ForeColor = Color.White;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Resize -= CloseButton_Resize;
            btnClose.Resize += CloseButton_Resize;
            CloseButton_Resize(btnClose, EventArgs.Empty);
        }

        private void Banner_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, pnlBanner.Width - 1, pnlBanner.Height - 1);
            using var path = CreateRoundedPath(rect, 16);
            using var brush = new LinearGradientBrush(
                rect,
                UiTheme.PrimaryDark,
                Color.FromArgb(200, 29, 37),
                LinearGradientMode.Horizontal);
            e.Graphics.FillPath(brush, path);
        }

        private void GridCard_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, pnlGridCard.Width - 1, pnlGridCard.Height - 1);
            using var path = CreateRoundedPath(rect, 14);
            using var fill = new SolidBrush(Color.White);
            using var pen = new Pen(Color.FromArgb(236, 224, 224), 1F);
            e.Graphics.FillPath(fill, path);
            e.Graphics.DrawPath(pen, path);
        }

        private static void CloseButton_Resize(object? sender, EventArgs e)
        {
            if (sender is not Button btn || btn.Width <= 0 || btn.Height <= 0) return;
            using var path = CreateRoundedPath(new Rectangle(0, 0, btn.Width, btn.Height), 12);
            btn.Region = new Region(path);
        }

        private void ConfigureGrid()
        {
            dgvResults.BackgroundColor = Color.White;
            dgvResults.EnableHeadersVisualStyles = false;
            dgvResults.GridColor = Color.FromArgb(242, 232, 232);
            dgvResults.RowTemplate.Height = 44;
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvResults.ColumnHeadersDefaultCellStyle.BackColor = UiTheme.PrimaryDark;
            dgvResults.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvResults.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvResults.ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 10, 12, 10);
            dgvResults.ColumnHeadersHeight = 48;

            dgvResults.DefaultCellStyle.BackColor = Color.White;
            dgvResults.DefaultCellStyle.ForeColor = UiTheme.TextDark;
            dgvResults.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvResults.DefaultCellStyle.Padding = new Padding(12, 6, 12, 6);
            dgvResults.DefaultCellStyle.SelectionBackColor = Color.FromArgb(252, 232, 232);
            dgvResults.DefaultCellStyle.SelectionForeColor = UiTheme.TextDark;

            dgvResults.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(253, 245, 245);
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

            this.Text = $"K A Taec - Exam Results ({Session.CurrentUser.Fullname})";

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

                if (dgvResults.Columns["No"] != null)
                {
                    dgvResults.Columns["No"].HeaderText = "#";
                    dgvResults.Columns["No"].FillWeight = 10;
                }
                if (dgvResults.Columns["ExamId"] != null)
                {
                    dgvResults.Columns["ExamId"].HeaderText = "Exam";
                    dgvResults.Columns["ExamId"].FillWeight = 30;
                }
                if (dgvResults.Columns["Score"] != null)
                {
                    dgvResults.Columns["Score"].HeaderText = "Score";
                    dgvResults.Columns["Score"].FillWeight = 15;
                    dgvResults.Columns["Score"].DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                }
                if (dgvResults.Columns["CorrectAnswers"] != null)
                {
                    dgvResults.Columns["CorrectAnswers"].HeaderText = "Correct";
                    dgvResults.Columns["CorrectAnswers"].FillWeight = 15;
                }
                if (dgvResults.Columns["TimeSpent"] != null)
                {
                    dgvResults.Columns["TimeSpent"].HeaderText = "Time Spent";
                    dgvResults.Columns["TimeSpent"].FillWeight = 15;
                }
                if (dgvResults.Columns["SubmittedAt"] != null)
                {
                    dgvResults.Columns["SubmittedAt"].HeaderText = "Submitted At";
                    dgvResults.Columns["SubmittedAt"].FillWeight = 22;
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

        private static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
