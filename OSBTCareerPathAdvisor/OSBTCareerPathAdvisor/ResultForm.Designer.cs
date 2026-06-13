namespace OSBTCareerPathAdvisor
{
    partial class ResultForm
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
            this.mainPanel = new System.Windows.Forms.Panel();
            this.btnHome = new System.Windows.Forms.Button();
            this.lblExplanation = new System.Windows.Forms.Label();
            this.lblTopScoreValue = new System.Windows.Forms.Label();
            this.lblTopScore = new System.Windows.Forms.Label();
            this.lblTopCategoryValue = new System.Windows.Forms.Label();
            this.lblTopCategory = new System.Windows.Forms.Label();
            this.lblRecommendedProgramValue = new System.Windows.Forms.Label();
            this.lblRecommendedProgram = new System.Windows.Forms.Label();
            this.lblStudyLevelValue = new System.Windows.Forms.Label();
            this.lblStudyLevel = new System.Windows.Forms.Label();
            this.lblStudentNameValue = new System.Windows.Forms.Label();
            this.lblStudentName = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.mainPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.White;
            this.mainPanel.Controls.Add(this.btnHome);
            this.mainPanel.Controls.Add(this.lblExplanation);
            this.mainPanel.Controls.Add(this.lblTopScoreValue);
            this.mainPanel.Controls.Add(this.lblTopScore);
            this.mainPanel.Controls.Add(this.lblTopCategoryValue);
            this.mainPanel.Controls.Add(this.lblTopCategory);
            this.mainPanel.Controls.Add(this.lblRecommendedProgramValue);
            this.mainPanel.Controls.Add(this.lblRecommendedProgram);
            this.mainPanel.Controls.Add(this.lblStudyLevelValue);
            this.mainPanel.Controls.Add(this.lblStudyLevel);
            this.mainPanel.Controls.Add(this.lblStudentNameValue);
            this.mainPanel.Controls.Add(this.lblStudentName);
            this.mainPanel.Controls.Add(this.lblTitle);
            this.mainPanel.Location = new System.Drawing.Point(45, 32);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Padding = new System.Windows.Forms.Padding(30);
            this.mainPanel.Size = new System.Drawing.Size(650, 436);
            this.mainPanel.TabIndex = 0;
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.btnHome.FlatAppearance.BorderSize = 0;
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnHome.ForeColor = System.Drawing.Color.White;
            this.btnHome.Location = new System.Drawing.Point(220, 360);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(210, 42);
            this.btnHome.TabIndex = 12;
            this.btnHome.Text = "Retour à l’accueil";
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // lblExplanation
            // 
            this.lblExplanation.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblExplanation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(85)))), ((int)(((byte)(104)))));
            this.lblExplanation.Location = new System.Drawing.Point(77, 285);
            this.lblExplanation.Name = "lblExplanation";
            this.lblExplanation.Size = new System.Drawing.Size(496, 48);
            this.lblExplanation.TabIndex = 11;
            this.lblExplanation.Text = "Cette recommandation est basée sur vos réponses et votre niveau d’études sélectio" +
    "nné.";
            this.lblExplanation.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTopScoreValue
            // 
            this.lblTopScoreValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTopScoreValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.lblTopScoreValue.Location = new System.Drawing.Point(292, 237);
            this.lblTopScoreValue.Name = "lblTopScoreValue";
            this.lblTopScoreValue.Size = new System.Drawing.Size(281, 25);
            this.lblTopScoreValue.TabIndex = 10;
            this.lblTopScoreValue.Text = "0";
            // 
            // lblTopScore
            // 
            this.lblTopScore.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblTopScore.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.lblTopScore.Location = new System.Drawing.Point(77, 237);
            this.lblTopScore.Name = "lblTopScore";
            this.lblTopScore.Size = new System.Drawing.Size(190, 25);
            this.lblTopScore.TabIndex = 9;
            this.lblTopScore.Text = "Meilleur score :";
            // 
            // lblTopCategoryValue
            // 
            this.lblTopCategoryValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTopCategoryValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.lblTopCategoryValue.Location = new System.Drawing.Point(292, 200);
            this.lblTopCategoryValue.Name = "lblTopCategoryValue";
            this.lblTopCategoryValue.Size = new System.Drawing.Size(281, 25);
            this.lblTopCategoryValue.TabIndex = 8;
            this.lblTopCategoryValue.Text = "Catégorie";
            // 
            // lblTopCategory
            // 
            this.lblTopCategory.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblTopCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.lblTopCategory.Location = new System.Drawing.Point(77, 200);
            this.lblTopCategory.Name = "lblTopCategory";
            this.lblTopCategory.Size = new System.Drawing.Size(190, 25);
            this.lblTopCategory.TabIndex = 7;
            this.lblTopCategory.Text = "Catégorie principale :";
            // 
            // lblRecommendedProgramValue
            // 
            this.lblRecommendedProgramValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRecommendedProgramValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.lblRecommendedProgramValue.Location = new System.Drawing.Point(292, 159);
            this.lblRecommendedProgramValue.Name = "lblRecommendedProgramValue";
            this.lblRecommendedProgramValue.Size = new System.Drawing.Size(281, 32);
            this.lblRecommendedProgramValue.TabIndex = 6;
            this.lblRecommendedProgramValue.Text = "Programme";
            // 
            // lblRecommendedProgram
            // 
            this.lblRecommendedProgram.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblRecommendedProgram.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.lblRecommendedProgram.Location = new System.Drawing.Point(77, 159);
            this.lblRecommendedProgram.Name = "lblRecommendedProgram";
            this.lblRecommendedProgram.Size = new System.Drawing.Size(190, 32);
            this.lblRecommendedProgram.TabIndex = 5;
            this.lblRecommendedProgram.Text = "Formation recommandée :";
            // 
            // lblStudyLevelValue
            // 
            this.lblStudyLevelValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStudyLevelValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.lblStudyLevelValue.Location = new System.Drawing.Point(292, 122);
            this.lblStudyLevelValue.Name = "lblStudyLevelValue";
            this.lblStudyLevelValue.Size = new System.Drawing.Size(281, 25);
            this.lblStudyLevelValue.TabIndex = 4;
            this.lblStudyLevelValue.Text = "Niveau";
            // 
            // lblStudyLevel
            // 
            this.lblStudyLevel.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblStudyLevel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.lblStudyLevel.Location = new System.Drawing.Point(77, 122);
            this.lblStudyLevel.Name = "lblStudyLevel";
            this.lblStudyLevel.Size = new System.Drawing.Size(190, 25);
            this.lblStudyLevel.TabIndex = 3;
            this.lblStudyLevel.Text = "Niveau d’études :";
            // 
            // lblStudentNameValue
            // 
            this.lblStudentNameValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStudentNameValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.lblStudentNameValue.Location = new System.Drawing.Point(292, 85);
            this.lblStudentNameValue.Name = "lblStudentNameValue";
            this.lblStudentNameValue.Size = new System.Drawing.Size(281, 25);
            this.lblStudentNameValue.TabIndex = 2;
            this.lblStudentNameValue.Text = "Nom";
            // 
            // lblStudentName
            // 
            this.lblStudentName.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblStudentName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.lblStudentName.Location = new System.Drawing.Point(77, 85);
            this.lblStudentName.Name = "lblStudentName";
            this.lblStudentName.Size = new System.Drawing.Size(190, 25);
            this.lblStudentName.TabIndex = 1;
            this.lblStudentName.Text = "Étudiant :";
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.lblTitle.Location = new System.Drawing.Point(77, 28);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(496, 48);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Résultat d’orientation";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ResultForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(740, 500);
            this.Controls.Add(this.mainPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ResultForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Résultat d’orientation";
            this.mainPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Label lblExplanation;
        private System.Windows.Forms.Label lblTopScoreValue;
        private System.Windows.Forms.Label lblTopScore;
        private System.Windows.Forms.Label lblTopCategoryValue;
        private System.Windows.Forms.Label lblTopCategory;
        private System.Windows.Forms.Label lblRecommendedProgramValue;
        private System.Windows.Forms.Label lblRecommendedProgram;
        private System.Windows.Forms.Label lblStudyLevelValue;
        private System.Windows.Forms.Label lblStudyLevel;
        private System.Windows.Forms.Label lblStudentNameValue;
        private System.Windows.Forms.Label lblStudentName;
        private System.Windows.Forms.Label lblTitle;
    }
}
