namespace GUI
{
    partial class Main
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.lblExit = new System.Windows.Forms.Label();
            this.plMainControl = new System.Windows.Forms.Panel();
            this.lblMainRole = new System.Windows.Forms.Label();
            this.lblMainNameUser = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnMainReport = new System.Windows.Forms.Button();
            this.imaBtn = new System.Windows.Forms.ImageList(this.components);
            this.btnMainSignOut = new System.Windows.Forms.Button();
            this.btnMainEmployee = new System.Windows.Forms.Button();
            this.btnMainSalary = new System.Windows.Forms.Button();
            this.btnMainDashBoard = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pbAvatar = new System.Windows.Forms.PictureBox();
            this.pnlContainer = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.plMainControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbAvatar)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(212)))));
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.lblExit);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 52);
            this.panel1.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(13, 16);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(326, 24);
            this.label6.TabIndex = 3;
            this.label6.Text = "Employee Management System";
            // 
            // lblExit
            // 
            this.lblExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblExit.Font = new System.Drawing.Font("Tahoma", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExit.ForeColor = System.Drawing.Color.White;
            this.lblExit.Location = new System.Drawing.Point(768, 16);
            this.lblExit.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblExit.Name = "lblExit";
            this.lblExit.Size = new System.Drawing.Size(18, 18);
            this.lblExit.TabIndex = 2;
            this.lblExit.Text = "X";
            this.lblExit.Click += new System.EventHandler(this.lblExit_Click);
            // 
            // plMainControl
            // 
            this.plMainControl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.plMainControl.Controls.Add(this.lblMainRole);
            this.plMainControl.Controls.Add(this.lblMainNameUser);
            this.plMainControl.Controls.Add(this.label5);
            this.plMainControl.Controls.Add(this.btnMainReport);
            this.plMainControl.Controls.Add(this.btnMainSignOut);
            this.plMainControl.Controls.Add(this.btnMainEmployee);
            this.plMainControl.Controls.Add(this.btnMainSalary);
            this.plMainControl.Controls.Add(this.btnMainDashBoard);
            this.plMainControl.Controls.Add(this.label1);
            this.plMainControl.Controls.Add(this.pbAvatar);
            this.plMainControl.Dock = System.Windows.Forms.DockStyle.Left;
            this.plMainControl.Location = new System.Drawing.Point(0, 52);
            this.plMainControl.Margin = new System.Windows.Forms.Padding(2);
            this.plMainControl.Name = "plMainControl";
            this.plMainControl.Size = new System.Drawing.Size(200, 416);
            this.plMainControl.TabIndex = 2;
            // 
            // lblMainRole
            // 
            this.lblMainRole.AutoSize = true;
            this.lblMainRole.Font = new System.Drawing.Font("Tahoma", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMainRole.ForeColor = System.Drawing.Color.White;
            this.lblMainRole.Location = new System.Drawing.Point(12, 163);
            this.lblMainRole.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMainRole.Name = "lblMainRole";
            this.lblMainRole.Size = new System.Drawing.Size(46, 23);
            this.lblMainRole.TabIndex = 13;
            this.lblMainRole.Text = "Role";
            // 
            // lblMainNameUser
            // 
            this.lblMainNameUser.AutoSize = true;
            this.lblMainNameUser.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMainNameUser.ForeColor = System.Drawing.Color.White;
            this.lblMainNameUser.Location = new System.Drawing.Point(12, 142);
            this.lblMainNameUser.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMainNameUser.Name = "lblMainNameUser";
            this.lblMainNameUser.Size = new System.Drawing.Size(97, 24);
            this.lblMainNameUser.TabIndex = 12;
            this.lblMainNameUser.Text = "Ten user";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(52, 376);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(83, 23);
            this.label5.TabIndex = 11;
            this.label5.Text = "Sign Out";
            // 
            // btnMainReport
            // 
            this.btnMainReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(63)))), ((int)(((byte)(84)))));
            this.btnMainReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMainReport.FlatAppearance.BorderSize = 0;
            this.btnMainReport.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnMainReport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnMainReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMainReport.Font = new System.Drawing.Font("Arial", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMainReport.ForeColor = System.Drawing.Color.White;
            this.btnMainReport.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMainReport.ImageIndex = 3;
            this.btnMainReport.ImageList = this.imaBtn;
            this.btnMainReport.Location = new System.Drawing.Point(12, 334);
            this.btnMainReport.Margin = new System.Windows.Forms.Padding(2);
            this.btnMainReport.Name = "btnMainReport";
            this.btnMainReport.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnMainReport.Size = new System.Drawing.Size(175, 31);
            this.btnMainReport.TabIndex = 9;
            this.btnMainReport.Text = "REPORT";
            this.btnMainReport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnMainReport.UseVisualStyleBackColor = false;
            this.btnMainReport.Click += new System.EventHandler(this.btnMainReport_Click);
            // 
            // imaBtn
            // 
            this.imaBtn.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imaBtn.ImageStream")));
            this.imaBtn.TransparentColor = System.Drawing.Color.Transparent;
            this.imaBtn.Images.SetKeyName(0, "Move Up_3.png");
            this.imaBtn.Images.SetKeyName(1, "Name Tag.png");
            this.imaBtn.Images.SetKeyName(2, "Receive Dollar.png");
            this.imaBtn.Images.SetKeyName(3, "Statistics Report.png");
            this.imaBtn.Images.SetKeyName(4, "Control Panel.png");
            this.imaBtn.Images.SetKeyName(5, "Search.png");
            this.imaBtn.Images.SetKeyName(6, "Add_1.png");
            this.imaBtn.Images.SetKeyName(7, "Available Updates.png");
            this.imaBtn.Images.SetKeyName(8, "Pencil.png");
            this.imaBtn.Images.SetKeyName(9, "Delete.png");
            // 
            // btnMainSignOut
            // 
            this.btnMainSignOut.FlatAppearance.BorderSize = 0;
            this.btnMainSignOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMainSignOut.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnMainSignOut.ImageIndex = 0;
            this.btnMainSignOut.ImageList = this.imaBtn;
            this.btnMainSignOut.Location = new System.Drawing.Point(12, 371);
            this.btnMainSignOut.Margin = new System.Windows.Forms.Padding(2);
            this.btnMainSignOut.Name = "btnMainSignOut";
            this.btnMainSignOut.Size = new System.Drawing.Size(30, 31);
            this.btnMainSignOut.TabIndex = 10;
            this.btnMainSignOut.UseVisualStyleBackColor = true;
            this.btnMainSignOut.Click += new System.EventHandler(this.btnMainSignOut_Click);
            // 
            // btnMainEmployee
            // 
            this.btnMainEmployee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(63)))), ((int)(((byte)(84)))));
            this.btnMainEmployee.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMainEmployee.FlatAppearance.BorderSize = 0;
            this.btnMainEmployee.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnMainEmployee.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnMainEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMainEmployee.Font = new System.Drawing.Font("Arial", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMainEmployee.ForeColor = System.Drawing.Color.White;
            this.btnMainEmployee.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMainEmployee.ImageIndex = 1;
            this.btnMainEmployee.ImageList = this.imaBtn;
            this.btnMainEmployee.Location = new System.Drawing.Point(12, 252);
            this.btnMainEmployee.Margin = new System.Windows.Forms.Padding(2);
            this.btnMainEmployee.Name = "btnMainEmployee";
            this.btnMainEmployee.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnMainEmployee.Size = new System.Drawing.Size(175, 31);
            this.btnMainEmployee.TabIndex = 8;
            this.btnMainEmployee.Text = "EMPLOYEE";
            this.btnMainEmployee.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnMainEmployee.UseVisualStyleBackColor = false;
            this.btnMainEmployee.Click += new System.EventHandler(this.btnMainEmployee_Click);
            // 
            // btnMainSalary
            // 
            this.btnMainSalary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(63)))), ((int)(((byte)(84)))));
            this.btnMainSalary.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMainSalary.FlatAppearance.BorderSize = 0;
            this.btnMainSalary.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnMainSalary.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnMainSalary.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMainSalary.Font = new System.Drawing.Font("Arial", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMainSalary.ForeColor = System.Drawing.Color.White;
            this.btnMainSalary.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMainSalary.ImageIndex = 2;
            this.btnMainSalary.ImageList = this.imaBtn;
            this.btnMainSalary.Location = new System.Drawing.Point(12, 293);
            this.btnMainSalary.Margin = new System.Windows.Forms.Padding(2);
            this.btnMainSalary.Name = "btnMainSalary";
            this.btnMainSalary.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnMainSalary.Size = new System.Drawing.Size(175, 31);
            this.btnMainSalary.TabIndex = 7;
            this.btnMainSalary.Text = "SALARY";
            this.btnMainSalary.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnMainSalary.UseVisualStyleBackColor = false;
            this.btnMainSalary.Click += new System.EventHandler(this.btnMainSalary_Click);
            // 
            // btnMainDashBoard
            // 
            this.btnMainDashBoard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(63)))), ((int)(((byte)(84)))));
            this.btnMainDashBoard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMainDashBoard.FlatAppearance.BorderSize = 0;
            this.btnMainDashBoard.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnMainDashBoard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnMainDashBoard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMainDashBoard.Font = new System.Drawing.Font("Arial", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMainDashBoard.ForeColor = System.Drawing.Color.White;
            this.btnMainDashBoard.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMainDashBoard.ImageIndex = 4;
            this.btnMainDashBoard.ImageList = this.imaBtn;
            this.btnMainDashBoard.Location = new System.Drawing.Point(12, 211);
            this.btnMainDashBoard.Margin = new System.Windows.Forms.Padding(2);
            this.btnMainDashBoard.Name = "btnMainDashBoard";
            this.btnMainDashBoard.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnMainDashBoard.Size = new System.Drawing.Size(175, 31);
            this.btnMainDashBoard.TabIndex = 6;
            this.btnMainDashBoard.Text = "DASH BOARD";
            this.btnMainDashBoard.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnMainDashBoard.UseVisualStyleBackColor = false;
            this.btnMainDashBoard.Click += new System.EventHandler(this.btnMainDashBoard_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(56, 116);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 24);
            this.label1.TabIndex = 5;
            this.label1.Text = "Welcome!";
            // 
            // pbAvatar
            // 
            this.pbAvatar.BackColor = System.Drawing.Color.Transparent;
            this.pbAvatar.Image = global::GUI.Properties.Resources.Manager;
            this.pbAvatar.Location = new System.Drawing.Point(55, 3);
            this.pbAvatar.Margin = new System.Windows.Forms.Padding(2);
            this.pbAvatar.Name = "pbAvatar";
            this.pbAvatar.Size = new System.Drawing.Size(100, 104);
            this.pbAvatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbAvatar.TabIndex = 4;
            this.pbAvatar.TabStop = false;
            this.pbAvatar.Click += new System.EventHandler(this.pbAvatar_Click);
            // 
            // pnlContainer
            // 
            this.pnlContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContainer.Location = new System.Drawing.Point(200, 52);
            this.pnlContainer.Margin = new System.Windows.Forms.Padding(2);
            this.pnlContainer.Name = "pnlContainer";
            this.pnlContainer.Size = new System.Drawing.Size(600, 416);
            this.pnlContainer.TabIndex = 3;
            this.pnlContainer.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlContainer_Paint);
            // 
            // Main
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(800, 468);
            this.Controls.Add(this.pnlContainer);
            this.Controls.Add(this.plMainControl);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Main";
            this.Text = "Main";
            this.Load += new System.EventHandler(this.Main_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.plMainControl.ResumeLayout(false);
            this.plMainControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbAvatar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblExit;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel plMainControl;
        private System.Windows.Forms.PictureBox pbAvatar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnMainDashBoard;
        private System.Windows.Forms.Button btnMainReport;
        private System.Windows.Forms.Button btnMainEmployee;
        private System.Windows.Forms.Button btnMainSalary;
        private System.Windows.Forms.Button btnMainSignOut;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblMainNameUser;
        private System.Windows.Forms.ImageList imaBtn;
        private System.Windows.Forms.Label lblMainRole;
        private System.Windows.Forms.Panel pnlContainer;
    }
}