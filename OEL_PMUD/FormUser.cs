using OEL_PMUD.BLL;
using System;
using System.Linq;
using System.Windows.Forms;

namespace OEL_PMUD
{
    public partial class FormUser : Form
    {
        private readonly UserBLL _userBLL = new UserBLL();
        private string? _selectedUserId = null;

        public FormUser()
        {
            InitializeComponent();

            dgvUsers.ReadOnly = true;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.MultiSelect = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (cboRole.Items.Count == 0)
            {
                cboRole.Items.AddRange(new object[] { "Student", "Admin" });
            }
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
                dgvUsers.DataSource = _userBLL.GetUsers(keyword)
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
                var user = _userBLL.GetUserById(_selectedUserId);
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
                _userBLL.AddUser(id, fullname, email, phone, password, role);

                ClearForm();
                LoadUsers(txtSearch.Text);
                MessageBox.Show("Thêm tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                _userBLL.UpdateUser(_selectedUserId, fullname, email, phone, password, role);

                LoadUsers(txtSearch.Text);
                MessageBox.Show("Cập nhật tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                _userBLL.DeleteUser(_selectedUserId, Session.CurrentUser?.Id);

                ClearForm();
                LoadUsers(txtSearch.Text);
                MessageBox.Show("Đã xóa tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
