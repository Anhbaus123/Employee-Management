using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;


namespace DAL
{
    
    public class DepartmentDAL
    {
        private DBConnection db = new DBConnection();

        public string GetDepartmentName(int deptId)
        {
            using (SqlConnection conn = db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT DeptName FROM Department WHERE DeptID=@DeptID", conn))
            {
                cmd.Parameters.Add("@DeptID", SqlDbType.Int).Value = deptId;

                conn.Open();
                object result = cmd.ExecuteScalar();
                return result?.ToString();
            }
        }

        public DataTable GetEmployeeCountByDepartment()
        {
            using (SqlConnection conn = db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT d.DeptName, COUNT(e.EmpID) AS EmployeeCount
          FROM Department d
          LEFT JOIN Employee e ON d.DeptID = e.DeptID
          GROUP BY d.DeptName", conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable ListDep()
        {
            using (SqlConnection conn = db.GetConnection())
            using (SqlDataAdapter da = new SqlDataAdapter(
                "SELECT DeptID, DeptName FROM Department", conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
