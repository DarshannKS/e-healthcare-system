using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EHealthCare
{
    public class DataCenterInfo
    {
        public string Id { get; set; }
        public string Password { get; set; }
        public string UserType { get; set; }

        public int DeptId { get; set; }
        public string DeptName { get; set; }
        public string Description { get; set; }

        public int HospitalId { get; set; }
        public string Name { get; set; }
        public string MobileNo { get; set; }
        public string EmailId { get; set; }
        public string Address { get; set; }
        public string Gender { get; set; }

        public int PId { get; set; }
        public int LabId { get; set; }

        public int DoctorId { get; set; }
        public string PatientId { get; set; }
        public int MId { get; set; }
        public int MQty { get; set; }

        public string Treatment { get; set; }
        public string Prescription { get; set; }
        public string FilePath { get; set; }
        public int PTId { get; set; }

        public int TestId { get; set; }
        public string TestName { get; set; }
    }
}
