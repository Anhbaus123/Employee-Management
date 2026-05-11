namespace GUI
{
    partial class ucDashBoardStaff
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            this.plMainDashAdmin = new System.Windows.Forms.Panel();
            this.charDasAd = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panel4 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblGreeting = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnDasStAtt = new System.Windows.Forms.Button();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.label28 = new System.Windows.Forms.Label();
            this.lblDasStAtt = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblDasStMemberNumber = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label27 = new System.Windows.Forms.Label();
            this.lblDasStNameDepartment = new System.Windows.Forms.Label();
            this.flpDasAdNotify = new System.Windows.Forms.FlowLayoutPanel();
            this.tmrClock = new System.Windows.Forms.Timer(this.components);
            this.plMainDashAdmin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.charDasAd)).BeginInit();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // plMainDashAdmin
            // 
            this.plMainDashAdmin.Controls.Add(this.charDasAd);
            this.plMainDashAdmin.Controls.Add(this.panel4);
            this.plMainDashAdmin.Controls.Add(this.panel3);
            this.plMainDashAdmin.Controls.Add(this.panel2);
            this.plMainDashAdmin.Controls.Add(this.flpDasAdNotify);
            this.plMainDashAdmin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plMainDashAdmin.Location = new System.Drawing.Point(0, 0);
            this.plMainDashAdmin.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.plMainDashAdmin.Name = "plMainDashAdmin";
            this.plMainDashAdmin.Size = new System.Drawing.Size(800, 512);
            this.plMainDashAdmin.TabIndex = 16;
            // 
            // charDasAd
            // 
            chartArea1.AxisX.IsLabelAutoFit = false;
            chartArea1.AxisX.LabelStyle.Angle = -45;
            chartArea1.AxisX.MajorGrid.Enabled = false;
            chartArea1.AxisY.MajorGrid.Enabled = false;
            chartArea1.Name = "ChartArea1";
            this.charDasAd.ChartAreas.Add(chartArea1);
            this.charDasAd.Location = new System.Drawing.Point(31, 170);
            this.charDasAd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.charDasAd.Name = "charDasAd";
            series1.ChartArea = "ChartArea1";
            series1.IsValueShownAsLabel = true;
            series1.Name = "Nhân viên";
            series1.YValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Int32;
            this.charDasAd.Series.Add(series1);
            this.charDasAd.Size = new System.Drawing.Size(353, 320);
            this.charDasAd.TabIndex = 5;
            title1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            title1.Name = "ttName";
            title1.Text = "STAFF STRUCTURE BY DEPARTMENT";
            this.charDasAd.Titles.Add(title1);
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Silver;
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel4.Controls.Add(this.pictureBox1);
            this.panel4.Controls.Add(this.lblDate);
            this.panel4.Controls.Add(this.lblTime);
            this.panel4.Controls.Add(this.lblGreeting);
            this.panel4.Location = new System.Drawing.Point(541, 23);
            this.panel4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(231, 121);
            this.panel4.TabIndex = 4;
            this.panel4.Paint += new System.Windows.Forms.PaintEventHandler(this.panel4_Paint);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = global::GUI.Properties.Resources.Clock;
            this.pictureBox1.Location = new System.Drawing.Point(16, 15);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(53, 52);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI Symbol", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDate.Location = new System.Drawing.Point(19, 69);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(55, 23);
            this.lblDate.TabIndex = 2;
            this.lblDate.Text = "label1";
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Font = new System.Drawing.Font("Segoe UI Symbol", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTime.Location = new System.Drawing.Point(80, 11);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(97, 41);
            this.lblTime.TabIndex = 1;
            this.lblTime.Text = "label1";
            // 
            // lblGreeting
            // 
            this.lblGreeting.BackColor = System.Drawing.Color.Green;
            this.lblGreeting.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblGreeting.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGreeting.Location = new System.Drawing.Point(0, 93);
            this.lblGreeting.Name = "lblGreeting";
            this.lblGreeting.Size = new System.Drawing.Size(229, 26);
            this.lblGreeting.TabIndex = 0;
            this.lblGreeting.Text = "List of absent employees";
            this.lblGreeting.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Silver;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.btnDasStAtt);
            this.panel3.Controls.Add(this.pictureBox3);
            this.panel3.Controls.Add(this.label28);
            this.panel3.Controls.Add(this.lblDasStAtt);
            this.panel3.Location = new System.Drawing.Point(285, 23);
            this.panel3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(231, 121);
            this.panel3.TabIndex = 4;
            // 
            // btnDasStAtt
            // 
            this.btnDasStAtt.BackColor = System.Drawing.Color.Red;
            this.btnDasStAtt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDasStAtt.Location = new System.Drawing.Point(88, 42);
            this.btnDasStAtt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDasStAtt.Name = "btnDasStAtt";
            this.btnDasStAtt.Size = new System.Drawing.Size(91, 41);
            this.btnDasStAtt.TabIndex = 3;
            this.btnDasStAtt.Text = "X";
            this.btnDasStAtt.UseVisualStyleBackColor = false;
            this.btnDasStAtt.Click += new System.EventHandler(this.btnDasStAtt_Click);
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox3.Image = global::GUI.Properties.Resources.Attendance;
            this.pictureBox3.Location = new System.Drawing.Point(15, 15);
            this.pictureBox3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(53, 52);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 2;
            this.pictureBox3.TabStop = false;
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.Location = new System.Drawing.Point(72, 11);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(95, 21);
            this.label28.TabIndex = 1;
            this.label28.Text = "Attendance";
            // 
            // lblDasStAtt
            // 
            this.lblDasStAtt.BackColor = System.Drawing.Color.Green;
            this.lblDasStAtt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblDasStAtt.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDasStAtt.Location = new System.Drawing.Point(0, 93);
            this.lblDasStAtt.Name = "lblDasStAtt";
            this.lblDasStAtt.Size = new System.Drawing.Size(229, 26);
            this.lblDasStAtt.TabIndex = 0;
            this.lblDasStAtt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Silver;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.lblDasStMemberNumber);
            this.panel2.Controls.Add(this.pictureBox2);
            this.panel2.Controls.Add(this.label27);
            this.panel2.Controls.Add(this.lblDasStNameDepartment);
            this.panel2.Location = new System.Drawing.Point(31, 23);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(231, 121);
            this.panel2.TabIndex = 0;
            // 
            // lblDasStMemberNumber
            // 
            this.lblDasStMemberNumber.AutoSize = true;
            this.lblDasStMemberNumber.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDasStMemberNumber.ForeColor = System.Drawing.Color.Black;
            this.lblDasStMemberNumber.Location = new System.Drawing.Point(99, 42);
            this.lblDasStMemberNumber.Name = "lblDasStMemberNumber";
            this.lblDasStMemberNumber.Size = new System.Drawing.Size(32, 35);
            this.lblDasStMemberNumber.TabIndex = 3;
            this.lblDasStMemberNumber.Text = "2";
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = global::GUI.Properties.Resources.Management;
            this.pictureBox2.Location = new System.Drawing.Point(15, 15);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(53, 52);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 2;
            this.pictureBox2.TabStop = false;
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Font = new System.Drawing.Font("Tahoma", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label27.Location = new System.Drawing.Point(72, 11);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(137, 21);
            this.label27.TabIndex = 1;
            this.label27.Text = "Member number:";
            // 
            // lblDasStNameDepartment
            // 
            this.lblDasStNameDepartment.BackColor = System.Drawing.Color.Green;
            this.lblDasStNameDepartment.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblDasStNameDepartment.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDasStNameDepartment.Location = new System.Drawing.Point(0, 93);
            this.lblDasStNameDepartment.Name = "lblDasStNameDepartment";
            this.lblDasStNameDepartment.Size = new System.Drawing.Size(229, 26);
            this.lblDasStNameDepartment.TabIndex = 0;
            this.lblDasStNameDepartment.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flpDasAdNotify
            // 
            this.flpDasAdNotify.AutoScroll = true;
            this.flpDasAdNotify.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpDasAdNotify.Location = new System.Drawing.Point(419, 170);
            this.flpDasAdNotify.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.flpDasAdNotify.Name = "flpDasAdNotify";
            this.flpDasAdNotify.Size = new System.Drawing.Size(353, 320);
            this.flpDasAdNotify.TabIndex = 13;
            this.flpDasAdNotify.WrapContents = false;
            // 
            // tmrClock
            // 
            this.tmrClock.Enabled = true;
            this.tmrClock.Interval = 1000;
            this.tmrClock.Tick += new System.EventHandler(this.tmrClock_Tick);
            // 
            // ucDashBoardStaff
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.plMainDashAdmin);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "ucDashBoardStaff";
            this.Size = new System.Drawing.Size(800, 512);
            this.Load += new System.EventHandler(this.ucDashBoardStaff_Load);
            this.plMainDashAdmin.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.charDasAd)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel plMainDashAdmin;
        private System.Windows.Forms.DataVisualization.Charting.Chart charDasAd;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label lblGreeting;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Label lblDasStAtt;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblDasStMemberNumber;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label lblDasStNameDepartment;
        private System.Windows.Forms.FlowLayoutPanel flpDasAdNotify;
        private System.Windows.Forms.Button btnDasStAtt;
        private System.Windows.Forms.Timer tmrClock;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
