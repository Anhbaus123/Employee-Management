    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Data;
    using System.Data.SqlClient;
    using ENTITY;
    using System.Windows.Forms;


    namespace DAL
    {
        public class EmployeeDAL
        {
            private DBConnection db = new DBConnection();

            public List<Employee> SearchEmployee(string keyword)
            {
                List<Employee> list = new List<Employee>();

                using (SqlConnection conn = db.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT * FROM Employee 
              WHERE FullName LIKE @kw OR CAST(EmpID AS NVARCHAR) LIKE @kw", conn))
                {
                    cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        list.Add(new Employee
                        {
                            EmpID = Convert.ToInt32(reader["EmpID"]),
                            FullName = reader["FullName"]?.ToString(),
                            DeptID = reader["DeptID"] != DBNull.Value ? Convert.ToInt32(reader["DeptID"]) : 0,
                            PosID = reader["PosID"] != DBNull.Value ? Convert.ToInt32(reader["PosID"]) : 0,
                            Sex = reader["Sex"] != DBNull.Value ? Convert.ToInt32(reader["Sex"]) : 0
                        });
                    }
                }

                return list;
            }

            public bool CheckAttendance(int empId, DateTime date)
            {
                using (SqlConnection conn = db.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT COUNT(*) 
                    FROM Employee 
                    WHERE EmpID = @EmpID 
                    AND CAST(Attendance AS DATE) = @Date", conn))
            {
                cmd.Parameters.Add("@EmpID", SqlDbType.Int).Value = empId;
                cmd.Parameters.Add("@Date", SqlDbType.Date).Value = date.Date;

                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

            public bool InsertAttendance(int empId, DateTime time)
            {
                using (SqlConnection conn = db.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    @"UPDATE Employee 
                    SET Attendance = @Date 
                    WHERE EmpID = @EmpID", conn))
            {
                cmd.Parameters.Add("@EmpID", SqlDbType.Int).Value = empId;
                cmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = time;

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

            public int CountMembersByDepartment(int deptId)
            {
                using (SqlConnection conn = db.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT COUNT(*) 
                  FROM Employee 
                  WHERE DeptID = @DeptID", conn))
                {
                    cmd.Parameters.Add("@DeptID", SqlDbType.Int).Value = deptId;

                    conn.Open();
                    return (int)cmd.ExecuteScalar();
                }
            }

            public bool CreateEmp(string userName, string passWord, int role,
                          string fullName, DateTime dob, int sex,
                          string address, string email, string cccd, string phone,
                          int deptId, int posId)
            {
                using (SqlConnection conn = db.GetConnection())
                {
                    conn.Open();
                    SqlTransaction trans = conn.BeginTransaction();

                    try
                    {
                        SqlCommand cmdEmp = new SqlCommand(
                            @"INSERT INTO Employee
                      (FullName, DOB, Sex, Address, Email, CCCD, Phone, DeptID, PosID, Status, Attendance)
                      VALUES
                      (@FullName, @DOB, @Sex, @Address, @Email, @CCCD, @Phone, @DeptID, @PosID, 1, @Attendance);
                      SELECT SCOPE_IDENTITY();", conn, trans);

                        cmdEmp.Parameters.AddWithValue("@FullName", fullName);
                        cmdEmp.Parameters.AddWithValue("@DOB", dob);
                        cmdEmp.Parameters.AddWithValue("@Sex", sex);
                        cmdEmp.Parameters.AddWithValue("@Address", address);
                        cmdEmp.Parameters.AddWithValue("@Email", email);
                        cmdEmp.Parameters.AddWithValue("@CCCD", cccd);
                        cmdEmp.Parameters.AddWithValue("@Phone", phone);
                        cmdEmp.Parameters.AddWithValue("@DeptID", deptId);
                        cmdEmp.Parameters.AddWithValue("@PosID", posId);
                        cmdEmp.Parameters.AddWithValue("@Attendance", DateTime.Now);


                        int empId = Convert.ToInt32(cmdEmp.ExecuteScalar());

                        SqlCommand cmdAcc = new SqlCommand(
                            @"INSERT INTO Account(UserName, PassWord, Role, EmpID)
                      VALUES (@UserName, @PassWord, @Role, @EmpID)", conn, trans);

                        cmdAcc.Parameters.AddWithValue("@UserName", userName);
                        cmdAcc.Parameters.AddWithValue("@PassWord", passWord);
                        cmdAcc.Parameters.AddWithValue("@Role", role);
                        cmdAcc.Parameters.AddWithValue("@EmpID", empId);

                        cmdAcc.ExecuteNonQuery();

                        trans.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        MessageBox.Show(ex.Message);
                        return false;
                    }
                }
            }

            public bool UpdateStatus(int empId)
            {
                using (SqlConnection conn = db.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE Employee SET Status = 0 WHERE EmpID = @EmpID", conn))
                {
                    cmd.Parameters.Add("@EmpID", SqlDbType.Int).Value = empId;

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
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

            public DataTable GetAllEmp()
            {
                using (SqlConnection conn = db.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT 
                e.EmpID,
                e.FullName,
                e.DOB,
                e.Address,
                e.Phone,
                d.DeptName AS DepartmentName,
                p.PosName AS PositionName,
                e.Sex,
                e.Email,
                e.CCCD
            FROM Employee e
            LEFT JOIN Department d ON e.DeptID = d.DeptID
            LEFT JOIN Position p ON e.PosID = p.PosID where e.Status = 1", conn))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }

            public Employee GetEmployeeById(int empId)
            {
                using (SqlConnection conn = db.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Employee WHERE EmpID = @EmpID", conn))
                {
                    cmd.Parameters.Add("@EmpID", SqlDbType.Int).Value = empId;

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        return new Employee
                        {
                            EmpID = Convert.ToInt32(reader["EmpID"]),
                            FullName = reader["FullName"]?.ToString(),
                            Address = reader["Address"]?.ToString(),
                            Phone = reader["Phone"]?.ToString(),
                            Email = reader["Email"]?.ToString(),
                            CCCD = reader["CCCD"]?.ToString(),
                            DOB = Convert.ToDateTime(reader["DOB"]),
                            Sex = Convert.ToInt32(reader["Sex"]),
                            DeptID = Convert.ToInt32(reader["DeptID"]),
                            PosID = Convert.ToInt32(reader["PosID"]),
                            Status = Convert.ToInt32(reader["Status"])
                        };
                    }
                }

                return null;
            }

            public int GetTotalEmpActive()
            {
                using (SqlConnection conn = db.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Employee WHERE Status = 1", conn))
                {
                    conn.Open();
                    return (int)cmd.ExecuteScalar();
                }
            }

            public int GetCountPresent()
            {
            using (SqlConnection conn = db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT COUNT(*) 
                FROM Employee 
                WHERE CAST(Attendance AS DATE) = CAST(GETDATE() AS DATE)", conn))
            {
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

            public string GetGenderRatio()
            {
                using (SqlConnection conn = db.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT 
                    SUM(CASE WHEN Sex = 1 THEN 1 ELSE 0 END) AS Male,
                    SUM(CASE WHEN Sex = 0 THEN 1 ELSE 0 END) AS Female
                    FROM Employee Where Status = 1", conn))
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        int male = Convert.ToInt32(reader["Male"]);
                        int female = Convert.ToInt32(reader["Female"]);

                        return $"Male: {male} - Female: {female}";
                    }
                }

                return "No data";
            }

            public List<string> GetListAbsentNames()
            {
            List<string> list = new List<string>();

            using (SqlConnection conn = db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                    @"SELECT e.FullName
                    FROM Employee e
                    JOIN Account a ON e.EmpID = a.EmpID
                    WHERE e.Status = 1
                    AND a.Role = 0
                    AND (
                    CAST(e.Attendance AS DATE) <> CAST(GETDATE() AS DATE)
                    OR e.Attendance IS NULL
                    )", conn))
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(reader["FullName"].ToString());
                }
            }

                return list;
            }

        }
    }
