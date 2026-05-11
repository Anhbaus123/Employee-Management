using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using ENTITY;

namespace DAL
{
    

    public class SalaryDAL
    {
        private DBConnection db = new DBConnection();

        public decimal GetTotalSalaryByEmp(int empId)
        {
            using (SqlConnection conn = db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT ISNULL(SUM((p.BasicSalary / 26 * s.WorkingDays) + p.Allowance + s.Bonus),0)
          FROM SalarySheet s
          JOIN Employee e ON s.EmpID = e.EmpID
          JOIN Position p ON e.PosID = p.PosID
          WHERE s.EmpID = @EmpID", conn))
            {
                cmd.Parameters.Add("@EmpID", SqlDbType.Int).Value = empId;

                conn.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        public List<Salary> GetSalaryByEmp(int empId)
        {
            List<Salary> list = new List<Salary>();

            using (SqlConnection conn = db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT * FROM SalarySheet WHERE EmpID=@EmpID", conn))
            {
                cmd.Parameters.AddWithValue("@EmpID", empId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Salary
                    {
                        SheetID = Convert.ToInt32(reader["SheetID"]),
                        EmpID = Convert.ToInt32(reader["EmpID"]),
                        WorkingDays = Convert.ToInt32(reader["WorkingDays"]),
                        Bonus = Convert.ToDecimal(reader["Bonus"]),
                        Month = Convert.ToInt32(reader["Month"]),
                        Year = Convert.ToInt32(reader["Year"])
                    });
                }
            }

            return list;
        }

        public DataTable GetListSalary(int month, int year)
        {
            using (SqlConnection conn = db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                 @"SELECT 
            s.EmpID,
            e.FullName,
            p.BasicSalary,
            s.WorkingDays,
            s.Bonus,
            ((p.BasicSalary / 26 * s.WorkingDays) + p.Allowance + s.Bonus) AS Total
        FROM SalarySheet s
        JOIN Employee e ON s.EmpID = e.EmpID
        JOIN Position p ON e.PosID = p.PosID
        WHERE s.Month = @Month AND s.Year = @Year", conn))
            {
                cmd.Parameters.AddWithValue("@Month", month);
                cmd.Parameters.AddWithValue("@Year", year);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                conn.Open();
                da.Fill(dt);

                return dt;
            }
        }

        public bool UpdateBonus(int empId, float bonus)
        {
            using (SqlConnection conn = db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                @"UPDATE SalarySheet 
          SET Bonus = @Bonus
          WHERE EmpID = @EmpID", conn))
            {
                cmd.Parameters.AddWithValue("@EmpID", empId);
                cmd.Parameters.AddWithValue("@Bonus", bonus);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }


        public DataTable GetAnnualIncome(int year)
        {
            using (SqlConnection conn = db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT 
            e.EmpID,
            e.FullName,
            d.DeptName AS DeptName,
            p.PosName AS PosName,
            s.Year,
            SUM((p.BasicSalary / 26.0 * s.WorkingDays) 
                + p.Allowance 
                + s.Bonus) AS TotalIncome
          FROM SalarySheet s
          JOIN Employee e ON s.EmpID = e.EmpID
          JOIN Position p ON e.PosID = p.PosID
          JOIN Department d ON e.DeptID = d.DeptID
          WHERE s.Year = @Year
          GROUP BY 
            e.EmpID, 
            e.FullName, 
            d.DeptName,
            p.PosName,
            s.Year", conn))
            {
                cmd.Parameters.AddWithValue("@Year", year);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }


    }
}
