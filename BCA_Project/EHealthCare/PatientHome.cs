using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace EHealthCare
{
    public partial class PatientHome : Form
    {
        public PatientHome()
        {
            InitializeComponent();
        }

        private void btnViewTreatment_Click(object sender, EventArgs e)
        {
            PatientViewTreatment objPT = new PatientViewTreatment();
            objPT.ShowDialog();
        }

        private void btnViewTest_Click(object sender, EventArgs e)
        {
            PatientViewMedicalTest objPVMT = new PatientViewMedicalTest();
            objPVMT.ShowDialog();
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
