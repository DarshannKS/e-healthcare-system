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
    public partial class AddPatient : Form
    {
        public AddPatient()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            MyConnection obj = new MyConnection();
            errorProvider1.Dispose();
            if (txtPatientName.Text.Trim() == "")
                errorProvider1.SetError(txtPatientName, "Enter Patient Name");
            else if (txtContactNo.Text.Trim() == "")
                errorProvider1.SetError(txtContactNo, "Enter MobileNo");
            else if (txtAddress.Text.Trim() == "")
                errorProvider1.SetError(txtAddress, "Enter Address");
           
            else
            {
                DataCenterInfo objDataCenterInfo = new DataCenterInfo();
                Random rnd = new Random();
                objDataCenterInfo.PatientId = txtPatientId.Text;
                objDataCenterInfo.Password = rnd.Next(1000, 9999).ToString();
                objDataCenterInfo.Gender = cmbGender.Text;
                objDataCenterInfo.Name = txtPatientName.Text;
                objDataCenterInfo.MobileNo = txtContactNo.Text;
                objDataCenterInfo.Address = txtAddress.Text;
                string res = obj.CreatePatient(objDataCenterInfo);
                if (res == "1")
                {
                    txtPatientName.Text = txtContactNo.Text = txtAddress.Text = "";
                    LoadPatient();
                    MessageBox.Show("Patient Created Successfully & Patient Id:" + objDataCenterInfo.PatientId + " & Password:" + objDataCenterInfo.Password, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    txtPatientName.Text = txtContactNo.Text = txtAddress.Text = "";
                    MessageBox.Show("Patient Creation Error!!...", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void AddPatient_Load(object sender, EventArgs e)
        {
            cmbGender.SelectedIndex = 0;
            lstPatient.Columns.Add("Patient Id", 100, HorizontalAlignment.Left);
            lstPatient.Columns.Add("Patient Name", 100, HorizontalAlignment.Left);
            lstPatient.Columns.Add("Mobile No", 100, HorizontalAlignment.Left);
            LoadPatient();
        }
        private void LoadPatient()
        {
            MyConnection obj = new MyConnection();
            lstPatient.Items.Clear();
            DataTable buffer = obj.GetPatient();
            for (int i = 0; i < buffer.Rows.Count; i++)
            {
                ListViewItem L = new ListViewItem(buffer.Rows[i]["PatientId"].ToString());
                L.SubItems.Add(buffer.Rows[i]["Name"].ToString());
                L.SubItems.Add(buffer.Rows[i]["MobileNo"].ToString());

                lstPatient.Items.Add(L);
            }
        }
    }
}
