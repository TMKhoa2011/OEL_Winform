namespace OEL_PMUD
{
    partial class Form1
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
            pnlHeaderCard = new Panel();
            lblTopicname = new Label();
            pnlTopicNameBox = new Panel();
            txtTopicname = new TextBox();
            lblDescription = new Label();
            pnlDescriptionBox = new Panel();
            txtDescription = new TextBox();
            lblSearch = new Label();
            pnlSearchBox = new Panel();
            txtSearch = new TextBox();
            pnlGridCard = new Panel();
            dataGridView1 = new DataGridView();
            pnlActions = new Panel();
            btnAdd = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnClear = new Button();
            btnManagequestions = new Button();
            btnAdminresult = new Button();
            pnlHeaderCard.SuspendLayout();
            pnlTopicNameBox.SuspendLayout();
            pnlDescriptionBox.SuspendLayout();
            pnlSearchBox.SuspendLayout();
            pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            pnlActions.SuspendLayout();
            SuspendLayout();
            //
            // pnlHeaderCard
            //
            pnlHeaderCard.Controls.Add(pnlSearchBox);
            pnlHeaderCard.Controls.Add(lblSearch);
            pnlHeaderCard.Controls.Add(pnlDescriptionBox);
            pnlHeaderCard.Controls.Add(lblDescription);
            pnlHeaderCard.Controls.Add(pnlTopicNameBox);
            pnlHeaderCard.Controls.Add(lblTopicname);
            pnlHeaderCard.Dock = DockStyle.Top;
            pnlHeaderCard.Location = new Point(16, 12);
            pnlHeaderCard.Name = "pnlHeaderCard";
            pnlHeaderCard.Size = new Size(928, 122);
            pnlHeaderCard.TabIndex = 0;
            //
            // lblTopicname
            //
            lblTopicname.AutoSize = true;
            lblTopicname.BackColor = System.Drawing.Color.Transparent;
            lblTopicname.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTopicname.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblTopicname.Location = new Point(8, 22);
            lblTopicname.Name = "lblTopicname";
            lblTopicname.Text = "Topic Name";
            //
            // pnlTopicNameBox
            //
            pnlTopicNameBox.Controls.Add(txtTopicname);
            pnlTopicNameBox.Location = new Point(140, 12);
            pnlTopicNameBox.Name = "pnlTopicNameBox";
            pnlTopicNameBox.Size = new Size(376, 42);
            //
            // txtTopicname
            //
            txtTopicname.BorderStyle = BorderStyle.None;
            txtTopicname.Font = new Font("Segoe UI", 10.5F);
            txtTopicname.Location = new Point(16, 9);
            txtTopicname.Name = "txtTopicname";
            txtTopicname.PlaceholderText = "Nhập tên chủ đề...";
            txtTopicname.Size = new Size(344, 24);
            txtTopicname.TabIndex = 0;
            txtTopicname.TextChanged += txtTopicname_TextChanged;
            //
            // lblDescription
            //
            lblDescription.AutoSize = true;
            lblDescription.BackColor = System.Drawing.Color.Transparent;
            lblDescription.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDescription.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblDescription.Location = new Point(8, 76);
            lblDescription.Name = "lblDescription";
            lblDescription.Text = "Description";
            //
            // pnlDescriptionBox
            //
            pnlDescriptionBox.Controls.Add(txtDescription);
            pnlDescriptionBox.Location = new Point(140, 66);
            pnlDescriptionBox.Name = "pnlDescriptionBox";
            pnlDescriptionBox.Size = new Size(376, 42);
            //
            // txtDescription
            //
            txtDescription.BorderStyle = BorderStyle.None;
            txtDescription.Font = new Font("Segoe UI", 10.5F);
            txtDescription.Location = new Point(16, 9);
            txtDescription.Name = "txtDescription";
            txtDescription.PlaceholderText = "Mô tả ngắn về chủ đề...";
            txtDescription.Size = new Size(344, 24);
            txtDescription.TabIndex = 1;
            //
            // lblSearch
            //
            lblSearch.AutoSize = true;
            lblSearch.BackColor = System.Drawing.Color.Transparent;
            lblSearch.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblSearch.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblSearch.Location = new Point(530, 76);
            lblSearch.Name = "lblSearch";
            lblSearch.Text = "Search";
            //
            // pnlSearchBox
            //
            pnlSearchBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlSearchBox.Controls.Add(txtSearch);
            pnlSearchBox.Location = new Point(598, 66);
            pnlSearchBox.Name = "pnlSearchBox";
            pnlSearchBox.Size = new Size(322, 42);
            //
            // txtSearch
            //
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Font = new Font("Segoe UI", 10.5F);
            txtSearch.Location = new Point(16, 9);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Tìm chủ đề...";
            txtSearch.Size = new Size(290, 24);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += txtSearch_TextChanged;
            //
            // pnlGridCard
            //
            pnlGridCard.Controls.Add(dataGridView1);
            pnlGridCard.Dock = DockStyle.Fill;
            pnlGridCard.Location = new Point(16, 134);
            pnlGridCard.Name = "pnlGridCard";
            pnlGridCard.Padding = new Padding(2);
            pnlGridCard.Size = new Size(928, 434);
            pnlGridCard.TabIndex = 1;
            //
            // dataGridView1
            //
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(2, 2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(924, 430);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
            //
            // pnlActions
            //
            pnlActions.Controls.Add(btnAdminresult);
            pnlActions.Controls.Add(btnManagequestions);
            pnlActions.Controls.Add(btnClear);
            pnlActions.Controls.Add(btnUpdate);
            pnlActions.Controls.Add(btnDelete);
            pnlActions.Controls.Add(btnAdd);
            pnlActions.Dock = DockStyle.Bottom;
            pnlActions.Location = new Point(16, 568);
            pnlActions.Name = "pnlActions";
            pnlActions.Padding = new Padding(0, 12, 0, 0);
            pnlActions.Size = new Size(928, 62);
            pnlActions.TabIndex = 2;
            //
            // btnAdd
            //
            btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdd.Location = new Point(0, 12);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(96, 44);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add";
            btnAdd.Click += btnAdd_Click;
            //
            // btnDelete
            //
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDelete.Location = new Point(106, 12);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(102, 44);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "Delete";
            btnDelete.Click += btnDelete_Click;
            //
            // btnUpdate
            //
            btnUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUpdate.Location = new Point(218, 12);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(106, 44);
            btnUpdate.TabIndex = 2;
            btnUpdate.Text = "Update";
            btnUpdate.Click += btnUpdate_Click;
            //
            // btnClear
            //
            btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClear.Location = new Point(334, 12);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(102, 44);
            btnClear.TabIndex = 3;
            btnClear.Text = "Clear";
            btnClear.Click += btnClear_Click;
            //
            // btnManagequestions
            //
            btnManagequestions.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnManagequestions.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnManagequestions.Location = new Point(598, 12);
            btnManagequestions.Name = "btnManagequestions";
            btnManagequestions.Size = new Size(176, 44);
            btnManagequestions.TabIndex = 4;
            btnManagequestions.Text = "Manage Questions";
            btnManagequestions.Click += btnManagequestions_Click;
            //
            // btnAdminresult
            //
            btnAdminresult.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdminresult.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdminresult.Location = new Point(784, 12);
            btnAdminresult.Name = "btnAdminresult";
            btnAdminresult.Size = new Size(144, 44);
            btnAdminresult.TabIndex = 5;
            btnAdminresult.Text = "Statistics";
            btnAdminresult.Click += btnAdminResult_Click;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(960, 642);
            Controls.Add(pnlGridCard);
            Controls.Add(pnlActions);
            Controls.Add(pnlHeaderCard);
            Font = new Font("Segoe UI", 9.5F);
            Name = "Form1";
            Padding = new Padding(16, 12, 16, 12);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "K A Taec - Manage Topics";
            Load += Form1_Load;
            pnlHeaderCard.ResumeLayout(false);
            pnlHeaderCard.PerformLayout();
            pnlTopicNameBox.ResumeLayout(false);
            pnlTopicNameBox.PerformLayout();
            pnlDescriptionBox.ResumeLayout(false);
            pnlDescriptionBox.PerformLayout();
            pnlSearchBox.ResumeLayout(false);
            pnlSearchBox.PerformLayout();
            pnlGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            pnlActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeaderCard;
        private Label lblTopicname;
        private Panel pnlTopicNameBox;
        private TextBox txtTopicname;
        private Label lblDescription;
        private Panel pnlDescriptionBox;
        private TextBox txtDescription;
        private Label lblSearch;
        private Panel pnlSearchBox;
        private TextBox txtSearch;
        private Panel pnlGridCard;
        private DataGridView dataGridView1;
        private Panel pnlActions;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnClear;
        private Button btnManagequestions;
        private Button btnAdminresult;
    }
}
