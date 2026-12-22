using OEL_PMUD.BLL;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace OEL_PMUD
{
    public partial class FormUser : Form
    {
        private readonly UserBLL _userBLL = new UserBLL();
        private readonly Dictionary<Control, Panel> _inputBoxes = new();
        private readonly HashSet<Control> _focusedInputs = new();
        private string? _selectedUserId = null;
        private bool _isPasswordVisible = false;

        public FormUser()
        {
            InitializeComponent();

            UiTheme.OptOutButtonTheme(btnBack);
            UiTheme.OptOutButtonTheme(btnTogglePassword);
            UiTheme.Apply(this);

            ConfigureTheme();
            ConfigureBoxes();
            ConfigureGrid();

            if (cboRole.Items.Count == 0)
            {
                cboRole.Items.AddRange(new object[] { "Student", "Admin" });
            }
            if (cboRole.Items.Count > 0 && cboRole.SelectedIndex < 0)
            {
                cboRole.SelectedIndex = 0;
            }

            this.Load -= FormUser_Load;
            this.Load += FormUser_Load;
            btnAdd.Click -= btnAdd_Click;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click -= btnUpdate_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click -= btnDelete_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click -= btnClear_Click;
            btnClear.Click += btnClear_Click;
            btnBack.Click -= btnBack_Click;
            btnBack.Click += btnBack_Click;
            btnTogglePassword.Click -= btnTogglePassword_Click;
            btnTogglePassword.Click += btnTogglePassword_Click;
            txtSearch.TextChanged -= txtSearch_TextChanged;
            txtSearch.TextChanged += txtSearch_TextChanged;
            dgvUsers.CellClick -= dgvUsers_CellClick;
            dgvUsers.CellClick += dgvUsers_CellClick;
            dgvUsers.CellPainting -= dgvUsers_CellPainting;
            dgvUsers.CellPainting += dgvUsers_CellPainting;
        }

        private void ConfigureTheme()
        {
            this.BackColor = Color.FromArgb(249, 243, 243);

            pnlFormCard.BackColor = Color.White;
            pnlFormCard.Paint -= Card_Paint;
            pnlFormCard.Paint += Card_Paint;

            pnlGridCard.BackColor = Color.White;
            pnlGridCard.Paint -= Card_Paint;
            pnlGridCard.Paint += Card_Paint;

            StyleButtonRegion(btnAdd, 10);
            StyleButtonRegion(btnUpdate, 10);
            StyleButtonRegion(btnDelete, 10);
            StyleButtonRegion(btnClear, 10);

            btnTogglePassword.FlatAppearance.BorderSize = 0;
            btnTogglePassword.Cursor = Cursors.Hand;

            // Đồng bộ Back giống Add (nền đỏ, chữ trắng)
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.BackColor = btnAdd.BackColor;
            btnBack.ForeColor = btnAdd.ForeColor;
            btnBack.Cursor = Cursors.Hand;
            StyleButtonRegion(btnBack, 10);

            pnlFormCard.Resize -= PnlFormCard_Resize;
            pnlFormCard.Resize += PnlFormCard_Resize;
            SyncFormCardColumns();

            pnlActionBar.Resize -= PnlActionBar_Resize;
            pnlActionBar.Resize += PnlActionBar_Resize;
            SyncActionBarLayout();
        }

        private void PnlFormCard_Resize(object? sender, EventArgs e) => SyncFormCardColumns();

        private void SyncFormCardColumns()
        {
            const int marginX = 24;
            const int gap = 24;
            int usable = Math.Max(600, pnlFormCard.ClientSize.Width - marginX * 2 - gap * 2);
            int colW = usable / 3;

            int x1 = marginX;
            int x2 = x1 + colW + gap;
            int x3 = x2 + colW + gap;
            int lastW = Math.Max(180, pnlFormCard.ClientSize.Width - marginX - x3);

            lblID.Location = new Point(x1, 56);
            pnlIdBox.SetBounds(x1, 80, colW, 44);
            txtID.SetBounds(14, 11, Math.Max(80, colW - 28), 24);

            lblFullname.Location = new Point(x2, 56);
            pnlFullnameBox.SetBounds(x2, 80, colW, 44);
            txtFullname.SetBounds(14, 11, Math.Max(80, colW - 28), 24);

            lblEmail.Location = new Point(x3, 56);
            pnlEmailBox.SetBounds(x3, 80, lastW, 44);
            txtEmail.SetBounds(14, 11, Math.Max(80, lastW - 28), 24);

            lblRole.Location = new Point(x1, 144);
            pnlRoleBox.SetBounds(x1, 168, colW, 44);
            cboRole.SetBounds(12, 8, Math.Max(80, colW - 24), 28);

            lblPassword.Location = new Point(x2, 144);
            pnlPasswordBox.SetBounds(x2, 168, colW, 44);
            btnTogglePassword.SetBounds(Math.Max(120, colW - 62), 6, 52, 32);
            txtPassword.SetBounds(14, 11, Math.Max(80, colW - 84), 24);

            lblPhone.Location = new Point(x3, 144);
            pnlPhoneBox.SetBounds(x3, 168, lastW, 44);
            txtPhone.SetBounds(14, 11, Math.Max(80, lastW - 28), 24);

            pnlIdBox.Invalidate();
            pnlFullnameBox.Invalidate();
            pnlEmailBox.Invalidate();
            pnlRoleBox.Invalidate();
            pnlPasswordBox.Invalidate();
            pnlPhoneBox.Invalidate();
        }

        private void PnlActionBar_Resize(object? sender, EventArgs e) => SyncActionBarLayout();

        private void SyncActionBarLayout()
        {
            btnBack.Location = new Point(Math.Max(490, pnlActionBar.ClientSize.Width - btnBack.Width), 2);
            pnlSearchBox.Width = Math.Clamp(pnlActionBar.ClientSize.Width - 774, 180, 320);
            pnlSearchBox.Location = new Point(btnBack.Left - 12 - pnlSearchBox.Width, 2);
            txtSearch.SetBounds(16, 13, Math.Max(80, pnlSearchBox.Width - 32), 24);
            pnlSearchBox.Invalidate();
        }

        private void ConfigureBoxes()
        {
            StyleInputBox(pnlIdBox, txtID, readOnlyFill: true);
            StyleInputBox(pnlFullnameBox, txtFullname);
            StyleInputBox(pnlEmailBox, txtEmail);
            StyleInputBox(pnlRoleBox, cboRole);
            StyleInputBox(pnlPasswordBox, txtPassword);
            StyleInputBox(pnlPhoneBox, txtPhone);
            StyleInputBox(pnlSearchBox, txtSearch);

            cboRole.DrawMode = DrawMode.OwnerDrawFixed;
            cboRole.ItemHeight = 26;
            cboRole.DrawItem -= CboRole_DrawItem;
            cboRole.DrawItem += CboRole_DrawItem;
        }

        private void StyleInputBox(Panel box, Control inner, bool readOnlyFill = false)
        {
            Color fill = readOnlyFill ? Color.FromArgb(243, 244, 246) : Color.White;
            box.Tag = fill;
            box.BackColor = fill;
            _inputBoxes[inner] = box;

            inner.BackColor = fill;
            inner.ForeColor = UiTheme.TextDark;

            if (inner is TextBox tb)
            {
                tb.BorderStyle = BorderStyle.None;
                tb.TextChanged -= InnerText_TextChanged;
                tb.TextChanged += InnerText_TextChanged;
            }

            box.Paint -= InputBox_Paint;
            box.Paint += InputBox_Paint;

            inner.Enter -= Input_Enter;
            inner.Enter += Input_Enter;
            inner.Leave -= Input_Leave;
            inner.Leave += Input_Leave;
        }

        private void InnerText_TextChanged(object? sender, EventArgs e)
        {
            if (sender is not TextBox tb || !_inputBoxes.TryGetValue(tb, out var box)) return;
            Color fill = box.Tag is Color col ? col : Color.White;
            if (tb.BackColor != fill) tb.BackColor = fill;
        }

        private void InputBox_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel box) return;
            bool focused = _inputBoxes.FirstOrDefault(x => x.Value == box).Key is Control c && _focusedInputs.Contains(c);
            Color fill = box.Tag is Color col ? col : Color.White;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, box.Width - 1, box.Height - 1);
            using var path = CreateRoundedPath(rect, 12);
            using var brush = new SolidBrush(fill);
            using var pen = new Pen(
                focused ? UiTheme.Primary : Color.FromArgb(226, 212, 212),
                focused ? 1.5F : 1F);
            e.Graphics.FillPath(brush, path);
            e.Graphics.DrawPath(pen, path);
        }

        private void Input_Enter(object? sender, EventArgs e)
        {
            if (sender is not Control c) return;
            _focusedInputs.Add(c);
            if (_inputBoxes.TryGetValue(c, out var box))
            {
                Color fill = box.Tag is Color col ? col : Color.White;
                c.BackColor = fill;
                box.Invalidate();
            }
        }

        private void Input_Leave(object? sender, EventArgs e)
        {
            if (sender is not Control c) return;
            _focusedInputs.Remove(c);
            if (_inputBoxes.TryGetValue(c, out var box))
            {
                Color fill = box.Tag is Color col ? col : Color.White;
                c.BackColor = fill;
                box.Invalidate();
            }
        }

        private void CboRole_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (sender is not ComboBox cb || e.Index < 0) return;
            bool isHover = (e.State & DrawItemState.ComboBoxEdit) != DrawItemState.ComboBoxEdit
                           && (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            using var brush = new SolidBrush(isHover ? Color.FromArgb(254, 242, 242) : Color.White);
            e.Graphics.FillRectangle(brush, e.Bounds);
            TextRenderer.DrawText(
                e.Graphics,
                cb.GetItemText(cb.Items[e.Index]),
                cb.Font,
                new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 10, e.Bounds.Height),
                isHover ? UiTheme.Primary : UiTheme.TextDark,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }

        private void Card_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel card) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
            using var path = CreateRoundedPath(rect, 16);
            using var fill = new SolidBrush(Color.White);
            using var pen = new Pen(Color.FromArgb(236, 224, 224), 1F);
            e.Graphics.FillPath(fill, path);
            e.Graphics.DrawPath(pen, path);
        }

        private static void StyleButtonRegion(Button btn, int radius)
        {
            btn.Cursor = Cursors.Hand;
            btn.Resize -= Button_Resize;
            btn.Resize += Button_Resize;
            ApplyRegion(btn, radius);
        }

        private static void Button_Resize(object? sender, EventArgs e)
        {
            if (sender is Button btn) ApplyRegion(btn, 10);
        }

        private static void ApplyRegion(Control c, int radius)
        {
            if (c.Width <= 0 || c.Height <= 0) return;
            using var path = CreateRoundedPath(new Rectangle(0, 0, c.Width, c.Height), radius);
            c.Region = new Region(path);
        }

        private static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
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

        private void ConfigureGrid()
        {
            dgvUsers.ReadOnly = true;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.MultiSelect = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.GridColor = Color.FromArgb(242, 232, 232);
            dgvUsers.RowTemplate.Height = 42;

            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = UiTheme.PrimaryDark;
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvUsers.ColumnHeadersHeight = 46;

            dgvUsers.DefaultCellStyle.BackColor = Color.White;
            dgvUsers.DefaultCellStyle.ForeColor = UiTheme.TextDark;
            dgvUsers.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvUsers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(252, 232, 232);
            dgvUsers.DefaultCellStyle.SelectionForeColor = UiTheme.TextDark;
            dgvUsers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(253, 245, 245);
        }

        private void dgvUsers_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvUsers.Columns[e.ColumnIndex].Name != "Role") return;

            string role = e.Value?.ToString() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(role)) return;

            e.PaintBackground(e.CellBounds, true);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            bool isAdmin = role.Equals("Admin", StringComparison.OrdinalIgnoreCase);
            var badgeRect = new Rectangle(e.CellBounds.X + 12, e.CellBounds.Y + 9, 76, 24);

            using var path = CreateRoundedPath(badgeRect, 12);
            using var fill = new SolidBrush(isAdmin ? UiTheme.PrimaryDark : Color.FromArgb(254, 226, 226));
            e.Graphics.FillPath(fill, path);

            TextRenderer.DrawText(
                e.Graphics,
                role,
                new Font("Segoe UI", 9F, FontStyle.Bold),
                badgeRect,
                isAdmin ? Color.White : UiTheme.Primary,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            e.Handled = true;
        }

        private void btnTogglePassword_Click(object? sender, EventArgs e)
        {
            _isPasswordVisible = !_isPasswordVisible;
            txtPassword.PasswordChar = _isPasswordVisible ? '\0' : '●';
            btnTogglePassword.Text = _isPasswordVisible ? "Ẩn" : "Hiện";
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
