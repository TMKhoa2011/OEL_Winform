namespace OEL_PMUD
{
    partial class FormUser
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblID = new Label();
            lblFullname = new Label();
            lblEmail = new Label();
            lblRole = new Label();
            txtID = new TextBox();
            txtFullname = new TextBox();
            txtEmail = new TextBox();
            cboRole = new ComboBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnBack = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            dgvUsers = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Font = new Font("Segoe UI", 10F);
            lblID.Location = new Point(28, 59);
            lblID.Name = "lblID";
            lblID.Size = new Size(27, 23);
            lblID.TabIndex = 0;
            lblID.Text = "ID";
            // 
            // lblFullname
            // 
            lblFullname.AutoSize = true;
            lblFullname.Font = new Font("Segoe UI", 10F);
            lblFullname.Location = new Point(258, 58);
            lblFullname.Name = "lblFullname";
            lblFullname.Size = new Size(87, 23);
            lblFullname.TabIndex = 1;
            lblFullname.Text = "Full Name";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10F);
            lblEmail.Location = new Point(604, 63);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(51, 23);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email";
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI", 10F);
            lblRole.Location = new Point(12, 109);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(43, 23);
            lblRole.TabIndex = 3;
            lblRole.Text = "Role";
            // 
            // txtID
            // 
            txtID.Font = new Font("Segoe UI", 10F);
            txtID.Location = new Point(61, 55);
            txtID.Name = "txtID";
            txtID.Size = new Size(191, 30);
            txtID.TabIndex = 4;
            // 
            // txtFullname
            // 
            txtFullname.Location = new Point(351, 55);
            txtFullname.Name = "txtFullname";
            txtFullname.Size = new Size(247, 27);
            txtFullname.TabIndex = 5;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(669, 54);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(284, 30);
            txtEmail.TabIndex = 6;
            // 
            // cboRole
            // 
            cboRole.Font = new Font("Segoe UI", 10F);
            cboRole.FormattingEnabled = true;
            cboRole.Location = new Point(61, 106);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(256, 31);
            cboRole.TabIndex = 7;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.Location = new Point(323, 109);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(80, 23);
            lblPassword.TabIndex = 8;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(409, 106);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(189, 30);
            txtPassword.TabIndex = 9;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 10F);
            lblPhone.Location = new Point(604, 113);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(59, 23);
            lblPhone.TabIndex = 10;
            lblPhone.Text = "Phone";
            // 
            // txtPhone
            // 
            txtPhone.Font = new Font("Segoe UI", 10F);
            txtPhone.Location = new Point(669, 110);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(284, 30);
            txtPhone.TabIndex = 11;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 10F);
            btnAdd.Location = new Point(61, 181);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(133, 36);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Segoe UI", 10F);
            btnUpdate.Location = new Point(242, 181);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(133, 36);
            btnUpdate.TabIndex = 13;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Segoe UI", 10F);
            btnDelete.Location = new Point(421, 181);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(133, 36);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 10F);
            btnClear.Location = new Point(614, 181);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(133, 36);
            btnClear.TabIndex = 15;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnBack
            // 
            btnBack.Font = new Font("Segoe UI", 10F);
            btnBack.Location = new Point(801, 181);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(133, 36);
            btnBack.TabIndex = 16;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 10F);
            lblSearch.Location = new Point(12, 246);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(61, 23);
            lblSearch.TabIndex = 17;
            lblSearch.Text = "Search";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(79, 243);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(403, 30);
            txtSearch.TabIndex = 18;
            // 
            // dgvUsers
            // 
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Location = new Point(12, 292);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.RowHeadersWidth = 51;
            dgvUsers.Size = new Size(1029, 283);
            dgvUsers.TabIndex = 19;
            // 
            // FormUser
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1053, 595);
            Controls.Add(dgvUsers);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(btnBack);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtPhone);
            Controls.Add(lblPhone);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(cboRole);
            Controls.Add(txtEmail);
            Controls.Add(txtFullname);
            Controls.Add(txtID);
            Controls.Add(lblRole);
            Controls.Add(lblEmail);
            Controls.Add(lblFullname);
            Controls.Add(lblID);
            Name = "FormUser";
            Text = "FormUser";
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblID;
        private Label lblFullname;
        private Label lblEmail;
        private Label lblRole;
        private TextBox txtID;
        private TextBox txtFullname;
        private TextBox txtEmail;
        private ComboBox cboRole;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblPhone;
        private TextBox txtPhone;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnBack;
        private Label lblSearch;
        private TextBox txtSearch;
        private DataGridView dgvUsers;
    }
}