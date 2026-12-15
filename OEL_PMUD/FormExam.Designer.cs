namespace OEL_PMUD
{
    partial class FormExam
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
            lblExamTitle = new Label();
            txtExamTitle = new TextBox();
            lblTime = new Label();
            numDuration = new NumericUpDown();
            lblDiscription = new Label();
            txtDescription = new TextBox();
            btnAddExam = new Button();
            btnUpdateExam = new Button();
            btnDeleteExam = new Button();
            btnClearExam = new Button();
            dataGridView1 = new DataGridView();
            lblFilter = new Label();
            cboTopicFilter = new ComboBox();
            label1 = new Label();
            clbQuestions = new CheckedListBox();
            btnSaveExamQuestions = new Button();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)numDuration).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lblExamTitle
            // 
            lblExamTitle.AutoSize = true;
            lblExamTitle.Font = new Font("Segoe UI", 10F);
            lblExamTitle.Location = new Point(29, 25);
            lblExamTitle.Name = "lblExamTitle";
            lblExamTitle.Size = new Size(102, 23);
            lblExamTitle.TabIndex = 0;
            lblExamTitle.Text = "Name Exam";
            // 
            // txtExamTitle
            // 
            txtExamTitle.Font = new Font("Segoe UI", 10F);
            txtExamTitle.Location = new Point(137, 22);
            txtExamTitle.Name = "txtExamTitle";
            txtExamTitle.Size = new Size(324, 30);
            txtExamTitle.TabIndex = 1;
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Segoe UI", 10F);
            lblTime.Location = new Point(505, 25);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(47, 23);
            lblTime.TabIndex = 2;
            lblTime.Text = "Time";
            // 
            // numDuration
            // 
            numDuration.Font = new Font("Segoe UI", 10F);
            numDuration.Location = new Point(558, 22);
            numDuration.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            numDuration.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numDuration.Name = "numDuration";
            numDuration.Size = new Size(150, 30);
            numDuration.TabIndex = 3;
            numDuration.Value = new decimal(new int[] { 45, 0, 0, 0 });
            // 
            // lblDiscription
            // 
            lblDiscription.AutoSize = true;
            lblDiscription.Font = new Font("Segoe UI", 10F);
            lblDiscription.Location = new Point(29, 77);
            lblDiscription.Name = "lblDiscription";
            lblDiscription.Size = new Size(91, 23);
            lblDiscription.TabIndex = 4;
            lblDiscription.Text = "Discription";
            // 
            // txtDescription
            // 
            txtDescription.Font = new Font("Segoe UI", 10F);
            txtDescription.Location = new Point(137, 74);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(324, 30);
            txtDescription.TabIndex = 5;
            // 
            // btnAddExam
            // 
            btnAddExam.Font = new Font("Segoe UI", 10F);
            btnAddExam.Location = new Point(629, 125);
            btnAddExam.Name = "btnAddExam";
            btnAddExam.Size = new Size(124, 36);
            btnAddExam.TabIndex = 6;
            btnAddExam.Text = "Add Exam";
            btnAddExam.UseVisualStyleBackColor = true;
            // 
            // btnUpdateExam
            // 
            btnUpdateExam.Font = new Font("Segoe UI", 10F);
            btnUpdateExam.Location = new Point(629, 183);
            btnUpdateExam.Name = "btnUpdateExam";
            btnUpdateExam.Size = new Size(124, 36);
            btnUpdateExam.TabIndex = 7;
            btnUpdateExam.Text = "Update Exam";
            btnUpdateExam.UseVisualStyleBackColor = true;
            // 
            // btnDeleteExam
            // 
            btnDeleteExam.Font = new Font("Segoe UI", 10F);
            btnDeleteExam.Location = new Point(629, 240);
            btnDeleteExam.Name = "btnDeleteExam";
            btnDeleteExam.Size = new Size(127, 36);
            btnDeleteExam.TabIndex = 8;
            btnDeleteExam.Text = "Delete Exam";
            btnDeleteExam.UseVisualStyleBackColor = true;
            // 
            // btnClearExam
            // 
            btnClearExam.Font = new Font("Segoe UI", 10F);
            btnClearExam.Location = new Point(629, 301);
            btnClearExam.Name = "btnClearExam";
            btnClearExam.Size = new Size(128, 36);
            btnClearExam.TabIndex = 9;
            btnClearExam.Text = "Clear Exam";
            btnClearExam.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 125);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(603, 212);
            dataGridView1.TabIndex = 10;
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.Font = new Font("Segoe UI", 10F);
            lblFilter.Location = new Point(12, 354);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(113, 23);
            lblFilter.TabIndex = 11;
            lblFilter.Text = "Filter by topic";
            // 
            // cboTopicFilter
            // 
            cboTopicFilter.Font = new Font("Segoe UI", 10F);
            cboTopicFilter.FormattingEnabled = true;
            cboTopicFilter.Location = new Point(131, 351);
            cboTopicFilter.Name = "cboTopicFilter";
            cboTopicFilter.Size = new Size(269, 31);
            cboTopicFilter.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(16, 405);
            label1.Name = "label1";
            label1.Size = new Size(109, 23);
            label1.TabIndex = 13;
            label1.Text = "Question List";
            // 
            // clbQuestions
            // 
            clbQuestions.CheckOnClick = true;
            clbQuestions.FormattingEnabled = true;
            clbQuestions.Location = new Point(131, 405);
            clbQuestions.Name = "clbQuestions";
            clbQuestions.Size = new Size(484, 114);
            clbQuestions.TabIndex = 14;
            // 
            // btnSaveExamQuestions
            // 
            btnSaveExamQuestions.Font = new Font("Segoe UI", 10F);
            btnSaveExamQuestions.Location = new Point(634, 426);
            btnSaveExamQuestions.Name = "btnSaveExamQuestions";
            btnSaveExamQuestions.Size = new Size(115, 47);
            btnSaveExamQuestions.TabIndex = 15;
            btnSaveExamQuestions.Text = "Save";
            btnSaveExamQuestions.UseVisualStyleBackColor = true;
            // 
            // btnBack
            // 
            btnBack.Font = new Font("Segoe UI", 10F);
            btnBack.Location = new Point(634, 479);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(115, 40);
            btnBack.TabIndex = 16;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            // 
            // FormExam
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(761, 536);
            Controls.Add(btnBack);
            Controls.Add(btnSaveExamQuestions);
            Controls.Add(clbQuestions);
            Controls.Add(label1);
            Controls.Add(cboTopicFilter);
            Controls.Add(lblFilter);
            Controls.Add(dataGridView1);
            Controls.Add(btnClearExam);
            Controls.Add(btnDeleteExam);
            Controls.Add(btnUpdateExam);
            Controls.Add(btnAddExam);
            Controls.Add(txtDescription);
            Controls.Add(lblDiscription);
            Controls.Add(numDuration);
            Controls.Add(lblTime);
            Controls.Add(txtExamTitle);
            Controls.Add(lblExamTitle);
            Name = "FormExam";
            Text = "FormExam";
            ((System.ComponentModel.ISupportInitialize)numDuration).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblExamTitle;
        private TextBox txtExamTitle;
        private Label lblTime;
        private NumericUpDown numDuration;
        private Label lblDiscription;
        private TextBox txtDescription;
        private Button btnAddExam;
        private Button btnUpdateExam;
        private Button btnDeleteExam;
        private Button btnClearExam;
        private DataGridView dataGridView1;
        private Label lblFilter;
        private ComboBox cboTopicFilter;
        private Label label1;
        private CheckedListBox clbQuestions;
        private Button btnSaveExamQuestions;
        private Button btnBack;
    }
}
