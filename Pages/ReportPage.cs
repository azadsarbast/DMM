using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;

namespace DMM.Pages
{
    public partial class ReportPage : DevExpress.XtraEditors.XtraUserControl
    {
        public ReportPage()
        {
            InitializeComponent();
        }

        private void btn_SupplierReport_Click(object sender, EventArgs e)
        {
            DMM.Report.SuppliersRePort report = new Report.SuppliersRePort();
            ReportPrintTool reportprint=new ReportPrintTool(report);
            reportprint.ShowPreview();

        }

        private void btn_CustomerReport_Click(object sender, EventArgs e)
        {
            DMM.Report.CustomerReport report = new Report.CustomerReport();
            ReportPrintTool reportprint = new ReportPrintTool(report);
            reportprint.ShowPreview();

        }
    }
}
