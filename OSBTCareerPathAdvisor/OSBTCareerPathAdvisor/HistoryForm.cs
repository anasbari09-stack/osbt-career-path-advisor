using System;
using System.Data;
using System.Windows.Forms;
using OSBTCareerPathAdvisor.Data;

namespace OSBTCareerPathAdvisor
{
    public partial class HistoryForm : Form
    {
        public HistoryForm()
        {
            InitializeComponent();
        }

        private void HistoryForm_Load(object sender, EventArgs e)
        {
            LoadHistory();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadHistory();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void LoadHistory()
        {
            try
            {
                DataTable historyTable = DatabaseHelper.GetQuizHistory();
                dgvHistory.DataSource = historyTable;
                SetColumnHeaders();
            }
            catch
            {
                MessageBox.Show("Impossible de charger l’historique des résultats.");
            }
        }

        private void SetColumnHeaders()
        {
            if (dgvHistory.Columns.Contains("FullName"))
            {
                dgvHistory.Columns["FullName"].HeaderText = "Nom complet";
            }

            if (dgvHistory.Columns.Contains("Email"))
            {
                dgvHistory.Columns["Email"].HeaderText = "Email";
            }

            if (dgvHistory.Columns.Contains("StudyLevel"))
            {
                dgvHistory.Columns["StudyLevel"].HeaderText = "Niveau";
            }

            if (dgvHistory.Columns.Contains("RecommendedPath"))
            {
                dgvHistory.Columns["RecommendedPath"].HeaderText = "Programme recommandé";
            }

            if (dgvHistory.Columns.Contains("TopScore"))
            {
                dgvHistory.Columns["TopScore"].HeaderText = "Score principal";
            }

            if (dgvHistory.Columns.Contains("CompletedAt"))
            {
                dgvHistory.Columns["CompletedAt"].HeaderText = "Date";
            }
        }
    }
}
