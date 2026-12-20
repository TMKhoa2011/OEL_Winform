namespace OEL_PMUD
{
    partial class FormAdminMain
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
            pnlSidebar = new Panel();
            lblBrand = new Label();
            btnNavHome = new Button();
            btnNavTopics = new Button();
            btnNavQuestions = new Button();
            btnNavExams = new Button();
            btnNavResults = new Button();
            btnNavUsers = new Button();
            btnNavLogout = new Button();
            pnlMain = new Panel();
            pnlHero = new Panel();
            lblWelcome = new Label();
            lblHeroRole = new Label();
            lblHeroDesc = new Label();
            picGraduationCap = new PictureBox();
            tblCards = new TableLayoutPanel();
            cardTopics = new Panel();
            lblCardTopicsTitle = new Label();
            lblCardTopicsSub = new Label();
            btnTopics = new Button();
            cardQuestions = new Panel();
            lblCardQuestionsTitle = new Label();
            lblCardQuestionsSub = new Label();
            btnQuestions = new Button();
            cardExams = new Panel();
            lblCardExamsTitle = new Label();
            lblCardExamsSub = new Label();
            btnExams = new Button();
            cardResults = new Panel();
            lblCardResultsTitle = new Label();
            lblCardResultsSub = new Label();
            btnResults = new Button();
            cardUsers = new Panel();
            lblCardUsersTitle = new Label();
            lblCardUsersSub = new Label();
            btnUsers = new Button();
            cardLogout = new Panel();
            lblCardLogoutTitle = new Label();
            lblCardLogoutSub = new Label();
            btnLogout = new Button();
            pnlSidebar.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlHero.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picGraduationCap).BeginInit();
            tblCards.SuspendLayout();
            cardTopics.SuspendLayout();
            cardQuestions.SuspendLayout();
            cardExams.SuspendLayout();
            cardResults.SuspendLayout();
            cardUsers.SuspendLayout();
            cardLogout.SuspendLayout();
            SuspendLayout();
            //
            // pnlSidebar
            //
            pnlSidebar.BackColor = System.Drawing.Color.White;
            pnlSidebar.Controls.Add(btnNavLogout);
            pnlSidebar.Controls.Add(btnNavUsers);
            pnlSidebar.Controls.Add(btnNavResults);
            pnlSidebar.Controls.Add(btnNavExams);
            pnlSidebar.Controls.Add(btnNavQuestions);
            pnlSidebar.Controls.Add(btnNavTopics);
            pnlSidebar.Controls.Add(btnNavHome);
            pnlSidebar.Controls.Add(lblBrand);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Padding = new Padding(12, 16, 12, 16);
            pnlSidebar.Size = new Size(225, 670);
            pnlSidebar.TabIndex = 0;
            //
            // lblBrand
            //
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblBrand.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            lblBrand.Location = new Point(18, 20);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(116, 37);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "K A Taec";
            //
            // btnNavHome
            //
            btnNavHome.Location = new Point(14, 78);
            btnNavHome.Name = "btnNavHome";
            btnNavHome.Size = new Size(197, 44);
            btnNavHome.TabIndex = 1;
            btnNavHome.Text = "  Trang chủ";
            //
            // btnNavTopics
            //
            btnNavTopics.Location = new Point(14, 132);
            btnNavTopics.Name = "btnNavTopics";
            btnNavTopics.Size = new Size(197, 44);
            btnNavTopics.TabIndex = 2;
            btnNavTopics.Text = "  Chủ đề";
            //
            // btnNavQuestions
            //
            btnNavQuestions.Location = new Point(14, 186);
            btnNavQuestions.Name = "btnNavQuestions";
            btnNavQuestions.Size = new Size(197, 44);
            btnNavQuestions.TabIndex = 3;
            btnNavQuestions.Text = "  Câu hỏi";
            //
            // btnNavExams
            //
            btnNavExams.Location = new Point(14, 240);
            btnNavExams.Name = "btnNavExams";
            btnNavExams.Size = new Size(197, 44);
            btnNavExams.TabIndex = 4;
            btnNavExams.Text = "  Đề thi";
            //
            // btnNavResults
            //
            btnNavResults.Location = new Point(14, 294);
            btnNavResults.Name = "btnNavResults";
            btnNavResults.Size = new Size(197, 44);
            btnNavResults.TabIndex = 5;
            btnNavResults.Text = "  Kết quả thi";
            //
            // btnNavUsers
            //
            btnNavUsers.Location = new Point(14, 348);
            btnNavUsers.Name = "btnNavUsers";
            btnNavUsers.Size = new Size(197, 44);
            btnNavUsers.TabIndex = 6;
            btnNavUsers.Text = "  Người dùng";
            //
            // btnNavLogout
            //
            btnNavLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnNavLogout.Location = new Point(14, 604);
            btnNavLogout.Name = "btnNavLogout";
            btnNavLogout.Size = new Size(197, 42);
            btnNavLogout.TabIndex = 7;
            btnNavLogout.Text = "  Đăng xuất";
            //
            // pnlMain
            //
            pnlMain.BackColor = System.Drawing.Color.FromArgb(249, 245, 245);
            pnlMain.Controls.Add(tblCards);
            pnlMain.Controls.Add(pnlHero);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(225, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(24, 20, 24, 20);
            pnlMain.Size = new Size(955, 670);
            pnlMain.TabIndex = 1;
            //
            // pnlHero
            //
            pnlHero.Controls.Add(picGraduationCap);
            pnlHero.Controls.Add(lblHeroDesc);
            pnlHero.Controls.Add(lblHeroRole);
            pnlHero.Controls.Add(lblWelcome);
            pnlHero.Dock = DockStyle.Top;
            pnlHero.Location = new Point(24, 20);
            pnlHero.Name = "pnlHero";
            pnlHero.Size = new Size(907, 152);
            pnlHero.TabIndex = 0;
            //
            // lblWelcome
            //
            lblWelcome.AutoSize = true;
            lblWelcome.BackColor = System.Drawing.Color.Transparent;
            lblWelcome.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblWelcome.ForeColor = System.Drawing.Color.White;
            lblWelcome.Location = new Point(28, 22);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(340, 50);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Admin Control Panel";
            //
            // lblHeroRole
            //
            lblHeroRole.AutoSize = true;
            lblHeroRole.BackColor = System.Drawing.Color.Transparent;
            lblHeroRole.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHeroRole.ForeColor = System.Drawing.Color.FromArgb(254, 226, 226);
            lblHeroRole.Location = new Point(30, 74);
            lblHeroRole.Name = "lblHeroRole";
            lblHeroRole.Size = new Size(123, 28);
            lblHeroRole.TabIndex = 1;
            lblHeroRole.Text = "Quản trị viên";
            //
            // lblHeroDesc
            //
            lblHeroDesc.AutoSize = true;
            lblHeroDesc.BackColor = System.Drawing.Color.Transparent;
            lblHeroDesc.Font = new Font("Segoe UI", 9.5F);
            lblHeroDesc.ForeColor = System.Drawing.Color.FromArgb(255, 241, 242);
            lblHeroDesc.Location = new Point(30, 106);
            lblHeroDesc.Name = "lblHeroDesc";
            lblHeroDesc.Size = new Size(440, 21);
            lblHeroDesc.TabIndex = 2;
            lblHeroDesc.Text = "Hệ thống ôn thi ngoại ngữ - Quản lý chủ đề, câu hỏi, đề thi và người dùng";
            //
            // picGraduationCap
            //
            picGraduationCap.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            picGraduationCap.BackColor = System.Drawing.Color.Transparent;
            picGraduationCap.Location = new Point(795, 34);
            picGraduationCap.Name = "picGraduationCap";
            picGraduationCap.Size = new Size(86, 86);
            picGraduationCap.TabIndex = 3;
            picGraduationCap.TabStop = false;
            //
            // tblCards
            //
            tblCards.ColumnCount = 3;
            tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tblCards.Controls.Add(cardTopics, 0, 0);
            tblCards.Controls.Add(cardQuestions, 1, 0);
            tblCards.Controls.Add(cardExams, 2, 0);
            tblCards.Controls.Add(cardResults, 0, 1);
            tblCards.Controls.Add(cardUsers, 1, 1);
            tblCards.Controls.Add(cardLogout, 2, 1);
            tblCards.Dock = DockStyle.Fill;
            tblCards.Location = new Point(24, 172);
            tblCards.Name = "tblCards";
            tblCards.Padding = new Padding(0, 16, 0, 0);
            tblCards.RowCount = 2;
            tblCards.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblCards.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblCards.Size = new Size(907, 478);
            tblCards.TabIndex = 1;
            //
            // cardTopics
            //
            cardTopics.Controls.Add(btnTopics);
            cardTopics.Controls.Add(lblCardTopicsSub);
            cardTopics.Controls.Add(lblCardTopicsTitle);
            cardTopics.Dock = DockStyle.Fill;
            cardTopics.Margin = new Padding(0, 0, 14, 14);
            cardTopics.Name = "cardTopics";
            cardTopics.TabIndex = 0;
            //
            // lblCardTopicsTitle
            //
            lblCardTopicsTitle.AutoSize = true;
            lblCardTopicsTitle.BackColor = System.Drawing.Color.Transparent;
            lblCardTopicsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCardTopicsTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblCardTopicsTitle.Location = new Point(20, 106);
            lblCardTopicsTitle.Name = "lblCardTopicsTitle";
            lblCardTopicsTitle.Size = new Size(158, 28);
            lblCardTopicsTitle.Text = "1. Manage Topics";
            //
            // lblCardTopicsSub
            //
            lblCardTopicsSub.AutoSize = true;
            lblCardTopicsSub.BackColor = System.Drawing.Color.Transparent;
            lblCardTopicsSub.Font = new Font("Segoe UI", 9.5F);
            lblCardTopicsSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblCardTopicsSub.Location = new Point(20, 138);
            lblCardTopicsSub.Name = "lblCardTopicsSub";
            lblCardTopicsSub.Size = new Size(106, 21);
            lblCardTopicsSub.Text = "Quản lý chủ đề";
            //
            // btnTopics
            //
            btnTopics.FlatAppearance.BorderSize = 0;
            btnTopics.FlatStyle = FlatStyle.Flat;
            btnTopics.Location = new Point(20, 170);
            btnTopics.Name = "btnTopics";
            btnTopics.Size = new Size(1, 1);
            btnTopics.Text = "1. Manage Topics";
            btnTopics.Visible = false;
            //
            // cardQuestions
            //
            cardQuestions.Controls.Add(btnQuestions);
            cardQuestions.Controls.Add(lblCardQuestionsSub);
            cardQuestions.Controls.Add(lblCardQuestionsTitle);
            cardQuestions.Dock = DockStyle.Fill;
            cardQuestions.Margin = new Padding(7, 0, 7, 14);
            cardQuestions.Name = "cardQuestions";
            cardQuestions.TabIndex = 1;
            //
            // lblCardQuestionsTitle
            //
            lblCardQuestionsTitle.AutoSize = true;
            lblCardQuestionsTitle.BackColor = System.Drawing.Color.Transparent;
            lblCardQuestionsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCardQuestionsTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblCardQuestionsTitle.Location = new Point(20, 106);
            lblCardQuestionsTitle.Name = "lblCardQuestionsTitle";
            lblCardQuestionsTitle.Size = new Size(192, 28);
            lblCardQuestionsTitle.Text = "2. Manage Questions";
            //
            // lblCardQuestionsSub
            //
            lblCardQuestionsSub.AutoSize = true;
            lblCardQuestionsSub.BackColor = System.Drawing.Color.Transparent;
            lblCardQuestionsSub.Font = new Font("Segoe UI", 9.5F);
            lblCardQuestionsSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblCardQuestionsSub.Location = new Point(20, 138);
            lblCardQuestionsSub.Name = "lblCardQuestionsSub";
            lblCardQuestionsSub.Size = new Size(116, 21);
            lblCardQuestionsSub.Text = "Quản lý câu hỏi";
            //
            // btnQuestions
            //
            btnQuestions.FlatAppearance.BorderSize = 0;
            btnQuestions.FlatStyle = FlatStyle.Flat;
            btnQuestions.Location = new Point(20, 170);
            btnQuestions.Name = "btnQuestions";
            btnQuestions.Size = new Size(1, 1);
            btnQuestions.Text = "2. Manage Questions";
            btnQuestions.Visible = false;
            //
            // cardExams
            //
            cardExams.Controls.Add(btnExams);
            cardExams.Controls.Add(lblCardExamsSub);
            cardExams.Controls.Add(lblCardExamsTitle);
            cardExams.Dock = DockStyle.Fill;
            cardExams.Margin = new Padding(14, 0, 0, 14);
            cardExams.Name = "cardExams";
            cardExams.TabIndex = 2;
            //
            // lblCardExamsTitle
            //
            lblCardExamsTitle.AutoSize = true;
            lblCardExamsTitle.BackColor = System.Drawing.Color.Transparent;
            lblCardExamsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCardExamsTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblCardExamsTitle.Location = new Point(20, 106);
            lblCardExamsTitle.Name = "lblCardExamsTitle";
            lblCardExamsTitle.Size = new Size(167, 28);
            lblCardExamsTitle.Text = "3. Manage Exams";
            //
            // lblCardExamsSub
            //
            lblCardExamsSub.AutoSize = true;
            lblCardExamsSub.BackColor = System.Drawing.Color.Transparent;
            lblCardExamsSub.Font = new Font("Segoe UI", 9.5F);
            lblCardExamsSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblCardExamsSub.Location = new Point(20, 138);
            lblCardExamsSub.Name = "lblCardExamsSub";
            lblCardExamsSub.Size = new Size(101, 21);
            lblCardExamsSub.Text = "Quản lý đề thi";
            //
            // btnExams
            //
            btnExams.FlatAppearance.BorderSize = 0;
            btnExams.FlatStyle = FlatStyle.Flat;
            btnExams.Location = new Point(20, 170);
            btnExams.Name = "btnExams";
            btnExams.Size = new Size(1, 1);
            btnExams.Text = "3. Manage Exams";
            btnExams.Visible = false;
            //
            // cardResults
            //
            cardResults.Controls.Add(btnResults);
            cardResults.Controls.Add(lblCardResultsSub);
            cardResults.Controls.Add(lblCardResultsTitle);
            cardResults.Dock = DockStyle.Fill;
            cardResults.Margin = new Padding(0, 0, 14, 0);
            cardResults.Name = "cardResults";
            cardResults.TabIndex = 3;
            //
            // lblCardResultsTitle
            //
            lblCardResultsTitle.AutoSize = true;
            lblCardResultsTitle.BackColor = System.Drawing.Color.Transparent;
            lblCardResultsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCardResultsTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblCardResultsTitle.Location = new Point(20, 106);
            lblCardResultsTitle.Name = "lblCardResultsTitle";
            lblCardResultsTitle.Size = new Size(194, 28);
            lblCardResultsTitle.Text = "4. View Exam Results";
            //
            // lblCardResultsSub
            //
            lblCardResultsSub.AutoSize = true;
            lblCardResultsSub.BackColor = System.Drawing.Color.Transparent;
            lblCardResultsSub.Font = new Font("Segoe UI", 9.5F);
            lblCardResultsSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblCardResultsSub.Location = new Point(20, 138);
            lblCardResultsSub.Name = "lblCardResultsSub";
            lblCardResultsSub.Size = new Size(112, 21);
            lblCardResultsSub.Text = "Xem kết quả thi";
            //
            // btnResults
            //
            btnResults.FlatAppearance.BorderSize = 0;
            btnResults.FlatStyle = FlatStyle.Flat;
            btnResults.Location = new Point(20, 170);
            btnResults.Name = "btnResults";
            btnResults.Size = new Size(1, 1);
            btnResults.Text = "4. View Exam Results";
            btnResults.Visible = false;
            //
            // cardUsers
            //
            cardUsers.Controls.Add(btnUsers);
            cardUsers.Controls.Add(lblCardUsersSub);
            cardUsers.Controls.Add(lblCardUsersTitle);
            cardUsers.Dock = DockStyle.Fill;
            cardUsers.Margin = new Padding(7, 0, 7, 0);
            cardUsers.Name = "cardUsers";
            cardUsers.TabIndex = 4;
            //
            // lblCardUsersTitle
            //
            lblCardUsersTitle.AutoSize = true;
            lblCardUsersTitle.BackColor = System.Drawing.Color.Transparent;
            lblCardUsersTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCardUsersTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblCardUsersTitle.Location = new Point(20, 106);
            lblCardUsersTitle.Name = "lblCardUsersTitle";
            lblCardUsersTitle.Size = new Size(165, 28);
            lblCardUsersTitle.Text = "5. Manage Users";
            //
            // lblCardUsersSub
            //
            lblCardUsersSub.AutoSize = true;
            lblCardUsersSub.BackColor = System.Drawing.Color.Transparent;
            lblCardUsersSub.Font = new Font("Segoe UI", 9.5F);
            lblCardUsersSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblCardUsersSub.Location = new Point(20, 138);
            lblCardUsersSub.Name = "lblCardUsersSub";
            lblCardUsersSub.Size = new Size(134, 21);
            lblCardUsersSub.Text = "Quản lý người dùng";
            //
            // btnUsers
            //
            btnUsers.FlatAppearance.BorderSize = 0;
            btnUsers.FlatStyle = FlatStyle.Flat;
            btnUsers.Location = new Point(20, 170);
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(1, 1);
            btnUsers.Text = "5. Manage Users";
            btnUsers.Visible = false;
            //
            // cardLogout
            //
            cardLogout.Controls.Add(btnLogout);
            cardLogout.Controls.Add(lblCardLogoutSub);
            cardLogout.Controls.Add(lblCardLogoutTitle);
            cardLogout.Dock = DockStyle.Fill;
            cardLogout.Margin = new Padding(14, 0, 0, 0);
            cardLogout.Name = "cardLogout";
            cardLogout.TabIndex = 5;
            //
            // lblCardLogoutTitle
            //
            lblCardLogoutTitle.AutoSize = true;
            lblCardLogoutTitle.BackColor = System.Drawing.Color.Transparent;
            lblCardLogoutTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblCardLogoutTitle.ForeColor = System.Drawing.Color.White;
            lblCardLogoutTitle.Location = new Point(20, 106);
            lblCardLogoutTitle.Name = "lblCardLogoutTitle";
            lblCardLogoutTitle.Size = new Size(92, 30);
            lblCardLogoutTitle.Text = "Logout";
            //
            // lblCardLogoutSub
            //
            lblCardLogoutSub.AutoSize = true;
            lblCardLogoutSub.BackColor = System.Drawing.Color.Transparent;
            lblCardLogoutSub.Font = new Font("Segoe UI", 9.5F);
            lblCardLogoutSub.ForeColor = System.Drawing.Color.FromArgb(254, 226, 226);
            lblCardLogoutSub.Location = new Point(20, 138);
            lblCardLogoutSub.Name = "lblCardLogoutSub";
            lblCardLogoutSub.Size = new Size(82, 21);
            lblCardLogoutSub.Text = "Đăng xuất";
            //
            // btnLogout
            //
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Location = new Point(20, 170);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(1, 1);
            btnLogout.Text = "Logout";
            btnLogout.Visible = false;
            //
            // FormAdminMain
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1180, 670);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);
            Name = "FormAdminMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "K A Taec - Admin - Quản trị viên";
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlMain.ResumeLayout(false);
            pnlHero.ResumeLayout(false);
            pnlHero.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picGraduationCap).EndInit();
            tblCards.ResumeLayout(false);
            cardTopics.ResumeLayout(false);
            cardTopics.PerformLayout();
            cardQuestions.ResumeLayout(false);
            cardQuestions.PerformLayout();
            cardExams.ResumeLayout(false);
            cardExams.PerformLayout();
            cardResults.ResumeLayout(false);
            cardResults.PerformLayout();
            cardUsers.ResumeLayout(false);
            cardUsers.PerformLayout();
            cardLogout.ResumeLayout(false);
            cardLogout.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Label lblBrand;
        private Button btnNavHome;
        private Button btnNavTopics;
        private Button btnNavQuestions;
        private Button btnNavExams;
        private Button btnNavResults;
        private Button btnNavUsers;
        private Button btnNavLogout;
        private Panel pnlMain;
        private Panel pnlHero;
        private Label lblWelcome;
        private Label lblHeroRole;
        private Label lblHeroDesc;
        private PictureBox picGraduationCap;
        private TableLayoutPanel tblCards;
        private Panel cardTopics;
        private Label lblCardTopicsTitle;
        private Label lblCardTopicsSub;
        private Button btnTopics;
        private Panel cardQuestions;
        private Label lblCardQuestionsTitle;
        private Label lblCardQuestionsSub;
        private Button btnQuestions;
        private Panel cardExams;
        private Label lblCardExamsTitle;
        private Label lblCardExamsSub;
        private Button btnExams;
        private Panel cardResults;
        private Label lblCardResultsTitle;
        private Label lblCardResultsSub;
        private Button btnResults;
        private Panel cardUsers;
        private Label lblCardUsersTitle;
        private Label lblCardUsersSub;
        private Button btnUsers;
        private Panel cardLogout;
        private Label lblCardLogoutTitle;
        private Label lblCardLogoutSub;
        private Button btnLogout;
    }
}
