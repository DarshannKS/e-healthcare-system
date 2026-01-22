using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using MySql.Data.MySqlClient;

namespace EHealthCare
{
    class MyConnection
    {

        MySqlConnection con = null;
        MySqlCommand cmd = null;
        MySqlDataAdapter adp = null;

        public MyConnection()
        {
            con = new MySqlConnection("server=localhost;database=patient;user id=root;password=root;port=3306;");
            con.Open();
        }

        public int LoginVerify(DataCenterInfo objDTO)
        {
            cmd = new MySqlCommand();
            cmd.Connection = con;
            string sql = "";
            if (objDTO.UserType == "Admin")
            {
                sql = string.Format("Select count(*) from adminmaster where AdminId={0} and Password='{1}'", objDTO.Id, objDTO.Password);
            }
            else if (objDTO.UserType == "HospitalStaff")
            {
                sql = string.Format("Select count(*) from hospitalmaster where HospitalId='{0}' and Password='{1}'", objDTO.Id, objDTO.Password);
            }
            else if (objDTO.UserType == "Doctor")
            {
                sql = string.Format("Select count(*) from doctormaster where DoctorId='{0}' and Password='{1}'", objDTO.Id, objDTO.Password);
            }
            else if (objDTO.UserType == "Patient")
            {
                sql = string.Format("Select count(*) from patientmaster where PatientId='{0}' and Password='{1}'", objDTO.Id, objDTO.Password);
            }
            
            cmd.CommandText = sql;
            int result = int.Parse(cmd.ExecuteScalar().ToString());
            con.Close();
            return result;
        }
        public string CreateDepartment(DataCenterInfo objDTO)
        {
            cmd = new MySqlCommand();
            cmd.Connection = con;
            string chksql = string.Format("Select count(*) from departmentmaster where DeptName='{0}'", objDTO.DeptName);
            cmd.CommandText = chksql;
            string res = cmd.ExecuteScalar().ToString();
            string result = "";
            if (res == "0")
            {
                string sql = string.Format("insert into departmentmaster(DeptName,Description)values('{0}','{1}')", objDTO.DeptName,objDTO.Description);
                cmd.CommandText = sql;
                result = cmd.ExecuteNonQuery().ToString();
            }
            else
            {
                result = "2";
            }
            con.Close();
            return result;
        }
        public string CreateHospital(DataCenterInfo objDTO)
        {
            cmd = new MySqlCommand();
            cmd.Connection = con;
            string chksql = string.Format("Select count(*) from hospitalmaster where Name='{0}'", objDTO.Name);
            cmd.CommandText = chksql;
            string res = cmd.ExecuteScalar().ToString();
            string result = "";
            if (res == "0")
            {
                string sql = string.Format("insert into hospitalmaster(HospitalId,Name,Password,MobileNo,EmailId,Address)values({0},'{1}','{2}','{3}','{4}','{5}')", objDTO.HospitalId, objDTO.Name,objDTO.Password,objDTO.MobileNo,objDTO.EmailId,objDTO.Address);
                cmd.CommandText = sql;
                result = cmd.ExecuteNonQuery().ToString();
            }
            else
            {
                result = "2";
            }
            con.Close();
            return result;
        }
        
        public DataTable GetDepartment()
        {
            cmd = new MySqlCommand();
            cmd.Connection = con;
            string sql = string.Format("select * from departmentmaster");
            cmd.CommandText = sql;
            DataTable tab=new DataTable();
            adp = new MySqlDataAdapter(cmd);
            adp.Fill(tab);
            con.Close();
            return tab;
        }
        public DataTable GetHospital()
        {
            cmd = new MySqlCommand();
            cmd.Connection = con;
            string sql = string.Format("select * from hospitalmaster");
            cmd.CommandText = sql;
            DataTable tab = new DataTable();
            adp = new MySqlDataAdapter(cmd);
            adp.Fill(tab);
            con.Close();
            return tab;
        }
        
        public string CreateDoctor(DataCenterInfo objDTO)
        {
            cmd = new MySqlCommand();
            cmd.Connection = con;
            string result = "";
            string sql = string.Format("insert into doctormaster(DoctorId,HospitalId,DeptId,Name,Password,MobileNo,EmailId,Address)values({0},{1},{2},'{3}','{4}','{5}','{6}','{7}')", objDTO.DoctorId, objDTO.HospitalId,objDTO.DeptId,objDTO.Name, objDTO.Password, objDTO.MobileNo, objDTO.EmailId, objDTO.Address);
            cmd.CommandText = sql;
            result = cmd.ExecuteNonQuery().ToString();
            con.Close();
            return result;
        }
        public DataTable GetDoctor()
        {
            cmd = new MySqlCommand();
            cmd.Connection = con;
            string sql = string.Format("select doctormaster.Name,departmentmaster.DeptName,doctormaster.MobileNo from doctormaster Inner Join departmentmaster on doctormaster.DeptId=departmentmaster.DeptId");
            cmd.CommandText = sql;
            DataTable tab = new DataTable();
            adp = new MySqlDataAdapter(cmd);
            adp.Fill(tab);
            con.Close();
            return tab;
        }
       
