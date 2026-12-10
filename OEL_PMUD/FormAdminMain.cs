using System;
using System.Drawing;
using System.Windows.Forms;

namespace OEL_PMUD
{
    public partial class FormAdminMain : Form
    {
        public FormAdminMain()
        {
            InitializeComponent();
            BuildMinimalLogicLayout();
        }

        private void BuildMinimalLogicLayout()
        {
            this.Text = "OEL_PMUD - Admin Dashboard";
            this.Size = new Size(450, 420);
            this.StartPosition = FormStartPosition.CenterScreen;

            var lblWelcome = new Label
            {
                Text = $"Xin chào Admin: {Session.CurrentUser?.Fullname ?? "Admin"}",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(40, 25)
            };

            var btnTopics = CreateNavButton("1. Quản lý Chủ đề (Topics)", 75);
            btnTopics.Click += (s, e) => { using var f = new Form1(); f.ShowDialog(); };

            var btnQuestions = CreateNavButton("2. Quản lý Câu hỏi & Đáp án (Questions)", 130);
            btnQuestions.Click += (s, e) => { using var f = new FormQuestion(); f.ShowDialog(); };

            var btnExams = CreateNavButton("3. Quản lý Đề thi & Gán câu hỏi (Exams)", 185);
            btnExams.Click += (s, e) => { using var f = new FormExam(); f.ShowDialog(); };

            var btnResults = CreateNavButton("4. Xem & Thống kê Kết quả (Results)", 240);
            btnResults.Click += (s, e) => { using var f = new FormAdminResult(); f.ShowDialog(); };

            var btnLogout = CreateNavButton("Đăng xuất", 305);
            btnLogout.BackColor = Color.MistyRose;
            btnLogout.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { lblWelcome, btnTopics, btnQuestions, btnExams, btnResults, btnLogout });
        }

        private Button CreateNavButton(string text, int top)
        {
            return new Button
            {
                Text = text,
                Location = new Point(40, top),
                Size = new Size(350, 42),
                Font = new Font("Segoe UI", 10, FontStyle.Regular)
            };
        }
    }
}
