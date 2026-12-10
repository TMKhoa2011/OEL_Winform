using OEL_PMUD.Models;
using OEL_PMUD.Models.Data;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace OEL_PMUD
{
    public partial class FormExam : Form
    {
        private TextBox txtTitle = new();
        private NumericUpDown numDuration = new();
        private DataGridView dgvExams = new();
        private CheckedListBox clbQuestions = new();
        private int _selectedExamId = 0;

        public FormExam()
        {
            InitializeComponent();
            BuildMinimalLogicLayout();
            this.Load += FormExam_Load;
        }

        private void BuildMinimalLogicLayout()
        {
            this.Text = "Quản lý Đề thi & Gán câu hỏi (Exams)";
            this.Size = new Size(920, 560);
            this.StartPosition = FormStartPosition.CenterScreen;

            var lblTitle = new Label { Text = "Tên đề thi:", Location = new Point(20, 20), AutoSize = true };
            txtTitle.Location = new Point(100, 17);
            txtTitle.Width = 260;

            var lblDur = new Label { Text = "Thời gian (phút):", Location = new Point(380, 20), AutoSize = true };
            numDuration.Location = new Point(485, 17);
            numDuration.Width = 70;
            numDuration.Minimum = 5;
            numDuration.Maximum = 180;
            numDuration.Value = 30;

            var btnAdd = new Button { Text = "Thêm đề", Location = new Point(580, 15), Size = new Size(85, 28) };
            btnAdd.Click += BtnAdd_Click;

            var btnUpdate = new Button { Text = "Cập nhật", Location = new Point(675, 15), Size = new Size(85, 28) };
            btnUpdate.Click += BtnUpdate_Click;

            var btnDelete = new Button { Text = "Xóa đề", Location = new Point(770, 15), Size = new Size(85, 28) };
            btnDelete.Click += BtnDelete_Click;

            var lblListExam = new Label { Text = "Danh sách Đề thi (Click chọn đề để gán câu hỏi):", Location = new Point(20, 60), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            dgvExams.Location = new Point(20, 85);
            dgvExams.Size = new Size(440, 380);
            dgvExams.ReadOnly = true;
            dgvExams.AllowUserToAddRows = false;
            dgvExams.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvExams.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvExams.CellClick += DgvExams_CellClick;

            var lblBank = new Label { Text = "Chọn câu hỏi thuộc đề thi này:", Location = new Point(480, 60), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            clbQuestions.Location = new Point(480, 85);
            clbQuestions.Size = new Size(400, 380);
            clbQuestions.CheckOnClick = true;

            var btnSaveQuestions = new Button
            {
                Text = "Lưu danh sách câu hỏi cho đề đang chọn",
                Location = new Point(480, 475),
                Size = new Size(400, 35),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            btnSaveQuestions.Click += BtnSaveQuestions_Click;

            this.Controls.AddRange(new Control[]
            {
                lblTitle, txtTitle, lblDur, numDuration,
                btnAdd, btnUpdate, btnDelete,
                lblListExam, dgvExams, lblBank, clbQuestions, btnSaveQuestions
            });
        }

        private void FormExam_Load(object? sender, EventArgs e)
        {
            LoadQuestionsBank();
            LoadExams();
        }

        private void LoadQuestionsBank()
        {
            using var db = new Appdbcontext();
            var questions = db.Questions
                .Select(q => new QuestionItem
                {
                    Id = q.Id,
                    Display = $"[{q.Id}] {q.Content}"
                })
                .ToList();

            clbQuestions.Items.Clear();
            foreach (var q in questions)
            {
                clbQuestions.Items.Add(q, false);
            }
        }

        private void LoadExams()
        {
            using var db = new Appdbcontext();
            dgvExams.DataSource = db.Exams
                .OrderByDescending(x => x.Id)
                .Select(x => new
                {
                    x.Id,
                    x.Title,
                    x.Durationminutes,
                    x.Totalquestions,
                    x.Createdat
                })
                .ToList();
        }

        private void DgvExams_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvExams.Rows[e.RowIndex];
            _selectedExamId = Convert.ToInt32(row.Cells["Id"].Value);
            txtTitle.Text = row.Cells["Title"].Value?.ToString() ?? "";
            numDuration.Value = Convert.ToDecimal(row.Cells["Durationminutes"].Value);

            using var db = new Appdbcontext();
            var assignedIds = db.ExamQuestions
                .Where(eq => eq.Examid == _selectedExamId)
                .Select(eq => eq.Questionid)
                .ToHashSet();

            for (int i = 0; i < clbQuestions.Items.Count; i++)
            {
                if (clbQuestions.Items[i] is QuestionItem item)
                {
                    clbQuestions.SetItemChecked(i, assignedIds.Contains(item.Id));
                }
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đề thi!");
                return;
            }

            using var db = new Appdbcontext();
            var exam = new Exam
            {
                Title = txtTitle.Text.Trim(),
                Durationminutes = (int)numDuration.Value,
                Totalquestions = 0,
                Createdat = DateTime.Now,
                Createdbyuserid = Session.CurrentUser?.Id ?? "ADMIN"
            };
            db.Exams.Add(exam);
            db.SaveChanges();

            txtTitle.Clear();
            LoadExams();
            MessageBox.Show("Thêm đề thi thành công!");
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedExamId == 0)
            {
                MessageBox.Show("Vui lòng chọn đề thi cần sửa!");
                return;
            }

            using var db = new Appdbcontext();
            var exam = db.Exams.FirstOrDefault(x => x.Id == _selectedExamId);
            if (exam == null) return;

            exam.Title = txtTitle.Text.Trim();
            exam.Durationminutes = (int)numDuration.Value;
            db.SaveChanges();

            LoadExams();
            MessageBox.Show("Cập nhật đề thi thành công!");
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedExamId == 0) return;
            if (MessageBox.Show("Xóa đề thi này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            using var db = new Appdbcontext();
            var links = db.ExamQuestions.Where(eq => eq.Examid == _selectedExamId).ToList();
            db.ExamQuestions.RemoveRange(links);

            var exam = db.Exams.FirstOrDefault(x => x.Id == _selectedExamId);
            if (exam != null) db.Exams.Remove(exam);

            db.SaveChanges();
            _selectedExamId = 0;
            txtTitle.Clear();
            LoadExams();
            MessageBox.Show("Đã xóa đề thi!");
        }

        private void BtnSaveQuestions_Click(object? sender, EventArgs e)
        {
            if (_selectedExamId == 0)
            {
                MessageBox.Show("Vui lòng click chọn một đề thi bên trái trước!");
                return;
            }

            using var db = new Appdbcontext();
            var oldLinks = db.ExamQuestions.Where(eq => eq.Examid == _selectedExamId).ToList();
            db.ExamQuestions.RemoveRange(oldLinks);

            int order = 1;
            foreach (var checkedObj in clbQuestions.CheckedItems)
            {
                if (checkedObj is QuestionItem q)
                {
                    db.ExamQuestions.Add(new ExamQuestion
                    {
                        Examid = _selectedExamId,
                        Questionid = q.Id,
                        Questionorder = order++
                    });
                }
            }

            var exam = db.Exams.FirstOrDefault(x => x.Id == _selectedExamId);
            if (exam != null)
            {
                exam.Totalquestions = order - 1;
            }

            db.SaveChanges();
            LoadExams();
            MessageBox.Show($"Đã lưu {order - 1} câu hỏi vào đề thi!");
        }

        private class QuestionItem
        {
            public int Id { get; set; }
            public string Display { get; set; } = "";
            public override string ToString() => Display;
        }
    }
}
