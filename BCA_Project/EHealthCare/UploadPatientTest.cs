using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net;
using System.IO;
using System.IO.Ports;
using System.Threading;

namespace EHealthCare
{
    public partial class UploadPatientTest : Form
    {
        public UploadPatientTest()
        {
            InitializeComponent();
            TextBox.CheckForIllegalCrossThreadCalls = false;
        }
        static int PatientTestId = 0;
        private void btnSearch_Click(object sender, EventArgs e)
        {
            
            MyConnection obj = new MyConnection();
            lstPatient.Items.Clear();
            DataCenterInfo objDataCenterInfo = new DataCenterInfo();
            objDataCenterInfo.PatientId = txtPatientId.Text;
            DataTable buffer = obj.GetMedicalTest_PTId(objDataCenterInfo);
            for (int i = 0; i < buffer.Rows.Count; i++)
            {
                ListViewItem L = new ListViewItem(buffer.Rows[i]["PTId"].ToString());
                L.SubItems.Add(buffer.Rows[i]["TDate"].ToString());

                lstPatient.Items.Add(L);
            }
        }

        private void lstPatient_DoubleClick(object sender, EventArgs e)
        {
            if (lstPatient.SelectedIndices.Count != 0)
            {

                MyConnection obj = new MyConnection();
                DataCenterInfo objDataCenterInfo = new DataCenterInfo();
                objDataCenterInfo.PTId = int.Parse(lstPatient.SelectedItems[0].Text);
                PatientTestId = int.Parse(lstPatient.SelectedItems[0].Text);
                DataTable tab = new DataTable();
                tab = obj.GetTest_PTId(objDataCenterInfo);
                if (tab.Rows.Count > 0)
                {
                    SaveFileDialog dialog = new SaveFileDialog();
                    if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        string filename = dialog.FileName;
                        WebClient client = new WebClient();
                        client.DownloadFile(Application.StartupPath + "/MedicalTest/" + tab.Rows[0]["FilePath"].ToString(), filename);
                        MessageBox.Show("File Downloaded Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        System.Diagnostics.Process.Start(filename);
                    }
                }
            }
        }

        private void UploadPatientTest_Load(object sender, EventArgs e)
        {
            MyConnection obj = new MyConnection();
            DataTable tab = new DataTable();
            tab = obj.GetTest();
            cmbTest.DataSource = tab;
            cmbTest.DisplayMember = "TestName";
            cmbTest.ValueMember = "TestId";

            lstPatient.Columns.Add("Patient Test Id", 50, HorizontalAlignment.Left);
            lstPatient.Columns.Add("Test Date", 100, HorizontalAlignment.Left);
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string filename = dialog.FileName;
                if (filename.ToLower().EndsWith(".jpg") || filename.ToLower().EndsWith(".png"))
                {
                    txtFile.Text = filename;
                }
                else
                {
                    MessageBox.Show("Please choose File with jpg/png extension", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int p = txtFile.Text.LastIndexOf('\\');
            string fname = txtFile.Text.Substring(p+1);
            string filepath = Application.StartupPath + "/TestFiles/" + fname;
            if (File.Exists(filepath) == false)
            {
                File.Copy(txtFile.Text, filepath);
                MyConnection obj = new MyConnection();
                DataCenterInfo objDataCenterInfo = new DataCenterInfo();
                objDataCenterInfo.PatientId = txtPatientId.Text;
                objDataCenterInfo.PTId = PatientTestId;
                objDataCenterInfo.TestId = int.Parse(cmbTest.SelectedValue.ToString());
                objDataCenterInfo.FilePath = fname;
                string res = obj.UploadPatientMedicalTest(objDataCenterInfo);
                if (res == "1")
                {
                    MessageBox.Show("Test File Uploaded Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                }
            }
            else
            {
                MessageBox.Show("File Name Already Found,Rename File", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        SerialPort port = null;
        Thread thr = null;
        private void btnStart_Click(object sender, EventArgs e)
        {
            btnStart.Enabled = false;
            btnStop.Enabled = true;
            port = new SerialPort(Program.portno, 9600);
            port.Open();
            port.DataReceived += new SerialDataReceivedEventHandler(port_DataReceived);
        }
        void port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            //throw new NotImplementedException();
            Thread.Sleep(500);
            string number = port.ReadExisting();
            if (number.Length >= 8)
            {
                txtPatientId.Text = number.Substring(1, 10);
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            btnStart.Enabled = true;
            btnStop.Enabled = false;
            port.Close();
        }
    }
}
