using BLL;
using ENTITY;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace GUI
{
    public partial class Main : Form
    {
        public Account LoginAccount;
        public Employee LoginEmployee;

        public Main()
        {
            InitializeComponent();
        }

        //%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%% HAM LOAD NE &&&&&&&&&&&&&&&&&&&&&&&&&
        private void Main_Load(object sender, EventArgs e)
        {
            LoadtxtNameRole();
            btnMainDashBoard_Click(sender, e);
            if(LoginAccount.Role  == 0)
            {
                btnMainReport.Visible = false;
                btnMainSalary.Visible = false;
            }
        }


        //*************************** CAC CONTROL DIEU KHIEN MAIN CHINH **********************
        private void lblExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMainSignOut_Click(object sender, EventArgs e)
        {
            Login LogForm = new Login();
            LogForm.Show();
            this.Hide();
        }
        
        private void LoadtxtNameRole()
        {
            lblMainNameUser.Text = LoginEmployee.FullName;
            if (LoginAccount.Role == 1)
            {
                lblMainRole.Text = "Role: Admin";
                lblMainRole.ForeColor = Color.Red;
            }
            else
            {
                lblMainRole.Text = "Role: Staff";
                lblMainRole.ForeColor = Color.Green;

            }
        }

        private void ShowControl(UserControl uc)
        {
            pnlContainer.Controls.Clear();

            uc.Dock = DockStyle.Fill;

            pnlContainer.Controls.Add(uc);
            uc.BringToFront();
        }

        private void btnMainDashBoard_Click(object sender, EventArgs e)
        {
            if(LoginAccount.Role == 1) ShowControl(new ucDashboardAdmin());
            else ShowControl(new ucDashBoardStaff(LoginAccount, LoginEmployee));
        }

        private void btnMainEmployee_Click(object sender, EventArgs e)
        {
            ShowControl(new ucEmployee(LoginAccount, LoginEmployee));
        }

        private void btnMainSalary_Click(object sender, EventArgs e)
        {
            ShowControl(new ucSalarySheet(LoginAccount, LoginEmployee));
        }

        private void btnMainReport_Click(object sender, EventArgs e)
        {
            ShowControl(new ucReport(LoginAccount, LoginEmployee));
        }

        private void pbAvatar_Click(object sender, EventArgs e)
        {
            ShowControl(new ucPersonalInfo(LoginAccount, LoginEmployee));
        }

        private void pnlContainer_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
