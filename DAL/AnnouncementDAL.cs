using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;
using ENTITY;


namespace DAL
{

    public class AnnouncementDAL
    {
        private DBConnection db = new DBConnection();

        public bool CreateAnn(string title, string content)
        {
            using (SqlConnection conn = db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                @"INSERT INTO Announcement (Title, AnnContent, CreatedAt)
              VALUES (@Title, @Content, GETDATE())", conn))
            {
                cmd.Parameters.AddWithValue("@Title", title);
                cmd.Parameters.AddWithValue("@Content", content);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool HideAnnouncement(int id)
        {
            using (SqlConnection conn = db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                @"UPDATE Announcement
          SET Hide = 1
          WHERE AnnID = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<Announcement> GetAllAnnouncements()
        {
            List<Announcement> list = new List<Announcement>();

            using (SqlConnection conn = db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT AnnID, Title, AnnContent, CreatedAt 
          FROM Announcement 
          WHERE Hide = 0
          ORDER BY CreatedAt DESC", conn))
            {
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Announcement ann = new Announcement
                        {
                            AnnID = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            AnnContent = reader.GetString(2),
                            CreatedAt = reader.IsDBNull(3) ? (DateTime?)null : reader.GetDateTime(3)
                        };

                        list.Add(ann);
                    }
                }
            }

            return list;
        }
    }
}
