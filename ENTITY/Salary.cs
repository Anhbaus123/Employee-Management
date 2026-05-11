using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ENTITY
{
    public class Salary
    {
        public int SheetID { get; set; }
        public int EmpID { get; set; }
        public int WorkingDays { get; set; }
        public decimal Bonus { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }

        public int Total {  get; set; }
    }
}
