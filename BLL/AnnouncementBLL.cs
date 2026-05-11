using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ENTITY;
using DAL;

namespace BLL
{
    public class AnnouncementBLL
    {
        private AnnouncementDAL dal = new AnnouncementDAL();

        public bool CreateAnn(string title, string content)
        {
            return dal.CreateAnn(title, content);
        }

        public List<Announcement> GetAnn()
        {
            return dal.GetAllAnnouncements();
        }

        public bool HideAnnouncement(int id)
        {
            return dal.HideAnnouncement(id);
        }
    }
}
