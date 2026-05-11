using DAL;
using ENTITY;
using System.Collections.Generic;
using System.Data;

namespace BLL
{
    public class ReportBLL
    {
        ReportDAL dal = new ReportDAL();

        public List<EmployeeReportDTO> GetEmployeeReport()
        {
            return dal.GetEmployeeReport();
        }

        public int GetTodayPresent()
        {
            return dal.GetTodayPresent();
        }

        public int GetTodayAbsent()
        {
            return dal.GetTodayAbsent();
        }

        public DataTable GetDepartmentChart()
        {
            return (DataTable)dal.GetDepartmentChart();
        }
    }
}