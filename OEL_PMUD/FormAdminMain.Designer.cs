namespace OEL_PMUD
{
    partial class FormAdminMain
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
            lblWelcome = new Label();
            btnTopics = new Button();
            btnQuestions = new Button();
            btnExams = new Button();
            btnResults = new Button();
            btnUsers = new Button();
            btnLogout = new Button();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 15F);
            lblWelcome.Location = new Point(262, 24);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(243, 35);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Admin Control Panel";
            // 
            // btnTopics
            // 
            btnTopics.Font = new Font("Segoe UI", 11F);
            btnTopics.Location = new Point(262, 89);
            btnTopics.Name = "btnTopics";
            btnTopics.Size = new Size(233, 41);
            btnTopics.TabIndex = 1;
            btnTopics.Text = "1. Manage Topics";
            btnTopics.UseVisualStyleBackColor = true;
            // 
            // btnQuestions
            // 
            btnQuestions.Font = new Font("Segoe UI", 11F);
            btnQuestions.Location = new Point(262, 147);
            btnQuestions.Name = "btnQuestions";
            btnQuestions.Size = new Size(233, 41);
            btnQuestions.TabIndex = 2;
            btnQuestions.Text = "2. Manage Questions";
            btnQuestions.UseVisualStyleBackColor = true;
            // 
            // btnExams
            // 
            btnExams.Font = new Font("Segoe UI", 11F);
            btnExams.Location = new Point(262, 207);
            btnExams.Name = "btnExams";
            btnExams.Size = new Size(233, 41);
            btnExams.TabIndex = 3;
            btnExams.Text = "3. Manage Exams";
            btnExams.UseVisualStyleBackColor = true;
            // 
            // btnResults
            // 
            btnResults.Font = new Font("Segoe UI", 11F);
            btnResults.Location = new Point(262, 267);
            btnResults.Name = "btnResults";
            btnResults.Size = new Size(233, 41);
            btnResults.TabIndex = 4;
            btnResults.Text = "4. View Exam Results";
            btnResults.UseVisualStyleBackColor = true;
            // 
            // btnUsers
            // 
            btnUsers.Font = new Font("Segoe UI", 11F);
            btnUsers.Location = new Point(262, 325);
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(233, 41);
            btnUsers.TabIndex = 5;
            btnUsers.Text = "5. Manage Users";
            btnUsers.UseVisualStyleBackColor = true;
            // 
            // btnLogout
            // 
            btnLogout.Font = new Font("Segoe UI", 11F);
            btnLogout.ForeColor = Color.Red;
            btnLogout.Location = new Point(262, 383);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(233, 41);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // FormAdminMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLogout);
            Controls.Add(btnUsers);
            Controls.Add(btnResults);
            Controls.Add(btnExams);
            Controls.Add(btnQuestions);
            Controls.Add(btnTopics);
            Controls.Add(lblWelcome);
            Name = "FormAdminMain";
            Text = "FormAdminMain";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private Button btnTopics;
        private Button btnQuestions;
        private Button btnExams;
        private Button btnResults;
        private Button btnUsers;
        private Button btnLogout;
    }
}