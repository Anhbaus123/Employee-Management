namespace GUI
{
    partial class ucEmployee
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.plMainEmp = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.plEmpButton = new System.Windows.Forms.Panel();
            this.btnEmpDelete = new System.Windows.Forms.Button();
            this.btnEmpRefresh = new System.Windows.Forms.Button();
            this.BbtnEmpUpDate = new System.Windows.Forms.Button();
            this.btnEmpAdd = new System.Windows.Forms.Button();
            this.btnEmpSearch = new System.Windows.Forms.Button();
            this.txtEmpSearch = new System.Windows.Forms.TextBox();
            this.plEmpAdd = new System.Windows.Forms.Panel();
            this.rbtnFemale = new System.Windows.Forms.RadioButton();
            this.rbtnMale = new System.Windows.Forms.RadioButton();
            this.txtAddEmail = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtAddCCCD = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cbAddIsAdmin = new System.Windows.Forms.CheckBox();
            this.txtAddPassword = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtAddUserName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpAddDOB = new System.Windows.Forms.DateTimePicker();
            this.btnAddCancel = new System.Windows.Forms.Button();
            this.cbbAddDepartment = new System.Windows.Forms.ComboBox();
            this.cbbAddPosition = new System.Windows.Forms.ComboBox();
            this.btnAddSave = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtAddPhone = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtAddAddress = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.txtAddFullName = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvEmp = new System.Windows.Forms.DataGridView();
            this.plEmpUpdate = new System.Windows.Forms.Panel();
            this.lblUpdEmpID = new System.Windows.Forms.Label();
            this.rbtnUpdFemale = new System.Windows.Forms.RadioButton();
            this.rbtnUpdMale = new System.Windows.Forms.RadioButton();
            this.txtUpdEmail = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtUpdCCCD = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.cbUpdIsAdmin = new System.Windows.Forms.CheckBox();
            this.txtUpdPassword = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.txtUpdUserName = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.dtpUpdDOB = new System.Windows.Forms.DateTimePicker();
            this.cbbUpdDepartment = new System.Windows.Forms.ComboBox();
            this.cbbUpdPosition = new System.Windows.Forms.ComboBox();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.txtUpdPhone = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.txtUpdAddress = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.txtUpdFullName = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.btnUpdCancel = new System.Windows.Forms.Button();
            this.btnUpdSave = new System.Windows.Forms.Button();
            this.label25 = new System.Windows.Forms.Label();
            this.EmpID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DOB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Address = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Phone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DepartmentName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PositionName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Sex = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CCCD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.plMainEmp.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.plEmpButton.SuspendLayout();
            this.plEmpAdd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmp)).BeginInit();
            this.plEmpUpdate.SuspendLayout();
            this.SuspendLayout();
            // 
            // plMainEmp
            // 
            this.plMainEmp.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.plMainEmp.Controls.Add(this.groupBox1);
            this.plMainEmp.Controls.Add(this.dgvEmp);
            this.plMainEmp.Controls.Add(this.plEmpUpdate);
            this.plMainEmp.Controls.Add(this.plEmpAdd);
            this.plMainEmp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plMainEmp.Location = new System.Drawing.Point(0, 0);
            this.plMainEmp.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.plMainEmp.Name = "plMainEmp";
            this.plMainEmp.Size = new System.Drawing.Size(800, 512);
            this.plMainEmp.TabIndex = 4;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.plEmpButton);
            this.groupBox1.Controls.Add(this.btnEmpSearch);
            this.groupBox1.Controls.Add(this.txtEmpSearch);
            this.groupBox1.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(16, 18);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(767, 96);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Actions";
            // 
            // plEmpButton
            // 
            this.plEmpButton.Controls.Add(this.btnEmpDelete);
            this.plEmpButton.Controls.Add(this.btnEmpRefresh);
            this.plEmpButton.Controls.Add(this.BbtnEmpUpDate);
            this.plEmpButton.Controls.Add(this.btnEmpAdd);
            this.plEmpButton.Location = new System.Drawing.Point(277, 21);
            this.plEmpButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.plEmpButton.Name = "plEmpButton";
            this.plEmpButton.Size = new System.Drawing.Size(469, 64);
            this.plEmpButton.TabIndex = 12;
            // 
            // btnEmpDelete
            // 
            this.btnEmpDelete.BackColor = System.Drawing.Color.Red;
            this.btnEmpDelete.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnEmpDelete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnEmpDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmpDelete.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEmpDelete.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnEmpDelete.ImageIndex = 9;
            this.btnEmpDelete.Location = new System.Drawing.Point(237, 12);
            this.btnEmpDelete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEmpDelete.Name = "btnEmpDelete";
            this.btnEmpDelete.Size = new System.Drawing.Size(108, 38);
            this.btnEmpDelete.TabIndex = 15;
            this.btnEmpDelete.Text = "Delete";
            this.btnEmpDelete.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnEmpDelete.UseVisualStyleBackColor = false;
            this.btnEmpDelete.Click += new System.EventHandler(this.btnEmpDelete_Click);
            // 
            // btnEmpRefresh
            // 
            this.btnEmpRefresh.BackColor = System.Drawing.Color.Gray;
            this.btnEmpRefresh.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnEmpRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnEmpRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmpRefresh.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEmpRefresh.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnEmpRefresh.ImageIndex = 7;
            this.btnEmpRefresh.Location = new System.Drawing.Point(352, 12);
            this.btnEmpRefresh.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEmpRefresh.Name = "btnEmpRefresh";
            this.btnEmpRefresh.Size = new System.Drawing.Size(108, 38);
            this.btnEmpRefresh.TabIndex = 14;
            this.btnEmpRefresh.Text = "Refresh";
            this.btnEmpRefresh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnEmpRefresh.UseVisualStyleBackColor = false;
            this.btnEmpRefresh.Click += new System.EventHandler(this.btnEmpRefresh_Click);
            // 
            // BbtnEmpUpDate
            // 
            this.BbtnEmpUpDate.BackColor = System.Drawing.Color.Orange;
            this.BbtnEmpUpDate.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.BbtnEmpUpDate.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.BbtnEmpUpDate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BbtnEmpUpDate.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BbtnEmpUpDate.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.BbtnEmpUpDate.ImageIndex = 8;
            this.BbtnEmpUpDate.Location = new System.Drawing.Point(123, 12);
            this.BbtnEmpUpDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.BbtnEmpUpDate.Name = "BbtnEmpUpDate";
            this.BbtnEmpUpDate.Size = new System.Drawing.Size(108, 38);
            this.BbtnEmpUpDate.TabIndex = 13;
            this.BbtnEmpUpDate.Text = "Update";
            this.BbtnEmpUpDate.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.BbtnEmpUpDate.UseVisualStyleBackColor = false;
            this.BbtnEmpUpDate.Click += new System.EventHandler(this.BbtnEmpUpDate_Click);
            // 
            // btnEmpAdd
            // 
            this.btnEmpAdd.BackColor = System.Drawing.Color.Green;
            this.btnEmpAdd.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnEmpAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnEmpAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmpAdd.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEmpAdd.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnEmpAdd.ImageIndex = 6;
            this.btnEmpAdd.Location = new System.Drawing.Point(8, 12);
            this.btnEmpAdd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEmpAdd.Name = "btnEmpAdd";
            this.btnEmpAdd.Size = new System.Drawing.Size(108, 38);
            this.btnEmpAdd.TabIndex = 12;
            this.btnEmpAdd.Text = "Add";
            this.btnEmpAdd.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnEmpAdd.UseVisualStyleBackColor = false;
            this.btnEmpAdd.Click += new System.EventHandler(this.btnEmpAdd_Click);
            // 
            // btnEmpSearch
            // 
            this.btnEmpSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnEmpSearch.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnEmpSearch.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnEmpSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmpSearch.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnEmpSearch.ImageIndex = 5;
            this.btnEmpSearch.Location = new System.Drawing.Point(224, 33);
            this.btnEmpSearch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEmpSearch.Name = "btnEmpSearch";
            this.btnEmpSearch.Size = new System.Drawing.Size(40, 38);
            this.btnEmpSearch.TabIndex = 11;
            this.btnEmpSearch.UseVisualStyleBackColor = false;
            this.btnEmpSearch.Click += new System.EventHandler(this.btnEmpSearch_Click);
            // 
            // txtEmpSearch
            // 
            this.txtEmpSearch.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmpSearch.ForeColor = System.Drawing.Color.Gray;
            this.txtEmpSearch.Location = new System.Drawing.Point(21, 39);
            this.txtEmpSearch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtEmpSearch.Name = "txtEmpSearch";
            this.txtEmpSearch.Size = new System.Drawing.Size(197, 28);
            this.txtEmpSearch.TabIndex = 0;
            this.txtEmpSearch.Text = "Search by Name or ID...";
            this.txtEmpSearch.TextChanged += new System.EventHandler(this.txtEmpSearch_TextChanged);
            this.txtEmpSearch.Enter += new System.EventHandler(this.txtEmpSearch_Enter);
            this.txtEmpSearch.Leave += new System.EventHandler(this.txtEmpSearch_Leave);
            // 
            // plEmpAdd
            // 
            this.plEmpAdd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.plEmpAdd.Controls.Add(this.rbtnFemale);
            this.plEmpAdd.Controls.Add(this.rbtnMale);
            this.plEmpAdd.Controls.Add(this.txtAddEmail);
            this.plEmpAdd.Controls.Add(this.label14);
            this.plEmpAdd.Controls.Add(this.txtAddCCCD);
            this.plEmpAdd.Controls.Add(this.label7);
            this.plEmpAdd.Controls.Add(this.cbAddIsAdmin);
            this.plEmpAdd.Controls.Add(this.txtAddPassword);
            this.plEmpAdd.Controls.Add(this.label3);
            this.plEmpAdd.Controls.Add(this.txtAddUserName);
            this.plEmpAdd.Controls.Add(this.label4);
            this.plEmpAdd.Controls.Add(this.dtpAddDOB);
            this.plEmpAdd.Controls.Add(this.btnAddCancel);
            this.plEmpAdd.Controls.Add(this.cbbAddDepartment);
            this.plEmpAdd.Controls.Add(this.cbbAddPosition);
            this.plEmpAdd.Controls.Add(this.btnAddSave);
            this.plEmpAdd.Controls.Add(this.label8);
            this.plEmpAdd.Controls.Add(this.label9);
            this.plEmpAdd.Controls.Add(this.txtAddPhone);
            this.plEmpAdd.Controls.Add(this.label10);
            this.plEmpAdd.Controls.Add(this.txtAddAddress);
            this.plEmpAdd.Controls.Add(this.label11);
            this.plEmpAdd.Controls.Add(this.label12);
            this.plEmpAdd.Controls.Add(this.txtAddFullName);
            this.plEmpAdd.Controls.Add(this.label13);
            this.plEmpAdd.Controls.Add(this.label2);
            this.plEmpAdd.Location = new System.Drawing.Point(16, 143);
            this.plEmpAdd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.plEmpAdd.Name = "plEmpAdd";
            this.plEmpAdd.Size = new System.Drawing.Size(767, 353);
            this.plEmpAdd.TabIndex = 2;
            this.plEmpAdd.Visible = false;
            // 
            // rbtnFemale
            // 
            this.rbtnFemale.AutoSize = true;
            this.rbtnFemale.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnFemale.Location = new System.Drawing.Point(279, 271);
            this.rbtnFemale.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rbtnFemale.Name = "rbtnFemale";
            this.rbtnFemale.Size = new System.Drawing.Size(85, 25);
            this.rbtnFemale.TabIndex = 67;
            this.rbtnFemale.Text = "Female";
            this.rbtnFemale.UseVisualStyleBackColor = true;
            // 
            // rbtnMale
            // 
            this.rbtnMale.AutoSize = true;
            this.rbtnMale.Checked = true;
            this.rbtnMale.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnMale.Location = new System.Drawing.Point(176, 271);
            this.rbtnMale.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rbtnMale.Name = "rbtnMale";
            this.rbtnMale.Size = new System.Drawing.Size(66, 25);
            this.rbtnMale.TabIndex = 66;
            this.rbtnMale.TabStop = true;
            this.rbtnMale.Text = "Male";
            this.rbtnMale.UseVisualStyleBackColor = true;
            // 
            // txtAddEmail
            // 
            this.txtAddEmail.Font = new System.Drawing.Font("Tahoma", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddEmail.Location = new System.Drawing.Point(524, 231);
            this.txtAddEmail.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtAddEmail.Name = "txtAddEmail";
            this.txtAddEmail.Size = new System.Drawing.Size(191, 29);
            this.txtAddEmail.TabIndex = 64;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(400, 238);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(57, 21);
            this.label14.TabIndex = 65;
            this.label14.Text = "Email:";
            // 
            // txtAddCCCD
            // 
            this.txtAddCCCD.Font = new System.Drawing.Font("Tahoma", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddCCCD.Location = new System.Drawing.Point(176, 228);
            this.txtAddCCCD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtAddCCCD.Name = "txtAddCCCD";
            this.txtAddCCCD.Size = new System.Drawing.Size(191, 29);
            this.txtAddCCCD.TabIndex = 62;
            this.txtAddCCCD.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAddCCCD_KeyDown);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(53, 234);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(58, 21);
            this.label7.TabIndex = 63;
            this.label7.Text = "CCCD:";
            // 
            // cbAddIsAdmin
            // 
            this.cbAddIsAdmin.AutoSize = true;
            this.cbAddIsAdmin.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbAddIsAdmin.Location = new System.Drawing.Point(404, 272);
            this.cbAddIsAdmin.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbAddIsAdmin.Name = "cbAddIsAdmin";
            this.cbAddIsAdmin.Size = new System.Drawing.Size(79, 25);
            this.cbAddIsAdmin.TabIndex = 61;
            this.cbAddIsAdmin.Text = "Admin";
            this.cbAddIsAdmin.UseVisualStyleBackColor = true;
            // 
            // txtAddPassword
            // 
            this.txtAddPassword.Font = new System.Drawing.Font("Tahoma", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddPassword.Location = new System.Drawing.Point(176, 114);
            this.txtAddPassword.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtAddPassword.Name = "txtAddPassword";
            this.txtAddPassword.Size = new System.Drawing.Size(191, 29);
            this.txtAddPassword.TabIndex = 58;
            this.txtAddPassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAddPassword_KeyDown);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(53, 121);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 21);
            this.label3.TabIndex = 60;
            this.label3.Text = "Password:";
            // 
            // txtAddUserName
            // 
            this.txtAddUserName.Font = new System.Drawing.Font("Tahoma", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddUserName.Location = new System.Drawing.Point(176, 78);
            this.txtAddUserName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtAddUserName.Name = "txtAddUserName";
            this.txtAddUserName.Size = new System.Drawing.Size(191, 29);
            this.txtAddUserName.TabIndex = 57;
            this.txtAddUserName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAddUserName_KeyDown);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(53, 85);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(96, 21);
            this.label4.TabIndex = 59;
            this.label4.Text = "User name:";
            // 
            // dtpAddDOB
            // 
            this.dtpAddDOB.Font = new System.Drawing.Font("Tahoma", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpAddDOB.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpAddDOB.Location = new System.Drawing.Point(176, 186);
            this.dtpAddDOB.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpAddDOB.Name = "dtpAddDOB";
            this.dtpAddDOB.Size = new System.Drawing.Size(191, 29);
            this.dtpAddDOB.TabIndex = 43;
            this.dtpAddDOB.Value = new System.DateTime(2026, 4, 7, 23, 19, 53, 0);
            this.dtpAddDOB.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtpAddDOB_KeyDown);
            // 
            // btnAddCancel
            // 
            this.btnAddCancel.BackColor = System.Drawing.Color.Gray;
            this.btnAddCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddCancel.FlatAppearance.BorderSize = 0;
            this.btnAddCancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnAddCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnAddCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddCancel.Font = new System.Drawing.Font("Arial", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddCancel.Location = new System.Drawing.Point(29, 299);
            this.btnAddCancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAddCancel.Name = "btnAddCancel";
            this.btnAddCancel.Size = new System.Drawing.Size(123, 38);
            this.btnAddCancel.TabIndex = 56;
            this.btnAddCancel.Text = "CANCEL";
            this.btnAddCancel.UseVisualStyleBackColor = false;
            this.btnAddCancel.Click += new System.EventHandler(this.btnAddCancel_Click);
            // 
            // cbbAddDepartment
            // 
            this.cbbAddDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbAddDepartment.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cbbAddDepartment.Font = new System.Drawing.Font("Tahoma", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbbAddDepartment.FormattingEnabled = true;
            this.cbbAddDepartment.Location = new System.Drawing.Point(524, 186);
            this.cbbAddDepartment.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbbAddDepartment.Name = "cbbAddDepartment";
            this.cbbAddDepartment.Size = new System.Drawing.Size(191, 30);
            this.cbbAddDepartment.TabIndex = 48;
            this.cbbAddDepartment.SelectedIndexChanged += new System.EventHandler(this.cbbAddDepartment_SelectedIndexChanged);
            this.cbbAddDepartment.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cbbAddDepartment_KeyDown);
            // 
            // cbbAddPosition
            // 
            this.cbbAddPosition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbAddPosition.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cbbAddPosition.Font = new System.Drawing.Font("Tahoma", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbbAddPosition.FormattingEnabled = true;
            this.cbbAddPosition.Location = new System.Drawing.Point(524, 150);
            this.cbbAddPosition.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbbAddPosition.Name = "cbbAddPosition";
            this.cbbAddPosition.Size = new System.Drawing.Size(191, 30);
            this.cbbAddPosition.TabIndex = 47;
            this.cbbAddPosition.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cbbAddPosition_KeyDown);
            // 
            // btnAddSave
            // 
            this.btnAddSave.BackColor = System.Drawing.Color.Green;
            this.btnAddSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddSave.FlatAppearance.BorderSize = 0;
            this.btnAddSave.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnAddSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnAddSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddSave.Font = new System.Drawing.Font("Arial", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddSave.Location = new System.Drawing.Point(616, 299);
            this.btnAddSave.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAddSave.Name = "btnAddSave";
            this.btnAddSave.Size = new System.Drawing.Size(123, 38);
            this.btnAddSave.TabIndex = 55;
            this.btnAddSave.Text = "SAVE";
            this.btnAddSave.UseVisualStyleBackColor = false;
            this.btnAddSave.Click += new System.EventHandler(this.btnAddSave_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(400, 192);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(105, 21);
            this.label8.TabIndex = 54;
            this.label8.Text = "Department:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(400, 156);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(74, 21);
            this.label9.TabIndex = 53;
            this.label9.Text = "Position:";
            // 
            // txtAddPhone
            // 
            this.txtAddPhone.Font = new System.Drawing.Font("Tahoma", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddPhone.Location = new System.Drawing.Point(524, 114);
            this.txtAddPhone.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtAddPhone.Name = "txtAddPhone";
            this.txtAddPhone.Size = new System.Drawing.Size(191, 29);
            this.txtAddPhone.TabIndex = 45;
            this.txtAddPhone.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAddPhone_KeyDown);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(400, 121);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(61, 21);
            this.label10.TabIndex = 52;
            this.label10.Text = "Phone:";
            // 
            // txtAddAddress
            // 
            this.txtAddAddress.Font = new System.Drawing.Font("Tahoma", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddAddress.Location = new System.Drawing.Point(524, 78);
            this.txtAddAddress.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtAddAddress.Name = "txtAddAddress";
            this.txtAddAddress.Size = new System.Drawing.Size(191, 29);
            this.txtAddAddress.TabIndex = 44;
            this.txtAddAddress.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAddAddress_KeyDown);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(400, 85);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(76, 21);
            this.label11.TabIndex = 51;
            this.label11.Text = "Address:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(53, 192);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(110, 21);
            this.label12.TabIndex = 50;
            this.label12.Text = "Date of birth:";
            // 
            // txtAddFullName
            // 
            this.txtAddFullName.Font = new System.Drawing.Font("Tahoma", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddFullName.Location = new System.Drawing.Point(176, 150);
            this.txtAddFullName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtAddFullName.Name = "txtAddFullName";
            this.txtAddFullName.Size = new System.Drawing.Size(191, 29);
            this.txtAddFullName.TabIndex = 42;
            this.txtAddFullName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAddFullName_KeyDown);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(53, 156);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(88, 21);
            this.label13.TabIndex = 49;
            this.label13.Text = "Full name:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(261, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(236, 29);
            this.label2.TabIndex = 46;
            this.label2.Text = "Add New Employee";
            // 
            // dgvEmp
            // 
            this.dgvEmp.AllowUserToAddRows = false;
            this.dgvEmp.AllowUserToDeleteRows = false;
            this.dgvEmp.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEmp.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.EmpID,
            this.FullName,
            this.DOB,
            this.Address,
            this.Phone,
            this.DepartmentName,
            this.PositionName,
            this.Sex,
            this.Email,
            this.CCCD});
            this.dgvEmp.Location = new System.Drawing.Point(16, 143);
            this.dgvEmp.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvEmp.MultiSelect = false;
            this.dgvEmp.Name = "dgvEmp";
            this.dgvEmp.ReadOnly = true;
            this.dgvEmp.RowHeadersVisible = false;
            this.dgvEmp.RowHeadersWidth = 82;
            this.dgvEmp.RowTemplate.Height = 33;
            this.dgvEmp.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmp.Size = new System.Drawing.Size(767, 353);
            this.dgvEmp.TabIndex = 1;
            this.dgvEmp.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEmp_CellContentClick);
            this.dgvEmp.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvEmp_CellFormatting);
            // 
            // plEmpUpdate
            // 
            this.plEmpUpdate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.plEmpUpdate.Controls.Add(this.lblUpdEmpID);
            this.plEmpUpdate.Controls.Add(this.rbtnUpdFemale);
            this.plEmpUpdate.Controls.Add(this.rbtnUpdMale);
            this.plEmpUpdate.Controls.Add(this.txtUpdEmail);
            this.plEmpUpdate.Controls.Add(this.label15);
            this.plEmpUpdate.Controls.Add(this.txtUpdCCCD);
            this.plEmpUpdate.Controls.Add(this.label16);
            this.plEmpUpdate.Controls.Add(this.cbUpdIsAdmin);
            this.plEmpUpdate.Controls.Add(this.txtUpdPassword);
            this.plEmpUpdate.Controls.Add(this.label17);
            this.plEmpUpdate.Controls.Add(this.txtUpdUserName);
            this.plEmpUpdate.Controls.Add(this.label18);
            this.plEmpUpdate.Controls.Add(this.dtpUpdDOB);
            this.plEmpUpdate.Controls.Add(this.cbbUpdDepartment);
            this.plEmpUpdate.Controls.Add(this.cbbUpdPosition);
            this.plEmpUpdate.Controls.Add(this.label19);
            this.plEmpUpdate.Controls.Add(this.label20);
            this.plEmpUpdate.Controls.Add(this.txtUpdPhone);
            this.plEmpUpdate.Controls.Add(this.label21);
            this.plEmpUpdate.Controls.Add(this.txtUpdAddress);
            this.plEmpUpdate.Controls.Add(this.label22);
            this.plEmpUpdate.Controls.Add(this.label23);
            this.plEmpUpdate.Controls.Add(this.txtUpdFullName);
            this.plEmpUpdate.Controls.Add(this.label24);
            this.plEmpUpdate.Controls.Add(this.btnUpdCancel);
            this.plEmpUpdate.Controls.Add(this.btnUpdSave);
            this.plEmpUpdate.Controls.Add(this.label25);
            this.plEmpUpdate.Location = new System.Drawing.Point(16, 143);
            this.plEmpUpdate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.plEmpUpdate.Name = "plEmpUpdate";
            this.plEmpUpdate.Size = new System.Drawing.Size(767, 353);
            this.plEmpUpdate.TabIndex = 68;
            this.plEmpUpdate.Visible = false;
            // 
            // lblUpdEmpID
            // 
            this.lblUpdEmpID.AutoSize = true;
            this.lblUpdEmpID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.lblUpdEmpID.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblUpdEmpID.Font = new System.Drawing.Font("Arial", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUpdEmpID.Location = new System.Drawing.Point(55, 15);
            this.lblUpdEmpID.Name = "lblUpdEmpID";
            this.lblUpdEmpID.Size = new System.Drawing.Size(89, 29);
            this.lblUpdEmpID.TabIndex = 91;
            this.lblUpdEmpID.Text = "EmpID";
            // 
            // rbtnUpdFemale
            // 
            this.rbtnUpdFemale.AutoSize = true;
            this.rbtnUpdFemale.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnUpdFemale.Location = new System.Drawing.Point(279, 260);
            this.rbtnUpdFemale.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rbtnUpdFemale.Name = "rbtnUpdFemale";
            this.rbtnUpdFemale.Size = new System.Drawing.Size(85, 25);
            this.rbtnUpdFemale.TabIndex = 90;
            this.rbtnUpdFemale.Text = "Female";
            this.rbtnUpdFemale.UseVisualStyleBackColor = true;
            // 
            // rbtnUpdMale
            // 
            this.rbtnUpdMale.AutoSize = true;
            this.rbtnUpdMale.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnUpdMale.Location = new System.Drawing.Point(176, 260);
            this.rbtnUpdMale.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rbtnUpdMale.Name = "rbtnUpdMale";
            this.rbtnUpdMale.Size = new System.Drawing.Size(66, 25);
            this.rbtnUpdMale.TabIndex = 89;
            this.rbtnUpdMale.Text = "Male";
            this.rbtnUpdMale.UseVisualStyleBackColor = true;
            // 
            // txtUpdEmail
            // 
            this.txtUpdEmail.Font = new System.Drawing.Font("Tahoma", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUpdEmail.Location = new System.Drawing.Point(524, 219);
            this.txtUpdEmail.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtUpdEmail.Name = "txtUpdEmail";
            this.txtUpdEmail.Size = new System.Drawing.Size(191, 29);
            this.txtUpdEmail.TabIndex = 87;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(400, 226);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(57, 21);
            this.label15.TabIndex = 88;
            this.label15.Text = "Email:";
            // 
            // txtUpdCCCD
            // 
            this.txtUpdCCCD.Font = new System.Drawing.Font("Tahoma", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUpdCCCD.Location = new System.Drawing.Point(176, 217);
            this.txtUpdCCCD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtUpdCCCD.Name = "txtUpdCCCD";
            this.txtUpdCCCD.Size = new System.Drawing.Size(191, 29);
            this.txtUpdCCCD.TabIndex = 85;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(53, 223);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(58, 21);
            this.label16.TabIndex = 86;
            this.label16.Text = "CCCD:";
            // 
            // cbUpdIsAdmin
            // 
            this.cbUpdIsAdmin.AutoSize = true;
            this.cbUpdIsAdmin.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbUpdIsAdmin.Location = new System.Drawing.Point(404, 261);
            this.cbUpdIsAdmin.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbUpdIsAdmin.Name = "cbUpdIsAdmin";
            this.cbUpdIsAdmin.Size = new System.Drawing.Size(79, 25);
            this.cbUpdIsAdmin.TabIndex = 84;
            this.cbUpdIsAdmin.Text = "Admin";
            this.cbUpdIsAdmin.UseVisualStyleBackColor = true;
            // 
            // txtUpdPassword
            // 
            this.txtUpdPassword.Font = new System.Drawing.Font("Tahoma", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUpdPassword.Location = new System.Drawing.Point(176, 102);
            this.txtUpdPassword.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtUpdPassword.Name = "txtUpdPassword";
            this.txtUpdPassword.Size = new System.Drawing.Size(191, 29);
            this.txtUpdPassword.TabIndex = 81;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(53, 108);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(87, 21);
            this.label17.TabIndex = 83;
            this.label17.Text = "Password:";
            // 
            // txtUpdUserName
            // 
            this.txtUpdUserName.Font = new System.Drawing.Font("Tahoma", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUpdUserName.Location = new System.Drawing.Point(176, 66);
            this.txtUpdUserName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtUpdUserName.Name = "txtUpdUserName";
            this.txtUpdUserName.ReadOnly = true;
            this.txtUpdUserName.Size = new System.Drawing.Size(191, 29);
            this.txtUpdUserName.TabIndex = 0;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(53, 73);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(96, 21);
            this.label18.TabIndex = 82;
            this.label18.Text = "User name:";
            // 
            // dtpUpdDOB
            // 
            this.dtpUpdDOB.Font = new System.Drawing.Font("Tahoma", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpUpdDOB.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpUpdDOB.Location = new System.Drawing.Point(176, 174);
            this.dtpUpdDOB.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpUpdDOB.Name = "dtpUpdDOB";
            this.dtpUpdDOB.Size = new System.Drawing.Size(191, 29);
            this.dtpUpdDOB.TabIndex = 69;
            this.dtpUpdDOB.Value = new System.DateTime(2026, 4, 7, 23, 19, 53, 0);
            // 
            // cbbUpdDepartment
            // 
            this.cbbUpdDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbUpdDepartment.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cbbUpdDepartment.Font = new System.Drawing.Font("Tahoma", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbbUpdDepartment.FormattingEnabled = true;
            this.cbbUpdDepartment.Location = new System.Drawing.Point(524, 174);
            this.cbbUpdDepartment.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbbUpdDepartment.Name = "cbbUpdDepartment";
            this.cbbUpdDepartment.Size = new System.Drawing.Size(191, 30);
            this.cbbUpdDepartment.TabIndex = 73;
            // 
            // cbbUpdPosition
            // 
            this.cbbUpdPosition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbUpdPosition.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cbbUpdPosition.Font = new System.Drawing.Font("Tahoma", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbbUpdPosition.FormattingEnabled = true;
            this.cbbUpdPosition.Location = new System.Drawing.Point(524, 138);
            this.cbbUpdPosition.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbbUpdPosition.Name = "cbbUpdPosition";
            this.cbbUpdPosition.Size = new System.Drawing.Size(191, 30);
            this.cbbUpdPosition.TabIndex = 72;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(400, 181);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(105, 21);
            this.label19.TabIndex = 79;
            this.label19.Text = "Department:";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(400, 145);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(74, 21);
            this.label20.TabIndex = 78;
            this.label20.Text = "Position:";
            // 
            // txtUpdPhone
            // 
            this.txtUpdPhone.Font = new System.Drawing.Font("Tahoma", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUpdPhone.Location = new System.Drawing.Point(524, 102);
            this.txtUpdPhone.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtUpdPhone.Name = "txtUpdPhone";
            this.txtUpdPhone.Size = new System.Drawing.Size(191, 29);
            this.txtUpdPhone.TabIndex = 71;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(400, 108);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(61, 21);
            this.label21.TabIndex = 77;
            this.label21.Text = "Phone:";
            // 
            // txtUpdAddress
            // 
            this.txtUpdAddress.Font = new System.Drawing.Font("Tahoma", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUpdAddress.Location = new System.Drawing.Point(524, 66);
            this.txtUpdAddress.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtUpdAddress.Name = "txtUpdAddress";
            this.txtUpdAddress.Size = new System.Drawing.Size(191, 29);
            this.txtUpdAddress.TabIndex = 70;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(400, 73);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(76, 21);
            this.label22.TabIndex = 76;
            this.label22.Text = "Address:";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.Location = new System.Drawing.Point(53, 181);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(110, 21);
            this.label23.TabIndex = 75;
            this.label23.Text = "Date of birth:";
            // 
            // txtUpdFullName
            // 
            this.txtUpdFullName.Font = new System.Drawing.Font("Tahoma", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUpdFullName.Location = new System.Drawing.Point(176, 138);
            this.txtUpdFullName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtUpdFullName.Name = "txtUpdFullName";
            this.txtUpdFullName.Size = new System.Drawing.Size(191, 29);
            this.txtUpdFullName.TabIndex = 68;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(53, 145);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(88, 21);
            this.label24.TabIndex = 74;
            this.label24.Text = "Full name:";
            // 
            // btnUpdCancel
            // 
            this.btnUpdCancel.BackColor = System.Drawing.Color.Gray;
            this.btnUpdCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdCancel.FlatAppearance.BorderSize = 0;
            this.btnUpdCancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnUpdCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnUpdCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdCancel.Font = new System.Drawing.Font("Arial", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdCancel.Location = new System.Drawing.Point(29, 299);
            this.btnUpdCancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnUpdCancel.Name = "btnUpdCancel";
            this.btnUpdCancel.Size = new System.Drawing.Size(123, 38);
            this.btnUpdCancel.TabIndex = 56;
            this.btnUpdCancel.Text = "CANCEL";
            this.btnUpdCancel.UseVisualStyleBackColor = false;
            this.btnUpdCancel.Click += new System.EventHandler(this.btnUpdCancel_Click);
            // 
            // btnUpdSave
            // 
            this.btnUpdSave.BackColor = System.Drawing.Color.Green;
            this.btnUpdSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdSave.FlatAppearance.BorderSize = 0;
            this.btnUpdSave.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnUpdSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnUpdSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdSave.Font = new System.Drawing.Font("Arial", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdSave.Location = new System.Drawing.Point(616, 299);
            this.btnUpdSave.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnUpdSave.Name = "btnUpdSave";
            this.btnUpdSave.Size = new System.Drawing.Size(123, 38);
            this.btnUpdSave.TabIndex = 55;
            this.btnUpdSave.Text = "SAVE";
            this.btnUpdSave.UseVisualStyleBackColor = false;
            this.btnUpdSave.Click += new System.EventHandler(this.btnUpdSave_Click);
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Arial", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.Location = new System.Drawing.Point(203, 15);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(351, 29);
            this.label25.TabIndex = 46;
            this.label25.Text = "Update employee information";
            // 
            // EmpID
            // 
            this.EmpID.DataPropertyName = "EmpID";
            this.EmpID.HeaderText = "ID";
            this.EmpID.MinimumWidth = 10;
            this.EmpID.Name = "EmpID";
            this.EmpID.ReadOnly = true;
            this.EmpID.Width = 35;
            // 
            // FullName
            // 
            this.FullName.DataPropertyName = "FullName";
            this.FullName.HeaderText = "Full Name";
            this.FullName.MinimumWidth = 10;
            this.FullName.Name = "FullName";
            this.FullName.ReadOnly = true;
            this.FullName.Width = 130;
            // 
            // DOB
            // 
            this.DOB.DataPropertyName = "DOB";
            this.DOB.HeaderText = "Date Of Birth";
            this.DOB.MinimumWidth = 10;
            this.DOB.Name = "DOB";
            this.DOB.ReadOnly = true;
            this.DOB.Width = 70;
            // 
            // Address
            // 
            this.Address.DataPropertyName = "Address";
            this.Address.HeaderText = "Address";
            this.Address.MinimumWidth = 10;
            this.Address.Name = "Address";
            this.Address.ReadOnly = true;
            this.Address.Width = 115;
            // 
            // Phone
            // 
            this.Phone.DataPropertyName = "Phone";
            this.Phone.HeaderText = "Number Phone";
            this.Phone.MinimumWidth = 10;
            this.Phone.Name = "Phone";
            this.Phone.ReadOnly = true;
            this.Phone.Width = 70;
            // 
            // DepartmentName
            // 
            this.DepartmentName.DataPropertyName = "DepartmentName";
            this.DepartmentName.HeaderText = "Department Name";
            this.DepartmentName.MinimumWidth = 10;
            this.DepartmentName.Name = "DepartmentName";
            this.DepartmentName.ReadOnly = true;
            this.DepartmentName.Width = 130;
            // 
            // PositionName
            // 
            this.PositionName.DataPropertyName = "PositionName";
            this.PositionName.HeaderText = "Position";
            this.PositionName.MinimumWidth = 10;
            this.PositionName.Name = "PositionName";
            this.PositionName.ReadOnly = true;
            this.PositionName.Width = 130;
            // 
            // Sex
            // 
            this.Sex.DataPropertyName = "Sex";
            this.Sex.HeaderText = "Sex";
            this.Sex.MinimumWidth = 10;
            this.Sex.Name = "Sex";
            this.Sex.ReadOnly = true;
            this.Sex.Width = 35;
            // 
            // Email
            // 
            this.Email.DataPropertyName = "Email";
            this.Email.HeaderText = "Email";
            this.Email.MinimumWidth = 10;
            this.Email.Name = "Email";
            this.Email.ReadOnly = true;
            this.Email.Width = 110;
            // 
            // CCCD
            // 
            this.CCCD.DataPropertyName = "CCCD";
            this.CCCD.HeaderText = "CCCD";
            this.CCCD.MinimumWidth = 10;
            this.CCCD.Name = "CCCD";
            this.CCCD.ReadOnly = true;
            this.CCCD.Width = 75;
            // 
            // ucEmployee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.plMainEmp);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "ucEmployee";
            this.Size = new System.Drawing.Size(800, 512);
            this.Load += new System.EventHandler(this.ucEmployee_Load);
            this.plMainEmp.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.plEmpButton.ResumeLayout(false);
            this.plEmpAdd.ResumeLayout(false);
            this.plEmpAdd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmp)).EndInit();
            this.plEmpUpdate.ResumeLayout(false);
            this.plEmpUpdate.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel plMainEmp;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Panel plEmpButton;
        private System.Windows.Forms.Button btnEmpDelete;
        private System.Windows.Forms.Button btnEmpRefresh;
        private System.Windows.Forms.Button BbtnEmpUpDate;
        private System.Windows.Forms.Button btnEmpAdd;
        private System.Windows.Forms.Button btnEmpSearch;
        private System.Windows.Forms.TextBox txtEmpSearch;
        private System.Windows.Forms.DataGridView dgvEmp;
        private System.Windows.Forms.Panel plEmpUpdate;
        private System.Windows.Forms.Label lblUpdEmpID;
        private System.Windows.Forms.RadioButton rbtnUpdFemale;
        private System.Windows.Forms.RadioButton rbtnUpdMale;
        private System.Windows.Forms.TextBox txtUpdEmail;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtUpdCCCD;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.CheckBox cbUpdIsAdmin;
        private System.Windows.Forms.TextBox txtUpdPassword;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtUpdUserName;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.DateTimePicker dtpUpdDOB;
        private System.Windows.Forms.ComboBox cbbUpdDepartment;
        private System.Windows.Forms.ComboBox cbbUpdPosition;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox txtUpdPhone;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox txtUpdAddress;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox txtUpdFullName;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Button btnUpdCancel;
        private System.Windows.Forms.Button btnUpdSave;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Panel plEmpAdd;
        private System.Windows.Forms.RadioButton rbtnFemale;
        private System.Windows.Forms.RadioButton rbtnMale;
        private System.Windows.Forms.TextBox txtAddEmail;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtAddCCCD;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.CheckBox cbAddIsAdmin;
        private System.Windows.Forms.TextBox txtAddPassword;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtAddUserName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpAddDOB;
        private System.Windows.Forms.Button btnAddCancel;
        private System.Windows.Forms.ComboBox cbbAddDepartment;
        private System.Windows.Forms.ComboBox cbbAddPosition;
        private System.Windows.Forms.Button btnAddSave;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtAddPhone;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtAddAddress;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtAddFullName;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridViewTextBoxColumn EmpID;
        private System.Windows.Forms.DataGridViewTextBoxColumn FullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn DOB;
        private System.Windows.Forms.DataGridViewTextBoxColumn Address;
        private System.Windows.Forms.DataGridViewTextBoxColumn Phone;
        private System.Windows.Forms.DataGridViewTextBoxColumn DepartmentName;
        private System.Windows.Forms.DataGridViewTextBoxColumn PositionName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Sex;
        private System.Windows.Forms.DataGridViewTextBoxColumn Email;
        private System.Windows.Forms.DataGridViewTextBoxColumn CCCD;
    }
}
