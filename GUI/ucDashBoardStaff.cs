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
    public partial class ucDashBoardStaff : UserControl
    {
        private Account Acc;
        private Employee Emp;
        public ucDashBoardStaff(Account acc, Employee emp)
        {
            InitializeComponent();
            Acc = acc;
            Emp = emp;
        }

        private void ucDashBoardStaff_Load(object sender, EventArgs e)
        {
            LoadDasAdChart();
            LoadDasAdNotify();
            LoadDasSt();
        }

        private void LoadDasSt()
        {
            EmployeeBLL EmpBLL = new EmployeeBLL();
            SalaryBLL SalBLL = new SalaryBLL();

            if(EmpBLL.CheckAttendance(Emp.EmpID))
            {
                btnDasStAtt.BackColor = Color.Green;
                btnDasStAtt.Text = "✓";
                btnDasStAtt.Enabled = false;
                lblDasStAtt.Text = "you have taken attendance";
            }
            else
            {
                btnDasStAtt.BackColor = Color.Red;
                btnDasStAtt.Text = "X";
                lblDasStAtt.Text = "You have not taken attendance yet";
            }
            lblDasStMemberNumber.Text = EmpBLL.CountMenberNumber(Emp.DeptID).ToString();

            DepartmentBLL DepBLL = new DepartmentBLL();
            lblDasStNameDepartment.Text = DepBLL.GetDepName(Emp.DeptID);


            int hour = DateTime.Now.Hour;
            if (hour < 12) lblGreeting.Text = "GOOD MORNING";
            else if (hour < 18) lblGreeting.Text = "HAVE A PRODUCTIVE AFTERNOON";
            else lblGreeting.Text = "RELAX, IT'S EVENING TIME";
        }

        private void LoadDasAdChart()
        {
            DepartmentBLL deptBLL = new DepartmentBLL();
            DataTable dt = deptBLL.GetChartData();
            charDasAd.DataSource = dt;

            charDasAd.Series["Nhân viên"].XValueMember = "DeptName";
            charDasAd.Series["Nhân viên"].YValueType = ChartValueType.Int32;
            charDasAd.Series["Nhân viên"].YValueMembers = "EmployeeCount";

            charDasAd.DataBind();
        }
        private void LoadDasAdNotify()
        {
            flpDasAdNotify.Controls.Clear();
            AnnouncementBLL AnnBLL = new AnnouncementBLL();
            var list = AnnBLL.GetAnn();

            foreach (var item in list)
            {

                Panel p = new Panel();
                p.Width = flpDasAdNotify.Width - 25;
                p.Height = 60;
                p.Padding = new Padding(5);
                p.BackColor = Color.White;

                p.Tag = item;

                p.Click += new EventHandler(ShowDetail_Click);

                Label lblTitle = new Label();
                lblTitle.Text = "📣 " + item.Title;
                lblTitle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                lblTitle.Dock = DockStyle.Top;
                lblTitle.ForeColor = Color.DarkBlue;

                Label lblDate = new Label();
                lblDate.Text = item.CreatedAt.Value.ToString("dd/MM/yyyy HH:mm");
                lblDate.Font = new Font("Segoe UI", 8, FontStyle.Italic);
                lblDate.Dock = DockStyle.Bottom;
                lblDate.ForeColor = Color.Gray;

                lblTitle.Tag = item;
                lblTitle.Click += new EventHandler(ShowDetail_Click);
                lblDate.Click += new EventHandler(ShowDetail_Click);

                p.Controls.Add(lblTitle);
                p.Controls.Add(lblDate);
                flpDasAdNotify.Controls.Add(p);
            }
        }


       
        private void ShowDetail_Click(object sender, EventArgs e)
        {
            Control clickedControl = (Control)sender;
            Panel currentPanel;

            if (clickedControl is Panel)
                currentPanel = (Panel)clickedControl;
            else
                currentPanel = (Panel)clickedControl.Parent;

            
            currentPanel.BackColor = Color.LightCyan;

            Announcement data = (Announcement)currentPanel.Tag;
            if (data != null)
            {
                MessageBox.Show(data.AnnContent, data.Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDasStAtt_Click(object sender, EventArgs e)
        {
            EmployeeBLL EmpBLL = new EmployeeBLL();

            if (EmpBLL.TakeAttendance(Emp.EmpID))
            {
                btnDasStAtt.BackColor = Color.Green;
                btnDasStAtt.Text = "✓";
                btnDasStAtt.Enabled = false;
                MessageBox.Show("Attendance successful");
            }
            else
            {
                MessageBox.Show("You have already taken attendance today!");
            }
        }

        private void tmrClock_Tick(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;

            lblTime.Text = now.ToString("HH:mm:ss");

            lblDate.Text = now.ToString("dddd, dd/MM/yyyy");
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
