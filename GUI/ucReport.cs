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
using Microsoft.Reporting.WinForms;

namespace GUI
{
    public partial class ucReport : UserControl
    {
        private Account Acc;
        private Employee Emp;
        public ucReport(Account acc, Employee emp)
        {
            Acc = acc;
            Emp = emp;
            InitializeComponent();
        }

        private void ucReport_Load(object sender, EventArgs e)
        {
            button1_Click(sender, e);
        }

        private void plMainReport_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtYear_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int year;
            if (!int.TryParse(txtYear.Text.Trim(), out year))
            {
                MessageBox.Show("Please enter valid year!");
                return;
            }

            SalaryBLL bll = new SalaryBLL();
            DataTable dt = bll.GetAnnualIncome(year);

            ReportDataSource rds = new ReportDataSource("dsIncome", dt);

            reportViewer1.LocalReport.ReportPath = "rptAnnualIncome.rdlc";
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(rds);

            reportViewer1.RefreshReport();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
