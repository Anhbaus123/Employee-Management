using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ENTITY
{
    public class Announcement
    {
        public int AnnID { get; set; }
        public string Title { get; set; }
        public string AnnContent { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
