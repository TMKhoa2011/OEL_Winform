using OEL_PMUD.BLL;
using OEL_PMUD.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace OEL_PMUD
{
    public partial class FormExam : Form
    {
        private readonly ExamBLL _examBLL = new ExamBLL();
        private int? _selectedExamId = null;
        private bool _isLoadingTopics = false;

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
                var items = _examBLL.GetTopicFilters();

                cboTopicFilter.DataSource = items;
                cboTopicFilter.DisplayMember = nameof(TopicOptionDTO.Name);
                cboTopicFilter.ValueMember = nameof(TopicOptionDTO.TopicId);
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
                var list = _examBLL.GetExams()
                    .Select(e => new
                    {
                        e.Id,
                        e.Title,
                        e.Durationminutes,
                        e.QuestionCount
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
                var questions = _examBLL.GetQuestionsForExam(topicId, _selectedExamId);
                var assignedQuestionIds = _selectedExamId.HasValue
                    ? _examBLL.GetAssignedQuestionIds(_selectedExamId.Value)
                    : new HashSet<int>();

                clbQuestions.Items.Clear();
                foreach (var q in questions)
                {
                    int idx = clbQuestions.Items.Add(q);
                    if (assignedQuestionIds.Contains(q.QuestionId))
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
                var exam = _examBLL.GetExamDetail(_selectedExamId.Value);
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
                string? sessionUserId = Session.CurrentUser?.Id.ToString();
                _selectedExamId = _examBLL.CreateExam(title, Convert.ToInt32(numDuration.Value), sessionUserId);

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
                _examBLL.UpdateExam(_selectedExamId.Value, title, Convert.ToInt32(numDuration.Value));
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
                _examBLL.DeleteExam(_selectedExamId.Value);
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
                    .Cast<QuestionCheckDTO>()
                    .Select(i => i.QuestionId);

                var checkedQuestionIds = clbQuestions.CheckedItems
                    .Cast<QuestionCheckDTO>()
                    .Select(i => i.QuestionId);

                _examBLL.SaveExamQuestions(_selectedExamId.Value, topicFilterId, visibleQuestionIds, checkedQuestionIds);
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
