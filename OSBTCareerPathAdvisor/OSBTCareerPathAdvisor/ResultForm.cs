using System;
using System.Windows.Forms;

namespace OSBTCareerPathAdvisor
{
    public partial class ResultForm : Form
    {
        private readonly string fullName;
        private readonly string studyLevel;
        private readonly string recommendedProgram;
        private readonly string topCategory;
        private readonly int topScore;

        public ResultForm(
            string fullName,
            string email,
            string studyLevel,
            string recommendedProgram,
            string topCategory,
            int topScore,
            string scoresJson)
        {
            InitializeComponent();

            this.fullName = fullName;
            this.studyLevel = studyLevel;
            this.recommendedProgram = recommendedProgram;
            this.topCategory = topCategory;
            this.topScore = topScore;

            ShowResult();
        }

        private void ShowResult()
        {
            lblStudentNameValue.Text = fullName;
            lblStudyLevelValue.Text = studyLevel;
            lblRecommendedProgramValue.Text = recommendedProgram;
            lblTopCategoryValue.Text = topCategory;
            lblTopScoreValue.Text = topScore.ToString();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
