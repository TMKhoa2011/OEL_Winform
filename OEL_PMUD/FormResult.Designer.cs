namespace OEL_PMUD
{
    partial class FormResult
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
            pnlBanner = new Panel();
            lblExamhistory = new Label();
            pnlGridCard = new Panel();
            dgvResults = new DataGridView();
            btnClose = new Button();
            pnlBanner.SuspendLayout();
            pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
            SuspendLayout();
            //
            // pnlBanner
            //
            pnlBanner.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlBanner.Controls.Add(lblExamhistory);
            pnlBanner.Location = new Point(28, 24);
            pnlBanner.Name = "pnlBanner";
            pnlBanner.Size = new Size(944, 86);
            pnlBanner.TabIndex = 0;
            //
            // lblExamhistory
            //
            lblExamhistory.BackColor = System.Drawing.Color.Transparent;
            lblExamhistory.Dock = DockStyle.Fill;
            lblExamhistory.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblExamhistory.ForeColor = System.Drawing.Color.White;
            lblExamhistory.Name = "lblExamhistory";
            lblExamhistory.Text = "EXAM RESULTS HISTORY";
            lblExamhistory.TextAlign = ContentAlignment.MiddleCenter;
            //
            // pnlGridCard
            //
            pnlGridCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlGridCard.Controls.Add(dgvResults);
            pnlGridCard.Location = new Point(28, 134);
            pnlGridCard.Name = "pnlGridCard";
            pnlGridCard.Padding = new Padding(2);
            pnlGridCard.Size = new Size(944, 412);
            pnlGridCard.TabIndex = 1;
            //
            // dgvResults
            //
            dgvResults.AllowUserToAddRows = false;
            dgvResults.AllowUserToDeleteRows = false;
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResults.BorderStyle = BorderStyle.None;
            dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResults.Dock = DockStyle.Fill;
            dgvResults.MultiSelect = false;
            dgvResults.Name = "dgvResults";
            dgvResults.ReadOnly = true;
            dgvResults.RowHeadersVisible = false;
            dgvResults.RowHeadersWidth = 51;
            dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResults.TabIndex = 0;
            //
            // btnClose
            //
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnClose.Location = new Point(856, 570);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(116, 54);
            btnClose.TabIndex = 2;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            //
            // FormResult
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 648);
            Controls.Add(btnClose);
            Controls.Add(pnlGridCard);
            Controls.Add(pnlBanner);
            MinimumSize = new Size(760, 480);
            Name = "FormResult";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "K A Taec - FormResult";
            pnlBanner.ResumeLayout(false);
            pnlGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlBanner;
        private Label lblExamhistory;
        private Panel pnlGridCard;
        private DataGridView dgvResults;
        private Button btnClose;
    }
}
