using OEL_PMUD.BLL;
using OEL_PMUD.DTO;
using System;
using System.Linq;
using System.Windows.Forms;

namespace OEL_PMUD
{
    public partial class FormQuestion : Form
    {
        private readonly QuestionBLL _questionBLL = new QuestionBLL();
        private int? _selectedQuestionId = null;

        public FormQuestion()
        {
            InitializeComponent();

            // 1 & 2. Tự động khởi tạo câu hỏi và đáp án mẫu nếu bảng đang trống (qua BLL -> DAL)
            _questionBLL.InitializeSampleData();

            // 3. Load initial data
            LoadTopicComboBox();
            LoadQuestionData();
        }

        private void LoadTopicComboBox()
        {
            try
            {
                var topics = _questionBLL.GetTopics();
                cbTopic.DataSource = topics;
                cbTopic.DisplayMember = nameof(TopicOptionDTO.Name);
                cbTopic.ValueMember = nameof(TopicOptionDTO.TopicId);
                cbTopic.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading topics: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadQuestionData(string keyword = "")
        {
            try
            {
                var allQuestions = _questionBLL.GetQuestions();

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    string key = keyword.Trim().ToLower();
                    allQuestions = allQuestions
                        .Where(q =>
                            (q.Content ?? string.Empty).ToLower().Contains(key) ||
                            (q.TopicName ?? string.Empty).ToLower().Contains(key) ||
                            (q.Questiontype ?? string.Empty).ToLower().Contains(key))
                        .ToList();
                }

                var questions = allQuestions
                    .Select(q => new
                    {
                        ID = q.Id,
                        Content = q.Content,
                        TopicName = string.IsNullOrWhiteSpace(q.TopicName) ? "N/A" : q.TopicName,
                        TopicId = q.Topicid,
                        QuestionType = q.Questiontype
                    })
                    .ToList();

                dataGridView1.DataSource = questions;

                if (dataGridView1.Columns["ID"] != null) dataGridView1.Columns["ID"].Visible = false;
                if (dataGridView1.Columns["TopicId"] != null) dataGridView1.Columns["TopicId"].Visible = false;

                if (dataGridView1.Columns["Content"] != null) dataGridView1.Columns["Content"].HeaderText = "Question Content";
                if (dataGridView1.Columns["TopicName"] != null) dataGridView1.Columns["TopicName"].HeaderText = "Topic Name";
                if (dataGridView1.Columns["QuestionType"] != null) dataGridView1.Columns["QuestionType"].HeaderText = "Question Type";

                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading questions: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int ParseDifficulty()
        {
            return int.TryParse(txtDifficulty.Text.Trim(), out int diff) && diff > 0 ? diff : 1;
        }

        private void dataGridView1_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dataGridView1.Rows[e.RowIndex];
            if (row.Cells["ID"].Value != null && int.TryParse(row.Cells["ID"].Value.ToString(), out int id))
            {
                _selectedQuestionId = id;
            }

            txtContent.Text = row.Cells["Content"].Value?.ToString() ?? string.Empty;

            if (row.Cells["TopicId"].Value != null && int.TryParse(row.Cells["TopicId"].Value.ToString(), out int topicId))
            {
                cbTopic.SelectedValue = topicId;
            }

            txtQuestiontype.Text = row.Cells["QuestionType"].Value?.ToString() ?? string.Empty;
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            LoadQuestionData(txtSearch.Text);
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (cbTopic.SelectedValue == null || !int.TryParse(cbTopic.SelectedValue.ToString(), out int topicId) || topicId <= 0)
            {
                MessageBox.Show("Please select a topic!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContent.Text))
            {
                MessageBox.Show("Please enter question content!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string qType = string.IsNullOrWhiteSpace(txtQuestiontype.Text) ? "Multiple Choice" : txtQuestiontype.Text.Trim();
            int difficulty = ParseDifficulty();

            try
            {
                _selectedQuestionId = _questionBLL.CreateQuestion(topicId, txtContent.Text, qType, difficulty);
                LoadQuestionData(txtSearch.Text);
                MessageBox.Show("Question added successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding question: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!_selectedQuestionId.HasValue)
            {
                MessageBox.Show("Please select a question to update!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbTopic.SelectedValue == null || !int.TryParse(cbTopic.SelectedValue.ToString(), out int topicId) || topicId <= 0)
            {
                MessageBox.Show("Please select a topic!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContent.Text))
            {
                MessageBox.Show("Please enter question content!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string qType = string.IsNullOrWhiteSpace(txtQuestiontype.Text) ? "Multiple Choice" : txtQuestiontype.Text.Trim();
            int difficulty = ParseDifficulty();

            try
            {
                _questionBLL.UpdateQuestion(_selectedQuestionId.Value, topicId, txtContent.Text, qType, difficulty);
                LoadQuestionData(txtSearch.Text);
                MessageBox.Show("Question updated successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating question: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!_selectedQuestionId.HasValue)
            {
                MessageBox.Show("Please select a question to delete!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to delete this question?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                _questionBLL.DeleteQuestion(_selectedQuestionId.Value);
                ClearInputs();
                LoadQuestionData(txtSearch.Text);
                MessageBox.Show("Question deleted successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting question: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            _selectedQuestionId = null;
            txtContent.Clear();
            txtQuestiontype.Clear();
            txtDifficulty.Clear();
            cbTopic.SelectedIndex = -1;
            dataGridView1.ClearSelection();
            txtContent.Focus();
        }

        private void btnManageoptions_Click(object? sender, EventArgs e)
        {
            using var frmOption = new FormOption();
            frmOption.ShowDialog();
            LoadQuestionData(txtSearch.Text);
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
