using ENTITY;
using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class Login : Form
    {
        

        public Login()
        {
            InitializeComponent();
        }

        private void lblExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        

        private void chbLogShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtLogPassword.PasswordChar = chbLogShowPassword.Checked ? '\0' : '*';
        }

        private void txtLogUserName_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txtLogPassword.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtLogPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogLogin_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }

        
        private void btnLogLogin_Click(object sender, EventArgs e)
        {
            AccountBLL AccBLL = new AccountBLL();
            EmployeeBLL EmpBLL = new EmployeeBLL();

            string user = txtLogUserName.Text.Trim();
            string pass = txtLogPassword.Text.Trim();

            Account loginAcc = AccBLL.Login(user, pass);

            if (loginAcc != null)
            {
                Employee loginEmp = EmpBLL.GetEmployeeById(loginAcc.EmpID);

                if (loginEmp != null)
                {
                    Main mainForm = new Main();
                    mainForm.LoginAccount = loginAcc; 
                    mainForm.LoginEmployee = loginEmp;

                    mainForm.Show();
                    this.Hide();
                }
            }
            else
            {
                MessageBox.Show("Tên tài khoảng hoặc mật khẩu đã sai, vui lòng nhập lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLogUserName.Text = "";
                txtLogPassword.Text = "";
                txtLogUserName.Focus();
                
            }
        }

        
    }
}
