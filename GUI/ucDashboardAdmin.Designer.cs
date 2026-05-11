namespace GUI
{
    partial class ucDashboardAdmin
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            this.plMainDashAdmin = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.btnDasAdDelete = new System.Windows.Forms.Button();
            this.btnDasAdCreateNotify = new System.Windows.Forms.Button();
            this.charDasAd = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lbDasAdListAbsent = new System.Windows.Forms.ListBox();
            this.label32 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblDasAdPreToday = new System.Windows.Forms.Label();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.label28 = new System.Windows.Forms.Label();
            this.lblDasAdAttenRate = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblDasAdTotalEmp = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label27 = new System.Windows.Forms.Label();
            this.lblDasAdGender = new System.Windows.Forms.Label();
            this.plDasAdCreateNotify = new System.Windows.Forms.Panel();
            this.btnDasAdSave = new System.Windows.Forms.Button();
            this.btnDasAdCancel = new System.Windows.Forms.Button();
            this.label29 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.txtDasAdContent = new System.Windows.Forms.TextBox();
            this.txtDasAdTitle = new System.Windows.Forms.TextBox();
            this.flpDasAdNotify = new System.Windows.Forms.FlowLayoutPanel();
            this.plMainDashAdmin.SuspendLayout();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.charDasAd)).BeginInit();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.plDasAdCreateNotify.SuspendLayout();
            this.SuspendLayout();
            // 
            // plMainDashAdmin
            // 
            this.plMainDashAdmin.Controls.Add(this.panel5);
            this.plMainDashAdmin.Controls.Add(this.charDasAd);
            this.plMainDashAdmin.Controls.Add(this.panel4);
            this.plMainDashAdmin.Controls.Add(this.panel3);
            this.plMainDashAdmin.Controls.Add(this.panel2);
            this.plMainDashAdmin.Controls.Add(this.plDasAdCreateNotify);
            this.plMainDashAdmin.Controls.Add(this.flpDasAdNotify);
            this.plMainDashAdmin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plMainDashAdmin.Location = new System.Drawing.Point(0, 0);
            this.plMainDashAdmin.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.plMainDashAdmin.Name = "plMainDashAdmin";
            this.plMainDashAdmin.Size = new System.Drawing.Size(800, 512);
            this.plMainDashAdmin.TabIndex = 15;
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.btnDasAdDelete);
            this.panel5.Controls.Add(this.btnDasAdCreateNotify);
            this.panel5.Location = new System.Drawing.Point(403, 170);
            this.panel5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(353, 58);
            this.panel5.TabIndex = 11;
            // 
            // btnDasAdDelete
            // 
            this.btnDasAdDelete.BackColor = System.Drawing.Color.Red;
            this.btnDasAdDelete.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnDasAdDelete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnDasAdDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDasAdDelete.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDasAdDelete.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnDasAdDelete.ImageIndex = 9;
            this.btnDasAdDelete.Location = new System.Drawing.Point(184, 12);
            this.btnDasAdDelete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDasAdDelete.Name = "btnDasAdDelete";
            this.btnDasAdDelete.Size = new System.Drawing.Size(155, 38);
            this.btnDasAdDelete.TabIndex = 16;
            this.btnDasAdDelete.Text = "Delete";
            this.btnDasAdDelete.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDasAdDelete.UseVisualStyleBackColor = false;
            this.btnDasAdDelete.Click += new System.EventHandler(this.btnDasAdDelete_Click);
            // 
            // btnDasAdCreateNotify
            // 
            this.btnDasAdCreateNotify.BackColor = System.Drawing.Color.Green;
            this.btnDasAdCreateNotify.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnDasAdCreateNotify.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnDasAdCreateNotify.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDasAdCreateNotify.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDasAdCreateNotify.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnDasAdCreateNotify.ImageIndex = 6;
            this.btnDasAdCreateNotify.Location = new System.Drawing.Point(16, 12);
            this.btnDasAdCreateNotify.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDasAdCreateNotify.Name = "btnDasAdCreateNotify";
            this.btnDasAdCreateNotify.Size = new System.Drawing.Size(155, 38);
            this.btnDasAdCreateNotify.TabIndex = 13;
            this.btnDasAdCreateNotify.Text = "New";
            this.btnDasAdCreateNotify.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDasAdCreateNotify.UseVisualStyleBackColor = false;
            this.btnDasAdCreateNotify.Click += new System.EventHandler(this.btnDasAdCreateNotify_Click);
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
            this.panel4.Controls.Add(this.lbDasAdListAbsent);
            this.panel4.Controls.Add(this.label32);
            this.panel4.Location = new System.Drawing.Point(541, 23);
            this.panel4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(231, 121);
            this.panel4.TabIndex = 4;
            // 
            // lbDasAdListAbsent
            // 
            this.lbDasAdListAbsent.BackColor = System.Drawing.Color.Silver;
            this.lbDasAdListAbsent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbDasAdListAbsent.FormattingEnabled = true;
            this.lbDasAdListAbsent.ItemHeight = 16;
            this.lbDasAdListAbsent.Location = new System.Drawing.Point(0, 0);
            this.lbDasAdListAbsent.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lbDasAdListAbsent.Name = "lbDasAdListAbsent";
            this.lbDasAdListAbsent.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.lbDasAdListAbsent.Size = new System.Drawing.Size(229, 93);
            this.lbDasAdListAbsent.TabIndex = 2;
            this.lbDasAdListAbsent.SelectedIndexChanged += new System.EventHandler(this.lbDasAdListAbsent_SelectedIndexChanged);
            // 
            // label32
            // 
            this.label32.BackColor = System.Drawing.Color.Green;
            this.label32.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.label32.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label32.Location = new System.Drawing.Point(0, 93);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(229, 26);
            this.label32.TabIndex = 0;
            this.label32.Text = "List of absent employees";
            this.label32.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Silver;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.lblDasAdPreToday);
            this.panel3.Controls.Add(this.pictureBox3);
            this.panel3.Controls.Add(this.label28);
            this.panel3.Controls.Add(this.lblDasAdAttenRate);
            this.panel3.Location = new System.Drawing.Point(285, 23);
            this.panel3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(231, 121);
            this.panel3.TabIndex = 4;
            // 
            // lblDasAdPreToday
            // 
            this.lblDasAdPreToday.AutoSize = true;
            this.lblDasAdPreToday.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDasAdPreToday.ForeColor = System.Drawing.Color.Black;
            this.lblDasAdPreToday.Location = new System.Drawing.Point(99, 42);
            this.lblDasAdPreToday.Name = "lblDasAdPreToday";
            this.lblDasAdPreToday.Size = new System.Drawing.Size(32, 35);
            this.lblDasAdPreToday.TabIndex = 3;
            this.lblDasAdPreToday.Text = "2";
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
            this.label28.Size = new System.Drawing.Size(118, 21);
            this.label28.TabIndex = 1;
            this.label28.Text = "Present today:";
            // 
            // lblDasAdAttenRate
            // 
            this.lblDasAdAttenRate.BackColor = System.Drawing.Color.Green;
            this.lblDasAdAttenRate.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblDasAdAttenRate.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDasAdAttenRate.Location = new System.Drawing.Point(0, 93);
            this.lblDasAdAttenRate.Name = "lblDasAdAttenRate";
            this.lblDasAdAttenRate.Size = new System.Drawing.Size(229, 26);
            this.lblDasAdAttenRate.TabIndex = 0;
            this.lblDasAdAttenRate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Silver;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.lblDasAdTotalEmp);
            this.panel2.Controls.Add(this.pictureBox2);
            this.panel2.Controls.Add(this.label27);
            this.panel2.Controls.Add(this.lblDasAdGender);
            this.panel2.Location = new System.Drawing.Point(31, 23);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(231, 121);
            this.panel2.TabIndex = 0;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // lblDasAdTotalEmp
            // 
            this.lblDasAdTotalEmp.AutoSize = true;
            this.lblDasAdTotalEmp.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDasAdTotalEmp.ForeColor = System.Drawing.Color.Black;
            this.lblDasAdTotalEmp.Location = new System.Drawing.Point(99, 42);
            this.lblDasAdTotalEmp.Name = "lblDasAdTotalEmp";
            this.lblDasAdTotalEmp.Size = new System.Drawing.Size(32, 35);
            this.lblDasAdTotalEmp.TabIndex = 3;
            this.lblDasAdTotalEmp.Text = "2";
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
            this.label27.Size = new System.Drawing.Size(131, 21);
            this.label27.TabIndex = 1;
            this.label27.Text = "Total Employee:";
            // 
            // lblDasAdGender
            // 
            this.lblDasAdGender.BackColor = System.Drawing.Color.Green;
            this.lblDasAdGender.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblDasAdGender.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDasAdGender.Location = new System.Drawing.Point(0, 93);
            this.lblDasAdGender.Name = "lblDasAdGender";
            this.lblDasAdGender.Size = new System.Drawing.Size(229, 26);
            this.lblDasAdGender.TabIndex = 0;
            this.lblDasAdGender.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // plDasAdCreateNotify
            // 
            this.plDasAdCreateNotify.Controls.Add(this.btnDasAdSave);
            this.plDasAdCreateNotify.Controls.Add(this.btnDasAdCancel);
            this.plDasAdCreateNotify.Controls.Add(this.label29);
            this.plDasAdCreateNotify.Controls.Add(this.label26);
            this.plDasAdCreateNotify.Controls.Add(this.txtDasAdContent);
            this.plDasAdCreateNotify.Controls.Add(this.txtDasAdTitle);
            this.plDasAdCreateNotify.Location = new System.Drawing.Point(403, 239);
            this.plDasAdCreateNotify.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.plDasAdCreateNotify.Name = "plDasAdCreateNotify";
            this.plDasAdCreateNotify.Size = new System.Drawing.Size(352, 250);
            this.plDasAdCreateNotify.TabIndex = 8;
            this.plDasAdCreateNotify.Visible = false;
            // 
            // btnDasAdSave
            // 
            this.btnDasAdSave.BackColor = System.Drawing.Color.Green;
            this.btnDasAdSave.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnDasAdSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnDasAdSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDasAdSave.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDasAdSave.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnDasAdSave.Location = new System.Drawing.Point(248, 203);
            this.btnDasAdSave.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDasAdSave.Name = "btnDasAdSave";
            this.btnDasAdSave.Size = new System.Drawing.Size(88, 38);
            this.btnDasAdSave.TabIndex = 18;
            this.btnDasAdSave.Text = "Save";
            this.btnDasAdSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDasAdSave.UseVisualStyleBackColor = false;
            this.btnDasAdSave.Click += new System.EventHandler(this.btnDasAdSave_Click);
            // 
            // btnDasAdCancel
            // 
            this.btnDasAdCancel.BackColor = System.Drawing.Color.Gray;
            this.btnDasAdCancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnDasAdCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.btnDasAdCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDasAdCancel.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDasAdCancel.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnDasAdCancel.Location = new System.Drawing.Point(21, 203);
            this.btnDasAdCancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDasAdCancel.Name = "btnDasAdCancel";
            this.btnDasAdCancel.Size = new System.Drawing.Size(88, 38);
            this.btnDasAdCancel.TabIndex = 17;
            this.btnDasAdCancel.Text = "Cancel";
            this.btnDasAdCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDasAdCancel.UseVisualStyleBackColor = false;
            this.btnDasAdCancel.Click += new System.EventHandler(this.btnDasAdCancel_Click);
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label29.Location = new System.Drawing.Point(21, 47);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(72, 20);
            this.label29.TabIndex = 3;
            this.label29.Text = "Content:";
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.Location = new System.Drawing.Point(21, 17);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(58, 24);
            this.label26.TabIndex = 2;
            this.label26.Text = "Title:";
            // 
            // txtDasAdContent
            // 
            this.txtDasAdContent.Font = new System.Drawing.Font("Times New Roman", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDasAdContent.Location = new System.Drawing.Point(21, 70);
            this.txtDasAdContent.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtDasAdContent.Multiline = true;
            this.txtDasAdContent.Name = "txtDasAdContent";
            this.txtDasAdContent.Size = new System.Drawing.Size(316, 130);
            this.txtDasAdContent.TabIndex = 1;
            // 
            // txtDasAdTitle
            // 
            this.txtDasAdTitle.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDasAdTitle.Location = new System.Drawing.Point(104, 15);
            this.txtDasAdTitle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtDasAdTitle.Name = "txtDasAdTitle";
            this.txtDasAdTitle.Size = new System.Drawing.Size(233, 30);
            this.txtDasAdTitle.TabIndex = 0;
            // 
            // flpDasAdNotify
            // 
            this.flpDasAdNotify.AutoScroll = true;
            this.flpDasAdNotify.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpDasAdNotify.Location = new System.Drawing.Point(403, 239);
            this.flpDasAdNotify.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.flpDasAdNotify.Name = "flpDasAdNotify";
            this.flpDasAdNotify.Size = new System.Drawing.Size(352, 250);
            this.flpDasAdNotify.TabIndex = 13;
            this.flpDasAdNotify.WrapContents = false;
            // 
            // ucDashboardAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.plMainDashAdmin);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "ucDashboardAdmin";
            this.Size = new System.Drawing.Size(800, 512);
            this.Load += new System.EventHandler(this.ucDashboardAdmin_Load);
            this.plMainDashAdmin.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.charDasAd)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.plDasAdCreateNotify.ResumeLayout(false);
            this.plDasAdCreateNotify.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel plMainDashAdmin;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Button btnDasAdDelete;
        private System.Windows.Forms.Button btnDasAdCreateNotify;
        private System.Windows.Forms.DataVisualization.Charting.Chart charDasAd;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.ListBox lbDasAdListAbsent;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblDasAdPreToday;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Label lblDasAdAttenRate;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblDasAdTotalEmp;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label lblDasAdGender;
        private System.Windows.Forms.Panel plDasAdCreateNotify;
        private System.Windows.Forms.Button btnDasAdSave;
        private System.Windows.Forms.Button btnDasAdCancel;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.TextBox txtDasAdContent;
        private System.Windows.Forms.TextBox txtDasAdTitle;
        private System.Windows.Forms.FlowLayoutPanel flpDasAdNotify;
    }
}
