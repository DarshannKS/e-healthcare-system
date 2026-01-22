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
    public partial class AddDepartment : Form
    {
        public AddDepartment()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            MyConnection obj = new MyConnection();
            DataCenterInfo objDataCenterInfo = new DataCenterInfo();
            errorProvider1.Dispose();
            if (txtDepartment.Text.Trim() == "")
                errorProvider1.SetError(txtDepartment, "Enter Department Name");
            else if (txtDescp.Text.Trim() == "")
                errorProvider1.SetError(txtDescp, "Enter Description");
            else
            {
               
                objDataCenterInfo.DeptName = txtDepartment.Text;
                objDataCenterInfo.Description = txtDescp.Text;
                string result = obj.CreateDepartment(objDataCenterInfo);
                if (result == "1")
                {
                    txtDepartment.Text = txtDescp.Text = "";
                    LoadDept();
                    MessageBox.Show("Department Created Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (result == "2")
                {
                    txtDepartment.Text = txtDescp.Text = "";
                    MessageBox.Show("Department Already Created!!!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                    MessageBox.Show("Department Creation Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void LoadDept()
        {
            MyConnection obj = new MyConnection();
            lstDept.Items.Clear();
            DataTable buffer = obj.GetDepartment();
            for (int i = 0; i < buffer.Rows.Count; i++)
            {
                ListViewItem L = new ListViewItem((i + 1).ToString());
                L.SubItems.Add(buffer.Rows[i]["DeptName"].ToString());
                L.SubItems.Add(buffer.Rows[i]["Description"].ToString());

                lstDept.Items.Add(L);
            }
        }

        private void AddDepartment_Load(object sender, EventArgs e)
        {
            lstDept.Columns.Add("Sl No", 50, HorizontalAlignment.Left);
            lstDept.Columns.Add("Department Name", 100, HorizontalAlignment.Left);
            lstDept.Columns.Add("Description", 600, HorizontalAlignment.Left);
            LoadDept();
        }
    }
}
