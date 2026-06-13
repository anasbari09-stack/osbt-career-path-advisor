using System;
using System.Windows.Forms;

namespace OSBTCareerPathAdvisor
{
    public partial class StudentInfoForm : Form
    {
        public StudentInfoForm()
        {
            InitializeComponent();
        }

        private void btnContinue_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Le nom complet est obligatoire.");
                txtFullName.Focus();
                return;
            }

            if (cmbStudyLevel.SelectedIndex < 0)
            {
                MessageBox.Show("Veuillez choisir un niveau d’études.");
                cmbStudyLevel.Focus();
                return;
            }

            if (!string.IsNullOrWhiteSpace(email) && (!email.Contains("@") || !email.Contains(".")))
            {
                MessageBox.Show("Veuillez saisir une adresse email valide.");
                txtEmail.Focus();
                return;
            }

            string studyLevel = cmbStudyLevel.SelectedItem.ToString();

            using (QuizForm quizForm = new QuizForm(fullName, email, studyLevel))
            {
                if (quizForm.ShowDialog(this) == DialogResult.OK)
                {
                    Close();
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