        public string CreatePatient(DataCenterInfo objDTO)
        {
            cmd = new MySqlCommand();
            cmd.Connection = con;
            string result = "";
            string sql = string.Format("insert into patientmaster(PatientId,Name,Password,Gender,MobileNo,Address)values('{0}','{1}','{2}','{3}','{4}','{5}')", objDTO.PatientId, objDTO.Name, objDTO.Password,objDTO.Gender, objDTO.MobileNo, objDTO.Address);
            cmd.CommandText = sql;
            result = cmd.ExecuteNonQuery().ToString();
            con.Close();
            return result;
        }
        public DataTable GetPatient()
        {
            cmd = new MySqlCommand();
            cmd.Connection = con;
            string sql = string.Format("select * from patientmaster");
            cmd.CommandText = sql;
            DataTable tab = new DataTable();
            adp = new MySqlDataAdapter(cmd);
            adp.Fill(tab);
            con.Close();
            return tab;
        }
        
        
        public DataTable GetPatient_PId(DataCenterInfo objDTO)
        {
            cmd = new MySqlCommand();
            cmd.Connection = con;
            string sql = string.Format("select * from patientmaster where PatientId={0}", objDTO.PatientId);
            cmd.CommandText = sql;
            DataTable tab = new DataTable();
            adp = new MySqlDataAdapter(cmd);
            adp.Fill(tab);
            con.Close();
            return tab;
        }
        public DataTable GetDoctor_DId(DataCenterInfo objDTO)
        {
            cmd = new MySqlCommand();
            cmd.Connection = con;
            string sql = string.Format("select * from doctormaster where DoctorId={0}", objDTO.DoctorId);
            cmd.CommandText = sql;
            DataTable tab = new DataTable();
            adp = new MySqlDataAdapter(cmd);
            adp.Fill(tab);
            con.Close();
            return tab;
        }
        public string AddPatientTreatmentPrescription(DataCenterInfo objDTO)
        {
            cmd = new MySqlCommand();
            cmd.Connection = con;
            string result = "";
            string sql = string.Format("insert into patienttreatment(PatientId,DoctorId,TDate,TDetails,Prescription)values('{0}',{1},'{2}','{3}','{4}')", objDTO.PatientId, objDTO.DoctorId, DateTime.Now.ToString("dd/MM/yyyy"), objDTO.Treatment,objDTO.Prescription);
            cmd.CommandText = sql;
            result = cmd.ExecuteNonQuery().ToString();
            con.Close();
            return result;
        }

        public DataTable GetTreatment_PatientId(DataCenterInfo objDTO)
        {
            cmd = new MySqlCommand();
            cmd.Connection = con;
            string sql = string.Format("select patientmaster.Name,patienttreatment.PTId,patienttreatment.TDate,patienttreatment.TDetails, patienttreatment.Prescription from patientmaster inner join patienttreatment on patientmaster.PatientId=patienttreatment.PatientId where patientmaster.PatientId={0} order by PTId desc limit 5", objDTO.PatientId);
            cmd.CommandText = sql;
            DataTable tab = new DataTable();
            adp = new MySqlDataAdapter(cmd);
            adp.Fill(tab);
            con.Close();
            return tab;
        }
        public DataTable GetMedicalTest_PTId(DataCenterInfo objDTO)
        {
            cmd = new MySqlCommand();
            cmd.Connection = con;
            string sql = string.Format("select * from patienttest where PatientId='{0}' and Status='Pending'", objDTO.PatientId);
            cmd.CommandText = sql;
            DataTable tab = new DataTable();
            adp = new MySqlDataAdapter(cmd);
            adp.Fill(tab);
            con.Close();
            return tab;
        }
        
