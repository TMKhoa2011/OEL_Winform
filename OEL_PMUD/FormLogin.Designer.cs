namespace OEL_PMUD
{
    partial class FormLogin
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
            pnlLeftBanner = new Panel();
            picBanner = new PictureBox();
            pnlRightCard = new Panel();
            lblSystemlogin = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lnkForgotpassword = new LinkLabel();
            btnLogin = new Button();
            btnQuit = new Button();
            pnlLeftBanner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBanner).BeginInit();
            pnlRightCard.SuspendLayout();
            SuspendLayout();
            //
            // pnlLeftBanner
            //
            pnlLeftBanner.BackColor = System.Drawing.Color.FromArgb(153, 27, 27);
            pnlLeftBanner.Controls.Add(picBanner);
            pnlLeftBanner.Dock = DockStyle.Left;
            pnlLeftBanner.Location = new Point(0, 0);
            pnlLeftBanner.Name = "pnlLeftBanner";
            pnlLeftBanner.Size = new Size(340, 480);
            pnlLeftBanner.TabIndex = 0;
            //
            // picBanner
            //
            picBanner.Dock = DockStyle.Fill;
            picBanner.Location = new Point(0, 0);
            picBanner.Name = "picBanner";
            picBanner.Size = new Size(340, 480);
            picBanner.SizeMode = PictureBoxSizeMode.Zoom;
            picBanner.TabIndex = 0;
            picBanner.TabStop = false;
            //
            // pnlRightCard
            //
            pnlRightCard.BackColor = System.Drawing.Color.White;
            pnlRightCard.Controls.Add(btnQuit);
            pnlRightCard.Controls.Add(btnLogin);
            pnlRightCard.Controls.Add(lnkForgotpassword);
            pnlRightCard.Controls.Add(txtPassword);
            pnlRightCard.Controls.Add(lblPassword);
            pnlRightCard.Controls.Add(txtUsername);
            pnlRightCard.Controls.Add(lblUsername);
            pnlRightCard.Controls.Add(lblSystemlogin);
            pnlRightCard.Dock = DockStyle.Fill;
            pnlRightCard.Location = new Point(340, 0);
            pnlRightCard.Name = "pnlRightCard";
            pnlRightCard.Size = new Size(520, 480);
            pnlRightCard.TabIndex = 1;
            //
            // lblSystemlogin
            //
            lblSystemlogin.AutoSize = true;
            lblSystemlogin.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblSystemlogin.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            lblSystemlogin.Location = new Point(64, 52);
            lblSystemlogin.Name = "lblSystemlogin";
            lblSystemlogin.Size = new Size(192, 46);
            lblSystemlogin.TabIndex = 0;
            lblSystemlogin.Text = "Đăng nhập";
            //
            // lblUsername
            //
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUsername.Location = new Point(64, 128);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(87, 23);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username";
            //
            // txtUsername
            //
            txtUsername.Font = new Font("Segoe UI", 10.5F);
            txtUsername.Location = new Point(64, 156);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(388, 32);
            txtUsername.TabIndex = 2;
            //
            // lblPassword
            //
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPassword.Location = new Point(64, 206);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(80, 23);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Password";
            //
            // txtPassword
            //
            txtPassword.Font = new Font("Segoe UI", 10.5F);
            txtPassword.Location = new Point(64, 234);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(388, 32);
            txtPassword.TabIndex = 4;
            txtPassword.UseSystemPasswordChar = true;
            //
            // lnkForgotpassword
            //
            lnkForgotpassword.AutoSize = true;
            lnkForgotpassword.Font = new Font("Segoe UI", 9.5F);
            lnkForgotpassword.Location = new Point(328, 274);
            lnkForgotpassword.Name = "lnkForgotpassword";
            lnkForgotpassword.Size = new Size(124, 21);
            lnkForgotpassword.TabIndex = 5;
            lnkForgotpassword.TabStop = true;
            lnkForgotpassword.Text = "Forgot Password?";
            lnkForgotpassword.LinkClicked += lnkForgotPassword_LinkClicked;
            //
            // btnLogin
            //
            btnLogin.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnLogin.Location = new Point(64, 314);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(388, 44);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            //
            // btnQuit
            //
            btnQuit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnQuit.Location = new Point(332, 396);
            btnQuit.Name = "btnQuit";
            btnQuit.Size = new Size(120, 38);
            btnQuit.TabIndex = 7;
            btnQuit.Text = "Quit";
            btnQuit.UseVisualStyleBackColor = true;
            btnQuit.Click += btnExit_Click;
            //
            // FormLogin
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(860, 480);
            Controls.Add(pnlRightCard);
            Controls.Add(pnlLeftBanner);
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "OEL_PMUD - Login";
            pnlLeftBanner.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picBanner).EndInit();
            pnlRightCard.ResumeLayout(false);
            pnlRightCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLeftBanner;
        private PictureBox picBanner;
        private Panel pnlRightCard;
        private Label lblSystemlogin;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnQuit;
        private LinkLabel lnkForgotpassword;
    }
}
