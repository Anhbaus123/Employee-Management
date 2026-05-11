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
    
    public partial class ucEmployee : UserControl
    {
        private DepartmentBLL depBLL = new DepartmentBLL();
        private PositionBLL posBLL = new PositionBLL();
        private Account Acc;
        private Employee Emp;
        public ucEmployee(Account acc, Employee emp)
        {
            InitializeComponent();
            Acc = acc;
            Emp = emp;
        }

        private void ucEmployee_Load(object sender, EventArgs e)
        {
            LoadDataEmp();
            LoadcbbPosDep();
            if(Acc.Role == 0)
            {
                plEmpButton.Visible = false;
            }
        }
       
        private void LoadDataEmp()
        {
            dgvEmp.AutoGenerateColumns = false;
            EmployeeBLL EmpBLL = new EmployeeBLL();
            dgvEmp.DataSource = EmpBLL.GetAllEmp();
        }

        //^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^format cho dgv^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
        private void dgvEmp_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {

            if (dgvEmp.Columns[e.ColumnIndex].Name == "DeptID" && e.Value != null)
            {
                e.Value = depBLL.GetDepName((int)e.Value);
            }

            if (dgvEmp.Columns[e.ColumnIndex].Name == "PosID" && e.Value != null)
            {
                e.Value = posBLL.GetPosName((int)e.Value);
            }
            if (dgvEmp.Columns[e.ColumnIndex].Name == "Sex" && e.Value != null)
            {
                int genderCode = Convert.ToInt32(e.Value);
                if (genderCode == 1)
                    e.Value = "Nam";
                else
                    e.Value = "Nữ";
            }

            if (e.Value != null)
            {
                e.Value = e.Value.ToString().Trim();
            }
        }

        private void txtEmpSearch_Enter(object sender, EventArgs e)
        {
            if (txtEmpSearch.Text == "Search by Name or ID...")
            {
                txtEmpSearch.Text = "";
                txtEmpSearch.ForeColor = Color.Black;
            }
        }

        private void txtEmpSearch_Leave(object sender, EventArgs e)
        {
            if (txtEmpSearch.Text == "")
            {
                txtEmpSearch.Text = "Search by Name or ID...";
                txtEmpSearch.ForeColor = Color.Gray;
            }
        }
        // Chua test
        private void btnEmpSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtEmpSearch.Text;
            if (keyword != "Search by Name or ID...")
            {
                EmployeeBLL EmpBLL = new EmployeeBLL();
                dgvEmp.DataSource = EmpBLL.SearchEmployee(keyword);
                if (EmpBLL.SearchEmployee(keyword).Count == 0)
                {
                    MessageBox.Show("No staff found", "Notification");
                }
            }
            else
            {
                LoadDataEmp();
            }
        }

        private void txtEmpSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtEmpSearch.Text;
            if (keyword != "Search by Name or ID...")
            {
                EmployeeBLL EmpBLL = new EmployeeBLL();
                var result = EmpBLL.SearchEmployee(keyword);
                dgvEmp.DataSource = result;

                if (result.Count == 0)
                {
                    MessageBox.Show("No staff found", "Notification");
                }
            }
            else
            {
                LoadDataEmp();
            }
        }


        //chua test
        //-----------pl add -----------------
        private void btnEmpAdd_Click(object sender, EventArgs e)
        {
            dgvEmp.Visible = false;
            ClearFormAdd();
            plEmpAdd.Visible = true;
            txtAddUserName.Focus();
        }
        private void ClearFormAdd()
        {
            txtAddFullName.Text = "";
            txtAddAddress.Text = "";
            txtAddPhone.Text = "";
            txtAddUserName.Text = "";
            txtAddPassword.Text = "";
            dtpAddDOB.Value = DateTime.Now;
            cbAddIsAdmin.Checked = false;
            cbbAddDepartment.SelectedIndex = -1;
            cbbAddPosition.SelectedIndex = -1;
        }

        
        private void LoadcbbPosDep()
        {
            DepartmentBLL DepBLL = new DepartmentBLL();
            cbbAddDepartment.DataSource = DepBLL.ListDep();
            cbbAddDepartment.DisplayMember = "DeptName";
            cbbAddDepartment.ValueMember = "DeptID";

            PositionBLL PosBLL = new PositionBLL();
            cbbAddPosition.DataSource = PosBLL.ListPos();
            cbbAddPosition.DisplayMember = "PosName";
            cbbAddPosition.ValueMember = "PosID";

            cbbUpdDepartment.DataSource = DepBLL.ListDep();
            cbbUpdDepartment.DisplayMember = "DeptName";
            cbbUpdDepartment.ValueMember = "DeptID";

            cbbUpdPosition.DataSource = PosBLL.ListPos();
            cbbUpdPosition.DisplayMember = "PosName";
            cbbUpdPosition.ValueMember = "PosID";
        }
        private void btnAddCancel_Click(object sender, EventArgs e)
        {
            dgvEmp.Visible = true;
            plEmpAdd.Visible = false;
        }

        private void btnAddSave_Click(object sender, EventArgs e)
        {
            if (txtAddFullName.Text == "" || txtAddAddress.Text == ""
                || txtAddPhone.Text == "" || txtAddUserName.Text == ""
                || txtAddPassword.Text == "" || txtAddUserName.Text == ""
                || txtAddPassword.Text == "" || txtAddCCCD.Text == ""
                || txtAddEmail.Text == "")
            {
                MessageBox.Show("Please fill in all the information");
                return;
            }
            string FullName = txtAddFullName.Text.Trim();
            string Address = txtAddAddress.Text.Trim();
            string Phone = txtAddPhone.Text.Trim();
            DateTime DOB = dtpAddDOB.Value;
            int DeptID = (int)cbbAddDepartment.SelectedValue;
            int PosID = (int)cbbAddPosition.SelectedValue;
            int Sex = rbtnMale.Checked == true ? 1 : 0;
            string CCCD = txtAddCCCD.Text.Trim();
            string Email = txtAddEmail.Text.Trim()
;
            string UserName = txtAddUserName.Text.Trim();
            string PassWord = txtAddPassword.Text.Trim();
            int Role = cbAddIsAdmin.Checked == true ? 1 : 0;

            EmployeeBLL EmpBLL = new EmployeeBLL();
            if(EmpBLL.CreateEmp(UserName, PassWord, Role, FullName, DOB, Sex, Address, Email, CCCD, Phone, DeptID, PosID))
            {
                MessageBox.Show("Employee added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataEmp();
                ClearFormAdd();
                dgvEmp.Visible=true;
                plEmpAdd.Visible = false;
            }
            else
            {
                MessageBox.Show("Error occurred while saving!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        //--------------------refresh-----------------------------
        private void btnEmpRefresh_Click(object sender, EventArgs e)
        {
            LoadDataEmp();
        }
        //(((((((((((((((((((((((((((((((((********** delete**********)))))))))))))))))))))))))))))
        private void btnEmpDelete_Click(object sender, EventArgs e)
        {
            if (dgvEmp.CurrentRow != null)
            {
                int empId = (int)dgvEmp.CurrentRow.Cells["EmpID"].Value;
                EmployeeBLL EmpBLL = new EmployeeBLL();
                EmpBLL.UpdateStatus(empId);
                LoadDataEmp();
                MessageBox.Show("Employee removed");
            }
            else
            {
                MessageBox.Show("Errol!!!");
            }

        }


        //$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$8989 UPDATE 789 $$$$$$$$$$$$$$$$$$$$$$$
        private void BbtnEmpUpDate_Click(object sender, EventArgs e)
        {
            dgvEmp.Visible = false;
            plEmpUpdate.Visible = true;

            Employee empCur = new Employee();
            Account accCur = new Account();

            if (dgvEmp.CurrentRow != null)
            {
                int empId = (int)dgvEmp.CurrentRow.Cells["EmpID"].Value;
                EmployeeBLL EmpBLL = new EmployeeBLL();
                empCur = EmpBLL.GetEmployeeById(empId);
                AccountBLL AccBLL = new AccountBLL();
                accCur = AccBLL.GetAccByEmpId(empId);
            }
            LoadEmpCurrent(empCur, accCur);
        }
        private void LoadEmpCurrent(Employee empCur, Account accCur)
        {
            lblUpdEmpID.Text = empCur.EmpID.ToString();
            txtUpdFullName.Text = empCur.FullName;
            txtUpdCCCD.Text = empCur.CCCD;
            txtUpdEmail.Text = empCur.Email;
            txtUpdAddress.Text = empCur.Address;
            txtUpdPhone.Text = empCur.Phone;
            dtpUpdDOB.Value = empCur.DOB ?? DateTime.Now;
            cbbUpdDepartment.SelectedValue = empCur.DeptID;
            cbbUpdPosition.SelectedValue = empCur.PosID;
            if (empCur.Sex == 1) rbtnUpdMale.Checked = true;
            else rbtnUpdFemale.Checked = true;
            txtUpdUserName.Text = accCur.UserName;
            txtUpdPassword.Text = accCur.PassWord;
            if (accCur.Role == 1) cbUpdIsAdmin.Checked = true;
        }

        private void btnUpdCancel_Click(object sender, EventArgs e)
        {
            dgvEmp.Visible = true;
            plEmpUpdate.Visible = false;
        }

        private void btnUpdSave_Click(object sender, EventArgs e)
        {
            Account newAcc = new Account();
            newAcc.EmpID = int.Parse(lblUpdEmpID.Text);
            newAcc.UserName = txtUpdUserName.Text;
            newAcc.PassWord = txtUpdPassword.Text;
            if (cbUpdIsAdmin.Checked) newAcc.Role = 1;


            Employee newEmp = new Employee();
            newEmp.EmpID = int.Parse(lblUpdEmpID.Text);
            newEmp.FullName = txtUpdFullName.Text;
            newEmp.Address = txtUpdAddress.Text;
            newEmp.Phone = txtUpdPhone.Text;
            newEmp.Email = txtUpdEmail.Text;
            newEmp.CCCD = txtUpdCCCD.Text;
            newEmp.DOB = dtpUpdDOB.Value;
            newEmp.Sex = (rbtnUpdMale.Checked == true) ? 1 : 0;
            newEmp.Status = 1;
            newEmp.DeptID = (int)cbbUpdDepartment.SelectedValue;
            newEmp.PosID = (int)cbbUpdPosition.SelectedValue;


            EmployeeBLL EmpBLL = new EmployeeBLL();
            AccountBLL AccBLL = new AccountBLL();
            if (EmpBLL.UpdateEmp(newEmp) && AccBLL.UpdateAcc(newAcc))
            {
                MessageBox.Show("Update successful");
                LoadDataEmp();
                dgvEmp.Visible = true;
                plEmpUpdate.Visible = false;
            }
            else
            {
                MessageBox.Show("Update failed");
            }
        }


        // may cai focus thoi dung quan tam
        private void txtAddPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txtAddFullName.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtAddUserName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtAddPassword.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtAddFullName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                dtpAddDOB.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void dtpAddDOB_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtAddCCCD.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtAddCCCD_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtAddAddress.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtAddAddress_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtAddPhone.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtAddPhone_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cbbAddPosition.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void cbbAddPosition_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cbbAddDepartment.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void cbbAddDepartment_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtAddEmail.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void cbbAddDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dgvEmp_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
