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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            cmbUserType.SelectedIndex = 0;
        }
        public static string Id;
        private void btnLogin_Click(object sender, EventArgs e)
        {
            MyConnection obj = new MyConnection();
            errorProvider1.Dispose();
            if (txtUserId.Text.Trim() == "")
                errorProvider1.SetError(txtUserId, "Enter User Id");
            else if (txtPassword.Text.Trim() == "")
                errorProvider1.SetError(txtPassword, "Enter Password");
            else if (cmbUserType.Text == "--Select--")
                errorProvider1.SetError(cmbUserType, "Select User Type");
            else
            {
                DataCenterInfo objDataCenterInfo = new DataCenterInfo();
                objDataCenterInfo.UserType = cmbUserType.Text;
                objDataCenterInfo.Id = txtUserId.Text;
                objDataCenterInfo.Password = txtPassword.Text;
                Id = txtUserId.Text;
                int res = obj.LoginVerify(objDataCenterInfo);
                if (res > 0)
                {
                    if (cmbUserType.Text == "Admin")
                    {
                        AdminHome objMainScreen = new AdminHome();
                        objMainScreen.Show();
                        this.Hide();
                    }
                    else if (cmbUserType.Text == "HospitalStaff")
                    {
                        HospitalStaff objHospitalStaff = new HospitalStaff();
                        objHospitalStaff.Show();
                        this.Hide();
                    }
                    
                    else if (cmbUserType.Text == "Doctor")
                    {
                        DoctorHome objDoctorHome = new DoctorHome();
                        objDoctorHome.Show();
                        this.Hide();
                    }
                    else if (cmbUserType.Text == "Patient")
                    {
                        PatientHome objPatientHome = new PatientHome();
                        objPatientHome.Show();
                        this.Hide();
                    }
                   
                }
                else
                {
                    txtUserId.Text = "";
                    txtPassword.Text = "";
                    MessageBox.Show("Invalid UserName/Password!!...", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void cmbUserType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
