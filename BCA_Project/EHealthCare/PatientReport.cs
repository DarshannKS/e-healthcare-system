using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;

namespace EHealthCare
{
    public partial class PatientReport : Form
    {
        public PatientReport()
        {
            InitializeComponent();
        }
        static string stage;
        double pi;
        int nc, n;
        int cplus, cmin;
        double result;
        ArrayList output = new ArrayList();
        ArrayList mul = new ArrayList();
        private void btnLabTest_Click(object sender, EventArgs e)
        {
            
            LoadMining();
        }
        private void LoadMining()
        {
            MyConnection obj = new MyConnection();
            DataCenterInfo objDataCenterInfo = new DataCenterInfo();
            ArrayList s = new ArrayList();
            s.Add("0");
            s.Add("1");
            s.Add("2");
            s.Add("3");
            s.Add("4");

            ArrayList features = new ArrayList();
            DataTable tabFeatures = new DataTable();

            tabFeatures = obj.GetFactors();

            int m = tabFeatures.Rows.Count;
            double numer = 1.0;
            double dino = double.Parse(s.Count.ToString());
            double p = numer / dino;

            if (tabFeatures.Rows.Count > 0)
            {
                for (int i = 0; i < tabFeatures.Rows.Count; i++)
                {
                    features.Add(tabFeatures.Rows[i]["FactorType"].ToString());
                }
            }

            DataTable tab = new DataTable();
            objDataCenterInfo.PatientId = int.Parse(txtPatientId.Text);
            tab = obj.GetTestHDSet(objDataCenterInfo);
            if (tab.Rows.Count > 0)
            {

                ArrayList classify = new ArrayList();
                int serialNo = 1;

                txtAge.Text = tab.Rows[0]["Age"].ToString();
                if (tab.Rows[0]["Gender"].ToString() == "1")
                    txtGender.Text = "Male";
                else
                    txtGender.Text = "Female";

                txtCpValue.Text = tab.Rows[0]["Cp"].ToString();
                txtTrestbpsValue.Text = tab.Rows[0]["Trestbps"].ToString();
                txtCholValue.Text = tab.Rows[0]["Chol"].ToString();
                txtFbsValue.Text = tab.Rows[0]["Fbs"].ToString();
                txtRestecgValue.Text = tab.Rows[0]["Restecg"].ToString();
                txtThalachValue.Text = tab.Rows[0]["Thalach"].ToString();
                txtExangValue.Text = tab.Rows[0]["Exang"].ToString();
                txtOldpeakValue.Text = tab.Rows[0]["Oldpeak"].ToString();
                txtSlopeValue.Text = tab.Rows[0]["Slope"].ToString();
                txtCaValue.Text = tab.Rows[0]["Ca"].ToString();
                txtThalValue.Text = tab.Rows[0]["Thal"].ToString();

                classify.Add(txtAge.Text);
                classify.Add(tab.Rows[0]["Gender"].ToString());
                classify.Add(txtCpValue.Text);
                classify.Add(txtTrestbpsValue.Text);
                classify.Add(txtCholValue.Text);
                classify.Add(txtFbsValue.Text);
                classify.Add(txtRestecgValue.Text);
                classify.Add(txtThalachValue.Text);
                classify.Add(txtExangValue.Text);
                classify.Add(txtOldpeakValue.Text);
                classify.Add(txtSlopeValue.Text);
                classify.Add(txtCaValue.Text);
                classify.Add(txtThalValue.Text);



                DataTable tabTrainingSet = new DataTable();
                tabTrainingSet = obj.GetTrainHDSet();

                for (int i = 0; i < s.Count; i++)
                {
                    mul.Clear();

                    for (int j = 0; j < features.Count; j++)
                    {
                        n = 0;
                        nc = 0;
                        for (int d = 0; d < tabTrainingSet.Rows.Count; d++)
                        {

                            if (tabTrainingSet.Rows[d][j].ToString().Equals(classify[j]))
                            {
                                ++n;

                                if (tabTrainingSet.Rows[d][m].ToString().Equals(s[i]))

                                    ++nc;
                            }
                        }

                        double x = m * p;
                        double y = n + m;
                        double z = nc + x;

                        pi = z / y;
                        mul.Add(Math.Abs(pi));
                    }

                    double mulres = 1.0;

                    for (int z = 0; z < mul.Count; z++)
                    {
                        mulres *= double.Parse(mul[z].ToString());
                    }

                    result = mulres * p;
                    output.Add(Math.Abs(result));
                }

                DisplayOutput(s);
                //}
                //catch
                //{

                //}
            }
        }

        //function to display the output
        private void DisplayOutput(ArrayList s)
        {
            ArrayList list1 = new ArrayList();

            for (int x = 0; x < s.Count; x++)
            {
                list1.Add(output[x]);
            }

            list1.Sort();
            list1.Reverse();

            for (int y = 0; y < s.Count; y++)
            {
                if (output[y].Equals(list1[0]))
                {
                    if (s[y].ToString() == "0")
                    {
                        lblStage.Text = "No Heart Disease";
                        lblStage.ForeColor = System.Drawing.Color.Green;
                    }
                    else if (s[y].ToString() == "1")
                    {
                        lblStage.Text = "Heart Disease Initial";
                        lblStage.ForeColor = System.Drawing.Color.Orange;
                    }
                    else if (s[y].ToString() == "2")
                    {
                        lblStage.Text = "Heart Disease Minor";
                        lblStage.ForeColor = System.Drawing.Color.Red;
                    }
                    else if (s[y].ToString() == "3")
                    {
                        lblStage.Text = "Heart Disease Major";
                        lblStage.ForeColor = System.Drawing.Color.Red;

                    }
                    else if (s[y].ToString() == "4")
                    {
                        lblStage.Text = "Heart Disease Severe";
                        lblStage.ForeColor = System.Drawing.Color.Red;
                    }
                }
            }
        }
    }
}
