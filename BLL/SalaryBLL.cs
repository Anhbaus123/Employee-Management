using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using ENTITY;
using DAL;
using System.Data;

namespace BLL
{

    public class SalaryBLL
    {
        private SalaryDAL dal = new SalaryDAL();

        public DataTable GetAnnualIncome(int year)
        {
            if (year <= 0)
                throw new Exception("Year is invalid");

            return dal.GetAnnualIncome(year);
        }
        public decimal GetTotalSalary(int empId)
        {
            try
            {
                return dal.GetTotalSalaryByEmp(empId);
            }
            catch
            {
                return 0;
            }
        }

        
        public List<Salary> GetSalaryList(int empId)
        {
            return dal.GetSalaryByEmp(empId);
        }

        public DataTable GetListSalary(int month, int year)
        {
            return dal.GetListSalary(month, year);
        }

        public bool UpdateBonus(int empId, float bonus)
        {
            return dal.UpdateBonus(empId, bonus);
        }

    }
}
