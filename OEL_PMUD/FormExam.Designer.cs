namespace OEL_PMUD
{
    partial class FormExam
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
            lblExamTitle = new Label();
            pnlExamTitleBox = new Panel();
            txtExamTitle = new TextBox();
            lblTime = new Label();
            pnlDurationBox = new Panel();
            numDuration = new NumericUpDown();
            lblDiscription = new Label();
            pnlDescriptionBox = new Panel();
            txtDescription = new TextBox();
            pnlGridCard = new Panel();
            dataGridView1 = new DataGridView();
            btnAddExam = new Button();
            btnUpdateExam = new Button();
            btnDeleteExam = new Button();
            btnClearExam = new Button();
            lblFilter = new Label();
            pnlTopicFilterBox = new Panel();
            cboTopicFilter = new ComboBox();
            label1 = new Label();
            pnlQuestionListCard = new Panel();
            clbQuestions = new CheckedListBox();
            btnSaveExamQuestions = new Button();
            btnBack = new Button();
            pnlExamTitleBox.SuspendLayout();
            pnlDurationBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDuration).BeginInit();
            pnlDescriptionBox.SuspendLayout();
            pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            pnlTopicFilterBox.SuspendLayout();
            pnlQuestionListCard.SuspendLayout();
            SuspendLayout();
            //
            // lblExamTitle
            //
            lblExamTitle.AutoSize = true;
            lblExamTitle.BackColor = System.Drawing.Color.Transparent;
            lblExamTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblExamTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblExamTitle.Location = new Point(24, 28);
            lblExamTitle.Name = "lblExamTitle";
            lblExamTitle.Text = "Name Exam";
            //
            // pnlExamTitleBox
            //
            pnlExamTitleBox.Controls.Add(txtExamTitle);
            pnlExamTitleBox.Location = new Point(156, 18);
            pnlExamTitleBox.Name = "pnlExamTitleBox";
            pnlExamTitleBox.Size = new Size(440, 42);
            //
            // txtExamTitle
            //
            txtExamTitle.BorderStyle = BorderStyle.None;
            txtExamTitle.Font = new Font("Segoe UI", 10.5F);
            txtExamTitle.Location = new Point(16, 9);
            txtExamTitle.Name = "txtExamTitle";
            txtExamTitle.PlaceholderText = "TOEIC Practice Test 01";
            txtExamTitle.Size = new Size(408, 24);
            txtExamTitle.TabIndex = 0;
            //
            // lblTime
            //
            lblTime.AutoSize = true;
            lblTime.BackColor = System.Drawing.Color.Transparent;
            lblTime.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTime.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblTime.Location = new Point(822, 28);
            lblTime.Name = "lblTime";
            lblTime.Text = "Time";
            //
            // pnlDurationBox
            //
            pnlDurationBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlDurationBox.Controls.Add(numDuration);
            pnlDurationBox.Location = new Point(878, 18);
            pnlDurationBox.Name = "pnlDurationBox";
            pnlDurationBox.Size = new Size(126, 42);
            //
            // numDuration
            //
            numDuration.BorderStyle = BorderStyle.None;
            numDuration.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            numDuration.Location = new Point(16, 8);
            numDuration.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            numDuration.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numDuration.Name = "numDuration";
            numDuration.Size = new Size(94, 27);
            numDuration.TabIndex = 1;
            numDuration.Value = new decimal(new int[] { 45, 0, 0, 0 });
            //
            // lblDiscription
            //
            lblDiscription.AutoSize = true;
            lblDiscription.BackColor = System.Drawing.Color.Transparent;
            lblDiscription.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDiscription.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblDiscription.Location = new Point(24, 82);
            lblDiscription.Name = "lblDiscription";
            lblDiscription.Text = "Description";
            //
            // pnlDescriptionBox
            //
            pnlDescriptionBox.Controls.Add(txtDescription);
            pnlDescriptionBox.Location = new Point(156, 72);
            pnlDescriptionBox.Name = "pnlDescriptionBox";
            pnlDescriptionBox.Size = new Size(440, 42);
            //
            // txtDescription
            //
            txtDescription.BorderStyle = BorderStyle.None;
            txtDescription.Font = new Font("Segoe UI", 10.5F);
            txtDescription.Location = new Point(16, 9);
            txtDescription.Name = "txtDescription";
            txtDescription.PlaceholderText = "Mô tả ngắn về đề thi...";
            txtDescription.Size = new Size(408, 24);
            txtDescription.TabIndex = 2;
            //
            // pnlGridCard
            //
            pnlGridCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlGridCard.Controls.Add(dataGridView1);
            pnlGridCard.Location = new Point(24, 134);
            pnlGridCard.Name = "pnlGridCard";
            pnlGridCard.Padding = new Padding(2);
            pnlGridCard.Size = new Size(796, 250);
            pnlGridCard.TabIndex = 3;
            //
            // dataGridView1
            //
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(2, 2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(792, 246);
            dataGridView1.TabIndex = 0;
            //
            // btnAddExam
            //
            btnAddExam.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddExam.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddExam.Location = new Point(838, 134);
            btnAddExam.Name = "btnAddExam";
            btnAddExam.Size = new Size(166, 52);
            btnAddExam.TabIndex = 4;
            btnAddExam.Text = "Add Exam";
            //
            // btnUpdateExam
            //
            btnUpdateExam.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUpdateExam.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUpdateExam.Location = new Point(838, 198);
            btnUpdateExam.Name = "btnUpdateExam";
            btnUpdateExam.Size = new Size(166, 52);
            btnUpdateExam.TabIndex = 5;
            btnUpdateExam.Text = "Update Exam";
            //
            // btnDeleteExam
            //
            btnDeleteExam.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteExam.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDeleteExam.Location = new Point(838, 262);
            btnDeleteExam.Name = "btnDeleteExam";
            btnDeleteExam.Size = new Size(166, 52);
            btnDeleteExam.TabIndex = 6;
            btnDeleteExam.Text = "Delete Exam";
            //
            // btnClearExam
            //
            btnClearExam.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClearExam.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClearExam.Location = new Point(838, 326);
            btnClearExam.Name = "btnClearExam";
            btnClearExam.Size = new Size(166, 52);
            btnClearExam.TabIndex = 7;
            btnClearExam.Text = "Clear Exam";
            //
            // lblFilter
            //
            lblFilter.AutoSize = true;
            lblFilter.BackColor = System.Drawing.Color.Transparent;
            lblFilter.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblFilter.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblFilter.Location = new Point(24, 412);
            lblFilter.Name = "lblFilter";
            lblFilter.Text = "Filter by topic";
            //
            // pnlTopicFilterBox
            //
            pnlTopicFilterBox.Controls.Add(cboTopicFilter);
            pnlTopicFilterBox.Location = new Point(156, 402);
            pnlTopicFilterBox.Name = "pnlTopicFilterBox";
            pnlTopicFilterBox.Size = new Size(320, 42);
            //
            // cboTopicFilter
            //
            cboTopicFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTopicFilter.FlatStyle = FlatStyle.Flat;
            cboTopicFilter.Font = new Font("Segoe UI", 10.5F);
            cboTopicFilter.FormattingEnabled = true;
            cboTopicFilter.Location = new Point(14, 7);
            cboTopicFilter.Name = "cboTopicFilter";
            cboTopicFilter.Size = new Size(292, 28);
            cboTopicFilter.TabIndex = 8;
            //
            // label1
            //
            label1.AutoSize = true;
            label1.BackColor = System.Drawing.Color.Transparent;
            label1.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            label1.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            label1.Location = new Point(24, 468);
            label1.Name = "label1";
            label1.Text = "Question List";
            //
            // pnlQuestionListCard
            //
            pnlQuestionListCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlQuestionListCard.Controls.Add(clbQuestions);
            pnlQuestionListCard.Location = new Point(156, 464);
            pnlQuestionListCard.Name = "pnlQuestionListCard";
            pnlQuestionListCard.Padding = new Padding(12);
            pnlQuestionListCard.Size = new Size(664, 186);
            pnlQuestionListCard.TabIndex = 9;
            //
            // clbQuestions
            //
            clbQuestions.BorderStyle = BorderStyle.None;
            clbQuestions.CheckOnClick = true;
            clbQuestions.Dock = DockStyle.Fill;
            clbQuestions.Font = new Font("Segoe UI", 10F);
            clbQuestions.FormattingEnabled = true;
            clbQuestions.Location = new Point(12, 12);
            clbQuestions.Name = "clbQuestions";
            clbQuestions.Size = new Size(640, 162);
            clbQuestions.TabIndex = 0;
            //
            // btnSaveExamQuestions
            //
            btnSaveExamQuestions.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSaveExamQuestions.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnSaveExamQuestions.Location = new Point(838, 534);
            btnSaveExamQuestions.Name = "btnSaveExamQuestions";
            btnSaveExamQuestions.Size = new Size(166, 54);
            btnSaveExamQuestions.TabIndex = 10;
            btnSaveExamQuestions.Text = "Save";
            //
            // btnBack
            //
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBack.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnBack.Location = new Point(838, 596);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(166, 54);
            btnBack.TabIndex = 11;
            btnBack.Text = "Back";
            //
            // FormExam
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1028, 672);
            Controls.Add(btnBack);
            Controls.Add(btnSaveExamQuestions);
            Controls.Add(pnlQuestionListCard);
            Controls.Add(label1);
            Controls.Add(pnlTopicFilterBox);
            Controls.Add(lblFilter);
            Controls.Add(btnClearExam);
            Controls.Add(btnDeleteExam);
            Controls.Add(btnUpdateExam);
            Controls.Add(btnAddExam);
            Controls.Add(pnlGridCard);
            Controls.Add(pnlDescriptionBox);
            Controls.Add(lblDiscription);
            Controls.Add(pnlDurationBox);
            Controls.Add(lblTime);
            Controls.Add(pnlExamTitleBox);
            Controls.Add(lblExamTitle);
            Name = "FormExam";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "K A Taec - FormExam";
            pnlExamTitleBox.ResumeLayout(false);
            pnlExamTitleBox.PerformLayout();
            pnlDurationBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numDuration).EndInit();
            pnlDescriptionBox.ResumeLayout(false);
            pnlDescriptionBox.PerformLayout();
            pnlGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            pnlTopicFilterBox.ResumeLayout(false);
            pnlQuestionListCard.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblExamTitle;
        private Panel pnlExamTitleBox;
        private TextBox txtExamTitle;
        private Label lblTime;
        private Panel pnlDurationBox;
        private NumericUpDown numDuration;
        private Label lblDiscription;
        private Panel pnlDescriptionBox;
        private TextBox txtDescription;
        private Panel pnlGridCard;
        private DataGridView dataGridView1;
        private Button btnAddExam;
        private Button btnUpdateExam;
        private Button btnDeleteExam;
        private Button btnClearExam;
        private Label lblFilter;
        private Panel pnlTopicFilterBox;
        private ComboBox cboTopicFilter;
        private Label label1;
        private Panel pnlQuestionListCard;
        private CheckedListBox clbQuestions;
        private Button btnSaveExamQuestions;
        private Button btnBack;
    }
}
