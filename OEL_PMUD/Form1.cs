using OEL_PMUD.BLL;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace OEL_PMUD
{
    public partial class Form1 : Form
    {
        private readonly TopicBLL _topicBLL = new TopicBLL();
        private readonly Dictionary<TextBox, Panel> _inputBoxes = new();
        private readonly HashSet<TextBox> _focusedInputs = new();

        public Form1()
        {
            InitializeComponent();
            UiTheme.Apply(this);
            ConfigureRoundedInputs();

            try
            {
                _topicBLL.InitializeSampleData();
            }
            catch
            {
                // Bỏ qua nếu lỗi khởi tạo ban đầu
            }

            LoadTopicData();
        }

        private void ConfigureRoundedInputs()
        {
            StyleInputContainer(pnlTopicNameBox, txtTopicname);
            StyleInputContainer(pnlDescriptionBox, txtDescription);
            StyleInputContainer(pnlSearchBox, txtSearch);

            pnlGridCard.BackColor = Color.White;
            pnlGridCard.Paint -= GridCard_Paint;
            pnlGridCard.Paint += GridCard_Paint;
        }

        private void GridCard_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, pnlGridCard.Width - 1, pnlGridCard.Height - 1);
            using var path = GetRoundedRectPath(rect, 12);
            using var pen = new Pen(Color.FromArgb(241, 225, 225), 1);
            e.Graphics.DrawPath(pen, path);
        }

        private void StyleInputContainer(Panel box, TextBox txt)
        {
            box.BackColor = Color.White;
            _inputBoxes[txt] = box;

            // Tắt viền/màu nền hồng mà UiTheme.StyleTextBox gắn cho TextBox
            txt.BorderStyle = BorderStyle.None;
            txt.BackColor = Color.White;
            txt.Location = new Point(16, Math.Max(4, (box.Height - txt.Height) / 2));
            txt.Width = Math.Max(40, box.Width - 32);

            box.Paint -= InputBox_Paint;
            box.Paint += InputBox_Paint;

            txt.Enter -= InputBox_Enter;
            txt.Enter += InputBox_Enter;
            txt.Leave -= InputBox_Leave;
            txt.Leave += InputBox_Leave;
            txt.TextChanged -= InputBox_TextChanged;
            txt.TextChanged += InputBox_TextChanged;
        }

        private void InputBox_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel box) return;
            bool focused = _inputBoxes.FirstOrDefault(x => x.Value == box).Key is TextBox tb && _focusedInputs.Contains(tb);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, box.Width - 1, box.Height - 1);
            using var path = GetRoundedRectPath(rect, 12);
            using var fill = new SolidBrush(Color.White);
            using var pen = new Pen(
                focused ? UiTheme.Primary : Color.FromArgb(226, 212, 212),
                focused ? 1.5F : 1F);
            e.Graphics.FillPath(fill, path);
            e.Graphics.DrawPath(pen, path);
        }

        private void InputBox_Enter(object? sender, EventArgs e)
        {
            if (sender is not TextBox txt) return;
            _focusedInputs.Add(txt);
            txt.BackColor = Color.White;
            if (_inputBoxes.TryGetValue(txt, out var box)) box.Invalidate();
        }

        private void InputBox_Leave(object? sender, EventArgs e)
        {
            if (sender is not TextBox txt) return;
            _focusedInputs.Remove(txt);
            txt.BackColor = Color.White;
            if (_inputBoxes.TryGetValue(txt, out var box)) box.Invalidate();
        }

        private void InputBox_TextChanged(object? sender, EventArgs e)
        {
            if (sender is TextBox txt && txt.BackColor != Color.White)
                txt.BackColor = Color.White;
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

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        #region 1. NẠP DỮ LIỆU BẢNG TOPIC (READ)

        public void LoadTopicData(string keyword = "")
        {
            try
            {
                var topics = _topicBLL.GetTopics(keyword)
                    .Select(t => new
                    {
                        ID = t.Id,
                        TopicName = t.Name,
                        Description = t.Description,
                        CreatedAt = t.Createdat
                    })
                    .ToList();

                dataGridView1.DataSource = topics;

                if (dataGridView1.Columns["ID"] != null)
                {
                    dataGridView1.Columns["ID"].Visible = true;
                    dataGridView1.Columns["ID"].FillWeight = 12;
                }
                if (dataGridView1.Columns["TopicName"] != null)
                {
                    dataGridView1.Columns["TopicName"].HeaderText = "Topic Name";
                    dataGridView1.Columns["TopicName"].FillWeight = 30;
                }
                if (dataGridView1.Columns["Description"] != null)
                {
                    dataGridView1.Columns["Description"].HeaderText = "Description";
                    dataGridView1.Columns["Description"].FillWeight = 35;
                }
                if (dataGridView1.Columns["CreatedAt"] != null)
                {
                    dataGridView1.Columns["CreatedAt"].HeaderText = "Created At";
                    dataGridView1.Columns["CreatedAt"].FillWeight = 23;
                }

                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error connecting to database: " + ex.Message,
                                "Database Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        #endregion

        #region 2. CÁC PHƯƠNG THỨC XỬ LÝ NGHIỆP VỤ (CRUD)

        public bool AddTopic(string name, string description)
        {
            try
            {
                _topicBLL.AddTopic(name, description);
                LoadTopicData(txtSearch.Text);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding topic: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool UpdateTopic(int topicId, string newName, string newDescription)
        {
            try
            {
                bool updated = _topicBLL.UpdateTopic(topicId, newName, newDescription);
                if (updated)
                {
                    LoadTopicData(txtSearch.Text);
                    return true;
                }

                MessageBox.Show("Topic not found for updating!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating topic: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool DeleteTopic(int topicId)
        {
            try
            {
                bool deleted = _topicBLL.DeleteTopic(topicId);
                if (deleted)
                {
                    LoadTopicData(txtSearch.Text);
                    return true;
                }

                MessageBox.Show("Topic not found for deletion!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting topic: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        #endregion

        #region 3. SỰ KIỆN GIAO DIỆN (UI EVENTS)

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtTopicname.Text = row.Cells["TopicName"].Value?.ToString() ?? "";
                txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? "";
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!IsValidInput()) return;

            bool success = AddTopic(txtTopicname.Text.Trim(), txtDescription.Text.Trim());
            if (success)
            {
                MessageBox.Show("Topic added successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTopicname.Clear();
                txtDescription.Clear();
                txtTopicname.Focus();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a topic from the table to update!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);

            if (!IsValidInput(id)) return;

            bool success = UpdateTopic(id, txtTopicname.Text.Trim(), txtDescription.Text.Trim());
            if (success)
            {
                MessageBox.Show("Topic updated successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTopicname.Clear();
                txtDescription.Clear();
                txtTopicname.Focus();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a topic from the table to delete!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to delete this topic?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);
                bool success = DeleteTopic(id);
                if (success)
                {
                    MessageBox.Show("Topic deleted successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtTopicname.Clear();
                    txtDescription.Clear();
                    txtTopicname.Focus();
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtTopicname.Clear();
            txtDescription.Clear();
            txtSearch.Clear();

            dataGridView1.ClearSelection();
            txtTopicname.Focus();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                LoadTopicData(txtSearch.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching topics: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtTopicname_TextChanged(object sender, EventArgs e)
        {
        }

        #endregion

        #region 4. HÀM KIỂM TRA HỢP LỆ DỮ LIỆU (VALIDATION)

        private bool IsValidInput(int currentTopicId = 0)
        {
            string topicName = txtTopicname.Text.Trim();

            if (string.IsNullOrEmpty(topicName))
            {
                MessageBox.Show("Vui lòng nhập tên chủ đề!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTopicname.Focus();
                return false;
            }

            try
            {
                if (_topicBLL.IsDuplicateName(topicName, currentTopicId))
                {
                    MessageBox.Show("Tên chủ đề này đã tồn tại, vui lòng nhập tên khác!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTopicname.Focus();
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking topic name: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        #endregion

        private void btnManagequestions_Click(object sender, EventArgs e)
        {
            FormQuestion fq = new FormQuestion();
            fq.Show();
        }

        private void btnAdminResult_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new FormAdminResult())
            {
                frm.ShowDialog();
            }
            this.Show();
        }
    }
}
