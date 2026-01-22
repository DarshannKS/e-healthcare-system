using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net;

namespace EHealthCare
{
    public partial class DoctorViewTestFile : Form
    {
        public DoctorViewTestFile()
        {
            InitializeComponent();
        }

        private void lstPatient_DoubleClick(object sender, EventArgs e)
        {
            if (lstPatient.SelectedIndices.Count != 0)
            {

                MyConnection obj = new MyConnection();
                DataCenterInfo objDataCenterInfo = new DataCenterInfo();
                objDataCenterInfo.PTId = int.Parse(lstPatient.SelectedItems[0].Text);
                DataTable tab = new DataTable();
                tab = obj.GetTestFile_TId(objDataCenterInfo);
                if (tab.Rows.Count > 0)
                {
                    SaveFileDialog dialog = new SaveFileDialog();
                    if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        string filename = dialog.FileName;
                        WebClient client = new WebClient();
                        client.DownloadFile(Application.StartupPath + "/TestFiles/" + tab.Rows[0]["FilePath"].ToString(), filename);
                        MessageBox.Show("Test File Downloaded Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        System.Diagnostics.Process.Start(filename);
                    }
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            lstPatient.Columns.Add("Test Id", 50, HorizontalAlignment.Left);
            lstPatient.Columns.Add("Patient Name", 100, HorizontalAlignment.Left);
            lstPatient.Columns.Add("Test Name", 100, HorizontalAlignment.Left);
            lstPatient.Columns.Add("Test Date", 100, HorizontalAlignment.Left);
            MyConnection obj = new MyConnection();
            lstPatient.Items.Clear();
            DataCenterInfo objDataCenterInfo = new DataCenterInfo();
            objDataCenterInfo.PatientId = txtPatientId.Text;
            DataTable buffer = obj.GetTestFile_PatientId(objDataCenterInfo);
            for (int i = 0; i < buffer.Rows.Count; i++)
            {
                ListViewItem L = new ListViewItem(buffer.Rows[i]["PTDId"].ToString());
                L.SubItems.Add(buffer.Rows[i]["Name"].ToString());
                L.SubItems.Add(buffer.Rows[i]["TestName"].ToString());
                L.SubItems.Add(buffer.Rows[i]["DDate"].ToString());

                lstPatient.Items.Add(L);
            }
        }
    }
}
