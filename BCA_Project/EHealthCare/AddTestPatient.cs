using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using iTextSharp.text;
using System.Collections;
using System.IO;
using iTextSharp.text.pdf;

namespace EHealthCare
{
    public partial class AddTestPatient : Form
    {
        public AddTestPatient()
        {
            InitializeComponent();
        }

        private void AddTestPatient_Load(object sender, EventArgs e)
        {
            MyConnection obj = new MyConnection();
            DataTable buffer = obj.GetTest();
            for (int i = 0; i < buffer.Rows.Count; i++)
            {
                checkedListBox1.Items.Add(buffer.Rows[i]["TestName"].ToString());
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string testlst = "";
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                if (checkedListBox1.GetItemChecked(i))
                {
                    string str = (string)checkedListBox1.Items[i];
                    testlst = testlst + "," + str;
                }
            }

             errorProvider1.Dispose();
            if (txtPatientId.Text.Trim() == "")
                errorProvider1.SetError(txtPatientId, "Enter Patient Id");
            else
            {
                if (testlst.Length != 0)
                {
                    MyConnection obj = new MyConnection();
                    DataCenterInfo objDataCenterInfo = new DataCenterInfo();
                    objDataCenterInfo.PatientId = txtPatientId.Text;
                    objDataCenterInfo.DoctorId = int.Parse(Login.Id);

                    DataTable patienttab = new DataTable();
                    patienttab = obj.GetPatient_PId(objDataCenterInfo);

                    MyConnection obj1 = new MyConnection();
                    DataTable doctortab = new DataTable();
                    doctortab = obj1.GetDoctor_DId(objDataCenterInfo);

                    Random rnd = new Random();
                    string filename = txtPatientId.Text + "_" + rnd.Next(2000) + DateTime.Now.Second + ".pdf";
                    string filepath = Application.StartupPath + "/MedicalTest/" + filename;
                    FileStream fs = new FileStream(filepath, FileMode.Create, FileAccess.Write, FileShare.None);
                    iTextSharp.text.Rectangle rec2 = new iTextSharp.text.Rectangle(PageSize.A4);
                    Document doc = new Document(rec2, 36, 72, 20, 180);  // page size , left , right , top , bottom
                    PdfWriter writer = PdfWriter.GetInstance(doc, fs);
                    doc.Open();

                    string Body = "Medicine Test";
                    Paragraph Header = new Paragraph(Body);
                    Header.Font.Color = iTextSharp.text.BaseColor.BLACK;
                    Header.Alignment = Element.ALIGN_CENTER;
                    doc.Add(Header);

                    string Space = "\n\n";
                    Paragraph ReasonSpace = new Paragraph(Space);
                    doc.Add(ReasonSpace);

                    PdfContentByte cb = writer.DirectContent;
                    cb.SetLineWidth(2.0f);   // Make a bit thicker than 1.0 default
                    cb.SetGrayStroke(0.95f); // 1 = black, 0 = white
                    cb.MoveTo(20, 30);
                    cb.LineTo(400, 30);
                    cb.Stroke();

                    PdfPTable table = new PdfPTable(3);
                    table.DefaultCell.Border = 0;

                    string patient = "Patient Id:" + txtPatientId.Text + "\n" + "Patient Name:" + patienttab.Rows[0]["Name"].ToString() + "\n" + "MobileNo:" + patienttab.Rows[0]["MobileNo"].ToString() + "\n\n\n";
                    Paragraph PatientHeader = new Paragraph(patient);
                    PatientHeader.Font.Color = iTextSharp.text.BaseColor.BLACK;
                    PatientHeader.Font.Size = 8;

                    PdfPCell cellName = new PdfPCell(new Phrase(PatientHeader));
                    cellName.Colspan = 2;
                    cellName.Border = 0;
                    table.AddCell(cellName);

                    string Doctor = "Doctor Name:" + doctortab.Rows[0]["Name"].ToString() + "\n" + "MobileNo:" + doctortab.Rows[0]["MobileNo"].ToString() + "\n\n\n";
                    Paragraph DoctorHeader = new Paragraph(Doctor);
                    DoctorHeader.Font.Color = iTextSharp.text.BaseColor.BLACK;
                    DoctorHeader.Font.Size = 8;

                    PdfPCell cellCourse = new PdfPCell(new Phrase(DoctorHeader));
                    //cellCourse.Colspan = 2;
                    cellCourse.Border = 0;
                    table.AddCell(cellCourse);

                    doc.Add(table);

                    Paragraph p = new Paragraph(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(0.0F, 100.0F, BaseColor.BLACK, Element.ALIGN_LEFT, 0.0f)));
                    doc.Add(p);

                    string date = "Date : " + DateTime.Now.ToString();
                    Paragraph DateHeader = new Paragraph(date);
                    DateHeader.Font.Color = iTextSharp.text.BaseColor.BLACK;
                    DateHeader.Alignment = Element.ALIGN_LEFT;
                    DateHeader.Font.Size = 8;
                    doc.Add(DateHeader);

                    string Space1 = "\n\n";
                    Paragraph ReasonSpace1 = new Paragraph(Space1);
                    doc.Add(ReasonSpace1);

                    string test = testlst.Remove(0,1);
                    string[] t = test.Split(',');
                    PdfPTable tabletest = new PdfPTable(1);
                    for (int i = 0; i < t.Length; i++)
                    {

                        string md = (i + 1) + "." + (t[i]);
                        Paragraph mdp = new Paragraph(md);
                        mdp.Font.Color = iTextSharp.text.BaseColor.BLACK;
                        mdp.Font.Size = 10;

                        PdfPCell cellM = new PdfPCell(new Phrase(mdp));
                        cellM.Border = 0;
                        tabletest.AddCell(cellM);
                    }
                    doc.Add(tabletest);
                    doc.Close();

                    MyConnection obj2 = new MyConnection();
                    objDataCenterInfo.FilePath = filename;
                    string res = obj2.AddPatientMedicalTest(objDataCenterInfo);
                    if (res == "1")
                    {
                        txtPatientId.Text = "";
                        MessageBox.Show("Patient Test Uploaded Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        txtPatientId.Text = "";
                        MessageBox.Show("Patient Test Upload Error!!...", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                else
                {
                    MessageBox.Show("Select Medical Test!!...", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }
    }
}
