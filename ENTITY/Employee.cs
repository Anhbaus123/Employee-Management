using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ENTITY
{
    public class Employee
    {
        public int EmpID { get; set; }
        public string FullName { get; set; }
        public int DeptID { get; set; }
        public int PosID { get; set; }
        public int Sex { get; set; }

        public string CCCD { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }

        public DateTime? DOB { get; set; }

        public int Status { get; set; }

        public DateTime Attendance { get; set; }



    }
}
