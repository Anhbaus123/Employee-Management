using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ENTITY;
using DAL;

namespace BLL
{
    public class DepartmentBLL
    {
        private DepartmentDAL dal = new DepartmentDAL();

        public string GetDepName(int deptId)
        {
            return dal.GetDepartmentName(deptId);
        }

        public DataTable GetChartData()
        {
            return dal.GetEmployeeCountByDepartment();
        }
        public DataTable ListDep()
        {
            return dal.ListDep();
        }
    }
}
