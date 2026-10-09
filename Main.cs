using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using DMM.AddPages;
using DMM.Pages;
namespace DMM
{
    public partial class Main : DevExpress.XtraBars.FluentDesignSystem.FluentDesignForm
    {
        private MemoryStream ma;

        public Main()
        {
            InitializeComponent();
           LoadHomePage();

        }

        private void fluentDesignFormContainer1_Click(object sender, EventArgs e)
        {

        }

        //void for load home page
        private void accordionControlElement2_Click(object sender, EventArgs e)
        {
            page_home page=new page_home();
            LoadPage(page);
            
        }

        private void LoadPage(DevExpress.XtraEditors.XtraUserControl page)
        {
            try
            {
                pn_container.Controls.Clear();
                page.Dock= DockStyle.Fill;
                pn_container.Controls.Add(page);
            }
            catch
            {

            }
        }

        private void accordionControlElement1_Click(object sender, EventArgs e)
        {
            Page_Suppliers page = new Page_Suppliers();
            LoadPage(page);
        }

        private void LoadHomePage()
        {
            page_home page = new page_home();
            LoadPage(page);
        }

        private void Main_Load(object sender, EventArgs e)
        {

        }

        private async void Main_Activated(object sender, EventArgs e)
        {
            PL.Update update=new PL.Update();



           await Task.Run(()=> update.supplierdataupdate());


          



            await Task.Run(() => update.Customerdataupdate());
        }

        private void btn_customers_Click(object sender, EventArgs e)
        {
            Page_Customer page = new Page_Customer();
            LoadPage(page);
        }

        private void btn_reports_Click(object sender, EventArgs e)
        {
            ReportPage page = new ReportPage();
            LoadPage(page);
        }

        private void btn_analyses_Click(object sender, EventArgs e)
        {
            AnaylisisPage page = new AnaylisisPage();
            LoadPage(page);
        }

        private void btn_users_Click(object sender, EventArgs e)
        {
            Page_User page = new Page_User();
            LoadPage(page);
        }

        private void btn_settings_Click(object sender, EventArgs e)
        {
            FRM_Settings settings = new FRM_Settings();
            settings.Show();
        }

        private void btn_logout_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            
           AddPages.Frm_UserLogin frm_UserLogin = new AddPages.Frm_UserLogin();
            frm_UserLogin.Show();
            this.Hide();
        }

        private void Main_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit(); 
        }

        private void btn_about_Click(object sender, EventArgs e)
        {
            FRM_About about = new FRM_About();
            about.Show();
        }

       
    }
}
