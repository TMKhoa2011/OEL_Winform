namespace OEL_PMUD
{
    partial class FormQuestion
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
            lblTopic = new Label();
            pnlTopicBox = new Panel();
            cbTopic = new ComboBox();
            lblSearch = new Label();
            pnlSearchBox = new Panel();
            txtSearch = new TextBox();
            lblQuestioncontent = new Label();
            pnlContentBox = new Panel();
            txtContent = new TextBox();
            lblQuestiontype = new Label();
            pnlQuestionTypeBox = new Panel();
            txtQuestiontype = new TextBox();
            lblDifficulty = new Label();
            pnlDifficultyBox = new Panel();
            txtDifficulty = new TextBox();
            pnlGridCard = new Panel();
            dataGridView1 = new DataGridView();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnManageoptions = new Button();
            btnBack = new Button();
            pnlTopicBox.SuspendLayout();
            pnlSearchBox.SuspendLayout();
            pnlContentBox.SuspendLayout();
            pnlQuestionTypeBox.SuspendLayout();
            pnlDifficultyBox.SuspendLayout();
            pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            //
            // lblTopic
            //
            lblTopic.AutoSize = true;
            lblTopic.BackColor = System.Drawing.Color.Transparent;
            lblTopic.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTopic.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblTopic.Location = new Point(24, 28);
            lblTopic.Name = "lblTopic";
            lblTopic.Text = "Topic";
            //
            // pnlTopicBox
            //
            pnlTopicBox.Controls.Add(cbTopic);
            pnlTopicBox.Location = new Point(192, 18);
            pnlTopicBox.Name = "pnlTopicBox";
            pnlTopicBox.Size = new Size(376, 42);
            //
            // cbTopic
            //
            cbTopic.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTopic.FlatStyle = FlatStyle.Flat;
            cbTopic.Font = new Font("Segoe UI", 10.5F);
            cbTopic.FormattingEnabled = true;
            cbTopic.Location = new Point(14, 7);
            cbTopic.Name = "cbTopic";
            cbTopic.Size = new Size(348, 28);
            cbTopic.TabIndex = 0;
            //
            // lblSearch
            //
            lblSearch.AutoSize = true;
            lblSearch.BackColor = System.Drawing.Color.Transparent;
            lblSearch.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblSearch.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblSearch.Location = new Point(594, 28);
            lblSearch.Name = "lblSearch";
            lblSearch.Text = "Search";
            //
            // pnlSearchBox
            //
            pnlSearchBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSearchBox.Controls.Add(txtSearch);
            pnlSearchBox.Location = new Point(664, 18);
            pnlSearchBox.Name = "pnlSearchBox";
            pnlSearchBox.Size = new Size(340, 42);
            //
            // txtSearch
            //
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Font = new Font("Segoe UI", 10.5F);
            txtSearch.Location = new Point(14, 9);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Tìm câu hỏi...";
            txtSearch.Size = new Size(312, 24);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            //
            // lblQuestioncontent
            //
            lblQuestioncontent.AutoSize = true;
            lblQuestioncontent.BackColor = System.Drawing.Color.Transparent;
            lblQuestioncontent.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblQuestioncontent.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblQuestioncontent.Location = new Point(24, 82);
            lblQuestioncontent.Name = "lblQuestioncontent";
            lblQuestioncontent.Text = "Question Content";
            //
            // pnlContentBox
            //
            pnlContentBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlContentBox.Controls.Add(txtContent);
            pnlContentBox.Location = new Point(192, 72);
            pnlContentBox.Name = "pnlContentBox";
            pnlContentBox.Size = new Size(812, 44);
            //
            // txtContent
            //
            txtContent.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtContent.BorderStyle = BorderStyle.None;
            txtContent.Font = new Font("Segoe UI", 10.5F);
            txtContent.Location = new Point(14, 10);
            txtContent.Multiline = true;
            txtContent.Name = "txtContent";
            txtContent.Size = new Size(784, 26);
            txtContent.TabIndex = 2;
            //
            // lblQuestiontype
            //
            lblQuestiontype.AutoSize = true;
            lblQuestiontype.BackColor = System.Drawing.Color.Transparent;
            lblQuestiontype.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblQuestiontype.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblQuestiontype.Location = new Point(24, 138);
            lblQuestiontype.Name = "lblQuestiontype";
            lblQuestiontype.Text = "Question Type";
            //
            // pnlQuestionTypeBox
            //
            pnlQuestionTypeBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlQuestionTypeBox.Controls.Add(txtQuestiontype);
            pnlQuestionTypeBox.Location = new Point(192, 128);
            pnlQuestionTypeBox.Name = "pnlQuestionTypeBox";
            pnlQuestionTypeBox.Size = new Size(812, 42);
            //
            // txtQuestiontype
            //
            txtQuestiontype.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtQuestiontype.BorderStyle = BorderStyle.None;
            txtQuestiontype.Font = new Font("Segoe UI", 10.5F);
            txtQuestiontype.Location = new Point(14, 9);
            txtQuestiontype.Name = "txtQuestiontype";
            txtQuestiontype.Size = new Size(784, 24);
            txtQuestiontype.TabIndex = 3;
            //
            // lblDifficulty
            //
            lblDifficulty.AutoSize = true;
            lblDifficulty.BackColor = System.Drawing.Color.Transparent;
            lblDifficulty.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDifficulty.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblDifficulty.Location = new Point(24, 194);
            lblDifficulty.Name = "lblDifficulty";
            lblDifficulty.Text = "Difficulty";
            //
            // pnlDifficultyBox
            //
            pnlDifficultyBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlDifficultyBox.Controls.Add(txtDifficulty);
            pnlDifficultyBox.Location = new Point(192, 184);
            pnlDifficultyBox.Name = "pnlDifficultyBox";
            pnlDifficultyBox.Size = new Size(812, 42);
            //
            // txtDifficulty
            //
            txtDifficulty.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDifficulty.BorderStyle = BorderStyle.None;
            txtDifficulty.Font = new Font("Segoe UI", 10.5F);
            txtDifficulty.Location = new Point(14, 9);
            txtDifficulty.Name = "txtDifficulty";
            txtDifficulty.Size = new Size(784, 24);
            txtDifficulty.TabIndex = 4;
            //
            // pnlGridCard
            //
            pnlGridCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlGridCard.Controls.Add(dataGridView1);
            pnlGridCard.Location = new Point(24, 246);
            pnlGridCard.Name = "pnlGridCard";
            pnlGridCard.Padding = new Padding(2);
            pnlGridCard.Size = new Size(812, 434);
            pnlGridCard.TabIndex = 5;
            //
            // dataGridView1
            //
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(2, 2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(808, 430);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
            //
            // btnAdd
            //
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnAdd.Location = new Point(850, 246);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(154, 52);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            //
            // btnUpdate
            //
            btnUpdate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUpdate.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnUpdate.Location = new Point(850, 308);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(154, 52);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            //
            // btnDelete
            //
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnDelete.Location = new Point(850, 370);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(154, 52);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            //
            // btnClear
            //
            btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClear.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnClear.Location = new Point(850, 432);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(154, 52);
            btnClear.TabIndex = 9;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            //
            // btnManageoptions
            //
            btnManageoptions.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnManageoptions.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnManageoptions.Location = new Point(850, 494);
            btnManageoptions.Name = "btnManageoptions";
            btnManageoptions.Size = new Size(154, 96);
            btnManageoptions.TabIndex = 10;
            btnManageoptions.Text = "Manage Options";
            btnManageoptions.UseVisualStyleBackColor = true;
            btnManageoptions.Click += btnManageoptions_Click;
            //
            // btnBack
            //
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBack.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnBack.Location = new Point(850, 626);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(154, 54);
            btnBack.TabIndex = 11;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            //
            // FormQuestion
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1028, 704);
            Controls.Add(btnBack);
            Controls.Add(btnManageoptions);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(pnlGridCard);
            Controls.Add(pnlDifficultyBox);
            Controls.Add(lblDifficulty);
            Controls.Add(pnlQuestionTypeBox);
            Controls.Add(lblQuestiontype);
            Controls.Add(pnlContentBox);
            Controls.Add(lblQuestioncontent);
            Controls.Add(pnlSearchBox);
            Controls.Add(lblSearch);
            Controls.Add(pnlTopicBox);
            Controls.Add(lblTopic);
            Name = "FormQuestion";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "K A Taec - Manage Question";
            pnlTopicBox.ResumeLayout(false);
            pnlSearchBox.ResumeLayout(false);
            pnlSearchBox.PerformLayout();
            pnlContentBox.ResumeLayout(false);
            pnlContentBox.PerformLayout();
            pnlQuestionTypeBox.ResumeLayout(false);
            pnlQuestionTypeBox.PerformLayout();
            pnlDifficultyBox.ResumeLayout(false);
            pnlDifficultyBox.PerformLayout();
            pnlGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTopic;
        private Panel pnlTopicBox;
        private ComboBox cbTopic;
        private Label lblSearch;
        private Panel pnlSearchBox;
        private TextBox txtSearch;
        private Label lblQuestioncontent;
        private Panel pnlContentBox;
        private TextBox txtContent;
        private Label lblQuestiontype;
        private Panel pnlQuestionTypeBox;
        private TextBox txtQuestiontype;
        private Label lblDifficulty;
        private Panel pnlDifficultyBox;
        private TextBox txtDifficulty;
        private Panel pnlGridCard;
        private DataGridView dataGridView1;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnManageoptions;
        private Button btnBack;
    }
}
