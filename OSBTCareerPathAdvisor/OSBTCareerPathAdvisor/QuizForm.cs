using System;
using System.Collections.Generic;
using System.Windows.Forms;
using OSBTCareerPathAdvisor.Data;
using OSBTCareerPathAdvisor.Models;
using OSBTCareerPathAdvisor.Services;

namespace OSBTCareerPathAdvisor
{
    public partial class QuizForm : Form
    {
        private readonly string fullName;
        private readonly string email;
        private readonly string studyLevel;
        private readonly List<QuizQuestion> questions;
        private readonly List<QuizOption> selectedOptions;
        private int currentQuestionIndex;

        public QuizForm(string fullName, string email, string studyLevel)
        {
            InitializeComponent();

            this.fullName = fullName;
            this.email = email;
            this.studyLevel = studyLevel;

            questions = QuizData.GetQuestions();
            selectedOptions = new List<QuizOption>();

            for (int i = 0; i < questions.Count; i++)
            {
                selectedOptions.Add(null);
            }

            ShowQuestion();
        }

        private void ShowQuestion()
        {
            QuizQuestion question = questions[currentQuestionIndex];
            RadioButton[] optionButtons = GetOptionButtons();
            QuizOption savedOption = selectedOptions[currentQuestionIndex];

            lblQuestionCounter.Text = "Question " + (currentQuestionIndex + 1) + " / " + questions.Count;
            lblQuestionText.Text = question.Text;

            for (int i = 0; i < optionButtons.Length; i++)
            {
                QuizOption option = question.Options[i];
                optionButtons[i].Text = option.Letter + ") " + option.Text;
                optionButtons[i].Checked = savedOption == option;
            }

            btnPrevious.Enabled = currentQuestionIndex > 0;
            btnNext.Text = currentQuestionIndex == questions.Count - 1 ? "Voir le résultat" : "Suivant";
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            SaveCurrentAnswer();

            if (currentQuestionIndex > 0)
            {
                currentQuestionIndex--;
                ShowQuestion();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (!SaveCurrentAnswer())
            {
                MessageBox.Show("Veuillez choisir une réponse avant de continuer.");
                return;
            }

            if (currentQuestionIndex < questions.Count - 1)
            {
                currentQuestionIndex++;
                ShowQuestion();
                return;
            }

            OpenResultForm();
        }

        private bool SaveCurrentAnswer()
        {
            QuizOption selectedOption = GetSelectedOption();

            if (selectedOption == null)
            {
                return false;
            }

            selectedOptions[currentQuestionIndex] = selectedOption;
            return true;
        }

        private QuizOption GetSelectedOption()
        {
            RadioButton[] optionButtons = GetOptionButtons();
            QuizQuestion question = questions[currentQuestionIndex];

            for (int i = 0; i < optionButtons.Length; i++)
            {
                if (optionButtons[i].Checked)
                {
                    return question.Options[i];
                }
            }

            return null;
        }

        private RadioButton[] GetOptionButtons()
        {
            return new RadioButton[]
            {
                rdoOptionA,
                rdoOptionB,
                rdoOptionC,
                rdoOptionD
            };
        }

        private void OpenResultForm()
        {
            Dictionary<string, int> scores = CalculateScores();
            string topCategory = ScoringService.GetTopCategory(scores);
            int topScore = ScoringService.GetTopScore(scores);
            string scoresJson = ScoringService.SerializeScores(scores);
            string recommendedProgram = RecommendationService.GetRecommendedProgram(studyLevel, topCategory);

            try
            {
                Student student = new Student
                {
                    FullName = fullName,
                    Email = email,
                    StudyLevel = studyLevel,
                    CreatedAt = DateTime.Now
                };

                int studentId = DatabaseHelper.InsertStudent(student);

                QuizResult result = new QuizResult
                {
                    StudentId = studentId,
                    SelectedLevel = studyLevel,
                    RecommendedPath = recommendedProgram,
                    TopScore = topScore,
                    ScoresJson = scoresJson,
                    CompletedAt = DateTime.Now
                };

                DatabaseHelper.InsertQuizResult(result);
            }
            catch
            {
                MessageBox.Show("Une erreur est survenue lors de l’enregistrement du résultat.");
                return;
            }

            using (ResultForm resultForm = new ResultForm(
                fullName,
                email,
                studyLevel,
                recommendedProgram,
                topCategory,
                topScore,
                scoresJson))
            {
                resultForm.ShowDialog(this);
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private Dictionary<string, int> CalculateScores()
        {
            // Fresh calculation prevents double scoring when the user goes back and changes answers.
            Dictionary<string, int> scores = ScoringService.CreateEmptyScores();

            foreach (QuizOption selectedOption in selectedOptions)
            {
                if (selectedOption != null)
                {
                    ScoringService.ApplyScores(scores, selectedOption);
                }
            }

            return scores;
        }
    }
}
