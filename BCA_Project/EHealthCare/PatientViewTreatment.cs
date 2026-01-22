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
    public partial class PatientViewTreatment : Form
    {
        public PatientViewTreatment()
        {
            InitializeComponent();
        }

        private void PatientViewTreatment_Load(object sender, EventArgs e)
        {
            lstPatient.Columns.Add("Treatment Id", 50, HorizontalAlignment.Left);
            lstPatient.Columns.Add("Patient Name", 100, HorizontalAlignment.Left);
            lstPatient.Columns.Add("Treatment Date", 100, HorizontalAlignment.Left);
            lstPatient.Columns.Add("Treatment", 100, HorizontalAlignment.Left);
            lstPatient.Columns.Add("Prescription", 100, HorizontalAlignment.Left);
            LoadData();
        }
        public void LoadData()
        {
            MyConnection obj = new MyConnection();
            lstPatient.Items.Clear();
            DataCenterInfo objDataCenterInfo = new DataCenterInfo();
            objDataCenterInfo.PatientId = Login.Id;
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
    }
}
