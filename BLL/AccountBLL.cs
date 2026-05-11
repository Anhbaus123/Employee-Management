using DAL;
using ENTITY;

public class AccountBLL
{
    private AccountDAL dal = new AccountDAL();

    public Account GetAccByEmpId(int empId)
    {
        return dal.GetAccByEmpId(empId);
    }

        public bool UpdateAcc(Account acc)
        {
            return dal.UpdateAcc(acc);
        }
    public Account Login(string user, string pass)
    {
        return dal.Login(user, pass);
    }
}
