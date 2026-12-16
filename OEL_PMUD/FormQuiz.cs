using OEL_PMUD.BLL;
using OEL_PMUD.DTO;
using OEL_PMUD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace OEL_PMUD
{
    public partial class FormQuiz : Form
    {
        private readonly QuizBLL _quizBLL = new QuizBLL();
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
                var exams = _quizBLL.GetExamOptions();
                _examComboBox.DataSource = exams;
                _examComboBox.DisplayMember = nameof(ExamOptionDTO.DisplayText);
                _examComboBox.ValueMember = nameof(ExamOptionDTO.Id);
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
                var topics = _quizBLL.GetTopics();
                cbSelecttopicc.DataSource = topics;
                cbSelecttopicc.DisplayMember = nameof(TopicOptionDTO.Name);
                cbSelecttopicc.ValueMember = nameof(TopicOptionDTO.TopicId);
                cbSelecttopicc.SelectedIndex = -1;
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
                if (_examComboBox != null && _examComboBox.SelectedItem is ExamOptionDTO selectedExam)
                {
                    _activeExamId = selectedExam.Id;
                    _totalExamSeconds = selectedExam.Durationminutes * 60;
                    _questions = _quizBLL.LoadQuestionsForExam(selectedExam.Id);
                }
                else
                {
                    if (cbSelecttopicc.SelectedValue == null)
                    {
                        MessageBox.Show("Please select a topic to start the quiz!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int selectedTopicId = Convert.ToInt32(cbSelecttopicc.SelectedValue);
                    _activeExamId = null;
                    _totalExamSeconds = 3600;
                    _questions = _quizBLL.LoadQuestionsForTopic(selectedTopicId);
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
