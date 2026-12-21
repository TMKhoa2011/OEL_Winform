namespace OEL_PMUD
{
    partial class FormQuiz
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
            pnlTopBar = new Panel();
            tlpTopLayout = new TableLayoutPanel();
            pnlTitleBlock = new Panel();
            lblExamSubtitle = new Label();
            lblExamTitle = new Label();
            pnlSelectBox = new Panel();
            cbSelecttopicc = new ComboBox();
            pnlTimerPill = new Panel();
            lblTime = new Label();
            flpTopActions = new FlowLayoutPanel();
            btnMyresults = new Button();
            btnStartquiz = new Button();
            pnlNavigator = new Panel();
            flpQuestionMap = new FlowLayoutPanel();
            cboQuestionJump = new ComboBox();
            lblQuestionnumber = new Label();
            pnlLegend = new Panel();
            pnlBody = new Panel();
            pnlOptionscontainer = new Panel();
            pnlQuestionCard = new Panel();
            lblQuestioncontent = new Label();
            lblQuestionTag = new Label();
            pnlBottomBar = new Panel();
            btnSubmitexam = new Button();
            btnNext = new Button();
            btnPrevious = new Button();
            pnlTopBar.SuspendLayout();
            tlpTopLayout.SuspendLayout();
            pnlTitleBlock.SuspendLayout();
            pnlSelectBox.SuspendLayout();
            pnlTimerPill.SuspendLayout();
            flpTopActions.SuspendLayout();
            pnlNavigator.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlQuestionCard.SuspendLayout();
            pnlBottomBar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTopBar
            // 
            pnlTopBar.BackColor = Color.FromArgb(153, 27, 27);
            pnlTopBar.Controls.Add(tlpTopLayout);
            pnlTopBar.Dock = DockStyle.Top;
            pnlTopBar.Location = new Point(0, 0);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Padding = new Padding(18, 12, 18, 12);
            pnlTopBar.Size = new Size(1240, 88);
            pnlTopBar.TabIndex = 0;
            // 
            // tlpTopLayout
            // 
            tlpTopLayout.ColumnCount = 4;
            tlpTopLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tlpTopLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 310F));
            tlpTopLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 184F));
            tlpTopLayout.ColumnStyles.Add(new ColumnStyle());
            tlpTopLayout.Controls.Add(pnlTitleBlock, 0, 0);
            tlpTopLayout.Controls.Add(pnlSelectBox, 1, 0);
            tlpTopLayout.Controls.Add(pnlTimerPill, 2, 0);
            tlpTopLayout.Controls.Add(flpTopActions, 3, 0);
            tlpTopLayout.Dock = DockStyle.Fill;
            tlpTopLayout.Location = new Point(18, 12);
            tlpTopLayout.Name = "tlpTopLayout";
            tlpTopLayout.RowCount = 1;
            tlpTopLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTopLayout.Size = new Size(1204, 64);
            tlpTopLayout.TabIndex = 0;
            // 
            // pnlTitleBlock
            // 
            pnlTitleBlock.BackColor = Color.Transparent;
            pnlTitleBlock.Controls.Add(lblExamSubtitle);
            pnlTitleBlock.Controls.Add(lblExamTitle);
            pnlTitleBlock.Dock = DockStyle.Fill;
            pnlTitleBlock.Location = new Point(3, 3);
            pnlTitleBlock.Name = "pnlTitleBlock";
            pnlTitleBlock.Size = new Size(448, 58);
            pnlTitleBlock.TabIndex = 0;
            // 
            // lblExamSubtitle
            // 
            lblExamSubtitle.AutoSize = true;
            lblExamSubtitle.BackColor = Color.Transparent;
            lblExamSubtitle.Font = new Font("Segoe UI", 9F);
            lblExamSubtitle.ForeColor = Color.FromArgb(254, 226, 226);
            lblExamSubtitle.Location = new Point(0, 36);
            lblExamSubtitle.Name = "lblExamSubtitle";
            lblExamSubtitle.Size = new Size(291, 20);
            lblExamSubtitle.TabIndex = 0;
            lblExamSubtitle.Text = "Chọn đề thi hoặc chủ đề và bấm Start Quiz";
            // 
            // lblExamTitle
            // 
            lblExamTitle.AutoSize = true;
            lblExamTitle.BackColor = Color.Transparent;
            lblExamTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblExamTitle.ForeColor = Color.White;
            lblExamTitle.Location = new Point(0, 2);
            lblExamTitle.Name = "lblExamTitle";
            lblExamTitle.Size = new Size(175, 35);
            lblExamTitle.TabIndex = 1;
            lblExamTitle.Text = "K A Taec Quiz";
            // 
            // pnlSelectBox
            // 
            pnlSelectBox.BackColor = Color.White;
            pnlSelectBox.Controls.Add(cbSelecttopicc);
            pnlSelectBox.Dock = DockStyle.Fill;
            pnlSelectBox.Location = new Point(464, 11);
            pnlSelectBox.Margin = new Padding(10, 11, 12, 11);
            pnlSelectBox.Name = "pnlSelectBox";
            pnlSelectBox.Size = new Size(288, 42);
            pnlSelectBox.TabIndex = 1;
            // 
            // cbSelecttopicc
            // 
            cbSelecttopicc.Dock = DockStyle.Fill;
            cbSelecttopicc.DropDownStyle = ComboBoxStyle.DropDownList;
            cbSelecttopicc.FlatStyle = FlatStyle.Flat;
            cbSelecttopicc.Font = new Font("Segoe UI", 9.5F);
            cbSelecttopicc.FormattingEnabled = true;
            cbSelecttopicc.Location = new Point(0, 0);
            cbSelecttopicc.Name = "cbSelecttopicc";
            cbSelecttopicc.Size = new Size(288, 29);
            cbSelecttopicc.TabIndex = 0;
            // 
            // pnlTimerPill
            // 
            pnlTimerPill.BackColor = Color.White;
            pnlTimerPill.Controls.Add(lblTime);
            pnlTimerPill.Dock = DockStyle.Fill;
            pnlTimerPill.Location = new Point(768, 9);
            pnlTimerPill.Margin = new Padding(4, 9, 12, 9);
            pnlTimerPill.Name = "pnlTimerPill";
            pnlTimerPill.Size = new Size(168, 46);
            pnlTimerPill.TabIndex = 2;
            // 
            // lblTime
            // 
            lblTime.Dock = DockStyle.Fill;
            lblTime.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTime.ForeColor = Color.FromArgb(185, 28, 28);
            lblTime.Location = new Point(0, 0);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(168, 46);
            lblTime.TabIndex = 0;
            lblTime.Text = "Time Left: 60:00";
            lblTime.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // flpTopActions
            // 
            flpTopActions.AutoSize = true;
            flpTopActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpTopActions.Controls.Add(btnMyresults);
            flpTopActions.Controls.Add(btnStartquiz);
            flpTopActions.Dock = DockStyle.Fill;
            flpTopActions.Location = new Point(948, 9);
            flpTopActions.Margin = new Padding(0, 9, 0, 9);
            flpTopActions.Name = "flpTopActions";
            flpTopActions.Size = new Size(256, 46);
            flpTopActions.TabIndex = 3;
            flpTopActions.WrapContents = false;
            // 
            // btnMyresults
            // 
            btnMyresults.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnMyresults.Location = new Point(0, 0);
            btnMyresults.Margin = new Padding(0, 0, 8, 0);
            btnMyresults.Name = "btnMyresults";
            btnMyresults.Size = new Size(124, 46);
            btnMyresults.TabIndex = 1;
            btnMyresults.Text = "My Results";
            btnMyresults.Click += btnMyresults_Click;
            // 
            // btnStartquiz
            // 
            btnStartquiz.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnStartquiz.Location = new Point(132, 0);
            btnStartquiz.Margin = new Padding(0);
            btnStartquiz.Name = "btnStartquiz";
            btnStartquiz.Size = new Size(124, 46);
            btnStartquiz.TabIndex = 2;
            btnStartquiz.Text = "Start Quiz";
            // 
            // pnlNavigator
            // 
            pnlNavigator.BackColor = Color.White;
            pnlNavigator.Controls.Add(flpQuestionMap);
            pnlNavigator.Controls.Add(cboQuestionJump);
            pnlNavigator.Controls.Add(lblQuestionnumber);
            pnlNavigator.Controls.Add(pnlLegend);
            pnlNavigator.Dock = DockStyle.Left;
            pnlNavigator.Location = new Point(0, 88);
            pnlNavigator.Name = "pnlNavigator";
            pnlNavigator.Padding = new Padding(18);
            pnlNavigator.Size = new Size(276, 612);
            pnlNavigator.TabIndex = 1;
            // 
            // flpQuestionMap
            // 
            flpQuestionMap.AutoScroll = true;
            flpQuestionMap.Dock = DockStyle.Fill;
            flpQuestionMap.Location = new Point(18, 87);
            flpQuestionMap.Name = "flpQuestionMap";
            flpQuestionMap.Padding = new Padding(0, 12, 0, 10);
            flpQuestionMap.Size = new Size(240, 403);
            flpQuestionMap.TabIndex = 1;
            // 
            // cboQuestionJump
            // 
            cboQuestionJump.Dock = DockStyle.Top;
            cboQuestionJump.DropDownStyle = ComboBoxStyle.DropDownList;
            cboQuestionJump.FlatStyle = FlatStyle.Flat;
            cboQuestionJump.Font = new Font("Segoe UI", 10F);
            cboQuestionJump.FormattingEnabled = true;
            cboQuestionJump.Location = new Point(18, 56);
            cboQuestionJump.Name = "cboQuestionJump";
            cboQuestionJump.Size = new Size(240, 31);
            cboQuestionJump.TabIndex = 0;
            // 
            // lblQuestionnumber
            // 
            lblQuestionnumber.AutoSize = true;
            lblQuestionnumber.Dock = DockStyle.Top;
            lblQuestionnumber.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblQuestionnumber.ForeColor = Color.FromArgb(30, 41, 59);
            lblQuestionnumber.Location = new Point(18, 18);
            lblQuestionnumber.Name = "lblQuestionnumber";
            lblQuestionnumber.Padding = new Padding(0, 0, 0, 10);
            lblQuestionnumber.Size = new Size(159, 38);
            lblQuestionnumber.TabIndex = 2;
            lblQuestionnumber.Text = "Question 0 of 0";
            // 
            // pnlLegend
            // 
            pnlLegend.BackColor = Color.White;
            pnlLegend.Dock = DockStyle.Bottom;
            pnlLegend.Location = new Point(18, 490);
            pnlLegend.Name = "pnlLegend";
            pnlLegend.Size = new Size(240, 104);
            pnlLegend.TabIndex = 3;
            // 
            // pnlBody
            // 
            pnlBody.Controls.Add(pnlOptionscontainer);
            pnlBody.Controls.Add(pnlQuestionCard);
            pnlBody.Controls.Add(pnlBottomBar);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(276, 88);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(24, 20, 24, 18);
            pnlBody.Size = new Size(964, 612);
            pnlBody.TabIndex = 2;
            // 
            // pnlOptionscontainer
            // 
            pnlOptionscontainer.AutoScroll = true;
            pnlOptionscontainer.Dock = DockStyle.Fill;
            pnlOptionscontainer.Location = new Point(24, 158);
            pnlOptionscontainer.Name = "pnlOptionscontainer";
            pnlOptionscontainer.Padding = new Padding(0, 14, 0, 14);
            pnlOptionscontainer.Size = new Size(916, 374);
            pnlOptionscontainer.TabIndex = 0;
            // 
            // pnlQuestionCard
            // 
            pnlQuestionCard.Controls.Add(lblQuestioncontent);
            pnlQuestionCard.Controls.Add(lblQuestionTag);
            pnlQuestionCard.Dock = DockStyle.Top;
            pnlQuestionCard.Location = new Point(24, 20);
            pnlQuestionCard.Name = "pnlQuestionCard";
            pnlQuestionCard.Padding = new Padding(22, 16, 22, 16);
            pnlQuestionCard.Size = new Size(916, 138);
            pnlQuestionCard.TabIndex = 1;
            // 
            // lblQuestioncontent
            // 
            lblQuestioncontent.BackColor = Color.Transparent;
            lblQuestioncontent.Dock = DockStyle.Fill;
            lblQuestioncontent.Font = new Font("Segoe UI", 12F);
            lblQuestioncontent.ForeColor = Color.FromArgb(30, 41, 59);
            lblQuestioncontent.Location = new Point(22, 37);
            lblQuestioncontent.Name = "lblQuestioncontent";
            lblQuestioncontent.Padding = new Padding(0, 8, 0, 0);
            lblQuestioncontent.Size = new Size(872, 85);
            lblQuestioncontent.TabIndex = 0;
            lblQuestioncontent.Text = "Question content goes here...";
            // 
            // lblQuestionTag
            // 
            lblQuestionTag.AutoSize = true;
            lblQuestionTag.BackColor = Color.Transparent;
            lblQuestionTag.Dock = DockStyle.Top;
            lblQuestionTag.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblQuestionTag.ForeColor = Color.FromArgb(185, 28, 28);
            lblQuestionTag.Location = new Point(22, 16);
            lblQuestionTag.Name = "lblQuestionTag";
            lblQuestionTag.Size = new Size(91, 21);
            lblQuestionTag.TabIndex = 1;
            lblQuestionTag.Text = "QUESTION";
            // 
            // pnlBottomBar
            // 
            pnlBottomBar.Controls.Add(btnSubmitexam);
            pnlBottomBar.Controls.Add(btnNext);
            pnlBottomBar.Controls.Add(btnPrevious);
            pnlBottomBar.Dock = DockStyle.Bottom;
            pnlBottomBar.Location = new Point(24, 532);
            pnlBottomBar.Name = "pnlBottomBar";
            pnlBottomBar.Size = new Size(916, 62);
            pnlBottomBar.TabIndex = 2;
            // 
            // btnSubmitexam
            // 
            btnSubmitexam.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnSubmitexam.Location = new Point(0, 0);
            btnSubmitexam.Name = "btnSubmitexam";
            btnSubmitexam.Size = new Size(216, 54);
            btnSubmitexam.TabIndex = 2;
            btnSubmitexam.Text = "Submit Exam";
            // 
            // btnNext
            // 
            btnNext.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnNext.Location = new Point(158, 6);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(146, 50);
            btnNext.TabIndex = 1;
            btnNext.Text = "Next >";
            // 
            // btnPrevious
            // 
            btnPrevious.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnPrevious.Location = new Point(0, 6);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(146, 50);
            btnPrevious.TabIndex = 0;
            btnPrevious.Text = "< Previous";
            // 
            // FormQuiz
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1240, 700);
            Controls.Add(pnlBody);
            Controls.Add(pnlNavigator);
            Controls.Add(pnlTopBar);
            MinimumSize = new Size(1020, 620);
            Name = "FormQuiz";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "K A Taec - FormQuiz";
            pnlTopBar.ResumeLayout(false);
            tlpTopLayout.ResumeLayout(false);
            tlpTopLayout.PerformLayout();
            pnlTitleBlock.ResumeLayout(false);
            pnlTitleBlock.PerformLayout();
            pnlSelectBox.ResumeLayout(false);
            pnlTimerPill.ResumeLayout(false);
            flpTopActions.ResumeLayout(false);
            pnlNavigator.ResumeLayout(false);
            pnlNavigator.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlQuestionCard.ResumeLayout(false);
            pnlQuestionCard.PerformLayout();
            pnlBottomBar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTopBar;
        private TableLayoutPanel tlpTopLayout;
        private Panel pnlTitleBlock;
        private Label lblExamTitle;
        private Label lblExamSubtitle;
        private Panel pnlSelectBox;
        private ComboBox cbSelecttopicc;
        private Panel pnlTimerPill;
        private Label lblTime;
        private FlowLayoutPanel flpTopActions;
        private Button btnMyresults;
        private Button btnStartquiz;
        private Panel pnlNavigator;
        private Label lblQuestionnumber;
        private ComboBox cboQuestionJump;
        private FlowLayoutPanel flpQuestionMap;
        private Panel pnlLegend;
        private Panel pnlBody;
        private Panel pnlQuestionCard;
        private Label lblQuestionTag;
        private Label lblQuestioncontent;
        private Panel pnlOptionscontainer;
        private Panel pnlBottomBar;
        private Button btnPrevious;
        private Button btnNext;
        private Button btnSubmitexam;
    }
}