        public string CreateTest(DataCenterInfo objDTO)
        {
            cmd = new MySqlCommand();
            cmd.Connection = con;
            string chksql = string.Format("Select count(*) from testmaster where TestName='{0}'", objDTO.TestName);
            cmd.CommandText = chksql;
            string res = cmd.ExecuteScalar().ToString();
            string result = "";
            if (res == "0")
            {
                string sql = string.Format("insert into testmaster(TestName,Description)values('{0}','{1}')", objDTO.TestName, objDTO.Description);
                cmd.CommandText = sql;
                result = cmd.ExecuteNonQuery().ToString();
            }
            else
            {
                result = "2";
            }
            con.Close();
            return result;
        }
        public DataTable GetTest()
        {
            cmd = new MySqlCommand();
            cmd.Connection = con;
            string sql = string.Format("select * from testmaster");
            cmd.CommandText = sql;
            DataTable tab = new DataTable();
            adp = new MySqlDataAdapter(cmd);
            adp.Fill(tab);
            con.Close();
            return tab;
        }
        public string AddPatientMedicalTest(DataCenterInfo objDTO)
        {
            cmd = new MySqlCommand();
            cmd.Connection = con;
            string result = "";
            string sql = string.Format("insert into patienttest(PatientId,FilePath,TDate,Status)values('{0}','{1}','{2}','{3}')", objDTO.PatientId, objDTO.FilePath, DateTime.Now.ToString("dd/MM/yyyy"), "Pending");
            cmd.CommandText = sql;
            result = cmd.ExecuteNonQuery().ToString();
            con.Close();
            return result;
        }
        public DataTable GetTest_PatientId(DataCenterInfo objDTO)
        {
            cmd = new MySqlCommand();
            cmd.Connection = con;
            string sql = string.Format("select patientmaster.Name,patienttest.PTId,patienttest.TDate from patienttest inner join patientmaster on patientmaster.PatientId=patienttest.PatientId where patienttest.PatientId='{0}' and patienttest.Status='Pending' order by patienttest.PTId desc", objDTO.PatientId);
            cmd.CommandText = sql;
            DataTable tab = new DataTable();
            adp = new MySqlDataAdapter(cmd);
            adp.Fill(tab);
            con.Close();
            return tab;
        }
        public DataTable GetTest_PTId(DataCenterInfo objDTO)
        {
            cmd = new MySqlCommand();
            cmd.Connection = con;
            string sql = string.Format("select * from patienttest where PTId={0}", objDTO.PTId);
            cmd.CommandText = sql;
            DataTable tab = new DataTable();
            adp = new MySqlDataAdapter(cmd);
            adp.Fill(tab);
            con.Close();
            return tab;
        }
        public string UploadPatientMedicalTest(DataCenterInfo objDTO)
        {
            cmd = new MySqlCommand();
            cmd.Connection = con;
            string result = "";
            string sql = string.Format("insert into patienttestdocument(PatientId,TestId,DDate,FilePath)values('{0}',{1},'{2}','{3}')", objDTO.PatientId, objDTO.TestId, DateTime.Now.ToString("dd/MM/yyyy"), objDTO.FilePath);
            cmd.CommandText = sql;
            result = cmd.ExecuteNonQuery().ToString();
            string sqlupt = string.Format("update patienttest set Status='Complete' where PTId={0}", objDTO.PTId);
            cmd.CommandText = sqlupt;
            result = cmd.ExecuteNonQuery().ToString();
            con.Close();
            return result;
        }
        public DataTable GetTestFile_PatientId(DataCenterInfo objDTO)
        {
            cmd = new MySqlCommand();
            cmd.Connection = con;
            string sql = string.Format("select patientmaster.Name,testmaster.TestName,patienttestdocument.PTDId,patienttestdocument.DDate from patientmaster inner join patienttestdocument on patientmaster.PatientId=patienttestdocument.PatientId inner join testmaster on patienttestdocument.TestId=testmaster.TestId where patienttestdocument.PatientId='{0}' order by patienttestdocument.PTDId desc", objDTO.PatientId);
            cmd.CommandText = sql;
            DataTable tab = new DataTable();
            adp = new MySqlDataAdapter(cmd);
            adp.Fill(tab);
            con.Close();
            return tab;
        }
        public DataTable GetTestFile_TId(DataCenterInfo objDTO)
        {
            cmd = new MySqlCommand();
            cmd.Connection = con;
            string sql = string.Format("select * from patienttestdocument where PTDId={0}", objDTO.PTId);
            cmd.CommandText = sql;
            DataTable tab = new DataTable();
            adp = new MySqlDataAdapter(cmd);
            adp.Fill(tab);
            con.Close();
            return tab;
        }
        public DataTable GetPrescription_PatientId(DataCenterInfo objDTO)
        {
            cmd = new MySqlCommand();
            cmd.Connection = con;
            string sql = string.Format("select patientmaster.Name,doctormaster.Name as DoctorName,patientprescription.PPId,patienttreatment.TDate from patientmaster inner join patienttreatment on patientmaster.PatientId=patienttreatment.PatientId inner join doctormaster on patienttreatment.DoctorId=doctormaster.DoctorId inner join patientprescription on patienttreatment.PTId=patientprescription.PTId where patienttreatment.PatientId='{0}' order by patientprescription.PPId desc", objDTO.PatientId);
            cmd.CommandText = sql;
            DataTable tab = new DataTable();
            adp = new MySqlDataAdapter(cmd);
            adp.Fill(tab);
            con.Close();
            return tab;
        }
        
    }
}
