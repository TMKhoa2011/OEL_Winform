using OEL_PMUD.BLL;
using OEL_PMUD.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace OEL_PMUD
{
    public partial class FormAdminResult : Form
    {
        private readonly ResultBLL _resultBLL = new ResultBLL();

        private List<ResultRepository.StudentSummaryDTO> _students = new();
        private List<ResultRepository.ExamSummaryDTO> _exams = new();
        private List<ResultDto> _allResults = new();
        private List<ResultDto> _filteredResults = new();
        private List<StudentStatDto> _studentStats = new();
        private List<ResultDto> _selectedStudentHistory = new();
        private bool _isLoading = false;

        public FormAdminResult()
        {
            InitializeComponent();
            UiTheme.Apply(this);

            ConfigureThemeWidgets();

            this.Load += FormAdminResult_Load;
            btnApplyfilter.Click -= btnApplyfilter_Click;
            btnApplyfilter.Click += btnApplyfilter_Click;
            txtSearchstudent.TextChanged -= txtSearchstudent_TextChanged;
            txtSearchstudent.TextChanged += txtSearchstudent_TextChanged;
            dgvStudents.SelectionChanged -= dgvStudents_SelectionChanged;
            dgvStudents.SelectionChanged += dgvStudents_SelectionChanged;
        }

        private void ConfigureThemeWidgets()
        {
            pnlTopCard.BackColor = Color.White;
            pnlTopCard.Paint += (s, e) => DrawRoundedCard(e.Graphics, pnlTopCard.ClientRectangle, 14, Color.White, Color.FromArgb(241, 225, 225));

            StyleKpiCard(cardKpiStudents);
            StyleKpiCard(cardKpiAttempts);
            StyleKpiCard(cardKpiAvg);
            StyleKpiCard(cardKpiPass);

            btnBack.BackColor = Color.White;
            btnBack.ForeColor = UiTheme.Primary;
            btnBack.FlatAppearance.BorderColor = UiTheme.Primary;
            btnBack.FlatAppearance.BorderSize = 1;

            pnlTrendChart.BackColor = Color.White;
            pnlTrendChart.Paint += TrendChart_Paint;

            pnlStudentHistoryCard.BackColor = Color.White;
            pnlStudentHistoryCard.Paint += (s, e) => DrawRoundedCard(e.Graphics, pnlStudentHistoryCard.ClientRectangle, 12, Color.White, Color.FromArgb(241, 225, 225));
        }

        private static void StyleKpiCard(Panel panel)
        {
            panel.BackColor = Color.FromArgb(254, 242, 242);
            panel.Paint += (s, e) => DrawRoundedCard(e.Graphics, panel.ClientRectangle, 12, Color.FromArgb(254, 242, 242), Color.FromArgb(254, 226, 226));
        }

        private static void DrawRoundedCard(Graphics g, Rectangle bounds, int radius, Color fill, Color border)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, Math.Max(1, bounds.Width - 1), Math.Max(1, bounds.Height - 1));
            using var path = GetRoundedRectPath(rect, radius);
            using var brush = new SolidBrush(fill);
            using var pen = new Pen(border, 1);
            g.FillPath(brush, path);
            g.DrawPath(pen, path);
        }

        private static GraphicsPath GetRoundedRectPath(Rectangle rect, int radius)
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

        private void btnApplyfilter_Click(object? sender, EventArgs e) => ApplyFilter();
        private void txtSearchstudent_TextChanged(object? sender, EventArgs e) => FilterStudentGrid();

        private void FormAdminResult_Load(object? sender, EventArgs e) => LoadData();

        private void LoadData()
        {
            try
            {
                _isLoading = true;

                var dashboard = _resultBLL.GetAdminDashboardData();
                _exams = dashboard.Exams;
                _students = dashboard.Students;

                var studentMap = _students.ToDictionary(s => s.Id, s => s, StringComparer.OrdinalIgnoreCase);

                _allResults = dashboard.Results
                    .Select(r =>
                    {
                        studentMap.TryGetValue(r.Studentid, out var stu);
                        return new ResultDto
                        {
                            ResultId = r.Id,
                            StudentId = r.Studentid,
                            FullName = !string.IsNullOrWhiteSpace(r.StudentName)
                                ? r.StudentName
                                : (stu != null ? stu.FullName : r.Studentid),
                            Email = stu != null ? stu.Email : string.Empty,
                            ExamId = r.Examid,
                            ExamTitle = !string.IsNullOrWhiteSpace(r.ExamTitle) ? r.ExamTitle : $"Đề #{r.Examid}",
                            Score = r.Score,
                            TotalCorrect = r.Totalcorrect,
                            TimeSpentSeconds = r.Timespentseconds,
                            SubmittedAt = r.Submittedat
                        };
                    })
                    .OrderByDescending(x => x.SubmittedAt)
                    .ToList();

                var filterItems = _exams
                    .Select(e => new ExamFilterItem { ExamId = e.Id, Display = $"#{e.Id} - {e.Title}" })
                    .ToList();
                filterItems.Insert(0, new ExamFilterItem { ExamId = 0, Display = "-- Tất cả đề thi --" });

                cboExamfilter.DisplayMember = nameof(ExamFilterItem.Display);
                cboExamfilter.ValueMember = nameof(ExamFilterItem.ExamId);
                cboExamfilter.DataSource = filterItems;

                _isLoading = false;
                ApplyFilter();
            }
            catch (Exception ex)
            {
                _isLoading = false;
                MessageBox.Show($"Lỗi tải dữ liệu: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyFilter()
        {
            if (_isLoading) return;

            int selectedExamId = cboExamfilter.SelectedValue is int id ? id : 0;
            _filteredResults = selectedExamId > 0
                ? _allResults.Where(r => r.ExamId == selectedExamId).ToList()
                : _allResults.ToList();

            UpdateTopKpis();
            UpdateTab1Overview();
            BuildStudentStats();
            FilterStudentGrid();
        }

        private void UpdateTopKpis()
        {
            int totalStu = _students.Count;
            int testedStu = _filteredResults.Select(r => r.StudentId).Distinct().Count();
            int totalAttempts = _filteredResults.Count;
            double avgScore = totalAttempts > 0 ? _filteredResults.Average(r => r.Score) : 0;
            int passCount = _filteredResults.Count(r => r.Score >= 5.0);
            double passRate = totalAttempts > 0 ? (passCount * 100.0 / totalAttempts) : 0;

            lblKpistudents.Text = $"{testedStu} / {totalStu} HS";
            lblKpiattempts.Text = $"{totalAttempts} turn";
            lblKpiavgscore.Text = $"{avgScore:0.00}";
            lblKpipassrate.Text = $"{passRate:0.0}%";
        }

        private void UpdateTab1Overview()
        {
            var leaderboard = _filteredResults
                .GroupBy(r => new { r.StudentId, r.FullName })
                .Select(g => new
                {
                    g.Key.StudentId,
                    g.Key.FullName,
                    AttemptCount = g.Count(),
                    AvgScore = Math.Round(g.Average(x => x.Score), 2),
                    BestScore = g.Max(x => x.Score)
                })
                .OrderByDescending(x => x.AvgScore)
                .ThenByDescending(x => x.BestScore)
                .Select((x, idx) => new LeaderboardItem
                {
                    Rank = idx + 1,
                    StudentId = x.StudentId,
                    FullName = x.FullName,
                    Attempts = x.AttemptCount,
                    AvgScore = x.AvgScore,
                    BestScore = x.BestScore
                })
                .ToList();

            dgvLeaderboard.DataSource = null;
            dgvLeaderboard.DataSource = leaderboard;
            StyleGrid(dgvLeaderboard);
            if (dgvLeaderboard.Columns.Count > 0)
            {
                dgvLeaderboard.Columns[nameof(LeaderboardItem.Rank)].HeaderText = "Hạng";
                dgvLeaderboard.Columns[nameof(LeaderboardItem.StudentId)].HeaderText = "Mã HS";
                dgvLeaderboard.Columns[nameof(LeaderboardItem.FullName)].HeaderText = "Họ và tên";
                dgvLeaderboard.Columns[nameof(LeaderboardItem.Attempts)].HeaderText = "Số lượt";
                dgvLeaderboard.Columns[nameof(LeaderboardItem.AvgScore)].HeaderText = "Điểm TB";
                dgvLeaderboard.Columns[nameof(LeaderboardItem.BestScore)].HeaderText = "Cao nhất";
            }

            dgvRecentresults.DataSource = null;
            dgvRecentresults.DataSource = _filteredResults.Take(30).ToList();
            StyleGrid(dgvRecentresults);
            FormatResultGrid(dgvRecentresults, showStudent: true);
        }

        private void BuildStudentStats()
        {
            var grouped = _filteredResults
                .GroupBy(r => r.StudentId)
                .ToDictionary(g => g.Key, g => g.ToList());

            _studentStats = _students.Select(s =>
            {
                grouped.TryGetValue(s.Id, out var list);
                list ??= new List<ResultDto>();

                int count = list.Count;
                return new StudentStatDto
                {
                    StudentId = s.Id,
                    FullName = s.FullName,
                    Email = s.Email,
                    Attempts = count,
                    AvgScore = count > 0 ? Math.Round(list.Average(x => x.Score), 2) : 0,
                    BestScore = count > 0 ? list.Max(x => x.Score) : 0,
                    WorstScore = count > 0 ? list.Min(x => x.Score) : 0
                };
            }).ToList();
        }

        private void FilterStudentGrid()
        {
            string kw = txtSearchstudent.Text.Trim().ToLower();
            var list = string.IsNullOrWhiteSpace(kw)
                ? _studentStats
                : _studentStats.Where(s =>
                    s.StudentId.ToLower().Contains(kw) ||
                    s.FullName.ToLower().Contains(kw) ||
                    s.Email.ToLower().Contains(kw)).ToList();

            dgvStudents.DataSource = null;
            dgvStudents.DataSource = list;
            StyleGrid(dgvStudents);

            if (dgvStudents.Columns.Count > 0)
            {
                dgvStudents.Columns[nameof(StudentStatDto.StudentId)].HeaderText = "Mã HS";
                dgvStudents.Columns[nameof(StudentStatDto.FullName)].HeaderText = "Họ và tên";
                dgvStudents.Columns[nameof(StudentStatDto.Attempts)].HeaderText = "Lượt thi";
                dgvStudents.Columns[nameof(StudentStatDto.AvgScore)].HeaderText = "Điểm TB";
                dgvStudents.Columns[nameof(StudentStatDto.BestScore)].HeaderText = "Cao nhất";
                dgvStudents.Columns[nameof(StudentStatDto.Email)].Visible = false;
                dgvStudents.Columns[nameof(StudentStatDto.WorstScore)].Visible = false;
            }

            if (list.Count > 0)
                ShowStudentDetail(list[0]);
            else
                ClearStudentDetail();
        }

        private void dgvStudents_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow?.DataBoundItem is StudentStatDto stu)
            {
                ShowStudentDetail(stu);
            }
        }

        private void ShowStudentDetail(StudentStatDto stu)
        {
            lblStudentname.Text = $"{stu.FullName} ({stu.StudentId})";
            lblStudentattempts.Text = $"Attempts: {stu.Attempts}";
            lblStudentavg.Text = $"Avg: {stu.AvgScore:0.00}";
            lblStudentbest.Text = $"Best: {stu.BestScore:0.00}  (Lowest: {stu.WorstScore:0.00})";

            var orderedAsc = _filteredResults
                .Where(r => r.StudentId == stu.StudentId)
                .OrderBy(r => r.SubmittedAt)
                .ToList();

            _selectedStudentHistory = orderedAsc;
            pnlTrendChart.Invalidate();

            var historyDesc = orderedAsc.OrderByDescending(r => r.SubmittedAt).ToList();
            dgvStudenthistory.DataSource = null;
            dgvStudenthistory.DataSource = historyDesc;
            StyleGrid(dgvStudenthistory);
            FormatResultGrid(dgvStudenthistory, showStudent: false);
        }

        private void ClearStudentDetail()
        {
            lblStudentname.Text = "--";
            lblStudentattempts.Text = "Attempts: 0";
            lblStudentavg.Text = "Avg: 0.00";
            lblStudentbest.Text = "Best: 0.00";
            _selectedStudentHistory = new List<ResultDto>();
            dgvStudenthistory.DataSource = null;
            pnlTrendChart.Invalidate();
        }

        private void TrendChart_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            DrawRoundedCard(g, pnlTrendChart.ClientRectangle, 12, Color.White, Color.FromArgb(241, 225, 225));

            using var titleFont = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            using var titleBrush = new SolidBrush(UiTheme.Primary);
            g.DrawString("Tiến trình điểm theo lượt thi", titleFont, titleBrush, 18, 14);

            int left = 56, right = pnlTrendChart.Width - 24, top = 48, bottom = pnlTrendChart.Height - 36;
            int plotW = Math.Max(10, right - left);
            int plotH = Math.Max(10, bottom - top);

            double maxScale = _selectedStudentHistory.Count > 0 && _selectedStudentHistory.Max(x => x.Score) > 10
                ? 100.0
                : 10.0;

            using var gridPen = new Pen(Color.FromArgb(241, 245, 249), 1);
            using var axisFont = new Font("Segoe UI", 8.5F);
            using var axisBrush = new SolidBrush(UiTheme.TextMuted);

            for (int i = 0; i <= 4; i++)
            {
                float y = bottom - (plotH * i / 4f);
                g.DrawLine(gridPen, left, y, right, y);
                double val = maxScale * i / 4.0;
                g.DrawString(val.ToString("0"), axisFont, axisBrush, 12, y - 8);
            }

            if (_selectedStudentHistory.Count == 0)
            {
                g.DrawString("Chưa có lượt thi", axisFont, axisBrush, left + plotW / 2f - 40, top + plotH / 2f - 10);
                return;
            }

            var points = new PointF[_selectedStudentHistory.Count];
            for (int i = 0; i < _selectedStudentHistory.Count; i++)
            {
                float x = _selectedStudentHistory.Count == 1
                    ? left + plotW / 2f
                    : left + (plotW * i / (float)(_selectedStudentHistory.Count - 1));
                double clamped = Math.Max(0, Math.Min(maxScale, _selectedStudentHistory[i].Score));
                float y = bottom - (float)(clamped / maxScale * plotH);
                points[i] = new PointF(x, y);

                string label = $"Lượt {i + 1}";
                g.DrawString(label, axisFont, axisBrush, x - 18, bottom + 8);
            }

            if (points.Length >= 2)
            {
                using var linePen = new Pen(UiTheme.Primary, 2.5F);
                g.DrawLines(linePen, points);
            }

            using var dotBrush = new SolidBrush(UiTheme.PrimaryDark);
            foreach (var p in points)
            {
                g.FillEllipse(dotBrush, p.X - 4.5F, p.Y - 4.5F, 9F, 9F);
            }
        }

        private static void StyleGrid(DataGridView grid)
        {
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
        }

        private static void FormatResultGrid(DataGridView grid, bool showStudent)
        {
            if (grid.Columns.Count == 0) return;

            grid.Columns[nameof(ResultDto.ResultId)].HeaderText = "Mã KQ";
            grid.Columns[nameof(ResultDto.StudentId)].Visible = showStudent;
            grid.Columns[nameof(ResultDto.StudentId)].HeaderText = "Mã HS";
            grid.Columns[nameof(ResultDto.FullName)].Visible = showStudent;
            grid.Columns[nameof(ResultDto.FullName)].HeaderText = "Họ và tên";
            grid.Columns[nameof(ResultDto.Email)].Visible = false;
            grid.Columns[nameof(ResultDto.ExamId)].Visible = false;
            grid.Columns[nameof(ResultDto.ExamTitle)].HeaderText = "Đề thi";
            grid.Columns[nameof(ResultDto.Score)].HeaderText = "Điểm";
            grid.Columns[nameof(ResultDto.TotalCorrect)].HeaderText = "Số câu đúng";
            grid.Columns[nameof(ResultDto.TimeSpentSeconds)].HeaderText = "Thời gian (s)";
            grid.Columns[nameof(ResultDto.SubmittedAt)].HeaderText = "Ngày nộp";
            grid.Columns[nameof(ResultDto.SubmittedAt)].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        }

        private class ExamFilterItem
        {
            public int ExamId { get; set; }
            public string Display { get; set; } = string.Empty;
        }

        private class ResultDto
        {
            public int ResultId { get; set; }
            public string StudentId { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public int ExamId { get; set; }
            public string ExamTitle { get; set; } = string.Empty;
            public double Score { get; set; }
            public int TotalCorrect { get; set; }
            public int TimeSpentSeconds { get; set; }
            public DateTime SubmittedAt { get; set; }
        }

        private class LeaderboardItem
        {
            public int Rank { get; set; }
            public string StudentId { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
            public int Attempts { get; set; }
            public double AvgScore { get; set; }
            public double BestScore { get; set; }
        }

        private class StudentStatDto
        {
            public string StudentId { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public int Attempts { get; set; }
            public double AvgScore { get; set; }
            public double BestScore { get; set; }
            public double WorstScore { get; set; }
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
