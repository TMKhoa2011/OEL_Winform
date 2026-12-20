namespace OEL_PMUD
{
    partial class FormForgotPassword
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
            pnlLeftBrand = new Panel();
            picBrandLogo = new PictureBox();
            pnlRightContent = new Panel();
            lblResetpassword = new Label();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPhonenumber = new Label();
            txtPhonenumber = new TextBox();
            lblNewpassword = new Label();
            txtNewpassword = new TextBox();
            btnResetpassword = new Button();
            btnBack = new Button();
            pnlLeftBrand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBrandLogo).BeginInit();
            pnlRightContent.SuspendLayout();
            SuspendLayout();
            //
            // pnlLeftBrand
            //
            pnlLeftBrand.BackColor = System.Drawing.Color.FromArgb(153, 27, 27);
            pnlLeftBrand.Controls.Add(picBrandLogo);
            pnlLeftBrand.Dock = DockStyle.Left;
            pnlLeftBrand.Location = new Point(0, 0);
            pnlLeftBrand.Name = "pnlLeftBrand";
            pnlLeftBrand.Size = new Size(340, 520);
            pnlLeftBrand.TabIndex = 0;
            //
            // picBrandLogo
            //
            picBrandLogo.BackColor = System.Drawing.Color.FromArgb(153, 27, 27);
            picBrandLogo.Dock = DockStyle.Fill;
            picBrandLogo.Location = new Point(0, 0);
            picBrandLogo.Name = "picBrandLogo";
            picBrandLogo.Size = new Size(340, 520);
            picBrandLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picBrandLogo.TabIndex = 0;
            picBrandLogo.TabStop = false;
            //
            // pnlRightContent
            //
            pnlRightContent.BackColor = System.Drawing.Color.White;
            pnlRightContent.Controls.Add(btnBack);
            pnlRightContent.Controls.Add(btnResetpassword);
            pnlRightContent.Controls.Add(txtNewpassword);
            pnlRightContent.Controls.Add(lblNewpassword);
            pnlRightContent.Controls.Add(txtPhonenumber);
            pnlRightContent.Controls.Add(lblPhonenumber);
            pnlRightContent.Controls.Add(txtEmail);
            pnlRightContent.Controls.Add(lblEmail);
            pnlRightContent.Controls.Add(lblResetpassword);
            pnlRightContent.Dock = DockStyle.Fill;
            pnlRightContent.Location = new Point(340, 0);
            pnlRightContent.Name = "pnlRightContent";
            pnlRightContent.Size = new Size(560, 520);
            pnlRightContent.TabIndex = 1;
            //
            // lblResetpassword
            //
            lblResetpassword.AutoSize = true;
            lblResetpassword.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblResetpassword.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            lblResetpassword.Location = new Point(56, 38);
            lblResetpassword.Name = "lblResetpassword";
            lblResetpassword.Size = new Size(254, 50);
            lblResetpassword.TabIndex = 0;
            lblResetpassword.Text = "Quên mật khẩu";
            //
            // lblEmail
            //
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblEmail.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblEmail.Location = new Point(58, 118);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(146, 24);
            lblEmail.TabIndex = 1;
            lblEmail.Text = "Registered Email";
            //
            // txtEmail
            //
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 11F);
            txtEmail.Location = new Point(58, 148);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(444, 33);
            txtEmail.TabIndex = 2;
            //
            // lblPhonenumber
            //
            lblPhonenumber.AutoSize = true;
            lblPhonenumber.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblPhonenumber.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblPhonenumber.Location = new Point(58, 198);
            lblPhonenumber.Name = "lblPhonenumber";
            lblPhonenumber.Size = new Size(134, 24);
            lblPhonenumber.TabIndex = 3;
            lblPhonenumber.Text = "Phone Number";
            //
            // txtPhonenumber
            //
            txtPhonenumber.BorderStyle = BorderStyle.FixedSingle;
            txtPhonenumber.Font = new Font("Segoe UI", 11F);
            txtPhonenumber.Location = new Point(58, 228);
            txtPhonenumber.Name = "txtPhonenumber";
            txtPhonenumber.Size = new Size(444, 33);
            txtPhonenumber.TabIndex = 4;
            //
            // lblNewpassword
            //
            lblNewpassword.AutoSize = true;
            lblNewpassword.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblNewpassword.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblNewpassword.Location = new Point(58, 278);
            lblNewpassword.Name = "lblNewpassword";
            lblNewpassword.Size = new Size(127, 24);
            lblNewpassword.TabIndex = 5;
            lblNewpassword.Text = "New Password";
            //
            // txtNewpassword
            //
            txtNewpassword.BorderStyle = BorderStyle.FixedSingle;
            txtNewpassword.Font = new Font("Segoe UI", 11F);
            txtNewpassword.Location = new Point(58, 308);
            txtNewpassword.Name = "txtNewpassword";
            txtNewpassword.Size = new Size(444, 33);
            txtNewpassword.TabIndex = 6;
            txtNewpassword.UseSystemPasswordChar = true;
            //
            // btnResetpassword
            //
            btnResetpassword.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnResetpassword.Location = new Point(58, 372);
            btnResetpassword.Name = "btnResetpassword";
            btnResetpassword.Size = new Size(444, 52);
            btnResetpassword.TabIndex = 7;
            btnResetpassword.Text = "Reset Password";
            btnResetpassword.UseVisualStyleBackColor = false;
            btnResetpassword.Click += btnReset_Click;
            //
            // btnBack
            //
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBack.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnBack.Location = new Point(362, 448);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(140, 46);
            btnBack.TabIndex = 8;
            btnBack.Text = "Back to Login";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            //
            // FormForgotPassword
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 520);
            Controls.Add(pnlRightContent);
            Controls.Add(pnlLeftBrand);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormForgotPassword";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "OEL_PMUD - Forgot Password";
            pnlLeftBrand.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picBrandLogo).EndInit();
            pnlRightContent.ResumeLayout(false);
            pnlRightContent.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLeftBrand;
        private PictureBox picBrandLogo;
        private Panel pnlRightContent;
        private Label lblResetpassword;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPhonenumber;
        private TextBox txtPhonenumber;
        private Label lblNewpassword;
        private TextBox txtNewpassword;
        private Button btnResetpassword;
        private Button btnBack;
    }
}
