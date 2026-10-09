using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraReports.UI;
using DevExpress.XtraSplashScreen;

namespace DMM
{
    public partial class FRM_Start : SplashScreen
    {
        DBDMMEntities1 db;
        int State;

        public FRM_Start()
        {
            InitializeComponent();
            this.labelCopyright.Text = "Copyright © 1998-" + DateTime.Now.Year.ToString();
        }

        #region Overrides

        public override void ProcessCommand(Enum cmd, object arg)
        {
            base.ProcessCommand(cmd, arg);
        }

        #endregion

        public enum SplashScreenCommand
        {
        }


        private int CheckStartApp()
        {


            try
            {
                db= new DBDMMEntities1();
                var usernameid=db.TB_User.Select(x => x.ID).FirstOrDefault();
                if(usernameid>1)
                {
                   
                    State = 1;

                }
                else
                {
                    // sign up 

                   
                    State = 2;

                   
                    
                }

            }
            catch
            {
                State = 0;
            }


            return State;


        }

        private async void FRM_Start_Load(object sender, EventArgs e)
        {
            await Task.Run(() => Thread.Sleep(2000));
            labelStatus.Text = ".......الاتصال بقاعدة البيانات ";
          var st=  await Task.Run(() => CheckStartApp());
            if (st == 0)
            {
                MessageBox.Show("هنالك خطأ في الاتصال بقاعدة البيانات");
                Application.Exit();
            }
            else if(st == 1) 
            {
                // show login
                AddPages.Frm_UserLogin frm_UserLogin = new AddPages.Frm_UserLogin();
                frm_UserLogin.Show();
                this.Hide();

            }
            else
            {
                Pages.Page_User users=new Pages.Page_User();

                AddPages.Add_Users add = new AddPages.Add_Users();
                add.id = 0;
                add.page=users;
                add.btn_add.Visible = false;
                add.btn_addclose.Text = "اعادة التشغيل  + اضافة";
                add.Show();
            }



        }
    }
}