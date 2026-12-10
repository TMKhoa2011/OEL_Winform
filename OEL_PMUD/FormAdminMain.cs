using System;
using System.Windows.Forms;

namespace OEL_PMUD
{
    public partial class FormAdminMain : Form
    {
        public FormAdminMain()
        {
            InitializeComponent();

            this.Load += FormAdminMain_Load;

            btnTopics.Click -= btnTopics_Click;
            btnTopics.Click += btnTopics_Click;

            btnQuestions.Click -= btnQuestions_Click;
            btnQuestions.Click += btnQuestions_Click;

            btnExams.Click -= btnExams_Click;
            btnExams.Click += btnExams_Click;

            btnResults.Click -= btnResults_Click;
            btnResults.Click += btnResults_Click;

            btnUsers.Click -= btnUsers_Click;
            btnUsers.Click += btnUsers_Click;

            btnLogout.Click -= btnLogout_Click;
            btnLogout.Click += btnLogout_Click;
        }

        private void FormAdminMain_Load(object? sender, EventArgs e)
        {
            if (Session.CurrentUser != null && !string.IsNullOrWhiteSpace(Session.CurrentUser.Fullname))
            {
                lblWelcome.Text = $"Admin Control Panel - {Session.CurrentUser.Fullname}";
                this.Text = $"Admin Dashboard - {Session.CurrentUser.Fullname}";
            }
        }

        private void OpenChildForm(Func<Form> formFactory)
        {
            try
            {
                this.Hide();
                using var childForm = formFactory();
                childForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể mở chức năng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.IsDisposed)
                {
                    this.Show();
                    this.Activate();
                }
            }
        }

        private void btnTopics_Click(object? sender, EventArgs e)
        {
            OpenChildForm(() => new Form1());
        }

        private void btnQuestions_Click(object? sender, EventArgs e)
        {
            OpenChildForm(() => new FormQuestion());
        }

        private void btnExams_Click(object? sender, EventArgs e)
        {
            OpenChildForm(() => new FormExam());
        }

        private void btnResults_Click(object? sender, EventArgs e)
        {
            OpenChildForm(() => new FormAdminResult());
        }

        private void btnUsers_Click(object? sender, EventArgs e)
        {
            OpenChildForm(() => new FormUser());
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
