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
            tlpFields = new TableLayoutPanel();
            pnlIdCol = new Panel();
            pnlFullnameCol = new Panel();
            pnlEmailCol = new Panel();
            pnlRoleCol = new Panel();
            pnlRoleBox = new Panel();
            cboRole = new ComboBox();
            lblRole = new Label();
            pnlPasswordCol = new Panel();
            pnlPasswordBox = new Panel();
            tlpPasswordInner = new TableLayoutPanel();
            txtPassword = new TextBox();
            btnTogglePassword = new Button();
            lblPassword = new Label();
            pnlPhoneCol = new Panel();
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
            lblPhone = new Label();
            pnlPhoneBox = new Panel();
            txtPhone = new TextBox();
            pnlActionBar = new Panel();
            btnBack = new Button();
            pnlSearchBox = new Panel();
            txtSearch = new TextBox();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            pnlGridCard = new Panel();
            dgvUsers = new DataGridView();
            pnlFormCard.SuspendLayout();
            tlpFields.SuspendLayout();
            pnlRoleCol.SuspendLayout();
            pnlRoleBox.SuspendLayout();
            pnlPasswordCol.SuspendLayout();
            pnlPasswordBox.SuspendLayout();
            tlpPasswordInner.SuspendLayout();
            pnlActionBar.SuspendLayout();
            pnlSearchBox.SuspendLayout();
            pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // pnlFormCard
            // 
            pnlFormCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFormCard.Controls.Add(tlpFields);
            pnlFormCard.Controls.Add(lblCardTitle);
            pnlFormCard.Location = new Point(22, 18);
            pnlFormCard.Name = "pnlFormCard";
            pnlFormCard.Padding = new Padding(22, 14, 22, 16);
            pnlFormCard.Size = new Size(1060, 228);
            pnlFormCard.TabIndex = 0;
            // 
            // tlpFields
            // 
            tlpFields.ColumnCount = 3;
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tlpFields.Controls.Add(pnlIdCol, 0, 0);
            tlpFields.Controls.Add(pnlFullnameCol, 1, 0);
            tlpFields.Controls.Add(pnlEmailCol, 2, 0);
            tlpFields.Controls.Add(pnlRoleCol, 0, 1);
            tlpFields.Controls.Add(pnlPasswordCol, 1, 1);
            tlpFields.Controls.Add(pnlPhoneCol, 2, 1);
            tlpFields.Dock = DockStyle.Fill;
            tlpFields.Location = new Point(22, 50);
            tlpFields.Name = "tlpFields";
            tlpFields.RowCount = 2;
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpFields.Size = new Size(1016, 162);
            tlpFields.TabIndex = 0;
            // 
            // pnlIdCol
            // 
            pnlIdCol.Location = new Point(3, 3);
            pnlIdCol.Name = "pnlIdCol";
            pnlIdCol.Size = new Size(200, 75);
            pnlIdCol.TabIndex = 0;
            // 
            // pnlFullnameCol
            // 
            pnlFullnameCol.Location = new Point(341, 3);
            pnlFullnameCol.Name = "pnlFullnameCol";
            pnlFullnameCol.Size = new Size(200, 75);
            pnlFullnameCol.TabIndex = 1;
            // 
            // pnlEmailCol
            // 
            pnlEmailCol.Location = new Point(679, 3);
            pnlEmailCol.Name = "pnlEmailCol";
            pnlEmailCol.Size = new Size(200, 75);
            pnlEmailCol.TabIndex = 2;
            // 
            // pnlRoleCol
            // 
            pnlRoleCol.Controls.Add(pnlRoleBox);
            pnlRoleCol.Controls.Add(lblRole);
            pnlRoleCol.Dock = DockStyle.Fill;
            pnlRoleCol.Location = new Point(3, 84);
            pnlRoleCol.Name = "pnlRoleCol";
            pnlRoleCol.Padding = new Padding(0, 4, 12, 0);
            pnlRoleCol.Size = new Size(332, 75);
            pnlRoleCol.TabIndex = 3;
            // 
            // pnlRoleBox
            // 
            pnlRoleBox.Controls.Add(cboRole);
            pnlRoleBox.Dock = DockStyle.Fill;
            pnlRoleBox.Location = new Point(0, 25);
            pnlRoleBox.Margin = new Padding(0, 4, 0, 0);
            pnlRoleBox.Name = "pnlRoleBox";
            pnlRoleBox.Padding = new Padding(12, 8, 12, 8);
            pnlRoleBox.Size = new Size(320, 50);
            pnlRoleBox.TabIndex = 0;
            // 
            // cboRole
            // 
            cboRole.Dock = DockStyle.Fill;
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.FlatStyle = FlatStyle.Flat;
            cboRole.Font = new Font("Segoe UI", 10.5F);
            cboRole.FormattingEnabled = true;
            cboRole.Location = new Point(12, 8);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(296, 31);
            cboRole.TabIndex = 3;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.BackColor = Color.Transparent;
            lblRole.Dock = DockStyle.Top;
            lblRole.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRole.ForeColor = Color.FromArgb(30, 41, 59);
            lblRole.Location = new Point(0, 4);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(44, 21);
            lblRole.TabIndex = 1;
            lblRole.Text = "Role";
            // 
            // pnlPasswordCol
            // 
            pnlPasswordCol.Controls.Add(pnlPasswordBox);
            pnlPasswordCol.Controls.Add(lblPassword);
            pnlPasswordCol.Dock = DockStyle.Fill;
            pnlPasswordCol.Location = new Point(341, 84);
            pnlPasswordCol.Name = "pnlPasswordCol";
            pnlPasswordCol.Padding = new Padding(6, 4, 6, 0);
            pnlPasswordCol.Size = new Size(332, 75);
            pnlPasswordCol.TabIndex = 4;
            // 
            // pnlPasswordBox
            // 
            pnlPasswordBox.Controls.Add(tlpPasswordInner);
            pnlPasswordBox.Dock = DockStyle.Fill;
            pnlPasswordBox.Location = new Point(6, 25);
            pnlPasswordBox.Name = "pnlPasswordBox";
            pnlPasswordBox.Padding = new Padding(14, 0, 8, 0);
            pnlPasswordBox.Size = new Size(320, 50);
            pnlPasswordBox.TabIndex = 0;
            // 
            // tlpPasswordInner
            // 
            tlpPasswordInner.ColumnCount = 2;
            tlpPasswordInner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpPasswordInner.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56F));
            tlpPasswordInner.Controls.Add(txtPassword, 0, 0);
            tlpPasswordInner.Controls.Add(btnTogglePassword, 1, 0);
            tlpPasswordInner.Dock = DockStyle.Fill;
            tlpPasswordInner.Location = new Point(14, 0);
            tlpPasswordInner.Name = "tlpPasswordInner";
            tlpPasswordInner.RowCount = 1;
            tlpPasswordInner.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpPasswordInner.Size = new Size(298, 50);
            tlpPasswordInner.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Dock = DockStyle.Fill;
            txtPassword.Font = new Font("Segoe UI", 10.5F);
            txtPassword.Location = new Point(0, 12);
            txtPassword.Margin = new Padding(0, 12, 4, 0);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(238, 24);
            txtPassword.TabIndex = 4;
            // 
            // btnTogglePassword
            // 
            btnTogglePassword.BackColor = Color.Transparent;
            btnTogglePassword.Dock = DockStyle.Fill;
            btnTogglePassword.FlatStyle = FlatStyle.Flat;
            btnTogglePassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTogglePassword.ForeColor = Color.FromArgb(185, 28, 28);
            btnTogglePassword.Location = new Point(245, 3);
            btnTogglePassword.Name = "btnTogglePassword";
            btnTogglePassword.Size = new Size(50, 44);
            btnTogglePassword.TabIndex = 5;
            btnTogglePassword.Text = "Hiện";
            btnTogglePassword.UseVisualStyleBackColor = false;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.BackColor = Color.Transparent;
            lblPassword.Dock = DockStyle.Top;
            lblPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(30, 41, 59);
            lblPassword.Location = new Point(6, 4);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(82, 21);
            lblPassword.TabIndex = 1;
            lblPassword.Text = "Password";
            // 
            // pnlPhoneCol
            // 
            pnlPhoneCol.Location = new Point(679, 84);
            pnlPhoneCol.Name = "pnlPhoneCol";
            pnlPhoneCol.Size = new Size(200, 75);
            pnlPhoneCol.TabIndex = 5;
            // 
            // lblCardTitle
            // 
            lblCardTitle.AutoSize = true;
            lblCardTitle.BackColor = Color.Transparent;
            lblCardTitle.Dock = DockStyle.Top;
            lblCardTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCardTitle.ForeColor = Color.FromArgb(185, 28, 28);
            lblCardTitle.Location = new Point(22, 14);
            lblCardTitle.Name = "lblCardTitle";
            lblCardTitle.Padding = new Padding(0, 0, 0, 8);
            lblCardTitle.Size = new Size(220, 36);
            lblCardTitle.TabIndex = 1;
            lblCardTitle.Text = "Thông tin người dùng";
            // 
            // lblID
            // 
            lblID.Location = new Point(0, 0);
            lblID.Name = "lblID";
            lblID.Size = new Size(100, 23);
            lblID.TabIndex = 0;
            // 
            // pnlIdBox
            // 
            pnlIdBox.Location = new Point(0, 0);
            pnlIdBox.Name = "pnlIdBox";
            pnlIdBox.Size = new Size(200, 100);
            pnlIdBox.TabIndex = 0;
            // 
            // txtID
            // 
            txtID.Location = new Point(0, 0);
            txtID.Name = "txtID";
            txtID.Size = new Size(100, 27);
            txtID.TabIndex = 0;
            // 
            // lblFullname
            // 
            lblFullname.Location = new Point(0, 0);
            lblFullname.Name = "lblFullname";
            lblFullname.Size = new Size(100, 23);
            lblFullname.TabIndex = 0;
            // 
            // pnlFullnameBox
            // 
            pnlFullnameBox.Location = new Point(0, 0);
            pnlFullnameBox.Name = "pnlFullnameBox";
            pnlFullnameBox.Size = new Size(200, 100);
            pnlFullnameBox.TabIndex = 0;
            // 
            // txtFullname
            // 
            txtFullname.Location = new Point(0, 0);
            txtFullname.Name = "txtFullname";
            txtFullname.Size = new Size(100, 27);
            txtFullname.TabIndex = 0;
            // 
            // lblEmail
            // 
            lblEmail.Location = new Point(0, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(100, 23);
            lblEmail.TabIndex = 0;
            // 
            // pnlEmailBox
            // 
            pnlEmailBox.Location = new Point(0, 0);
            pnlEmailBox.Name = "pnlEmailBox";
            pnlEmailBox.Size = new Size(200, 100);
            pnlEmailBox.TabIndex = 0;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(0, 0);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(100, 27);
            txtEmail.TabIndex = 0;
            // 
            // lblPhone
            // 
            lblPhone.Location = new Point(0, 0);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(100, 23);
            lblPhone.TabIndex = 0;
            // 
            // pnlPhoneBox
            // 
            pnlPhoneBox.Location = new Point(0, 0);
            pnlPhoneBox.Name = "pnlPhoneBox";
            pnlPhoneBox.Size = new Size(200, 100);
            pnlPhoneBox.TabIndex = 0;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(0, 0);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(100, 27);
            txtPhone.TabIndex = 0;
            // 
            // pnlActionBar
            // 
            pnlActionBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlActionBar.BackColor = Color.Transparent;
            pnlActionBar.Controls.Add(btnBack);
            pnlActionBar.Controls.Add(pnlSearchBox);
            pnlActionBar.Controls.Add(btnClear);
            pnlActionBar.Controls.Add(btnDelete);
            pnlActionBar.Controls.Add(btnUpdate);
            pnlActionBar.Controls.Add(btnAdd);
            pnlActionBar.Location = new Point(22, 260);
            pnlActionBar.Name = "pnlActionBar";
            pnlActionBar.Size = new Size(1060, 52);
            pnlActionBar.TabIndex = 1;
            // 
            // btnBack
            // 
            btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBack.Location = new Point(960, 2);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(100, 48);
            btnBack.TabIndex = 5;
            btnBack.Text = "Back";
            // 
            // pnlSearchBox
            // 
            pnlSearchBox.Controls.Add(txtSearch);
            pnlSearchBox.Location = new Point(662, 2);
            pnlSearchBox.Name = "pnlSearchBox";
            pnlSearchBox.Padding = new Padding(14, 12, 14, 8);
            pnlSearchBox.Size = new Size(286, 48);
            pnlSearchBox.TabIndex = 6;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Font = new Font("Segoe UI", 10.5F);
            txtSearch.Location = new Point(14, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search...";
            txtSearch.Size = new Size(258, 24);
            txtSearch.TabIndex = 4;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClear.Location = new Point(366, 2);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(104, 48);
            btnClear.TabIndex = 3;
            btnClear.Text = "Clear";
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDelete.Location = new Point(242, 2);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 48);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUpdate.Location = new Point(114, 2);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(116, 48);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "Update";
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdd.Location = new Point(0, 2);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(102, 48);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add";
            // 
            // pnlGridCard
            // 
            pnlGridCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlGridCard.Controls.Add(dgvUsers);
            pnlGridCard.Location = new Point(22, 326);
            pnlGridCard.Name = "pnlGridCard";
            pnlGridCard.Padding = new Padding(2);
            pnlGridCard.Size = new Size(1060, 322);
            pnlGridCard.TabIndex = 2;
            // 
            // dgvUsers
            // 
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BorderStyle = BorderStyle.None;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.Location = new Point(2, 2);
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.RowHeadersWidth = 51;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(1056, 318);
            dgvUsers.TabIndex = 0;
            // 
            // FormUser
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1104, 670);
            Controls.Add(pnlGridCard);
            Controls.Add(pnlActionBar);
            Controls.Add(pnlFormCard);
            MinimumSize = new Size(920, 560);
            Name = "FormUser";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "K A Taec - FormUser";
            pnlFormCard.ResumeLayout(false);
            pnlFormCard.PerformLayout();
            tlpFields.ResumeLayout(false);
            pnlRoleCol.ResumeLayout(false);
            pnlRoleCol.PerformLayout();
            pnlRoleBox.ResumeLayout(false);
            pnlPasswordCol.ResumeLayout(false);
            pnlPasswordCol.PerformLayout();
            pnlPasswordBox.ResumeLayout(false);
            tlpPasswordInner.ResumeLayout(false);
            tlpPasswordInner.PerformLayout();
            pnlActionBar.ResumeLayout(false);
            pnlSearchBox.ResumeLayout(false);
            pnlSearchBox.PerformLayout();
            pnlGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
        }

        private static void ConfigureFieldColumn(
            Panel col, Label lbl, string lblName, string lblText,
            Panel box, string boxName, TextBox txt, string txtName, int tabIndex,
            int leftPad = 6, int rightPad = 6)
        {
            col.Dock = DockStyle.Fill;
            col.Padding = new Padding(leftPad, 0, rightPad, 0);

            lbl.AutoSize = true;
            lbl.BackColor = System.Drawing.Color.Transparent;
            lbl.Dock = DockStyle.Top;
            lbl.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lbl.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lbl.Name = lblName;
            lbl.Text = lblText;

            box.Dock = DockStyle.Fill;
            box.Margin = new Padding(0, 4, 0, 0);
            box.Name = boxName;
            box.Padding = new Padding(14, 12, 14, 8);

            txt.BorderStyle = BorderStyle.None;
            txt.Dock = DockStyle.Fill;
            txt.Font = new Font("Segoe UI", 10.5F);
            txt.Name = txtName;
            txt.TabIndex = tabIndex;

            box.Controls.Add(txt);
            col.Controls.Add(box);
            col.Controls.Add(lbl);
        }

        #endregion

        private Panel pnlFormCard;
        private Label lblCardTitle;
        private TableLayoutPanel tlpFields;

        private Panel pnlIdCol;
        private Label lblID;
        private Panel pnlIdBox;
        private TextBox txtID;

        private Panel pnlFullnameCol;
        private Label lblFullname;
        private Panel pnlFullnameBox;
        private TextBox txtFullname;

        private Panel pnlEmailCol;
        private Label lblEmail;
        private Panel pnlEmailBox;
        private TextBox txtEmail;

        private Panel pnlRoleCol;
        private Label lblRole;
        private Panel pnlRoleBox;
        private ComboBox cboRole;

        private Panel pnlPasswordCol;
        private Label lblPassword;
        private Panel pnlPasswordBox;
        private TableLayoutPanel tlpPasswordInner;
        private TextBox txtPassword;
        private Button btnTogglePassword;

        private Panel pnlPhoneCol;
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
