using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using ENTITY;

namespace DAL
{
    public class ReportDAL
    {
        DBConnection db = new DBConnection();

        // 1. Employee Report
        public List<EmployeeReportDTO> GetEmployeeReport()
        {
            List<EmployeeReportDTO> list = new List<EmployeeReportDTO>();

            using (SqlConnection conn = db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT e.EmpID, e.FullName,
                       d.DeptName,
                       p.PosName,
                       CASE WHEN e.Sex = 1 THEN N'Male' ELSE N'Female' END AS Gender,
                       CASE WHEN e.Status = 1 THEN N'Active' ELSE N'Inactive' END AS Status
                FROM Employee e
                JOIN Department d ON e.DeptID = d.DeptID
                JOIN Position p ON e.PosID = p.PosID
            ", conn))
            {
                conn.Open();
                SqlDataReader r = cmd.ExecuteReader();

                while (r.Read())
                {
                    list.Add(new EmployeeReportDTO
                    {
                        EmpID = (int)r["EmpID"],
                        FullName = r["FullName"].ToString(),
                        DepartmentName = r["DeptName"].ToString(),
                        PositionName = r["PosName"].ToString(),
                        Gender = r["Gender"].ToString(),
                        Status = r["Status"].ToString()
                    });
                }
            }

            return list;
        }

        // 2. Attendance Report
        public int GetTodayPresent()
        {
            using (SqlConnection conn = db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT COUNT(DISTINCT EmpID)
                FROM Attendance
                WHERE CAST([Date] AS DATE) = CAST(GETDATE() AS DATE)
            ", conn))
            {
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public int GetTodayAbsent()
        {
            using (SqlConnection conn = db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT COUNT(*)
                FROM Employee
                WHERE EmpID NOT IN (
                    SELECT EmpID FROM Attendance
                    WHERE CAST([Date] AS DATE) = CAST(GETDATE() AS DATE)
                ) AND Status = 1
            ", conn))
            {
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // 3. Department chart
        public object GetDepartmentChart()
        {
            using (SqlConnection conn = db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT d.DeptName, COUNT(e.EmpID) AS EmployeeCount
                FROM Department d
                LEFT JOIN Employee e ON d.DeptID = e.DeptID
                GROUP BY d.DeptName
            ", conn))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                System.Data.DataTable dt = new System.Data.DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}