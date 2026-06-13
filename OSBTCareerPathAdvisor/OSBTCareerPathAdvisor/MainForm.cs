using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OSBTCareerPathAdvisor
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnStartQuiz_Click(object sender, EventArgs e)
        {
            using (StudentInfoForm studentInfoForm = new StudentInfoForm())
            {
                studentInfoForm.ShowDialog(this);
            }
        }

        private void btnViewHistory_Click(object sender, EventArgs e)
        {
            using (HistoryForm historyForm = new HistoryForm())
            {
                historyForm.ShowDialog(this);
            }
        }
    }
}
