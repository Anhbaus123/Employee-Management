namespace GUI
{
    partial class ucReport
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
            this.plMainReport = new System.Windows.Forms.Panel();
            this.btnLoad = new System.Windows.Forms.Button();
            this.txtYear = new System.Windows.Forms.TextBox();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.directoryEntry1 = new System.DirectoryServices.DirectoryEntry();
            this.label6 = new System.Windows.Forms.Label();
            this.lblMainRole = new System.Windows.Forms.Label();
            this.dataTable1TableAdapter1 = new GUI.dsIncomeTableAdapters.DataTable1TableAdapter();
            this.label1 = new System.Windows.Forms.Label();
            this.plMainReport.SuspendLayout();
            this.SuspendLayout();
            // 
            // plMainReport
            // 
            this.plMainReport.Controls.Add(this.label1);
            this.plMainReport.Controls.Add(this.lblMainRole);
            this.plMainReport.Controls.Add(this.label6);
            this.plMainReport.Controls.Add(this.btnLoad);
            this.plMainReport.Controls.Add(this.txtYear);
            this.plMainReport.Controls.Add(this.reportViewer1);
            this.plMainReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plMainReport.Location = new System.Drawing.Point(0, 0);
            this.plMainReport.Margin = new System.Windows.Forms.Padding(2);
            this.plMainReport.Name = "plMainReport";
            this.plMainReport.Size = new System.Drawing.Size(800, 512);
            this.plMainReport.TabIndex = 0;
            this.plMainReport.Paint += new System.Windows.Forms.PaintEventHandler(this.plMainReport_Paint);
            // 
            // btnLoad
            // 
            this.btnLoad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnLoad.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btnLoad.Location = new System.Drawing.Point(666, 78);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(100, 39);
            this.btnLoad.TabIndex = 2;
            this.btnLoad.Text = "LOAD";
            this.btnLoad.UseVisualStyleBackColor = false;
            this.btnLoad.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtYear
            // 
            this.txtYear.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.txtYear.Location = new System.Drawing.Point(560, 78);
            this.txtYear.Name = "txtYear";
            this.txtYear.Size = new System.Drawing.Size(100, 36);
            this.txtYear.TabIndex = 1;
            this.txtYear.Text = "2026";
            this.txtYear.TextChanged += new System.EventHandler(this.txtYear_TextChanged);
            // 
            // reportViewer1
            // 
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "GUI.rptAnnualIncome.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(3, 136);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(794, 357);
            this.reportViewer1.TabIndex = 0;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(13, 15);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(158, 41);
            this.label6.TabIndex = 5;
            this.label6.Text = "REPORT";
            // 
            // lblMainRole
            // 
            this.lblMainRole.AutoSize = true;
            this.lblMainRole.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblMainRole.ForeColor = System.Drawing.Color.Black;
            this.lblMainRole.Location = new System.Drawing.Point(13, 78);
            this.lblMainRole.Name = "lblMainRole";
            this.lblMainRole.Size = new System.Drawing.Size(312, 21);
            this.lblMainRole.TabIndex = 15;
            this.lblMainRole.Text = "Statistics of annual income of employees";
            // 
            // dataTable1TableAdapter1
            // 
            this.dataTable1TableAdapter1.ClearBeforeFill = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ControlDark;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(472, 83);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 29);
            this.label1.TabIndex = 16;
            this.label1.Text = "Year";
            // 
            // ucReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.plMainReport);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "ucReport";
            this.Size = new System.Drawing.Size(800, 512);
            this.Load += new System.EventHandler(this.ucReport_Load);
            this.plMainReport.ResumeLayout(false);
            this.plMainReport.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel plMainReport;
        private System.DirectoryServices.DirectoryEntry directoryEntry1;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblMainRole;
        private dsIncomeTableAdapters.DataTable1TableAdapter dataTable1TableAdapter1;
        private System.Windows.Forms.Label label1;
    }
}
