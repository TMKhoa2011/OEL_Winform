using OEL_PMUD.BLL;
using OEL_PMUD.DTO;
using OEL_PMUD.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace OEL_PMUD
{
    public partial class FormQuiz : Form
    {
        private readonly QuizBLL _quizBLL = new QuizBLL();
        private readonly List<Button> _questionMapButtons = new();

        private List<Question> _questions = new List<Question>();
        private int _currentIndex = 0;
        private Dictionary<int, string> _studentAnswers = new Dictionary<int, string>();
        private System.Windows.Forms.Timer _quizTimer = null!;
        private int _totalExamSeconds = 3600;
        private int _timeLeftSeconds = 3600;
        private int? _activeExamId = null;
        private bool _isSyncingJumpCombo = false;

        public FormQuiz()
        {
            InitializeComponent();

            UiTheme.OptOutButtonTheme(btnMyresults);
            UiTheme.OptOutButtonTheme(btnStartquiz);
            UiTheme.OptOutButtonTheme(btnPrevious);
            UiTheme.OptOutButtonTheme(btnNext);
            UiTheme.OptOutButtonTheme(btnSubmitexam);
            UiTheme.Apply(this);

            ConfigureQuizTheme();

            if (Session.CurrentUser != null)
            {
                this.Text = $"K A Taec - FormQuiz ({Session.CurrentUser.Fullname})";
            }

            ConfigureComboBoxNoBlueHighlight(cbSelecttopicc);
            ConfigureComboBoxNoBlueHighlight(cboQuestionJump);

            LoadSelectionList();
            SetupTimer();

            btnStartquiz.Click += btnStartquiz_Click;
            btnPrevious.Click += btnPrevious_Click;
            btnNext.Click += btnNext_Click;
            btnSubmitexam.Click += btnSubmitexam_Click;
            cboQuestionJump.SelectedIndexChanged += cboQuestionJump_SelectedIndexChanged;
            this.FormClosing += FormQuiz_FormClosing;

            btnMyresults.Click -= btnMyresults_Click;
            btnMyresults.Click += btnMyresults_Click;

            var myResultsAlt = this.Controls.Find("btnMyResults", true).FirstOrDefault() as Button;
            if (myResultsAlt != null && !ReferenceEquals(myResultsAlt, btnMyresults))
            {
                UiTheme.OptOutButtonTheme(myResultsAlt);
                myResultsAlt.Click -= btnMyresults_Click;
                myResultsAlt.Click += btnMyresults_Click;
            }

            btnNext.Enabled = false;
            btnPrevious.Enabled = false;
            btnSubmitexam.Enabled = false;
        }

        private void ConfigureComboBoxNoBlueHighlight(ComboBox cb)
        {
            cb.DropDownStyle = ComboBoxStyle.DropDownList;
            cb.DrawMode = DrawMode.OwnerDrawFixed;
            cb.ItemHeight = 26;
            cb.BackColor = Color.White;
            cb.ForeColor = UiTheme.TextDark;

            cb.DrawItem -= ComboBox_DrawItem;
            cb.DrawItem += ComboBox_DrawItem;
        }

        private void ComboBox_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (sender is not ComboBox cb || e.Index < 0) return;

            bool isDropdownOpenItem = (e.State & DrawItemState.ComboBoxEdit) != DrawItemState.ComboBoxEdit;
            bool isSelectedInList = isDropdownOpenItem && (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            Color bgColor = isSelectedInList
                ? Color.FromArgb(254, 242, 242)   // Hồng nhạt khi rê chuột trong danh sách xổ xuống
                : Color.White;                    // Luôn nền trắng trên ô đang hiển thị (không bao giờ tô xanh)

            Color textColor = isSelectedInList
                ? UiTheme.Primary
                : UiTheme.TextDark;

            using var bgBrush = new SolidBrush(bgColor);
            e.Graphics.FillRectangle(bgBrush, e.Bounds);

            string text = cb.GetItemText(cb.Items[e.Index]);
            TextRenderer.DrawText(
                e.Graphics,
                text,
                cb.Font,
                new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 10, e.Bounds.Height),
                textColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (this.ActiveControl == cbSelecttopicc)
            {
                this.ActiveControl = null;
            }
        }

        private void ConfigureQuizTheme()
        {
            this.BackColor = UiTheme.BgMain;
            pnlBody.BackColor = UiTheme.BgMain;
            pnlNavigator.BackColor = Color.White;

            pnlTopBar.Paint -= TopBar_Paint;
            pnlTopBar.Paint += TopBar_Paint;

            pnlTimerPill.Paint -= TimerPill_Paint;
            pnlTimerPill.Paint += TimerPill_Paint;

            pnlQuestionCard.BackColor = Color.White;
            pnlQuestionCard.Paint -= QuestionCard_Paint;
            pnlQuestionCard.Paint += QuestionCard_Paint;

            pnlLegend.Paint -= Legend_Paint;
            pnlLegend.Paint += Legend_Paint;

            // My Results giống hệt Start Quiz
            StyleHeaderButton(btnMyresults, outline: false);
            StyleHeaderButton(btnStartquiz, outline: false);
            StyleNavButton(btnPrevious);
            StyleNavButton(btnNext);
            StyleSubmitButton(btnSubmitexam);

            pnlBottomBar.Resize -= PnlBottomBar_Resize;
            pnlBottomBar.Resize += PnlBottomBar_Resize;
            SyncBottomBarLayout();

            pnlOptionscontainer.Resize -= PnlOptionscontainer_Resize;
            pnlOptionscontainer.Resize += PnlOptionscontainer_Resize;
        }

        private void PnlBottomBar_Resize(object? sender, EventArgs e) => SyncBottomBarLayout();

        private void SyncBottomBarLayout()
        {
            btnPrevious.Location = new Point(0, 6);
            btnNext.Location = new Point(btnPrevious.Right + 12, 6);
            btnSubmitexam.Location = new Point(
                Math.Max(btnNext.Right + 16, pnlBottomBar.ClientSize.Width - btnSubmitexam.Width),
                4);
        }

        private void PnlOptionscontainer_Resize(object? sender, EventArgs e)
        {
            int targetWidth = Math.Max(260, pnlOptionscontainer.ClientSize.Width - 8);
            foreach (Control ctrl in pnlOptionscontainer.Controls)
            {
                if (ctrl is Panel card)
                {
                    card.Width = targetWidth;
                    card.Invalidate();
                }
                else if (ctrl is TextBox txt)
                {
                    txt.Width = Math.Max(260, pnlOptionscontainer.ClientSize.Width - 16);
                }
            }
        }

        private void TopBar_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var brush = new LinearGradientBrush(
                pnlTopBar.ClientRectangle,
                UiTheme.PrimaryDark,
                UiTheme.Primary,
                LinearGradientMode.Horizontal);
            e.Graphics.FillRectangle(brush, pnlTopBar.ClientRectangle);
        }

        private void TimerPill_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, pnlTimerPill.Width - 1, pnlTimerPill.Height - 1);
            using var path = CreateRoundedPath(rect, 22);
            using var fill = new SolidBrush(Color.White);
            e.Graphics.FillPath(fill, path);
        }

        private void QuestionCard_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, pnlQuestionCard.Width - 1, pnlQuestionCard.Height - 1);
            using var path = CreateRoundedPath(rect, 14);
            using var fill = new SolidBrush(Color.White);
            using var pen = new Pen(Color.FromArgb(236, 224, 224), 1F);
            e.Graphics.FillPath(fill, path);
            e.Graphics.DrawPath(pen, path);
        }

        private void Legend_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var font = new Font("Segoe UI", 9F);
            using var textBrush = new SolidBrush(UiTheme.TextDark);

            using (var p = CreateRoundedPath(new Rectangle(4, 6, 18, 18), 4))
            using (var b = new SolidBrush(UiTheme.Primary))
                e.Graphics.FillPath(b, p);
            e.Graphics.DrawString("Đã trả lời", font, textBrush, 30, 7);

            using (var p = CreateRoundedPath(new Rectangle(4, 36, 18, 18), 4))
            using (var b = new SolidBrush(Color.White))
            using (var pen = new Pen(Color.FromArgb(215, 205, 205), 1.2F))
            {
                e.Graphics.FillPath(b, p);
                e.Graphics.DrawPath(pen, p);
            }
            e.Graphics.DrawString("Chưa trả lời", font, textBrush, 30, 37);

            using (var p = CreateRoundedPath(new Rectangle(4, 66, 18, 18), 4))
            using (var b = new SolidBrush(Color.FromArgb(254, 242, 242)))
            using (var pen = new Pen(UiTheme.Primary, 2F))
            {
                e.Graphics.FillPath(b, p);
                e.Graphics.DrawPath(pen, p);
            }
            e.Graphics.DrawString("Câu hiện tại", font, textBrush, 30, 67);
        }

        private static void StyleHeaderButton(Button btn, bool outline)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            if (outline)
            {
                btn.BackColor = Color.FromArgb(127, 29, 29);
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
            }
            else
            {
                btn.BackColor = Color.FromArgb(220, 38, 38);
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderSize = 0;
            }
            btn.Resize -= ButtonRegion_Resize;
            btn.Resize += ButtonRegion_Resize;
            ApplyRegion(btn, 12);
        }

        private static void StyleNavButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = UiTheme.Primary;
            btn.BackColor = Color.White;
            btn.ForeColor = UiTheme.Primary;
            btn.Cursor = Cursors.Hand;
            btn.Resize -= ButtonRegion_Resize;
            btn.Resize += ButtonRegion_Resize;
            ApplyRegion(btn, 12);
        }

        private static void StyleSubmitButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = UiTheme.PrimaryDark;
            btn.ForeColor = Color.White;
            btn.Cursor = Cursors.Hand;
            btn.Resize -= ButtonRegion_Resize;
            btn.Resize += ButtonRegion_Resize;
            ApplyRegion(btn, 12);
        }

        private static void ButtonRegion_Resize(object? sender, EventArgs e)
        {
            if (sender is Control c) ApplyRegion(c, 12);
        }

        private static void ApplyRegion(Control c, int radius)
        {
            if (c.Width <= 0 || c.Height <= 0) return;
            using var path = CreateRoundedPath(new Rectangle(0, 0, c.Width, c.Height), radius);
            c.Region = new Region(path);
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

        private void LoadSelectionList()
        {
            try
            {
                var items = _quizBLL.GetQuizSelectionItems();
                cbSelecttopicc.DataSource = null;
                cbSelecttopicc.DataSource = items;
                cbSelecttopicc.DisplayMember = nameof(QuizSelectionItemDTO.DisplayText);
                cbSelecttopicc.SelectedIndex = items.Count > 0 ? 0 : -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading exams and topics: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupTimer()
        {
            _quizTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            _quizTimer.Tick += QuizTimer_Tick;
        }

        private void btnStartquiz_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cbSelecttopicc.SelectedItem is not QuizSelectionItemDTO selectedItem)
                {
                    MessageBox.Show("Please select an exam or a topic to start the quiz!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                lblExamTitle.Text = selectedItem.DisplayText;

                if (selectedItem.Kind == QuizSelectionKind.Exam)
                {
                    _activeExamId = selectedItem.Id;
                    _totalExamSeconds = selectedItem.DurationMinutes * 60;
                    _questions = _quizBLL.LoadQuestionsForExam(selectedItem.Id);
                }
                else
                {
                    _activeExamId = null;
                    _totalExamSeconds = 3600;
                    _questions = _quizBLL.LoadQuestionsForTopic(selectedItem.Id);
                }

                if (_questions.Count == 0)
                {
                    MessageBox.Show("No questions available for this selection yet!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _currentIndex = 0;
                _studentAnswers.Clear();
                _timeLeftSeconds = _totalExamSeconds;
                UpdateTimerLabel();
                _quizTimer.Start();

                BuildQuestionNavigator();

                cbSelecttopicc.Enabled = false;
                btnStartquiz.Enabled = false;
                btnNext.Enabled = true;
                btnSubmitexam.Enabled = true;

                DisplayCurrentQuestion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error starting quiz: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BuildQuestionNavigator()
        {
            flpQuestionMap.Controls.Clear();
            _questionMapButtons.Clear();

            _isSyncingJumpCombo = true;
            cboQuestionJump.Items.Clear();
            for (int i = 0; i < _questions.Count; i++)
            {
                cboQuestionJump.Items.Add($"Câu {i + 1}");

                int index = i;
                var btn = new Button
                {
                    Text = (i + 1).ToString(),
                    Size = new Size(44, 42),
                    Margin = new Padding(0, 0, 8, 8),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btn.Click += (s, e) =>
                {
                    _currentIndex = index;
                    DisplayCurrentQuestion();
                };
                _questionMapButtons.Add(btn);
                flpQuestionMap.Controls.Add(btn);
            }
            _isSyncingJumpCombo = false;
        }

        private void RefreshQuestionNavigatorStates()
        {
            for (int i = 0; i < _questionMapButtons.Count && i < _questions.Count; i++)
            {
                var btn = _questionMapButtons[i];
                var q = _questions[i];
                bool answered = _studentAnswers.TryGetValue(q.Id, out string? ans) && !string.IsNullOrWhiteSpace(ans);
                bool current = i == _currentIndex;

                if (answered)
                {
                    btn.BackColor = UiTheme.Primary;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.BorderSize = current ? 2 : 0;
                    btn.FlatAppearance.BorderColor = Color.White;
                }
                else if (current)
                {
                    btn.BackColor = Color.FromArgb(254, 242, 242);
                    btn.ForeColor = UiTheme.Primary;
                    btn.FlatAppearance.BorderSize = 2;
                    btn.FlatAppearance.BorderColor = UiTheme.Primary;
                }
                else
                {
                    btn.BackColor = Color.White;
                    btn.ForeColor = UiTheme.TextDark;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = Color.FromArgb(215, 205, 205);
                }

                ApplyRegion(btn, 10);
            }

            if (cboQuestionJump.Items.Count > _currentIndex && _currentIndex >= 0)
            {
                _isSyncingJumpCombo = true;
                cboQuestionJump.SelectedIndex = _currentIndex;
                _isSyncingJumpCombo = false;
            }
        }

        private void cboQuestionJump_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isSyncingJumpCombo) return;
            if (cboQuestionJump.SelectedIndex >= 0 && cboQuestionJump.SelectedIndex < _questions.Count)
            {
                _currentIndex = cboQuestionJump.SelectedIndex;
                DisplayCurrentQuestion();
            }
        }

        private void DisplayCurrentQuestion()
        {
            if (_questions.Count == 0) return;

            var q = _questions[_currentIndex];
            lblQuestionnumber.Text = $"Question {_currentIndex + 1} of {_questions.Count}";
            lblQuestionTag.Text = $"QUESTION {_currentIndex + 1}";
            lblQuestioncontent.Text = q.Content;

            pnlOptionscontainer.Controls.Clear();

            string qType = q.Questiontype?.Trim().ToLower() ?? "";
            int cardWidth = Math.Max(260, pnlOptionscontainer.ClientSize.Width - 8);

            if (qType.Contains("true") || qType.Contains("false") || qType.Contains("multiple"))
            {
                int yOffset = 0;
                foreach (var opt in q.Options)
                {
                    bool isSelected = _studentAnswers.TryGetValue(q.Id, out string? saved) && saved == opt.Optiontext;

                    var card = new Panel
                    {
                        Height = 56,
                        Width = cardWidth,
                        Location = new Point(0, yOffset),
                        BackColor = isSelected ? Color.FromArgb(254, 242, 242) : Color.White,
                        Cursor = Cursors.Hand
                    };

                    var rb = new RadioButton
                    {
                        Text = opt.Optiontext,
                        Location = new Point(18, 14),
                        AutoSize = true,
                        Font = new Font("Segoe UI", 10.5F, isSelected ? FontStyle.Bold : FontStyle.Regular),
                        ForeColor = UiTheme.TextDark,
                        BackColor = Color.Transparent,
                        Checked = isSelected
                    };

                    void SelectOption()
                    {
                        _studentAnswers[q.Id] = opt.Optiontext;
                        foreach (Control ctrl in pnlOptionscontainer.Controls)
                        {
                            if (ctrl is Panel p)
                            {
                                bool active = p == card;
                                p.BackColor = active ? Color.FromArgb(254, 242, 242) : Color.White;
                                foreach (var r in p.Controls.OfType<RadioButton>())
                                {
                                    r.Checked = active;
                                    r.Font = new Font("Segoe UI", 10.5F, active ? FontStyle.Bold : FontStyle.Regular);
                                }
                                p.Invalidate();
                            }
                        }
                        RefreshQuestionNavigatorStates();
                    }

                    card.Paint += (s, ev) =>
                    {
                        bool active = _studentAnswers.TryGetValue(q.Id, out string? cur) && cur == opt.Optiontext;
                        ev.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                        using var path = CreateRoundedPath(rect, 12);
                        using var pen = new Pen(active ? UiTheme.Primary : Color.FromArgb(226, 212, 212), active ? 1.8F : 1F);
                        ev.Graphics.DrawPath(pen, path);
                    };

                    rb.Click += (s, ev) => SelectOption();
                    card.Click += (s, ev) => SelectOption();

                    card.Controls.Add(rb);
                    pnlOptionscontainer.Controls.Add(card);
                    yOffset += 66;
                }
            }
            else
            {
                var lblHint = new Label
                {
                    Text = "Type your answer below:",
                    Location = new Point(4, 6),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                    ForeColor = UiTheme.TextDark
                };
                var txtAnswer = new TextBox
                {
                    Location = new Point(4, 38),
                    Width = Math.Max(260, pnlOptionscontainer.ClientSize.Width - 16),
                    Font = new Font("Segoe UI", 10.5F),
                    BackColor = Color.White,
                    ForeColor = UiTheme.TextDark
                };

                if (_studentAnswers.TryGetValue(q.Id, out string? savedAnswer))
                {
                    txtAnswer.Text = savedAnswer;
                }

                txtAnswer.TextChanged += (s, ev) =>
                {
                    _studentAnswers[q.Id] = txtAnswer.Text.Trim();
                    RefreshQuestionNavigatorStates();
                };

                pnlOptionscontainer.Controls.Add(lblHint);
                pnlOptionscontainer.Controls.Add(txtAnswer);
            }

            btnPrevious.Enabled = (_currentIndex > 0);
            btnNext.Enabled = (_currentIndex < _questions.Count - 1);
            RefreshQuestionNavigatorStates();
        }

        private void btnPrevious_Click(object? sender, EventArgs e)
        {
            if (_currentIndex > 0)
            {
                _currentIndex--;
                DisplayCurrentQuestion();
            }
        }

        private void btnNext_Click(object? sender, EventArgs e)
        {
            if (_currentIndex < _questions.Count - 1)
            {
                _currentIndex++;
                DisplayCurrentQuestion();
            }
        }

        private void UpdateTimerLabel()
        {
            int minutes = _timeLeftSeconds / 60;
            int seconds = _timeLeftSeconds % 60;
            lblTime.Text = $"Time Left: {minutes:D2}:{seconds:D2}";
        }

        private void QuizTimer_Tick(object? sender, EventArgs e)
        {
            if (_timeLeftSeconds > 0)
            {
                _timeLeftSeconds--;
                UpdateTimerLabel();
            }
            else
            {
                _quizTimer.Stop();
                MessageBox.Show("Time's up! Your exam will be submitted automatically.", "Time Out", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SubmitExam();
            }
        }

        private void btnSubmitexam_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Are you sure you want to submit your exam?", "Confirm Submit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                _quizTimer.Stop();
                SubmitExam();
            }
        }

        private void SubmitExam()
        {
            try
            {
                var submission = new QuizSubmissionDTO
                {
                    StudentId = Session.CurrentUser?.Id.ToString() ?? "GuestStudent",
                    ExamId = _activeExamId,
                    TotalExamSeconds = _totalExamSeconds,
                    TimeLeftSeconds = _timeLeftSeconds,
                    Questions = _questions,
                    StudentAnswers = _studentAnswers
                };

                var summary = _quizBLL.GradeAndSaveResult(submission);

                MessageBox.Show(
                    $"Exam Submitted Successfully!\nCandidate: {Session.CurrentUser?.Fullname ?? "Guest"}\nYour Score: {summary.Score} / {summary.MaxScore}",
                    "Result",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                this.Close();
            }
            catch (Exception ex)
            {
                string msg = ex.InnerException?.InnerException?.Message ?? ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show("Error submitting exam: " + msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormQuiz_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _quizTimer?.Stop();
        }

        private void btnViewResults_Click(object? sender, EventArgs e)
        {
            OpenResultForm();
        }

        private void btnMyresults_Click(object? sender, EventArgs e)
        {
            OpenResultForm();
        }

        private void OpenResultForm()
        {
            try
            {
                _quizTimer?.Stop();
                this.Hide();
                using (var frmResult = new FormResult())
                {
                    frmResult.ShowDialog();
                }
                this.Show();
                if (_timeLeftSeconds > 0 && btnSubmitexam.Enabled)
                {
                    _quizTimer?.Start();
                }
            }
            catch (Exception ex)
            {
                this.Show();
                MessageBox.Show("Error opening results: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
