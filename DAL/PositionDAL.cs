using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{

    public class PositionDAL
    {
        private DBConnection db = new DBConnection();

        public string GetPositionName(int posId)
        {
            using (SqlConnection conn = db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT PosName FROM Position WHERE PosID=@PosID", conn))
            {
                cmd.Parameters.AddWithValue("@PosID", posId);
                conn.Open();
                return cmd.ExecuteScalar()?.ToString();
            }
        }

        public DataTable GetAllPosition()
        {
            using (SqlConnection conn = db.GetConnection())
            using (SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Position", conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
