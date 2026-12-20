namespace OEL_PMUD
{
    partial class FormOption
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
            lblSelectquestion = new Label();
            pnlQuestionBox = new Panel();
            cbSelectquestion = new ComboBox();
            lblOptiontext = new Label();
            pnlOptionTextBox = new Panel();
            txtOptiontext = new TextBox();
            chkIscorrect = new CheckBox();
            pnlGridCard = new Panel();
            dgvOptions = new DataGridView();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnBack = new Button();
            pnlQuestionBox.SuspendLayout();
            pnlOptionTextBox.SuspendLayout();
            pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOptions).BeginInit();
            SuspendLayout();
            //
            // lblSelectquestion
            //
            lblSelectquestion.AutoSize = true;
            lblSelectquestion.BackColor = System.Drawing.Color.Transparent;
            lblSelectquestion.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblSelectquestion.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblSelectquestion.Location = new Point(28, 30);
            lblSelectquestion.Name = "lblSelectquestion";
            lblSelectquestion.Size = new Size(144, 24);
            lblSelectquestion.TabIndex = 0;
            lblSelectquestion.Text = "Select Question";
            //
            // pnlQuestionBox
            //
            pnlQuestionBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlQuestionBox.Controls.Add(cbSelectquestion);
            pnlQuestionBox.Location = new Point(192, 20);
            pnlQuestionBox.Name = "pnlQuestionBox";
            pnlQuestionBox.Size = new Size(644, 44);
            //
            // cbSelectquestion
            //
            cbSelectquestion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cbSelectquestion.DropDownStyle = ComboBoxStyle.DropDownList;
            cbSelectquestion.FlatStyle = FlatStyle.Flat;
            cbSelectquestion.Font = new Font("Segoe UI", 10.5F);
            cbSelectquestion.FormattingEnabled = true;
            cbSelectquestion.Location = new Point(14, 8);
            cbSelectquestion.Name = "cbSelectquestion";
            cbSelectquestion.Size = new Size(616, 28);
            cbSelectquestion.TabIndex = 1;
            cbSelectquestion.SelectedIndexChanged += cbSelectquestion_SelectedIndexChanged;
            //
            // lblOptiontext
            //
            lblOptiontext.AutoSize = true;
            lblOptiontext.BackColor = System.Drawing.Color.Transparent;
            lblOptiontext.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblOptiontext.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblOptiontext.Location = new Point(28, 88);
            lblOptiontext.Name = "lblOptiontext";
            lblOptiontext.Size = new Size(110, 24);
            lblOptiontext.TabIndex = 3;
            lblOptiontext.Text = "Option Text";
            //
            // pnlOptionTextBox
            //
            pnlOptionTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlOptionTextBox.Controls.Add(txtOptiontext);
            pnlOptionTextBox.Location = new Point(192, 78);
            pnlOptionTextBox.Name = "pnlOptionTextBox";
            pnlOptionTextBox.Size = new Size(644, 44);
            //
            // txtOptiontext
            //
            txtOptiontext.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtOptiontext.BorderStyle = BorderStyle.None;
            txtOptiontext.Font = new Font("Segoe UI", 10.5F);
            txtOptiontext.Location = new Point(14, 10);
            txtOptiontext.Name = "txtOptiontext";
            txtOptiontext.Size = new Size(616, 24);
            txtOptiontext.TabIndex = 4;
            //
            // chkIscorrect
            //
            chkIscorrect.AutoSize = true;
            chkIscorrect.BackColor = System.Drawing.Color.Transparent;
            chkIscorrect.Font = new Font("Segoe UI", 10F);
            chkIscorrect.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            chkIscorrect.Location = new Point(192, 136);
            chkIscorrect.Name = "chkIscorrect";
            chkIscorrect.Size = new Size(165, 27);
            chkIscorrect.TabIndex = 5;
            chkIscorrect.Text = "Is Correct Answer";
            chkIscorrect.UseVisualStyleBackColor = false;
            //
            // pnlGridCard
            //
            pnlGridCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlGridCard.Controls.Add(dgvOptions);
            pnlGridCard.Location = new Point(28, 180);
            pnlGridCard.Name = "pnlGridCard";
            pnlGridCard.Padding = new Padding(2);
            pnlGridCard.Size = new Size(808, 456);
            pnlGridCard.TabIndex = 2;
            //
            // dgvOptions
            //
            dgvOptions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOptions.Dock = DockStyle.Fill;
            dgvOptions.Location = new Point(2, 2);
            dgvOptions.Name = "dgvOptions";
            dgvOptions.RowHeadersWidth = 51;
            dgvOptions.Size = new Size(804, 452);
            dgvOptions.TabIndex = 0;
            dgvOptions.CellClick += dgvOptions_CellClick;
            //
            // btnAdd
            //
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnAdd.Location = new Point(856, 180);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(164, 54);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            //
            // btnUpdate
            //
            btnUpdate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUpdate.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnUpdate.Location = new Point(856, 246);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(164, 54);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            //
            // btnDelete
            //
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnDelete.Location = new Point(856, 312);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(164, 54);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            //
            // btnClear
            //
            btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClear.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnClear.Location = new Point(856, 378);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(164, 54);
            btnClear.TabIndex = 9;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            //
            // btnBack
            //
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBack.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnBack.Location = new Point(856, 582);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(164, 54);
            btnBack.TabIndex = 10;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            //
            // FormOption
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1044, 660);
            Controls.Add(btnBack);
            Controls.Add(btnClear);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(chkIscorrect);
            Controls.Add(pnlOptionTextBox);
            Controls.Add(lblOptiontext);
            Controls.Add(pnlGridCard);
            Controls.Add(pnlQuestionBox);
            Controls.Add(lblSelectquestion);
            Name = "FormOption";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "K A Taec - Manage Option";
            Load += FormOption_Load;
            pnlQuestionBox.ResumeLayout(false);
            pnlOptionTextBox.ResumeLayout(false);
            pnlGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOptions).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSelectquestion;
        private Panel pnlQuestionBox;
        private ComboBox cbSelectquestion;
        private DataGridView dgvOptions;
        private Panel pnlGridCard;
        private Label lblOptiontext;
        private Panel pnlOptionTextBox;
        private TextBox txtOptiontext;
        private CheckBox chkIscorrect;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnClear;
        private Button btnBack;
    }
}
