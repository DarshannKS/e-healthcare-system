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
    public partial class AddDoctor : Form
    {
        public AddDoctor()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            MyConnection obj = new MyConnection();
             errorProvider1.Dispose();
            if (txtDoctorName.Text.Trim() == "")
                errorProvider1.SetError(txtDoctorName, "Enter Doctor Name");
            else if (txtContactNo.Text.Trim() == "")
                errorProvider1.SetError(txtContactNo, "Enter MobileNo");
            else if (txtEmailId.Text.Trim() == "")
                errorProvider1.SetError(txtEmailId, "Enter EmailId");
            else if (txtAddress.Text.Trim() == "")
                errorProvider1.SetError(txtAddress, "Enter Address");
            else
            {
                DataCenterInfo objDataCenterInfo = new DataCenterInfo();
                Random rnd = new Random();
                objDataCenterInfo.DoctorId = rnd.Next(100000, 999999);
                objDataCenterInfo.DeptId = int.Parse(cmbDept.SelectedValue.ToString());
                objDataCenterInfo.HospitalId = int.Parse(Login.Id);
                objDataCenterInfo.Password = rnd.Next(1000, 9999).ToString();
                objDataCenterInfo.Name = txtDoctorName.Text;
                objDataCenterInfo.EmailId = txtEmailId.Text;
                objDataCenterInfo.MobileNo = txtContactNo.Text;
                objDataCenterInfo.Address = txtAddress.Text;
                string res = obj.CreateDoctor(objDataCenterInfo);
                if (res == "1")
                {

                    txtDoctorName.Text = txtContactNo.Text = txtAddress.Text = txtEmailId.Text = "";
                    LoadDoctor();
                    MessageBox.Show("Doctor Created Successfully & DoctorId:" + objDataCenterInfo.DoctorId + " & Password:" + objDataCenterInfo.Password, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    txtDoctorName.Text = txtContactNo.Text = txtAddress.Text = txtEmailId.Text = "";
                    MessageBox.Show("Doctor Creation Error!!...", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void AddDoctor_Load(object sender, EventArgs e)
        {
            MyConnection obj = new MyConnection();
            lstDoctor.Columns.Add("Sl No", 50, HorizontalAlignment.Left);
            lstDoctor.Columns.Add("Doctor Name", 100, HorizontalAlignment.Left);
            lstDoctor.Columns.Add("Department", 100, HorizontalAlignment.Left);
            lstDoctor.Columns.Add("Mobile No", 100, HorizontalAlignment.Left);
            LoadDoctor();
            DataTable tab = new DataTable();
            tab = obj.GetDepartment();
            cmbDept.DataSource = tab;
            cmbDept.DisplayMember = "DeptName";
            cmbDept.ValueMember = "DeptId";
            cmbDept.SelectedIndex = 0;
        }
        private void LoadDoctor()
        {
            MyConnection obj = new MyConnection();
            lstDoctor.Items.Clear();
            DataTable buffer = obj.GetDoctor();
            for (int i = 0; i < buffer.Rows.Count; i++)
            {
                ListViewItem L = new ListViewItem((i + 1).ToString());
                L.SubItems.Add(buffer.Rows[i]["Name"].ToString());
                L.SubItems.Add(buffer.Rows[i]["DeptName"].ToString());
                L.SubItems.Add(buffer.Rows[i]["MobileNo"].ToString());

                lstDoctor.Items.Add(L);
            }
        }
    }
}
