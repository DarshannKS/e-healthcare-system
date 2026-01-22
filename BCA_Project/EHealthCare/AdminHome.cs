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
    public partial class AdminHome : Form
    {
        public AdminHome()
        {
            InitializeComponent();
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void btnDept_Click(object sender, EventArgs e)
        {
            AddDepartment objDept = new AddDepartment();
            objDept.ShowDialog();
        }

        private void btnHospital_Click(object sender, EventArgs e)
        {
            AddHospital objHospital = new AddHospital();
            objHospital.ShowDialog();
        }
        private void btnTest_Click(object sender, EventArgs e)
        {
            AddTest objTest = new AddTest();
            objTest.ShowDialog();
        }
    }
}
