using Microsoft.EntityFrameworkCore;
using OEL_PMUD.Models;
using OEL_PMUD.Models.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace OEL_PMUD
{
    public partial class FormExam : Form
    {
        private int? _selectedExamId = null;
        private bool _isLoadingTopics = false;

        private sealed class TopicFilterOption
        {
            public int TopicId { get; set; }
            public string Name { get; set; } = string.Empty;
        }

        private sealed class QuestionCheckItem
        {
            public int QuestionId { get; set; }
            public string DisplayText { get; set; } = string.Empty;
            public override string ToString() => DisplayText;
        }

        public FormExam()
        {
            InitializeComponent();

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            clbQuestions.CheckOnClick = true;

            this.Load += FormExam_Load;
            btnAddExam.Click += btnAddExam_Click;
            btnUpdateExam.Click += btnUpdateExam_Click;
            btnDeleteExam.Click += btnDeleteExam_Click;
            btnClearExam.Click += btnClearExam_Click;
            btnSaveExamQuestions.Click += btnSaveExamQuestions_Click;
            btnBack.Click += btnBack_Click;
            dataGridView1.CellClick += dataGridView1_CellClick;
            cboTopicFilter.SelectedIndexChanged += cboTopicFilter_SelectedIndexChanged;
        }

        private string ResolveCreatedByUserId(Appdbcontext db)
        {
            if (Session.CurrentUser != null && !string.IsNullOrWhiteSpace(Session.CurrentUser.Id.ToString()))
            {
                return Session.CurrentUser.Id.ToString();
            }

            var firstUserId = db.Users
                .AsNoTracking()
                .OrderBy(u => u.Id)
                .Select(u => u.Id.ToString())
                .FirstOrDefault();

            return !string.IsNullOrWhiteSpace(firstUserId) ? firstUserId : "admin";
        }

        private void FormExam_Load(object? sender, EventArgs e)
        {
            LoadTopics();
            LoadExams();
            LoadQuestionsForExam();
        }

        private void LoadTopics()
        {
            try
            {
                _isLoadingTopics = true;
                using var db = new Appdbcontext();
                var items = db.Topics
                    .AsNoTracking()
                    .OrderBy(t => t.Id)
                    .Select(t => new TopicFilterOption
                    {
                        TopicId = t.Id,
                        Name = t.Name
                    })
                    .ToList();

                items.Insert(0, new TopicFilterOption { TopicId = 0, Name = "-- All Topics --" });

                cboTopicFilter.DataSource = items;
                cboTopicFilter.DisplayMember = nameof(TopicFilterOption.Name);
                cboTopicFilter.ValueMember = nameof(TopicFilterOption.TopicId);
                cboTopicFilter.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                string msg = ex.InnerException?.InnerException?.Message ?? ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show("Lỗi tải danh sách chủ đề: " + msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingTopics = false;
            }
        }

        private void LoadExams()
        {
            try
            {
                using var db = new Appdbcontext();
                var list = db.Exams
                    .AsNoTracking()
                    .OrderByDescending(e => e.Id)
                    .Select(e => new
                    {
                        e.Id,
                        e.Title,
                        e.Durationminutes,
                        QuestionCount = db.ExamQuestions.Count(eq => eq.Examid == e.Id)
                    })
                    .ToList();

                dataGridView1.DataSource = list;

                if (dataGridView1.Columns.Count > 0)
                {
                    dataGridView1.Columns["Id"].HeaderText = "ID";
                    dataGridView1.Columns["Title"].HeaderText = "Exam Name";
                    dataGridView1.Columns["Durationminutes"].HeaderText = "Time (mins)";
                    dataGridView1.Columns["QuestionCount"].HeaderText = "Questions";
                }
            }
            catch (Exception ex)
            {
                string msg = ex.InnerException?.InnerException?.Message ?? ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show("Lỗi tải danh sách đề thi: " + msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadQuestionsForExam()
        {
            try
            {
                int topicId = cboTopicFilter.SelectedValue is int id ? id : 0;

                using var db = new Appdbcontext();
                var qQuery = db.Questions.AsNoTracking().AsQueryable();
                if (topicId > 0)
                {
                    qQuery = qQuery.Where(q => q.Topicid == topicId);
                }

                var questions = qQuery
                    .OrderBy(q => q.Id)
                    .Select(q => new
                    {
                        q.Id,
                        q.Content,
                        q.Questiontype
                    })
                    .ToList();

                var assignedQuestionIds = new HashSet<int>();
                if (_selectedExamId.HasValue)
                {
                    assignedQuestionIds = db.ExamQuestions
                        .AsNoTracking()
                        .Where(eq => eq.Examid == _selectedExamId.Value)
                        .Select(eq => eq.Questionid)
                        .ToHashSet();
                }

                clbQuestions.Items.Clear();
                foreach (var q in questions)
                {
                    string shortContent = q.Content.Length > 70 ? q.Content[..70] + "..." : q.Content;
                    var item = new QuestionCheckItem
                    {
                        QuestionId = q.Id,
                        DisplayText = $"#{q.Id} [{q.Questiontype}] {shortContent}"
                    };

                    int idx = clbQuestions.Items.Add(item);
                    if (assignedQuestionIds.Contains(q.Id))
                    {
                        clbQuestions.SetItemChecked(idx, true);
                    }
                }
            }
            catch (Exception ex)
            {
                string msg = ex.InnerException?.InnerException?.Message ?? ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show("Lỗi tải danh sách câu hỏi: " + msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboTopicFilter_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isLoadingTopics) return;
            LoadQuestionsForExam();
        }

        private void dataGridView1_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dataGridView1.Rows[e.RowIndex];
            if (row.Cells["Id"].Value == null) return;

            _selectedExamId = Convert.ToInt32(row.Cells["Id"].Value);

            try
            {
                using var db = new Appdbcontext();
                var exam = db.Exams.AsNoTracking().FirstOrDefault(x => x.Id == _selectedExamId.Value);
                if (exam == null) return;

                txtExamTitle.Text = exam.Title;
                txtDescription.Clear();

                int mins = exam.Durationminutes > 0 ? exam.Durationminutes : 45;
                numDuration.Value = Math.Clamp(mins, numDuration.Minimum, numDuration.Maximum);

                LoadQuestionsForExam();
            }
            catch (Exception ex)
            {
                string msg = ex.InnerException?.InnerException?.Message ?? ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show("Lỗi lấy thông tin đề thi: " + msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddExam_Click(object? sender, EventArgs e)
        {
            string title = txtExamTitle.Text.Trim();
            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Vui lòng nhập tên đề thi!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var db = new Appdbcontext();
                var exam = new Exam
                {
                    Title = title,
                    Durationminutes = Convert.ToInt32(numDuration.Value),
                    Totalquestions = 0,
                    Createdat = DateTime.Now,
                    Createdbyuserid = ResolveCreatedByUserId(db)
                };

                db.Exams.Add(exam);
                db.SaveChanges();

                _selectedExamId = exam.Id;
                LoadExams();
                LoadQuestionsForExam();
                MessageBox.Show("Thêm đề thi thành công! Bạn có thể tick chọn câu hỏi rồi bấm Save.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                string msg = ex.InnerException?.InnerException?.Message ?? ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show("Lỗi thêm đề thi: " + msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateExam_Click(object? sender, EventArgs e)
        {
            if (!_selectedExamId.HasValue)
            {
                MessageBox.Show("Vui lòng chọn đề thi cần cập nhật!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string title = txtExamTitle.Text.Trim();
            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Tên đề thi không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var db = new Appdbcontext();
                var exam = db.Exams.FirstOrDefault(x => x.Id == _selectedExamId.Value);
                if (exam == null) return;

                exam.Title = title;
                exam.Durationminutes = Convert.ToInt32(numDuration.Value);

                db.SaveChanges();
                LoadExams();
                MessageBox.Show("Cập nhật đề thi thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                string msg = ex.InnerException?.InnerException?.Message ?? ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show("Lỗi cập nhật đề thi: " + msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteExam_Click(object? sender, EventArgs e)
        {
            if (!_selectedExamId.HasValue)
            {
                MessageBox.Show("Vui lòng chọn đề thi cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Xóa đề thi này (kèm liên kết câu hỏi trong đề)?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using var db = new Appdbcontext();
                var links = db.ExamQuestions.Where(eq => eq.Examid == _selectedExamId.Value).ToList();
                db.ExamQuestions.RemoveRange(links);

                var exam = db.Exams.FirstOrDefault(x => x.Id == _selectedExamId.Value);
                if (exam != null)
                {
                    db.Exams.Remove(exam);
                }

                db.SaveChanges();
                ClearExamForm();
                LoadExams();
                LoadQuestionsForExam();
                MessageBox.Show("Đã xóa đề thi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                string msg = ex.InnerException?.InnerException?.Message ?? ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show("Lỗi xóa đề thi: " + msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearExam_Click(object? sender, EventArgs e)
        {
            ClearExamForm();
            LoadQuestionsForExam();
        }

        private void btnSaveExamQuestions_Click(object? sender, EventArgs e)
        {
            if (!_selectedExamId.HasValue)
            {
                MessageBox.Show("Vui lòng chọn hoặc tạo đề thi trước khi lưu câu hỏi!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int topicFilterId = cboTopicFilter.SelectedValue is int id ? id : 0;
                var visibleQuestionIds = clbQuestions.Items
                    .Cast<QuestionCheckItem>()
                    .Select(i => i.QuestionId)
                    .ToHashSet();

                var checkedQuestionIds = clbQuestions.CheckedItems
                    .Cast<QuestionCheckItem>()
                    .Select(i => i.QuestionId)
                    .ToHashSet();

                using var db = new Appdbcontext();
                var existingLinks = db.ExamQuestions
                    .Where(eq => eq.Examid == _selectedExamId.Value)
                    .ToList();

                if (topicFilterId > 0)
                {
                    var toRemove = existingLinks.Where(eq => visibleQuestionIds.Contains(eq.Questionid) && !checkedQuestionIds.Contains(eq.Questionid)).ToList();
                    db.ExamQuestions.RemoveRange(toRemove);

                    var existingSet = existingLinks.Select(eq => eq.Questionid).ToHashSet();
                    int nextOrder = existingLinks.Count > 0 ? existingLinks.Max(eq => eq.Questionorder) + 1 : 1;

                    foreach (var qId in checkedQuestionIds)
                    {
                        if (!existingSet.Contains(qId))
                        {
                            db.ExamQuestions.Add(new ExamQuestion
                            {
                                Examid = _selectedExamId.Value,
                                Questionid = qId,
                                Questionorder = nextOrder++
                            });
                        }
                    }

                    db.SaveChanges();

                    int finalCount = db.ExamQuestions.Count(eq => eq.Examid == _selectedExamId.Value);
                    var exam = db.Exams.FirstOrDefault(x => x.Id == _selectedExamId.Value);
                    if (exam != null)
                    {
                        exam.Totalquestions = finalCount;
                        db.SaveChanges();
                    }
                }
                else
                {
                    db.ExamQuestions.RemoveRange(existingLinks);
                    int order = 1;
                    foreach (var qId in checkedQuestionIds)
                    {
                        db.ExamQuestions.Add(new ExamQuestion
                        {
                            Examid = _selectedExamId.Value,
                            Questionid = qId,
                            Questionorder = order++
                        });
                    }

                    var exam = db.Exams.FirstOrDefault(x => x.Id == _selectedExamId.Value);
                    if (exam != null)
                    {
                        exam.Totalquestions = checkedQuestionIds.Count;
                    }

                    db.SaveChanges();
                }

                LoadExams();
                MessageBox.Show("Đã lưu danh sách câu hỏi vào đề thi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                string msg = ex.InnerException?.InnerException?.Message ?? ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show("Lỗi lưu câu hỏi vào đề: " + msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearExamForm()
        {
            _selectedExamId = null;
            txtExamTitle.Clear();
            txtDescription.Clear();
            numDuration.Value = Math.Clamp(45, numDuration.Minimum, numDuration.Maximum);
        }
    }
}
