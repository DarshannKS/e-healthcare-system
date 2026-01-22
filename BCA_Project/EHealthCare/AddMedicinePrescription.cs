using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Net;
using System.IO.Ports;
using System.Threading;

namespace EHealthCare
{
    public partial class AddMedicinePrescription : Form
    {
        public AddMedicinePrescription()
        {
            InitializeComponent();
            TextBox.CheckForIllegalCrossThreadCalls = false;
        }
        static string filename;
        private void btnAdd_Click(object sender, EventArgs e)
        {
             errorProvider1.Dispose();
            if (txtPatientId.Text.Trim() == "")
                errorProvider1.SetError(txtPatientId, "Enter Patient Id");
            else if (txtTreatment.Text.Trim() == "")
                errorProvider1.SetError(txtTreatment, "Enter Treatment");
            else if (txtPrescription.Text.Trim() == "")
                errorProvider1.SetError(txtPrescription, "Enter Prescription");

            else
            {
                
                MyConnection obj = new MyConnection();
                DataCenterInfo objDataCenterInfo = new DataCenterInfo();
                objDataCenterInfo.Treatment = txtTreatment.Text;
                objDataCenterInfo.PatientId = txtPatientId.Text;
                objDataCenterInfo.DoctorId = int.Parse(Login.Id);
                objDataCenterInfo.Prescription = txtPrescription.Text;
                string res = obj.AddPatientTreatmentPrescription(objDataCenterInfo);
                if (res == "1")
                {
                    txtPatientId.Text = txtTreatment.Text = txtPrescription.Text = "";
                    //LoadPatient();
                    MessageBox.Show("Patient Treatment & Prescription Uploaded Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                   
                }
                else
                {
                    txtPatientId.Text = txtTreatment.Text = txtPrescription.Text = "";
                    MessageBox.Show("Patient Treatment & Prescription Upload Error!!...", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
           
            MyConnection obj = new MyConnection();
            lstPatient.Items.Clear();
            DataCenterInfo objDataCenterInfo = new DataCenterInfo();
            objDataCenterInfo.PatientId = txtPatientId.Text;
            DataTable buffer = obj.GetTreatment_PatientId(objDataCenterInfo);
            for (int i = 0; i < buffer.Rows.Count; i++)
            {
                ListViewItem L = new ListViewItem(buffer.Rows[i]["PTId"].ToString());
                L.SubItems.Add(buffer.Rows[i]["Name"].ToString());
                L.SubItems.Add(buffer.Rows[i]["TDate"].ToString());
                L.SubItems.Add(buffer.Rows[i]["TDetails"].ToString());
                L.SubItems.Add(buffer.Rows[i]["Prescription"].ToString());

                lstPatient.Items.Add(L);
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

        private void AddMedicinePrescription_Load(object sender, EventArgs e)
        {
            lstPatient.Columns.Add("Treatment Id", 50, HorizontalAlignment.Left);
            lstPatient.Columns.Add("Patient Name", 100, HorizontalAlignment.Left);
            lstPatient.Columns.Add("Treatment Date", 100, HorizontalAlignment.Left);
            lstPatient.Columns.Add("Treatment", 100, HorizontalAlignment.Left);
            lstPatient.Columns.Add("Prescription", 100, HorizontalAlignment.Left);
        }
    }
}
