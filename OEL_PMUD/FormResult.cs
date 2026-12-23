using OEL_PMUD.BLL;
using OEL_PMUD.DTO;
using OEL_PMUD.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OEL_PMUD
{
    public partial class FormResult : Form
    {
        private readonly ResultBLL _resultBLL = new ResultBLL();
        private readonly ResultApiClient _apiClient = new ResultApiClient();
        private readonly ExamGrpcClient _grpcClient = new ExamGrpcClient("https://localhost:7027");
        private bool _hasPingedApi;
        private bool _hasPingedGrpc;

        public FormResult()
        {
            InitializeComponent();

            UiTheme.OptOutButtonTheme(btnClose);
            UiTheme.Apply(this);

            ConfigureTheme();
            ConfigureGrid();

            btnClose.Click -= btnClose_Click;
            btnClose.Click += btnClose_Click;

            this.Shown -= FormResult_Shown;
            this.Shown += FormResult_Shown;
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

        private async void FormResult_Shown(object? sender, EventArgs e)
        {
            await LoadStudentResultsAsync();
        }

        private async Task LoadStudentResultsAsync()
        {
            if (Session.CurrentUser == null)
            {
                MessageBox.Show("No active user session found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string currentUserId = (Session.CurrentUser.Id ?? string.Empty).Trim();
            string currentEmail = (Session.CurrentUser.Email ?? string.Empty).Trim();
            string currentFullName = (Session.CurrentUser.Fullname ?? string.Empty).Trim();
            string queryKeyword = string.IsNullOrWhiteSpace(currentFullName) ? "Khoa" : currentFullName;

            if (!IsDisposed)
                this.Text = $"K A Taec - Exam Results ({Session.CurrentUser.Fullname})";

            await PingApiOnceAsync(queryKeyword);
            await PingGrpcOnceAsync(queryKeyword);

            try
            {
                string json = await _apiClient.GetStudentResultsJsonAsync(currentFullName);
                var apiRows = ParseApiRows(json);
                if (apiRows.Count > 0)
                {
                    if (!IsDisposed)
                        this.Text = $"K A Taec - Exam Results [SOA API] ({Session.CurrentUser.Fullname})";
                    BindResults(apiRows);
                    return;
                }
            }
            catch (HttpRequestException)
            {
                // API chưa bật -> fallback sang BLL nội bộ
            }
            catch (JsonException)
            {
                // JSON không khớp cấu trúc kết quả -> fallback sang BLL nội bộ
            }

            if (!IsDisposed)
                this.Text = $"K A Taec - Exam Results [Local Fallback] ({Session.CurrentUser.Fullname})";
            LoadLocalResults(currentUserId, currentEmail, currentFullName);
        }

        private async Task PingApiOnceAsync(string name)
        {
            if (_hasPingedApi) return;
            _hasPingedApi = true;

            try
            {
                string msg = await _apiClient.PingAsync(name);
                MessageBox.Show(msg, "SOA Connected", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                // Bỏ qua nếu API đang tắt để vẫn mở form mượt
            }
        }

        private async Task PingGrpcOnceAsync(string keyword)
        {
            if (_hasPingedGrpc) return;
            _hasPingedGrpc = true;

            try
            {
                var reply = await _grpcClient.GetSummaryAsync(keyword);
                MessageBox.Show(
                    $"{reply.Message} (TotalRecords: {reply.TotalRecords})",
                    "gRPC Connected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch
            {
                // Bỏ qua nếu gRPC service đang tắt để vẫn chạy SOA / Local Fallback
            }
        }

        private List<ResultRow> ParseApiRows(string json)
        {
            var list = new List<ResultRow>();
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Array) return list;

            int index = 0;
            foreach (var item in doc.RootElement.EnumerateArray())
            {
                if (!TryGetPropertyCaseInsensitive(item, "examid", out var examProp) &&
                    !TryGetPropertyCaseInsensitive(item, "score", out _))
                {
                    continue;
                }

                index++;
                int? timeSec = null;
                if (TryGetPropertyCaseInsensitive(item, "timespentseconds", out var timeProp))
                {
                    if (timeProp.ValueKind == JsonValueKind.Number && timeProp.TryGetInt32(out int parsedSec))
                        timeSec = parsedSec;
                    else if (timeProp.ValueKind == JsonValueKind.String && int.TryParse(timeProp.GetString(), out int strSec))
                        timeSec = strSec;
                }

                DateTime submittedAt = default;
                if (TryGetPropertyCaseInsensitive(item, "submittedat", out var subProp) &&
                    subProp.ValueKind == JsonValueKind.String)
                {
                    DateTime.TryParse(subProp.GetString(), out submittedAt);
                }

                double score = ParseDoubleElement(item, "score");
                int correctAnswers = ParseIntElement(item, "totalcorrect");

                list.Add(new ResultRow
                {
                    No = index,
                    ExamId = examProp.ValueKind == JsonValueKind.Undefined ? string.Empty : examProp.ToString(),
                    Score = score,
                    CorrectAnswers = correctAnswers,
                    TimeSpent = FormatDuration(timeSec),
                    SubmittedAt = submittedAt == default ? "" : submittedAt.ToString("dd/MM/yyyy HH:mm")
                });
            }

            return list;
        }

        private static double ParseDoubleElement(JsonElement element, string propertyName)
        {
            if (!TryGetPropertyCaseInsensitive(element, propertyName, out var prop))
                return 0;

            if (prop.ValueKind == JsonValueKind.Number && prop.TryGetDouble(out double d))
                return d;
            if (prop.ValueKind == JsonValueKind.String && double.TryParse(prop.GetString(), out double sd))
                return sd;

            return 0;
        }

        private static int ParseIntElement(JsonElement element, string propertyName)
        {
            if (!TryGetPropertyCaseInsensitive(element, propertyName, out var prop))
                return 0;

            if (prop.ValueKind == JsonValueKind.Number)
            {
                if (prop.TryGetInt32(out int i)) return i;
                if (prop.TryGetDouble(out double d)) return (int)Math.Round(d);
            }
            else if (prop.ValueKind == JsonValueKind.String)
            {
                if (int.TryParse(prop.GetString(), out int i)) return i;
                if (double.TryParse(prop.GetString(), out double d)) return (int)Math.Round(d);
            }

            return 0;
        }

        private static bool TryGetPropertyCaseInsensitive(JsonElement element, string name, out JsonElement value)
        {
            foreach (var prop in element.EnumerateObject())
            {
                if (string.Equals(prop.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    value = prop.Value;
                    return true;
                }
            }
            value = default;
            return false;
        }

        private void LoadLocalResults(string currentUserId, string currentEmail, string currentFullName)
        {
            try
            {
                var rawResults = _resultBLL.GetStudentResults(currentUserId, currentEmail, currentFullName);

                var results = rawResults
                    .Select((r, index) => new ResultRow
                    {
                        No = index + 1,
                        ExamId = r.Examid.ToString(),
                        Score = r.Score,
                        CorrectAnswers = r.Totalcorrect,
                        TimeSpent = FormatDuration(r.Timespentseconds),
                        SubmittedAt = r.Submittedat == default ? "" : r.Submittedat.ToString("dd/MM/yyyy HH:mm")
                    })
                    .ToList();

                BindResults(results);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading results: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindResults(List<ResultRow> results)
        {
            dgvResults.DataSource = results;

            if (dgvResults.Columns["No"] is { } colNo)
            {
                colNo.HeaderText = "#";
                colNo.FillWeight = 10;
            }
            if (dgvResults.Columns["ExamId"] is { } colExam)
            {
                colExam.HeaderText = "Exam";
                colExam.FillWeight = 30;
            }
            if (dgvResults.Columns["Score"] is { } colScore)
            {
                colScore.HeaderText = "Score";
                colScore.FillWeight = 15;
                colScore.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            }
            if (dgvResults.Columns["CorrectAnswers"] is { } colCorrect)
            {
                colCorrect.HeaderText = "Correct";
                colCorrect.FillWeight = 15;
            }
            if (dgvResults.Columns["TimeSpent"] is { } colTime)
            {
                colTime.HeaderText = "Time Spent";
                colTime.FillWeight = 15;
            }
            if (dgvResults.Columns["SubmittedAt"] is { } colSubmitted)
            {
                colSubmitted.HeaderText = "Submitted At";
                colSubmitted.FillWeight = 22;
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

        private sealed class ResultRow
        {
            public int No { get; set; }
            public string ExamId { get; set; } = string.Empty;
            public double Score { get; set; }
            public int CorrectAnswers { get; set; }
            public string TimeSpent { get; set; } = string.Empty;
            public string SubmittedAt { get; set; } = string.Empty;
        }
    }
}
