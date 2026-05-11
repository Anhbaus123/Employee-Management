using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using ENTITY;


namespace GUI
{
    public partial class ucPersonalInfo : UserControl
    {
        private Account Acc;
        private Employee Emp;
        public ucPersonalInfo(Account acc, Employee emp)
        {
            InitializeComponent();
            Acc  = acc;
            Emp = emp;
        }

        private void ucPersonalInfo_Load(object sender, EventArgs e)
        {
            LoadInFo();
        }
        public void LoadInFo()
        {
            txtUserName.Text = Acc.UserName;
            txtPassword.Text = Acc.PassWord;
            txtFullName.Text = Emp.FullName;
            txtAddress.Text = Emp.Address; ;
            txtPhone.Text = Emp.Phone;
            txtEmail.Text = Emp.Email;
            txtCCCD.Text = Emp.CCCD;
            dtpDOB.Value = Emp.DOB ?? DateTime.Now;
            if (Emp.Sex == 1) rbtnMale.Checked = true;
            else rbtnFemale.Checked = true;

            DepartmentBLL DepBLL = new DepartmentBLL();
            txtDepartment.Text = DepBLL.GetDepName(Emp.DeptID);

            PositionBLL PosBLL = new PositionBLL();
            txtPosition.Text = PosBLL.GetPosName(Emp.PosID);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Account newAcc = new Account();
            newAcc.EmpID = Emp.EmpID;
            newAcc.UserName = txtUserName.Text;
            newAcc.PassWord = txtPassword.Text;
            newAcc.Role = Acc.Role;

            Employee newEmp = new Employee();
            newEmp.EmpID = Emp.EmpID;
            newEmp.FullName = txtFullName.Text;
            newEmp.Address = txtAddress.Text;
            newEmp.Phone = txtPhone.Text;
            newEmp.Email = txtEmail.Text;
            newEmp.CCCD = txtCCCD.Text;
            newEmp.DOB = dtpDOB.Value;
            newEmp.Sex = (rbtnMale.Checked == true) ? 1 : 0;
            newEmp.Status = 1;
            newEmp.DeptID = Emp.DeptID;
            newEmp.PosID = Emp.PosID;


            EmployeeBLL EmpBLL = new EmployeeBLL();
            AccountBLL AccBLL = new AccountBLL();
            if (EmpBLL.UpdateEmp(newEmp) && AccBLL.UpdateAcc(newAcc))
            {
                Acc = AccBLL.GetAccByEmpId(Acc.EmpID);
                Emp = EmpBLL.GetEmployeeById(Emp.EmpID);
                MessageBox.Show("Update successful");
                LoadInFo();
            }
            else
            {
                MessageBox.Show("Update failled");
            }
        }
    }
}
