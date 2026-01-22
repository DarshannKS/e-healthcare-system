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
    public partial class PatientTestHD : Form
    {
        public PatientTestHD()
        {
            InitializeComponent();
        }

        private void btnLabTest_Click(object sender, EventArgs e)
        {
            MyConnection obj = new MyConnection();
            DataCenterInfo objDataCenterInfo = new DataCenterInfo();
            errorProvider1.Dispose();
            if (txtPatientId.Text.Trim() == "")
                errorProvider1.SetError(txtPatientId, "Enter Doctor Name");
            else if (txtAge.Text.Trim() == "")
                errorProvider1.SetError(txtAge, "Enter Age");
            else if (cmbGender.Text.Trim() == "--Select--")
                errorProvider1.SetError(cmbGender, "Select Gender");
            else if (txtCpValue.Text.Trim() == "")
                errorProvider1.SetError(txtCpValue, "Enter Cp Value");
            else if (txtTrestbpsValue.Text.Trim() == "")
                errorProvider1.SetError(txtTrestbpsValue, "Enter restbps Value");
            else if (txtCholValue.Text.Trim() == "")
                errorProvider1.SetError(txtCholValue, "Enter Chol Value");
            else if (txtFbsValue.Text.Trim() == "")
                errorProvider1.SetError(txtFbsValue, "Enter Fbs Value");
            else if (txtRestecgValue.Text.Trim() == "")
                errorProvider1.SetError(txtRestecgValue, "Enter Restecg Value");
            else if (txtThalachValue.Text.Trim() == "")
                errorProvider1.SetError(txtThalachValue, "Enter Thalach Value");
            else if (txtExangValue.Text.Trim() == "")
                errorProvider1.SetError(txtExangValue, "Enter Exang Value");
            else if (txtOldpeakValue.Text.Trim() == "")
                errorProvider1.SetError(txtOldpeakValue, "Enter Oldpeak Value");
            else if (txtSlopeValue.Text.Trim() == "")
                errorProvider1.SetError(txtSlopeValue, "Enter Slope Value");
            else if (txtCaValue.Text.Trim() == "")
                errorProvider1.SetError(txtCaValue, "Enter Ca Value");
            else if (txtThalValue.Text.Trim() == "")
                errorProvider1.SetError(txtThalValue, "Enter Thal Value");
            else
            {
                objDataCenterInfo.PatientId = int.Parse(txtPatientId.Text);
                objDataCenterInfo.Age = int.Parse(txtAge.Text);
                if (cmbGender.Text == "Male")
                {
                    objDataCenterInfo.Gender = "1";
                }
                else
                {
                    objDataCenterInfo.Gender = "0";
                }
                objDataCenterInfo.Cp = int.Parse(txtCpValue.Text);
                objDataCenterInfo.Trestbps = int.Parse(txtTrestbpsValue.Text);
                objDataCenterInfo.Chol = int.Parse(txtCholValue.Text);
                objDataCenterInfo.Fbs = int.Parse(txtFbsValue.Text);
                objDataCenterInfo.Restecg = int.Parse(txtRestecgValue.Text);
                objDataCenterInfo.Thalach = int.Parse(txtThalachValue.Text);
                objDataCenterInfo.Exang = int.Parse(txtExangValue.Text);
                objDataCenterInfo.Oldpeak = float.Parse(txtOldpeakValue.Text);
                objDataCenterInfo.Slope = int.Parse(txtSlopeValue.Text);
                objDataCenterInfo.Ca = int.Parse(txtCaValue.Text);
                objDataCenterInfo.Thal = int.Parse(txtThalValue.Text);
                string res = obj.PatientTestDataset(objDataCenterInfo);
                if (res == "1")
                {
                    txtPatientId.Text = txtAge.Text = txtCpValue.Text = txtTrestbpsValue.Text = txtCholValue.Text = txtFbsValue.Text = txtRestecgValue.Text = txtThalachValue.Text = txtExangValue.Text = txtOldpeakValue.Text = txtSlopeValue.Text = txtCaValue.Text = txtThalValue.Text = "";
                    MessageBox.Show("Patient Lab Test Data Added", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void PatientTestHD_Load(object sender, EventArgs e)
        {
            cmbGender.SelectedIndex = 0;
        }
    }
}
