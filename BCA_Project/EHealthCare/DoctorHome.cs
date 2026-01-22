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
    public partial class DoctorHome : Form
    {
        public DoctorHome()
        {
            InitializeComponent();
        }

        

        private void ExitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnAddMedicinePrescription_Click(object sender, EventArgs e)
        {
            AddMedicinePrescription objMP = new AddMedicinePrescription();
            objMP.ShowDialog();
        }

        private void btnMedicalTestPatient_Click(object sender, EventArgs e)
        {
            AddTestPatient objTP = new AddTestPatient();
            objTP.ShowDialog();
        }

        private void btnViewTest_Click(object sender, EventArgs e)
        {
            DoctorViewTestFile objVT = new DoctorViewTestFile();
            objVT.ShowDialog();
        }
    }
}
