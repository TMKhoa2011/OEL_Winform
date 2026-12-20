namespace OEL_PMUD
{
    partial class FormAdminResult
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
            pnlTopCard = new Panel();
            cardKpiPass = new Panel();
            lblKpiPassSub = new Label();
            lblKpipassrate = new Label();
            cardKpiAvg = new Panel();
            lblKpiAvgSub = new Label();
            lblKpiavgscore = new Label();
            cardKpiAttempts = new Panel();
            lblKpiAttemptsSub = new Label();
            lblKpiattempts = new Label();
            cardKpiStudents = new Panel();
            lblKpiStudentsSub = new Label();
            lblKpistudents = new Label();
            btnApplyfilter = new Button();
            cboExamfilter = new ComboBox();
            btnBack = new Button();
            lblTopTitle = new Label();
            tabControl1 = new TabControl();
            tabOverview = new TabPage();
            dgvRecentresults = new DataGridView();
            lblRecentattempts = new Label();
            dgvLeaderboard = new DataGridView();
            lblTopstudent = new Label();
            tabBystudent = new TabPage();
            pnlStudentDetailCard = new Panel();
            pnlStudentHistoryCard = new Panel();
            dgvStudenthistory = new DataGridView();
            lblStudentHistoryTitle = new Label();
            pnlStudentSummary = new Panel();
            lblStudentbest = new Label();
            lblStudentavg = new Label();
            lblStudentattempts = new Label();
            lblStudentname = new Label();
            pnlTrendChart = new Panel();
            dgvStudents = new DataGridView();
            txtSearchstudent = new TextBox();
            pnlTopCard.SuspendLayout();
            cardKpiPass.SuspendLayout();
            cardKpiAvg.SuspendLayout();
            cardKpiAttempts.SuspendLayout();
            cardKpiStudents.SuspendLayout();
            tabControl1.SuspendLayout();
            tabOverview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentresults).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLeaderboard).BeginInit();
            tabBystudent.SuspendLayout();
            pnlStudentDetailCard.SuspendLayout();
            pnlStudentHistoryCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudenthistory).BeginInit();
            pnlStudentSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // pnlTopCard
            // 
            pnlTopCard.Controls.Add(cardKpiPass);
            pnlTopCard.Controls.Add(cardKpiAvg);
            pnlTopCard.Controls.Add(cardKpiAttempts);
            pnlTopCard.Controls.Add(cardKpiStudents);
            pnlTopCard.Controls.Add(btnApplyfilter);
            pnlTopCard.Controls.Add(cboExamfilter);
            pnlTopCard.Controls.Add(btnBack);
            pnlTopCard.Controls.Add(lblTopTitle);
            pnlTopCard.Dock = DockStyle.Top;
            pnlTopCard.Location = new Point(16, 12);
            pnlTopCard.Name = "pnlTopCard";
            pnlTopCard.Padding = new Padding(18, 14, 18, 16);
            pnlTopCard.Size = new Size(1168, 178);
            pnlTopCard.TabIndex = 0;
            // 
            // cardKpiPass
            // 
            cardKpiPass.Controls.Add(lblKpiPassSub);
            cardKpiPass.Controls.Add(lblKpipassrate);
            cardKpiPass.Location = new Point(858, 96);
            cardKpiPass.Name = "cardKpiPass";
            cardKpiPass.Size = new Size(292, 66);
            cardKpiPass.TabIndex = 0;
            // 
            // lblKpiPassSub
            // 
            lblKpiPassSub.AutoSize = true;
            lblKpiPassSub.BackColor = Color.Transparent;
            lblKpiPassSub.Font = new Font("Segoe UI", 9F);
            lblKpiPassSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiPassSub.Location = new Point(18, 40);
            lblKpiPassSub.Name = "lblKpiPassSub";
            lblKpiPassSub.Size = new Size(63, 20);
            lblKpiPassSub.TabIndex = 0;
            lblKpiPassSub.Text = "Tỉ lệ đạt";
            // 
            // lblKpipassrate
            // 
            lblKpipassrate.AutoSize = true;
            lblKpipassrate.BackColor = Color.Transparent;
            lblKpipassrate.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblKpipassrate.ForeColor = Color.FromArgb(185, 28, 28);
            lblKpipassrate.Location = new Point(16, 8);
            lblKpipassrate.Name = "lblKpipassrate";
            lblKpipassrate.Size = new Size(70, 32);
            lblKpipassrate.TabIndex = 1;
            lblKpipassrate.Text = "0.0%";
            // 
            // cardKpiAvg
            // 
            cardKpiAvg.Controls.Add(lblKpiAvgSub);
            cardKpiAvg.Controls.Add(lblKpiavgscore);
            cardKpiAvg.Location = new Point(578, 96);
            cardKpiAvg.Name = "cardKpiAvg";
            cardKpiAvg.Size = new Size(268, 66);
            cardKpiAvg.TabIndex = 1;
            // 
            // lblKpiAvgSub
            // 
            lblKpiAvgSub.AutoSize = true;
            lblKpiAvgSub.BackColor = Color.Transparent;
            lblKpiAvgSub.Font = new Font("Segoe UI", 9F);
            lblKpiAvgSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiAvgSub.Location = new Point(18, 40);
            lblKpiAvgSub.Name = "lblKpiAvgSub";
            lblKpiAvgSub.Size = new Size(117, 20);
            lblKpiAvgSub.TabIndex = 0;
            lblKpiAvgSub.Text = "Điểm trung bình";
            // 
            // lblKpiavgscore
            // 
            lblKpiavgscore.AutoSize = true;
            lblKpiavgscore.BackColor = Color.Transparent;
            lblKpiavgscore.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblKpiavgscore.ForeColor = Color.FromArgb(185, 28, 28);
            lblKpiavgscore.Location = new Point(16, 8);
            lblKpiavgscore.Name = "lblKpiavgscore";
            lblKpiavgscore.Size = new Size(63, 32);
            lblKpiavgscore.TabIndex = 1;
            lblKpiavgscore.Text = "0.00";
            // 
            // cardKpiAttempts
            // 
            cardKpiAttempts.Controls.Add(lblKpiAttemptsSub);
            cardKpiAttempts.Controls.Add(lblKpiattempts);
            cardKpiAttempts.Location = new Point(298, 96);
            cardKpiAttempts.Name = "cardKpiAttempts";
            cardKpiAttempts.Size = new Size(268, 66);
            cardKpiAttempts.TabIndex = 2;
            // 
            // lblKpiAttemptsSub
            // 
            lblKpiAttemptsSub.AutoSize = true;
            lblKpiAttemptsSub.BackColor = Color.Transparent;
            lblKpiAttemptsSub.Font = new Font("Segoe UI", 9F);
            lblKpiAttemptsSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiAttemptsSub.Location = new Point(18, 40);
            lblKpiAttemptsSub.Name = "lblKpiAttemptsSub";
            lblKpiAttemptsSub.Size = new Size(95, 20);
            lblKpiAttemptsSub.TabIndex = 0;
            lblKpiAttemptsSub.Text = "Tổng lượt thi";
            // 
            // lblKpiattempts
            // 
            lblKpiattempts.AutoSize = true;
            lblKpiattempts.BackColor = Color.Transparent;
            lblKpiattempts.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblKpiattempts.ForeColor = Color.FromArgb(185, 28, 28);
            lblKpiattempts.Location = new Point(16, 8);
            lblKpiattempts.Name = "lblKpiattempts";
            lblKpiattempts.Size = new Size(84, 32);
            lblKpiattempts.TabIndex = 1;
            lblKpiattempts.Text = "0 turn";
            // 
            // cardKpiStudents
            // 
            cardKpiStudents.Controls.Add(lblKpiStudentsSub);
            cardKpiStudents.Controls.Add(lblKpistudents);
            cardKpiStudents.Location = new Point(18, 96);
            cardKpiStudents.Name = "cardKpiStudents";
            cardKpiStudents.Size = new Size(268, 66);
            cardKpiStudents.TabIndex = 3;
            // 
            // lblKpiStudentsSub
            // 
            lblKpiStudentsSub.AutoSize = true;
            lblKpiStudentsSub.BackColor = Color.Transparent;
            lblKpiStudentsSub.Font = new Font("Segoe UI", 9F);
            lblKpiStudentsSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiStudentsSub.Location = new Point(18, 40);
            lblKpiStudentsSub.Name = "lblKpiStudentsSub";
            lblKpiStudentsSub.Size = new Size(108, 20);
            lblKpiStudentsSub.TabIndex = 0;
            lblKpiStudentsSub.Text = "Học sinh đã thi";
            // 
            // lblKpistudents
            // 
            lblKpistudents.AutoSize = true;
            lblKpistudents.BackColor = Color.Transparent;
            lblKpistudents.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblKpistudents.ForeColor = Color.FromArgb(185, 28, 28);
            lblKpistudents.Location = new Point(16, 8);
            lblKpistudents.Name = "lblKpistudents";
            lblKpistudents.Size = new Size(119, 32);
            lblKpistudents.TabIndex = 1;
            lblKpistudents.Text = "0 / 20 HS";
            // 
            // btnApplyfilter
            // 
            btnApplyfilter.Location = new Point(556, 44);
            btnApplyfilter.Name = "btnApplyfilter";
            btnApplyfilter.Size = new Size(104, 36);
            btnApplyfilter.TabIndex = 2;
            btnApplyfilter.Text = "Filter";
            // 
            // cboExamfilter
            // 
            cboExamfilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboExamfilter.FormattingEnabled = true;
            cboExamfilter.Location = new Point(124, 46);
            cboExamfilter.Name = "cboExamfilter";
            cboExamfilter.Size = new Size(420, 28);
            cboExamfilter.TabIndex = 1;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(18, 44);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(96, 36);
            btnBack.TabIndex = 0;
            btnBack.Text = "← Back";
            btnBack.Click += btnBack_Click;
            // 
            // lblTopTitle
            // 
            lblTopTitle.AutoSize = true;
            lblTopTitle.BackColor = Color.Transparent;
            lblTopTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTopTitle.ForeColor = Color.FromArgb(185, 28, 28);
            lblTopTitle.Location = new Point(18, 12);
            lblTopTitle.Name = "lblTopTitle";
            lblTopTitle.Size = new Size(227, 25);
            lblTopTitle.TabIndex = 4;
            lblTopTitle.Text = "Filters - General Statistics";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabOverview);
            tabControl1.Controls.Add(tabBystudent);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            tabControl1.Location = new Point(16, 190);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 1;
            tabControl1.Size = new Size(1168, 512);
            tabControl1.TabIndex = 1;
            // 
            // tabOverview
            // 
            tabOverview.BackColor = Color.White;
            tabOverview.Controls.Add(dgvRecentresults);
            tabOverview.Controls.Add(lblRecentattempts);
            tabOverview.Controls.Add(dgvLeaderboard);
            tabOverview.Controls.Add(lblTopstudent);
            tabOverview.Location = new Point(4, 32);
            tabOverview.Name = "tabOverview";
            tabOverview.Padding = new Padding(14);
            tabOverview.Size = new Size(1160, 476);
            tabOverview.TabIndex = 0;
            tabOverview.Text = "Overview and Rankings";
            // 
            // dgvRecentresults
            // 
            dgvRecentresults.ColumnHeadersHeight = 29;
            dgvRecentresults.Dock = DockStyle.Fill;
            dgvRecentresults.Location = new Point(14, 259);
            dgvRecentresults.Name = "dgvRecentresults";
            dgvRecentresults.RowHeadersWidth = 51;
            dgvRecentresults.Size = new Size(1132, 203);
            dgvRecentresults.TabIndex = 0;
            // 
            // lblRecentattempts
            // 
            lblRecentattempts.AutoSize = true;
            lblRecentattempts.Dock = DockStyle.Top;
            lblRecentattempts.ForeColor = Color.FromArgb(185, 28, 28);
            lblRecentattempts.Location = new Point(14, 222);
            lblRecentattempts.Name = "lblRecentattempts";
            lblRecentattempts.Padding = new Padding(0, 10, 0, 4);
            lblRecentattempts.Size = new Size(145, 37);
            lblRecentattempts.TabIndex = 1;
            lblRecentattempts.Text = "Recent Attempts";
            // 
            // dgvLeaderboard
            // 
            dgvLeaderboard.ColumnHeadersHeight = 29;
            dgvLeaderboard.Dock = DockStyle.Top;
            dgvLeaderboard.Location = new Point(14, 37);
            dgvLeaderboard.Name = "dgvLeaderboard";
            dgvLeaderboard.RowHeadersWidth = 51;
            dgvLeaderboard.Size = new Size(1132, 185);
            dgvLeaderboard.TabIndex = 2;
            // 
            // lblTopstudent
            // 
            lblTopstudent.AutoSize = true;
            lblTopstudent.Dock = DockStyle.Top;
            lblTopstudent.ForeColor = Color.FromArgb(185, 28, 28);
            lblTopstudent.Location = new Point(14, 14);
            lblTopstudent.Name = "lblTopstudent";
            lblTopstudent.Size = new Size(115, 23);
            lblTopstudent.TabIndex = 3;
            lblTopstudent.Text = "Top Students";
            // 
            // tabBystudent
            // 
            tabBystudent.BackColor = Color.White;
            tabBystudent.Controls.Add(pnlStudentDetailCard);
            tabBystudent.Controls.Add(dgvStudents);
            tabBystudent.Controls.Add(txtSearchstudent);
            tabBystudent.Location = new Point(4, 32);
            tabBystudent.Name = "tabBystudent";
            tabBystudent.Padding = new Padding(14);
            tabBystudent.Size = new Size(1160, 476);
            tabBystudent.TabIndex = 1;
            tabBystudent.Text = "Student statics";
            // 
            // pnlStudentDetailCard
            // 
            pnlStudentDetailCard.Controls.Add(pnlStudentHistoryCard);
            pnlStudentDetailCard.Controls.Add(pnlStudentSummary);
            pnlStudentDetailCard.Controls.Add(pnlTrendChart);
            pnlStudentDetailCard.Dock = DockStyle.Fill;
            pnlStudentDetailCard.Location = new Point(14, 150);
            pnlStudentDetailCard.Name = "pnlStudentDetailCard";
            pnlStudentDetailCard.Padding = new Padding(0, 10, 0, 0);
            pnlStudentDetailCard.Size = new Size(1132, 312);
            pnlStudentDetailCard.TabIndex = 0;
            // 
            // pnlStudentHistoryCard
            // 
            pnlStudentHistoryCard.Controls.Add(dgvStudenthistory);
            pnlStudentHistoryCard.Controls.Add(lblStudentHistoryTitle);
            pnlStudentHistoryCard.Dock = DockStyle.Fill;
            pnlStudentHistoryCard.Location = new Point(650, 128);
            pnlStudentHistoryCard.Name = "pnlStudentHistoryCard";
            pnlStudentHistoryCard.Padding = new Padding(14, 4, 0, 0);
            pnlStudentHistoryCard.Size = new Size(482, 184);
            pnlStudentHistoryCard.TabIndex = 0;
            // 
            // dgvStudenthistory
            // 
            dgvStudenthistory.ColumnHeadersHeight = 29;
            dgvStudenthistory.Dock = DockStyle.Fill;
            dgvStudenthistory.Location = new Point(14, 27);
            dgvStudenthistory.Name = "dgvStudenthistory";
            dgvStudenthistory.RowHeadersWidth = 51;
            dgvStudenthistory.Size = new Size(468, 157);
            dgvStudenthistory.TabIndex = 0;
            // 
            // lblStudentHistoryTitle
            // 
            lblStudentHistoryTitle.AutoSize = true;
            lblStudentHistoryTitle.Dock = DockStyle.Top;
            lblStudentHistoryTitle.ForeColor = Color.FromArgb(185, 28, 28);
            lblStudentHistoryTitle.Location = new Point(14, 4);
            lblStudentHistoryTitle.Name = "lblStudentHistoryTitle";
            lblStudentHistoryTitle.Size = new Size(161, 23);
            lblStudentHistoryTitle.TabIndex = 1;
            lblStudentHistoryTitle.Text = "Lịch sử các lượt thi";
            // 
            // pnlStudentSummary
            // 
            pnlStudentSummary.Controls.Add(lblStudentbest);
            pnlStudentSummary.Controls.Add(lblStudentavg);
            pnlStudentSummary.Controls.Add(lblStudentattempts);
            pnlStudentSummary.Controls.Add(lblStudentname);
            pnlStudentSummary.Dock = DockStyle.Top;
            pnlStudentSummary.Location = new Point(650, 10);
            pnlStudentSummary.Name = "pnlStudentSummary";
            pnlStudentSummary.Padding = new Padding(14, 4, 10, 6);
            pnlStudentSummary.Size = new Size(482, 118);
            pnlStudentSummary.TabIndex = 1;
            // 
            // lblStudentbest
            // 
            lblStudentbest.AutoSize = true;
            lblStudentbest.Location = new Point(16, 88);
            lblStudentbest.Name = "lblStudentbest";
            lblStudentbest.Size = new Size(89, 23);
            lblStudentbest.TabIndex = 0;
            lblStudentbest.Text = "Best: 0.00";
            // 
            // lblStudentavg
            // 
            lblStudentavg.AutoSize = true;
            lblStudentavg.Location = new Point(16, 64);
            lblStudentavg.Name = "lblStudentavg";
            lblStudentavg.Size = new Size(87, 23);
            lblStudentavg.TabIndex = 1;
            lblStudentavg.Text = "Avg: 0.00";
            // 
            // lblStudentattempts
            // 
            lblStudentattempts.AutoSize = true;
            lblStudentattempts.Location = new Point(16, 40);
            lblStudentattempts.Name = "lblStudentattempts";
            lblStudentattempts.Size = new Size(106, 23);
            lblStudentattempts.TabIndex = 2;
            lblStudentattempts.Text = "Attempts: 0";
            // 
            // lblStudentname
            // 
            lblStudentname.AutoSize = true;
            lblStudentname.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblStudentname.ForeColor = Color.FromArgb(185, 28, 28);
            lblStudentname.Location = new Point(14, 6);
            lblStudentname.Name = "lblStudentname";
            lblStudentname.Size = new Size(31, 30);
            lblStudentname.TabIndex = 3;
            lblStudentname.Text = "--";
            // 
            // pnlTrendChart
            // 
            pnlTrendChart.Dock = DockStyle.Left;
            pnlTrendChart.Location = new Point(0, 10);
            pnlTrendChart.Name = "pnlTrendChart";
            pnlTrendChart.Size = new Size(650, 302);
            pnlTrendChart.TabIndex = 2;
            // 
            // dgvStudents
            // 
            dgvStudents.ColumnHeadersHeight = 29;
            dgvStudents.Dock = DockStyle.Top;
            dgvStudents.Location = new Point(14, 44);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.RowHeadersWidth = 51;
            dgvStudents.Size = new Size(1132, 106);
            dgvStudents.TabIndex = 1;
            // 
            // txtSearchstudent
            // 
            txtSearchstudent.Dock = DockStyle.Top;
            txtSearchstudent.Location = new Point(14, 14);
            txtSearchstudent.Name = "txtSearchstudent";
            txtSearchstudent.PlaceholderText = "Tìm học sinh theo mã, họ tên hoặc email...";
            txtSearchstudent.Size = new Size(1132, 30);
            txtSearchstudent.TabIndex = 2;
            // 
            // FormAdminResult
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 714);
            Controls.Add(tabControl1);
            Controls.Add(pnlTopCard);
            Name = "FormAdminResult";
            Padding = new Padding(16, 12, 16, 12);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "K A Taec - FormAdminResult";
            pnlTopCard.ResumeLayout(false);
            pnlTopCard.PerformLayout();
            cardKpiPass.ResumeLayout(false);
            cardKpiPass.PerformLayout();
            cardKpiAvg.ResumeLayout(false);
            cardKpiAvg.PerformLayout();
            cardKpiAttempts.ResumeLayout(false);
            cardKpiAttempts.PerformLayout();
            cardKpiStudents.ResumeLayout(false);
            cardKpiStudents.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabOverview.ResumeLayout(false);
            tabOverview.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentresults).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLeaderboard).EndInit();
            tabBystudent.ResumeLayout(false);
            tabBystudent.PerformLayout();
            pnlStudentDetailCard.ResumeLayout(false);
            pnlStudentHistoryCard.ResumeLayout(false);
            pnlStudentHistoryCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudenthistory).EndInit();
            pnlStudentSummary.ResumeLayout(false);
            pnlStudentSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTopCard;
        private Label lblTopTitle;
        private Button btnBack;
        private ComboBox cboExamfilter;
        private Button btnApplyfilter;
        private Panel cardKpiStudents;
        private Label lblKpistudents;
        private Label lblKpiStudentsSub;
        private Panel cardKpiAttempts;
        private Label lblKpiattempts;
        private Label lblKpiAttemptsSub;
        private Panel cardKpiAvg;
        private Label lblKpiavgscore;
        private Label lblKpiAvgSub;
        private Panel cardKpiPass;
        private Label lblKpipassrate;
        private Label lblKpiPassSub;
        private TabControl tabControl1;
        private TabPage tabOverview;
        private Label lblTopstudent;
        private DataGridView dgvLeaderboard;
        private Label lblRecentattempts;
        private DataGridView dgvRecentresults;
        private TabPage tabBystudent;
        private TextBox txtSearchstudent;
        private DataGridView dgvStudents;
        private Panel pnlStudentDetailCard;
        private Panel pnlTrendChart;
        private Panel pnlStudentSummary;
        private Label lblStudentname;
        private Label lblStudentattempts;
        private Label lblStudentavg;
        private Label lblStudentbest;
        private Panel pnlStudentHistoryCard;
        private Label lblStudentHistoryTitle;
        private DataGridView dgvStudenthistory;
    }
}
