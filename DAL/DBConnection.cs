using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace DAL
{
    public class DBConnection
    {
        private string connectionString =
    "Data Source=DESKTOP-DO7TGDO\\SQLEXPRESS;Initial Catalog=EmployeeManagement;Integrated Security=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}