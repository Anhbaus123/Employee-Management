using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ENTITY;
using DAL;
using System.Data;
using System.Data.SqlClient;

namespace BLL
{
    public class EmployeeBLL
    {
        private EmployeeDAL dal = new EmployeeDAL();


        public List<Employee> SearchEmployee(string keyword)
        {
            return dal.SearchEmployee(keyword);
        }

        // kiểm tra đã điểm danh chưa
        public bool CheckAttendance(int empId)
        {
            return dal.CheckAttendance(empId, DateTime.Today);
        }

        public DataTable GetAllEmp()
        {
            return dal.GetAllEmp();
        }
        // thực hiện điểm danh
        public bool TakeAttendance(int empId)
        {
            try
            {
                if (dal.CheckAttendance(empId, DateTime.Today))
                    return false;

                return dal.InsertAttendance(empId, DateTime.Now);
            }
            catch
            {
                return false;
            }
        }

        public int CountMenberNumber(int deptId)
        {
            return dal.CountMembersByDepartment(deptId);
        }

        public bool CreateEmp(string userName, string passWord, int role,
                          string fullName, DateTime dob, int sex,
                          string address, string email, string cccd, string phone,
                          int deptId, int posId)
        {
            return dal.CreateEmp(userName, passWord, role,
                                 fullName, dob, sex,
                                 address, email, cccd, phone,
                                 deptId, posId);
        }

        public bool UpdateStatus(int empId)
        {
            try
            {
                return dal.UpdateStatus(empId);
            }
            catch
            {
                return false;
            }
        }

        public Employee GetEmployeeById(int empId)
        {
            return dal.GetEmployeeById(empId);
        }

        public bool UpdateEmp(Employee emp)
        {
            return dal.UpdateEmp(emp);
        }

        public int GetTotalEmpActive()
        {
            return dal.GetTotalEmpActive();
        }

        public int GetCountPresent()
        {
            return dal.GetCountPresent();
        }

        public string GetGenderRatio()
        {
            return dal.GetGenderRatio();
        }

            public List<string> GetListAbsentNames()
            {
                return dal.GetListAbsentNames();
            }

    }
}
