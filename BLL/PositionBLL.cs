using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using System.Data;

namespace BLL
{

    public class PositionBLL
    {
        private PositionDAL dal = new PositionDAL();

        public string GetPosName(int posId)
        {
            return dal.GetPositionName(posId);
        }

        public DataTable ListPos()
        {
            return dal.GetAllPosition();
        }
    }
}
