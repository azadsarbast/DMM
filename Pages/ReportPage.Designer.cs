namespace DMM.Pages
{
    partial class ReportPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReportPage));
            this.btn_SupplierReport = new DevExpress.XtraEditors.SimpleButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_CustomerReport = new DevExpress.XtraEditors.SimpleButton();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_SupplierReport
            // 
            this.btn_SupplierReport.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btn_SupplierReport.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_SupplierReport.Appearance.Font = new System.Drawing.Font("Ebrima", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_SupplierReport.Appearance.ForeColor = System.Drawing.Color.Black;
            this.btn_SupplierReport.Appearance.Options.UseBackColor = true;
            this.btn_SupplierReport.Appearance.Options.UseFont = true;
            this.btn_SupplierReport.Appearance.Options.UseForeColor = true;
            this.btn_SupplierReport.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_SupplierReport.ImageOptions.Image")));
            this.btn_SupplierReport.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter;
            this.btn_SupplierReport.Location = new System.Drawing.Point(512, 75);
            this.btn_SupplierReport.Name = "btn_SupplierReport";
            this.btn_SupplierReport.Size = new System.Drawing.Size(213, 87);
            this.btn_SupplierReport.TabIndex = 5;
            this.btn_SupplierReport.Text = "تقرير ديون الموردين";
            this.btn_SupplierReport.Click += new System.EventHandler(this.btn_SupplierReport_Click);
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel1.Controls.Add(this.btn_CustomerReport);
            this.panel1.Controls.Add(this.btn_SupplierReport);
            this.panel1.Location = new System.Drawing.Point(229, 222);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(783, 243);
            this.panel1.TabIndex = 6;
            // 
            // btn_CustomerReport
            // 
            this.btn_CustomerReport.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btn_CustomerReport.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_CustomerReport.Appearance.Font = new System.Drawing.Font("Ebrima", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_CustomerReport.Appearance.ForeColor = System.Drawing.Color.Black;
            this.btn_CustomerReport.Appearance.Options.UseBackColor = true;
            this.btn_CustomerReport.Appearance.Options.UseFont = true;
            this.btn_CustomerReport.Appearance.Options.UseForeColor = true;
            this.btn_CustomerReport.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_CustomerReport.ImageOptions.Image")));
            this.btn_CustomerReport.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter;
            this.btn_CustomerReport.Location = new System.Drawing.Point(90, 75);
            this.btn_CustomerReport.Name = "btn_CustomerReport";
            this.btn_CustomerReport.Size = new System.Drawing.Size(213, 87);
            this.btn_CustomerReport.TabIndex = 5;
            this.btn_CustomerReport.Text = "تقرير ديون العملاء";
            this.btn_CustomerReport.Click += new System.EventHandler(this.btn_CustomerReport_Click);
            // 
            // ReportPage
            // 
            this.Appearance.BackColor = System.Drawing.Color.White;
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.panel1);
            this.Name = "ReportPage";
            this.Size = new System.Drawing.Size(1241, 686);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btn_SupplierReport;
        private System.Windows.Forms.Panel panel1;
        private DevExpress.XtraEditors.SimpleButton btn_CustomerReport;
    }
}
