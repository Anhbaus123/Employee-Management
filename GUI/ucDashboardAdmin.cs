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
    public partial class ucDashboardAdmin : UserControl
    {
        public ucDashboardAdmin()
        {
            InitializeComponent();
        }

        private void ucDashboardAdmin_Load(object sender, EventArgs e)
        {
            LoadDasAd();
            LoadDasAdChart();
            LoadDasAdNotify();
        }

        private void LoadDasAd()
        {
            EmployeeBLL EmpBLL = new EmployeeBLL();
            SalaryBLL SalBLL = new SalaryBLL();

            int totalEmp = EmpBLL.GetTotalEmpActive();
            int presentCount = EmpBLL.GetCountPresent();

            if (totalEmp > 0)
            {
                double rate = (double)presentCount / totalEmp * 100;
                lblDasAdAttenRate.Text = Math.Round(rate, 1) + "% Active this month";
            }
            lblDasAdPreToday.Text = presentCount.ToString();

            lblDasAdTotalEmp.Text = totalEmp.ToString();
            lblDasAdGender.Text = EmpBLL.GetGenderRatio();

            lbDasAdListAbsent.Items.Clear();
            var list = EmpBLL.GetListAbsentNames();

            if (list != null && list.Count > 0)
            {
                foreach (var emp in list)
                {
                    lbDasAdListAbsent.Items.Add(emp);
                }
            }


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
                p.Width = flpDasAdNotify.Width - 10;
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


        int selectedAnnouncementId = -1;
        private Panel selectedAnnouncementPanel = null;
        private void ShowDetail_Click(object sender, EventArgs e)
        {
            Control clickedControl = (Control)sender;
            Panel currentPanel;

            if (clickedControl is Panel)
                currentPanel = (Panel)clickedControl;
            else
                currentPanel = (Panel)clickedControl.Parent;

            if (selectedAnnouncementPanel != null)
            {
                selectedAnnouncementPanel.BackColor = Color.White;
            }

            currentPanel.BackColor = Color.LightCyan;
            selectedAnnouncementPanel = currentPanel;

            Announcement data = (Announcement)currentPanel.Tag;
            if (data != null)
            {
                selectedAnnouncementId = data.AnnID;
                MessageBox.Show(data.AnnContent, data.Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDasAdCreateNotify_Click(object sender, EventArgs e)
        {
            plDasAdCreateNotify.Visible = true;
            flpDasAdNotify.Visible = false;

        }

        private void btnDasAdCancel_Click(object sender, EventArgs e)
        {
            plDasAdCreateNotify.Visible = false;
            flpDasAdNotify.Visible = true;
            ClearCreateNotify();
        }

        private void btnDasAdSave_Click(object sender, EventArgs e)
        {
            string title = txtDasAdTitle.Text;
            string content = txtDasAdContent.Text;
            if (title == "")
            {
                MessageBox.Show("Please fill in the title");
                return;
            }
            if (content == "")
            {
                MessageBox.Show("Please fill in the content.");
                return;
            }

            AnnouncementBLL AnnBLL = new AnnouncementBLL();
            if (AnnBLL.CreateAnn(title, content))
            {
                plDasAdCreateNotify.Visible = false;
                flpDasAdNotify.Visible = true;
                ClearCreateNotify();
                LoadDasAdNotify();
                MessageBox.Show("A new notification has been added");
            }
            else MessageBox.Show("Errol");
        }

        private void ClearCreateNotify()
        {
            txtDasAdContent.Text = "";
            txtDasAdTitle.Text = "";
        }

        private void btnDasAdDelete_Click(object sender, EventArgs e)
        {
            if (selectedAnnouncementId == -1)
            {
                MessageBox.Show("Please select an announcement to delete!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AnnouncementBLL annBLL = new AnnouncementBLL();

            if (annBLL.HideAnnouncement(selectedAnnouncementId))
            {
                MessageBox.Show("Deleted successfully!");

                selectedAnnouncementId = -1;
                selectedAnnouncementPanel = null;

                LoadDasAdNotify();
            }

        }

        private void lbDasAdListAbsent_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
