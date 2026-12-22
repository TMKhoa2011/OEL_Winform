namespace OEL_PMUD
{
    partial class FormUser
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlFormCard = new Panel();
            lblCardTitle = new Label();

            lblID = new Label();
            pnlIdBox = new Panel();
            txtID = new TextBox();

            lblFullname = new Label();
            pnlFullnameBox = new Panel();
            txtFullname = new TextBox();

            lblEmail = new Label();
            pnlEmailBox = new Panel();
            txtEmail = new TextBox();

            lblRole = new Label();
            pnlRoleBox = new Panel();
            cboRole = new ComboBox();

            lblPassword = new Label();
            pnlPasswordBox = new Panel();
            txtPassword = new TextBox();
            btnTogglePassword = new Button();

            lblPhone = new Label();
            pnlPhoneBox = new Panel();
            txtPhone = new TextBox();

            pnlActionBar = new Panel();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            pnlSearchBox = new Panel();
            txtSearch = new TextBox();
            btnBack = new Button();

            pnlGridCard = new Panel();
            dgvUsers = new DataGridView();

            pnlFormCard.SuspendLayout();
            pnlIdBox.SuspendLayout();
            pnlFullnameBox.SuspendLayout();
            pnlEmailBox.SuspendLayout();
            pnlRoleBox.SuspendLayout();
            pnlPasswordBox.SuspendLayout();
            pnlPhoneBox.SuspendLayout();
            pnlActionBar.SuspendLayout();
            pnlSearchBox.SuspendLayout();
            pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();

            // pnlFormCard
            pnlFormCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFormCard.Location = new Point(22, 18);
            pnlFormCard.Name = "pnlFormCard";
            pnlFormCard.Size = new Size(1060, 248);
            pnlFormCard.TabIndex = 0;

            lblCardTitle.AutoSize = true;
            lblCardTitle.BackColor = System.Drawing.Color.Transparent;
            lblCardTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCardTitle.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            lblCardTitle.Location = new Point(24, 16);
            lblCardTitle.Name = "lblCardTitle";
            lblCardTitle.Text = "Thông tin người dùng";

            // Hàng 1: ID | Full Name | Email
            lblID.AutoSize = true;
            lblID.BackColor = System.Drawing.Color.Transparent;
            lblID.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblID.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblID.Location = new Point(24, 56);
            lblID.Name = "lblID";
            lblID.Text = "ID";

            pnlIdBox.Location = new Point(24, 80);
            pnlIdBox.Name = "pnlIdBox";
            pnlIdBox.Size = new Size(318, 44);
            pnlIdBox.Controls.Add(txtID);

            txtID.BorderStyle = BorderStyle.None;
            txtID.Font = new Font("Segoe UI", 10.5F);
            txtID.Location = new Point(14, 11);
            txtID.Name = "txtID";
            txtID.Size = new Size(290, 24);
            txtID.TabIndex = 0;

            lblFullname.AutoSize = true;
            lblFullname.BackColor = System.Drawing.Color.Transparent;
            lblFullname.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFullname.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblFullname.Location = new Point(366, 56);
            lblFullname.Name = "lblFullname";
            lblFullname.Text = "Full Name";

            pnlFullnameBox.Location = new Point(366, 80);
            pnlFullnameBox.Name = "pnlFullnameBox";
            pnlFullnameBox.Size = new Size(326, 44);
            pnlFullnameBox.Controls.Add(txtFullname);

            txtFullname.BorderStyle = BorderStyle.None;
            txtFullname.Font = new Font("Segoe UI", 10.5F);
            txtFullname.Location = new Point(14, 11);
            txtFullname.Name = "txtFullname";
            txtFullname.Size = new Size(298, 24);
            txtFullname.TabIndex = 1;

            lblEmail.AutoSize = true;
            lblEmail.BackColor = System.Drawing.Color.Transparent;
            lblEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEmail.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblEmail.Location = new Point(716, 56);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Email";

            pnlEmailBox.Location = new Point(716, 80);
            pnlEmailBox.Name = "pnlEmailBox";
            pnlEmailBox.Size = new Size(320, 44);
            pnlEmailBox.Controls.Add(txtEmail);

            txtEmail.BorderStyle = BorderStyle.None;
            txtEmail.Font = new Font("Segoe UI", 10.5F);
            txtEmail.Location = new Point(14, 11);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(292, 24);
            txtEmail.TabIndex = 2;

            // Hàng 2: Role | Password | Phone
            lblRole.AutoSize = true;
            lblRole.BackColor = System.Drawing.Color.Transparent;
            lblRole.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRole.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblRole.Location = new Point(24, 144);
            lblRole.Name = "lblRole";
            lblRole.Text = "Role";

            pnlRoleBox.Location = new Point(24, 168);
            pnlRoleBox.Name = "pnlRoleBox";
            pnlRoleBox.Size = new Size(318, 44);
            pnlRoleBox.Controls.Add(cboRole);

            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.FlatStyle = FlatStyle.Flat;
            cboRole.Font = new Font("Segoe UI", 10.5F);
            cboRole.FormattingEnabled = true;
            cboRole.Location = new Point(12, 8);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(294, 28);
            cboRole.TabIndex = 3;

            lblPassword.AutoSize = true;
            lblPassword.BackColor = System.Drawing.Color.Transparent;
            lblPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPassword.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblPassword.Location = new Point(366, 144);
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Password";

            pnlPasswordBox.Location = new Point(366, 168);
            pnlPasswordBox.Name = "pnlPasswordBox";
            pnlPasswordBox.Size = new Size(326, 44);
            pnlPasswordBox.Controls.Add(txtPassword);
            pnlPasswordBox.Controls.Add(btnTogglePassword);

            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Segoe UI", 10.5F);
            txtPassword.Location = new Point(14, 11);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(246, 24);
            txtPassword.TabIndex = 4;

            btnTogglePassword.BackColor = System.Drawing.Color.White;
            btnTogglePassword.FlatStyle = FlatStyle.Flat;
            btnTogglePassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTogglePassword.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            btnTogglePassword.Location = new Point(264, 6);
            btnTogglePassword.Name = "btnTogglePassword";
            btnTogglePassword.Size = new Size(52, 32);
            btnTogglePassword.Text = "Hiện";
            btnTogglePassword.UseVisualStyleBackColor = false;

            lblPhone.AutoSize = true;
            lblPhone.BackColor = System.Drawing.Color.Transparent;
            lblPhone.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPhone.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblPhone.Location = new Point(716, 144);
            lblPhone.Name = "lblPhone";
            lblPhone.Text = "Phone";

            pnlPhoneBox.Location = new Point(716, 168);
            pnlPhoneBox.Name = "pnlPhoneBox";
            pnlPhoneBox.Size = new Size(320, 44);
            pnlPhoneBox.Controls.Add(txtPhone);

            txtPhone.BorderStyle = BorderStyle.None;
            txtPhone.Font = new Font("Segoe UI", 10.5F);
            txtPhone.Location = new Point(14, 11);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(292, 24);
            txtPhone.TabIndex = 5;

            pnlFormCard.Controls.Add(pnlPhoneBox);
            pnlFormCard.Controls.Add(lblPhone);
            pnlFormCard.Controls.Add(pnlPasswordBox);
            pnlFormCard.Controls.Add(lblPassword);
            pnlFormCard.Controls.Add(pnlRoleBox);
            pnlFormCard.Controls.Add(lblRole);
            pnlFormCard.Controls.Add(pnlEmailBox);
            pnlFormCard.Controls.Add(lblEmail);
            pnlFormCard.Controls.Add(pnlFullnameBox);
            pnlFormCard.Controls.Add(lblFullname);
            pnlFormCard.Controls.Add(pnlIdBox);
            pnlFormCard.Controls.Add(lblID);
            pnlFormCard.Controls.Add(lblCardTitle);

            // pnlActionBar
            pnlActionBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlActionBar.BackColor = System.Drawing.Color.Transparent;
            pnlActionBar.Controls.Add(btnBack);
            pnlActionBar.Controls.Add(pnlSearchBox);
            pnlActionBar.Controls.Add(btnClear);
            pnlActionBar.Controls.Add(btnDelete);
            pnlActionBar.Controls.Add(btnUpdate);
            pnlActionBar.Controls.Add(btnAdd);
            pnlActionBar.Location = new Point(22, 282);
            pnlActionBar.Name = "pnlActionBar";
            pnlActionBar.Size = new Size(1060, 52);
            pnlActionBar.TabIndex = 1;

            btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdd.Location = new Point(0, 2);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(102, 48);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add";

            btnUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUpdate.Location = new Point(114, 2);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(116, 48);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "Update";

            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDelete.Location = new Point(242, 2);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 48);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";

            btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClear.Location = new Point(366, 2);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(104, 48);
            btnClear.TabIndex = 3;
            btnClear.Text = "Clear";

            pnlSearchBox.Controls.Add(txtSearch);
            pnlSearchBox.Location = new Point(662, 2);
            pnlSearchBox.Name = "pnlSearchBox";
            pnlSearchBox.Size = new Size(286, 48);

            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Font = new Font("Segoe UI", 10.5F);
            txtSearch.Location = new Point(16, 13);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search...";
            txtSearch.Size = new Size(254, 24);
            txtSearch.TabIndex = 4;

            btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBack.Location = new Point(960, 2);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(100, 48);
            btnBack.TabIndex = 5;
            btnBack.Text = "Back";

            // pnlGridCard
            pnlGridCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlGridCard.Controls.Add(dgvUsers);
            pnlGridCard.Location = new Point(22, 348);
            pnlGridCard.Name = "pnlGridCard";
            pnlGridCard.Padding = new Padding(2);
            pnlGridCard.Size = new Size(1060, 300);
            pnlGridCard.TabIndex = 2;

            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BorderStyle = BorderStyle.None;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.RowHeadersWidth = 51;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.TabIndex = 0;

            // FormUser
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1104, 670);
            Controls.Add(pnlGridCard);
            Controls.Add(pnlActionBar);
            Controls.Add(pnlFormCard);
            MinimumSize = new Size(980, 580);
            Name = "FormUser";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "K A Taec - FormUser";

            pnlFormCard.ResumeLayout(false);
            pnlFormCard.PerformLayout();
            pnlIdBox.ResumeLayout(false);
            pnlIdBox.PerformLayout();
            pnlFullnameBox.ResumeLayout(false);
            pnlFullnameBox.PerformLayout();
            pnlEmailBox.ResumeLayout(false);
            pnlEmailBox.PerformLayout();
            pnlRoleBox.ResumeLayout(false);
            pnlRoleBox.PerformLayout();
            pnlPasswordBox.ResumeLayout(false);
            pnlPasswordBox.PerformLayout();
            pnlPhoneBox.ResumeLayout(false);
            pnlPhoneBox.PerformLayout();
            pnlActionBar.ResumeLayout(false);
            pnlSearchBox.ResumeLayout(false);
            pnlSearchBox.PerformLayout();
            pnlGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlFormCard;
        private Label lblCardTitle;
        private Label lblID;
        private Panel pnlIdBox;
        private TextBox txtID;
        private Label lblFullname;
        private Panel pnlFullnameBox;
        private TextBox txtFullname;
        private Label lblEmail;
        private Panel pnlEmailBox;
        private TextBox txtEmail;
        private Label lblRole;
        private Panel pnlRoleBox;
        private ComboBox cboRole;
        private Label lblPassword;
        private Panel pnlPasswordBox;
        private TextBox txtPassword;
        private Button btnTogglePassword;
        private Label lblPhone;
        private Panel pnlPhoneBox;
        private TextBox txtPhone;

        private Panel pnlActionBar;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Panel pnlSearchBox;
        private TextBox txtSearch;
        private Button btnBack;

        private Panel pnlGridCard;
        private DataGridView dgvUsers;
    }
}
