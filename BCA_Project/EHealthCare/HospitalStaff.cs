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
    public partial class HospitalStaff : Form
    {
        public HospitalStaff()
        {
            InitializeComponent();
        }

        private void btnDoctor_Click(object sender, EventArgs e)
        {
            AddDoctor objDoctor = new AddDoctor();
            objDoctor.ShowDialog();
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnPatient_Click(object sender, EventArgs e)
        {
            AddPatient objPatient = new AddPatient();
            objPatient.ShowDialog();
        }

        private void btnPatientTest_Click(object sender, EventArgs e)
        {
            UploadPatientTest objUPT = new UploadPatientTest();
            objUPT.ShowDialog();
        }
    }
}
