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
    public partial class AddHospital : Form
    {
        public AddHospital()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            MyConnection obj = new MyConnection();
            errorProvider1.Dispose();
            if (txtHospitalName.Text.Trim() == "")
                errorProvider1.SetError(txtHospitalName, "Enter Hospital Name");
            else if (txtEmailId.Text.Trim() == "")
                errorProvider1.SetError(txtEmailId, "Enter Email Id");
            else if (txtContactNo.Text.Trim() == "")
                errorProvider1.SetError(txtContactNo, "Enter ContactNo");
            else if (txtAddress.Text.Trim() == "")
                errorProvider1.SetError(txtAddress, "Enter Address");
            else
            {
                DataCenterInfo objDataCenterInfo = new DataCenterInfo();
                objDataCenterInfo.Name = txtHospitalName.Text;
                objDataCenterInfo.EmailId = txtEmailId.Text;
                objDataCenterInfo.MobileNo = txtContactNo.Text;
                objDataCenterInfo.Address = txtAddress.Text;
                Random rnd = new Random();
                objDataCenterInfo.HospitalId = rnd.Next(100000, 999999) + DateTime.Now.Second;
                objDataCenterInfo.Password = (rnd.Next(1000, 9999) + 1000).ToString();
                string result = obj.CreateHospital(objDataCenterInfo);
                if (result == "1")
                {
                    LoadHospital();
                    SendEmail.Send(txtEmailId.Text, "Hospital Created Successfully & Login Id:" + objDataCenterInfo.HospitalId + ",Password:" + objDataCenterInfo.Password);
                    txtHospitalName.Text = txtEmailId.Text = txtContactNo.Text = txtAddress.Text = "";
                    MessageBox.Show("Hospital Created Successfully & Login Details Mailed", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (result == "2")
                {
                    txtHospitalName.Text = txtEmailId.Text = txtContactNo.Text = txtAddress.Text = "";
                    MessageBox.Show("Hospital Already Created!!!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                    MessageBox.Show("Hospital Creation Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddHospital_Load(object sender, EventArgs e)
        {
            lstDept.Columns.Add("Sl No", 50, HorizontalAlignment.Left);
            lstDept.Columns.Add("Hospital Name", 100, HorizontalAlignment.Left);
            lstDept.Columns.Add("Mobile No", 100, HorizontalAlignment.Left);
            LoadHospital();
        }
        private void LoadHospital()
        {
            MyConnection obj = new MyConnection();
            lstDept.Items.Clear();
            DataTable buffer = obj.GetHospital();
            for (int i = 0; i < buffer.Rows.Count; i++)
            {
                ListViewItem L = new ListViewItem((i + 1).ToString());
                L.SubItems.Add(buffer.Rows[i]["Name"].ToString());
                L.SubItems.Add(buffer.Rows[i]["MobileNo"].ToString());
                lstDept.Items.Add(L);
            }
        }
    }
}
