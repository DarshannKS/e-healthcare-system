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
    public partial class AddTest : Form
    {
        public AddTest()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            MyConnection obj = new MyConnection();
            DataCenterInfo objDataCenterInfo = new DataCenterInfo();
            errorProvider1.Dispose();
            if (txtTest.Text.Trim() == "")
                errorProvider1.SetError(txtTest, "Enter Test Name");
            else if (txtDescp.Text.Trim() == "")
                errorProvider1.SetError(txtDescp, "Enter Description");
            else
            {

                objDataCenterInfo.TestName = txtTest.Text;
                objDataCenterInfo.Description = txtDescp.Text;
                string result = obj.CreateTest(objDataCenterInfo);
                if (result == "1")
                {
                    txtTest.Text = txtDescp.Text = "";
                    LoadTest();
                    MessageBox.Show("Test Created Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (result == "2")
                {
                    txtTest.Text = txtDescp.Text = "";
                    MessageBox.Show("Test Already Created!!!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                    MessageBox.Show("Test Creation Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void AddTest_Load(object sender, EventArgs e)
        {
            lstTest.Columns.Add("Sl No", 50, HorizontalAlignment.Left);
            lstTest.Columns.Add("Test Name", 100, HorizontalAlignment.Left);
            lstTest.Columns.Add("Description", 600, HorizontalAlignment.Left);
            LoadTest();
        }
        private void LoadTest()
        {
            MyConnection obj = new MyConnection();
            lstTest.Items.Clear();
            DataTable buffer = obj.GetTest();
            for (int i = 0; i < buffer.Rows.Count; i++)
            {
                ListViewItem L = new ListViewItem((i + 1).ToString());
                L.SubItems.Add(buffer.Rows[i]["TestName"].ToString());
                L.SubItems.Add(buffer.Rows[i]["Description"].ToString());

                lstTest.Items.Add(L);
            }
        }
    }
}
