using OEL_PMUD.Models;
using OEL_PMUD.Models.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace OEL_PMUD
{
    public partial class FormUser : Form
    {
        private string? _selectedUserId = null;

        public FormUser()
        {
            InitializeComponent();

            dgvUsers.ReadOnly = true;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.MultiSelect = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (cboRole.Items.Count > 0 && cboRole.SelectedIndex < 0)
            {
                cboRole.SelectedIndex = 0;
            }

            this.Load += FormUser_Load;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnBack.Click += btnBack_Click;
            txtSearch.TextChanged += txtSearch_TextChanged;
            dgvUsers.CellClick += dgvUsers_CellClick;
        }

        private void FormUser_Load(object? sender, EventArgs e)
        {
            LoadUsers();
        }

        private void LoadUsers(string keyword = "")
        {
            try
            {
                using var db = new Appdbcontext();
                var query = db.Users.AsQueryable();

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    string kw = keyword.Trim().ToLower();
                    query = query.Where(u =>
                        (u.Id != null && u.Id.ToLower().Contains(kw)) ||
                        (u.Fullname != null && u.Fullname.ToLower().Contains(kw)) ||
                        (u.Email != null && u.Email.ToLower().Contains(kw)) ||
                        (u.Phone != null && u.Phone.ToLower().Contains(kw)));
                }

                dgvUsers.DataSource = query
                    .OrderBy(u => u.Role)
                    .ThenBy(u => u.Id)
                    .Select(u => new
                    {
                        u.Id,
                        u.Fullname,
                        u.Email,
                        u.Phone,
                        u.Role,
                        u.Createdat
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách người dùng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUsers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvUsers.Rows[e.RowIndex];
            _selectedUserId = row.Cells["Id"].Value?.ToString();
            if (string.IsNullOrWhiteSpace(_selectedUserId)) return;

            try
            {
                using var db = new Appdbcontext();
                var user = db.Users.FirstOrDefault(u => u.Id == _selectedUserId);
                if (user == null) return;

                txtID.Text = user.Id;
                txtID.ReadOnly = true;
                txtFullname.Text = user.Fullname;
                txtEmail.Text = user.Email;
                txtPhone.Text = user.Phone;
                txtPassword.Text = user.Passwordhash;

                if (!string.IsNullOrWhiteSpace(user.Role) && cboRole.Items.Contains(user.Role))
                {
                    cboRole.SelectedItem = user.Role;
                }
                else if (cboRole.Items.Count > 0)
                {
                    cboRole.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy thông tin người dùng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            string fullname = txtFullname.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string role = cboRole.SelectedItem?.ToString() ?? "Student";
            string id = string.IsNullOrWhiteSpace(txtID.Text) ? Guid.NewGuid().ToString() : txtID.Text.Trim();

            if (string.IsNullOrEmpty(fullname) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Họ tên, Email và Mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var db = new Appdbcontext();
                if (db.Users.Any(u => u.Id == id || u.Email == email))
                {
                    MessageBox.Show("Mã ID hoặc Email đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var user = new User
                {
                    Id = id,
                    Fullname = fullname,
                    Email = email,
                    Phone = phone,
                    Passwordhash = password,
                    Role = role,
                    Createdat = DateTime.Now
                };

                db.Users.Add(user);
                db.SaveChanges();

                ClearForm();
                LoadUsers(txtSearch.Text);
                MessageBox.Show("Thêm tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_selectedUserId))
            {
                MessageBox.Show("Vui lòng chọn một tài khoản trong bảng để cập nhật!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fullname = txtFullname.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string password = txtPassword.Text.Trim();
            string role = cboRole.SelectedItem?.ToString() ?? "Student";

            if (string.IsNullOrEmpty(fullname) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Họ tên và Email không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var db = new Appdbcontext();
                var user = db.Users.FirstOrDefault(u => u.Id == _selectedUserId);
                if (user == null) return;

                if (db.Users.Any(u => u.Email == email && u.Id != _selectedUserId))
                {
                    MessageBox.Show("Email này đã được dùng bởi tài khoản khác!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                user.Fullname = fullname;
                user.Email = email;
                user.Phone = phone;
                user.Role = role;
                if (!string.IsNullOrEmpty(password))
                {
                    user.Passwordhash = password;
                }

                db.SaveChanges();
                LoadUsers(txtSearch.Text);
                MessageBox.Show("Cập nhật tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_selectedUserId))
            {
                MessageBox.Show("Vui lòng chọn một tài khoản cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Session.CurrentUser != null && Session.CurrentUser.Id == _selectedUserId)
            {
                MessageBox.Show("Không thể xóa tài khoản đang đăng nhập!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc muốn xóa tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using var db = new Appdbcontext();
                var user = db.Users.FirstOrDefault(u => u.Id == _selectedUserId);
                if (user == null) return;

                db.Users.Remove(user);
                db.SaveChanges();

                ClearForm();
                LoadUsers(txtSearch.Text);
                MessageBox.Show("Đã xóa tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            LoadUsers(txtSearch.Text);
        }

        private void ClearForm()
        {
            _selectedUserId = null;
            txtID.ReadOnly = false;
            txtID.Clear();
            txtFullname.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtPassword.Clear();
            if (cboRole.Items.Count > 0)
            {
                cboRole.SelectedIndex = 0;
            }
        }
    }
}
