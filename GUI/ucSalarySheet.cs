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


namespace GUI
{
    
    public partial class ucSalarySheet : UserControl
    {
        private Account Acc;
        private Employee Emp;
        public ucSalarySheet(Account acc, Employee emp)
        {
            Acc = acc;
            Emp = emp;
            InitializeComponent();
        }

        private void ucSalarySheet_Load(object sender, EventArgs e)
        {
            txtYear.Text = DateTime.Today.Year.ToString();
            cbbMonth.SelectedIndex = DateTime.Today.Month - 1;
            LoadData();
            LoadIf();

        }
        public void LoadIf()
        {
            if (dgvSalarySheets.CurrentRow != null)
            {
                var row = dgvSalarySheets.CurrentRow;

                txtFullName.Text = row.Cells["FullName"]?.Value?.ToString() ?? "";
                txtBonus.Text = row.Cells["Bonus"]?.Value?.ToString() ?? "";
                txtWorkingDays.Text = row.Cells["WorkingDays"]?.Value?.ToString() ?? "";
                txtSalaryPerDay.Text = row.Cells["BasicSalary"]?.Value?.ToString() ?? "";
                lblTotal.Text = "Total: " + (row.Cells["Total"]?.Value?.ToString() ?? "0") + " VNĐ";
            }
            else
            {
                txtFullName.Text = "";
                txtBonus.Text = "";
                txtWorkingDays.Text = "";
                txtSalaryPerDay.Text = "";
                lblTotal.Text = "";
            }
        }
        public void LoadData()
        {
            SalaryBLL SalBLL = new SalaryBLL();
            int Year = int.Parse(txtYear.Text);
            int Month = cbbMonth.SelectedIndex + 1;
            dgvSalarySheets.DataSource = SalBLL.GetListSalary(Month, Year);
        }
        private void btnLoad_Click(object sender, EventArgs e)
        {

            LoadData();
        }

        private void btnUpRecord_Click(object sender, EventArgs e)
        {
            if(txtBonus.Text != "")
            {
                SalaryBLL SalBLL = new SalaryBLL();
                int empID = (int)dgvSalarySheets.CurrentRow.Cells["EmpID"].Value;
                float bonus = float.Parse(txtBonus.Text);
                if(SalBLL.UpdateBonus(empID, bonus))
                {
                    LoadData();
                    LoadIf();
                    MessageBox.Show("Update successful");
                }
                else
                {
                    MessageBox.Show("Update failed");
                }
            }
            else
            {
                MessageBox.Show("Please select row");
            }
        }

        private void dgvSalarySheets_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            LoadIf();
        }
    }
}
