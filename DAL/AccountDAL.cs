using System;
using System.Data;
using System.Data.SqlClient;
using DAL;
using ENTITY;

public class AccountDAL
{
    private DBConnection db = new DBConnection();

    public Account GetAccByEmpId(int empId)
    {
        using (SqlConnection conn = db.GetConnection())
        using (SqlCommand cmd = new SqlCommand(
            "SELECT * FROM Account WHERE EmpID = @EmpID", conn))
        {
            cmd.Parameters.Add("@EmpID", SqlDbType.Int).Value = empId;

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Account
                {
                    EmpID = Convert.ToInt32(reader["EmpID"]),
                    UserName = reader["UserName"]?.ToString(),
                    PassWord = reader["PassWord"]?.ToString(),
                    Role = Convert.ToInt32(reader["Role"])
                };
            }
        }
        return null;
    
    }


    public bool UpdateEmp(Employee emp)
    {
        using (SqlConnection conn = db.GetConnection())
        using (SqlCommand cmd = new SqlCommand(
            @"UPDATE Employee SET 
            FullName=@FullName,
            DOB=@DOB,
            Sex=@Sex,
            Address=@Address,
            Email=@Email,
            CCCD=@CCCD,
            Phone=@Phone,
            DeptID=@DeptID,
            PosID=@PosID,
            Status=@Status
          WHERE EmpID=@EmpID", conn))
        {
            cmd.Parameters.AddWithValue("@EmpID", emp.EmpID);
            cmd.Parameters.AddWithValue("@FullName", emp.FullName);
            cmd.Parameters.AddWithValue("@DOB", (object)emp.DOB ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Sex", emp.Sex);
            cmd.Parameters.AddWithValue("@Address", emp.Address ?? "");
            cmd.Parameters.AddWithValue("@Email", emp.Email ?? "");
            cmd.Parameters.AddWithValue("@CCCD", emp.CCCD ?? "");
            cmd.Parameters.AddWithValue("@Phone", emp.Phone ?? "");
            cmd.Parameters.AddWithValue("@DeptID", emp.DeptID);
            cmd.Parameters.AddWithValue("@PosID", emp.PosID);
            cmd.Parameters.AddWithValue("@Status", emp.Status);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }

    public bool UpdateAcc(Account acc)
    {
        using (SqlConnection conn = db.GetConnection())
        using (SqlCommand cmd = new SqlCommand(
            @"UPDATE Account 
              SET UserName=@UserName,
                  PassWord=@PassWord,
                  Role=@Role
              WHERE EmpID=@EmpID", conn))
        {
            cmd.Parameters.Add("@EmpID", SqlDbType.Int).Value = acc.EmpID;
            cmd.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = acc.UserName;
            cmd.Parameters.Add("@PassWord", SqlDbType.NVarChar).Value = acc.PassWord;
            cmd.Parameters.Add("@Role", SqlDbType.Int).Value = acc.Role;

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
    public Account Login(string user, string pass)
    {
        using (SqlConnection conn = db.GetConnection())
        using (SqlCommand cmd = new SqlCommand(
             @"SELECT a.* 
          FROM Account a
          INNER JOIN Employee e ON a.EmpID = e.EmpID
          WHERE a.UserName = @user 
            AND a.PassWord = @pass
            AND e.Status = 1", conn))
        {
            cmd.Parameters.Add("@user", SqlDbType.NVarChar).Value = user.Trim();
            cmd.Parameters.Add("@pass", SqlDbType.NVarChar).Value = pass.Trim();

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Account
                {
                    EmpID = Convert.ToInt32(reader["EmpID"]),
                    UserName = reader["UserName"]?.ToString(),
                    PassWord = reader["PassWord"]?.ToString(),
                    Role = Convert.ToInt32(reader["Role"])
                };
            }
        }
        return null;
    }


}