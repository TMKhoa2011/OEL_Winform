using Microsoft.EntityFrameworkCore;
using OEL_PMUD.Models;
using OEL_PMUD.Models.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace OEL_PMUD
{
    public partial class FormQuiz : Form
    {
        private sealed class ExamOption
        {
            public int Id { get; set; }
            public string Title { get; set; } = string.Empty;
            public int Durationminutes { get; set; }
            public string DisplayText => $"{Title} ({Durationminutes} mins)";
        }

        private List<Question> _questions = new List<Question>();
        private int _currentIndex = 0;
        private Dictionary<int, string> _studentAnswers = new Dictionary<int, string>();
        private System.Windows.Forms.Timer _quizTimer;
        private int _totalExamSeconds = 3600;
        private int _timeLeftSeconds = 3600;
        private int? _activeExamId = null;

        private ComboBox? _examComboBox;

        public FormQuiz()
        {
            InitializeComponent();

            if (Session.CurrentUser != null)
            {
                this.Text = $"Online Exam - Candidate: {Session.CurrentUser.Fullname}";
            }

            lblTime.Location = new System.Drawing.Point(220, 23);

            _examComboBox = (this.Controls.Find("cbSelectexam", true).FirstOrDefault()
                             ?? this.Controls.Find("cboExam", true).FirstOrDefault()) as ComboBox;

            LoadExams();
            LoadTopics();
            SetupTimer();

            btnStartquiz.Click += btnStartquiz_Click;
            btnPrevious.Click += btnPrevious_Click;
            btnNext.Click += btnNext_Click;
            btnSubmitexam.Click += btnSubmitexam_Click;
            this.FormClosing += FormQuiz_FormClosing;

            btnMyresults.Click -= btnMyresults_Click;
            btnMyresults.Click += btnMyresults_Click;

            var myResultsAlt = this.Controls.Find("btnMyResults", true).FirstOrDefault() as Button;
            if (myResultsAlt != null && !ReferenceEquals(myResultsAlt, btnMyresults))
            {
                myResultsAlt.Click -= btnMyresults_Click;
                myResultsAlt.Click += btnMyresults_Click;
            }

            btnNext.Enabled = false;
            btnPrevious.Enabled = false;
            btnSubmitexam.Enabled = false;
        }

        private void LoadExams()
        {
            if (_examComboBox == null) return;

            try
            {
                using var db = new Appdbcontext();
                var exams = db.Exams
                    .AsNoTracking()
                    .OrderByDescending(e => e.Id)
                    .Select(e => new ExamOption
                    {
                        Id = e.Id,
                        Title = e.Title,
                        Durationminutes = e.Durationminutes > 0 ? e.Durationminutes : 60
                    })
                    .ToList();

                _examComboBox.DataSource = exams;
                _examComboBox.DisplayMember = nameof(ExamOption.DisplayText);
                _examComboBox.ValueMember = nameof(ExamOption.Id);
                _examComboBox.SelectedIndex = exams.Count > 0 ? 0 : -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading exams: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTopics()
        {
            try
            {
                using (var db = new Appdbcontext())
                {
                    var topics = db.Topics.ToList();
                    cbSelecttopicc.DataSource = topics;
                    cbSelecttopicc.DisplayMember = "Name";
                    cbSelecttopicc.ValueMember = "Id";
                    cbSelecttopicc.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading topics: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupTimer()
        {
            _quizTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            _quizTimer.Tick += QuizTimer_Tick;
        }

        private void btnStartquiz_Click(object sender, EventArgs e)
        {
            try
            {
                using var db = new Appdbcontext();

                if (_examComboBox != null && _examComboBox.SelectedItem is ExamOption selectedExam)
                {
                    _activeExamId = selectedExam.Id;
                    _totalExamSeconds = selectedExam.Durationminutes * 60;

                    var linkedQuestionIds = db.ExamQuestions
                        .AsNoTracking()
                        .Where(eq => eq.Examid == selectedExam.Id)
                        .OrderBy(eq => eq.Questionorder)
                        .ThenBy(eq => eq.Questionid)
                        .Select(eq => eq.Questionid)
                        .ToList();

                    if (linkedQuestionIds.Count > 0)
                    {
                        var dictQuestions = db.Questions
                            .AsNoTracking()
                            .Where(q => linkedQuestionIds.Contains(q.Id))
                            .Include(q => q.Options)
                            .ToDictionary(q => q.Id);

                        _questions = linkedQuestionIds
                            .Where(id => dictQuestions.ContainsKey(id))
                            .Select(id => dictQuestions[id])
                            .ToList();
                    }
                    else
                    {
                        _questions = new List<Question>();
                    }
                }
                else
                {
                    if (cbSelecttopicc.SelectedValue == null)
                    {
                        MessageBox.Show("Please select a topic to start the quiz!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int selectedTopicId = Convert.ToInt32(cbSelecttopicc.SelectedValue);
                    _activeExamId = db.Exams.AsNoTracking().FirstOrDefault()?.Id ?? 1;
                    _totalExamSeconds = 3600;

                    _questions = db.Questions
                        .AsNoTracking()
                        .Where(q => q.Topicid == selectedTopicId)
                        .Include(q => q.Options)
                        .ToList();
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

                if (_examComboBox != null) _examComboBox.Enabled = false;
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

        private void DisplayCurrentQuestion()
        {
            if (_questions.Count == 0) return;

            var q = _questions[_currentIndex];
            lblQuestionnumber.Text = $"Question {_currentIndex + 1} of {_questions.Count}";
            lblQuestioncontent.Text = q.Content;

            pnlOptionscontainer.Controls.Clear();

            string qType = q.Questiontype?.Trim().ToLower() ?? "";

            if (qType.Contains("true") || qType.Contains("false") || qType.Contains("multiple"))
            {
                int yOffset = 15;
                foreach (var opt in q.Options)
                {
                    var rb = new RadioButton
                    {
                        Text = opt.Optiontext,
                        Location = new System.Drawing.Point(20, yOffset),
                        AutoSize = true,
                        Font = new System.Drawing.Font("Segoe UI", 10F)
                    };

                    if (_studentAnswers.ContainsKey(q.Id) && _studentAnswers[q.Id] == opt.Optiontext)
                    {
                        rb.Checked = true;
                    }

                    rb.CheckedChanged += (s, ev) =>
                    {
                        if (rb.Checked)
                        {
                            _studentAnswers[q.Id] = opt.Optiontext;
                        }
                    };

                    pnlOptionscontainer.Controls.Add(rb);
                    yOffset += 40;
                }
            }
            else
            {
                var lblHint = new Label
                {
                    Text = "Type your answer below:",
                    Location = new System.Drawing.Point(20, 15),
                    AutoSize = true,
                    Font = new System.Drawing.Font("Segoe UI", 10F)
                };
                var txtAnswer = new TextBox
                {
                    Location = new System.Drawing.Point(20, 45),
                    Width = 450,
                    Font = new System.Drawing.Font("Segoe UI", 10F)
                };

                if (_studentAnswers.ContainsKey(q.Id))
                {
                    txtAnswer.Text = _studentAnswers[q.Id];
                }

                txtAnswer.TextChanged += (s, ev) =>
                {
                    _studentAnswers[q.Id] = txtAnswer.Text.Trim();
                };

                pnlOptionscontainer.Controls.Add(lblHint);
                pnlOptionscontainer.Controls.Add(txtAnswer);
            }

            btnPrevious.Enabled = (_currentIndex > 0);
            btnNext.Enabled = (_currentIndex < _questions.Count - 1);
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (_currentIndex > 0)
            {
                _currentIndex--;
                DisplayCurrentQuestion();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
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

        private void QuizTimer_Tick(object sender, EventArgs e)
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

        private void btnSubmitexam_Click(object sender, EventArgs e)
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
            int totalScore = 0;
            int maxScore = _questions.Count;
            int timeSpent = _totalExamSeconds - _timeLeftSeconds;
            string currentStudentId = Session.CurrentUser?.Id.ToString() ?? "GuestStudent";

            try
            {
                using (var db = new Appdbcontext())
                {
                    OelSampleData.EnsureSeededToDatabase(db);

                    foreach (var q in _questions)
                    {
                        if (!_studentAnswers.ContainsKey(q.Id)) continue;

                        string studentAns = _studentAnswers[q.Id].Trim().ToLower();
                        string qType = q.Questiontype?.Trim().ToLower() ?? "";

                        var correctOptions = db.Options.Where(o => o.Questionid == q.Id && o.Iscorrect == true).ToList();

                        if (qType.Contains("fill") || qType.Contains("blank") || qType.Contains("short"))
                        {
                            bool isCorrect = correctOptions.Any(opt => studentAns.Contains(opt.Optiontext.Trim().ToLower()));
                            if (isCorrect) totalScore++;
                        }
                        else
                        {
                            bool isCorrect = correctOptions.Any(opt => opt.Optiontext.Trim().ToLower() == studentAns);
                            if (isCorrect) totalScore++;
                        }
                    }

                    int targetExamId = _activeExamId ?? (db.Exams.FirstOrDefault()?.Id ?? 1);

                    var resultRecord = new StudentResult
                    {
                        Studentid = currentStudentId,
                        Examid = targetExamId,
                        Score = totalScore,
                        Totalcorrect = totalScore,
                        Timespentseconds = timeSpent,
                        Submittedat = DateTime.Now
                    };

                    db.StudentResults.Add(resultRecord);
                    db.SaveChanges();
                }

                MessageBox.Show($"Exam Submitted Successfully!\nCandidate: {Session.CurrentUser?.Fullname ?? "Guest"}\nYour Score: {totalScore} / {maxScore}", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                string msg = ex.InnerException?.InnerException?.Message ?? ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show("Error submitting exam: " + msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormQuiz_FormClosing(object sender, FormClosingEventArgs e)
        {
            _quizTimer?.Stop();
        }

        private void btnViewResults_Click(object sender, EventArgs e)
        {
            OpenResultForm();
        }

        private void btnMyresults_Click(object sender, EventArgs e)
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
