using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace DMM.Pages
{
    public partial class page_home : DevExpress.XtraEditors.XtraUserControl
    {
        private MemoryStream ma;

        public page_home()
        {
            InitializeComponent();
        }

        private void page_home_Load(object sender, EventArgs e)
        {
            setsettings();
        }


        //timer for date and time 
        private void timer1_Tick(object sender, EventArgs e)
        {
            txt_datetime.Text = DateTime.Now.ToString();

        }


        private void setsettings()
        {
            var compname = Properties.Settings.Default.CompanyName;
            var compdes = Properties.Settings.Default.CompanyDes;
            txt_companytitle.Text = compname;



            try
            {


                var imagebyt = Convert.FromBase64String(Properties.Settings.Default.Logo);

                ma = new MemoryStream(imagebyt);

                pictureBox1.Image = Image.FromStream(ma);



            }
            catch { }
        }
    }
}
