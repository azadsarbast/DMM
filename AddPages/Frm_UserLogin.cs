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

namespace DMM.AddPages
{
    public partial class Frm_UserLogin : DevExpress.XtraEditors.XtraForm
    {
        // DataBase and Tables
        DBDMMEntities1 db;
        TB_User tbAdd;
       public  DMM.Pages.Page_User page;

        // other var 
        public int id;


        public Frm_UserLogin()
        {
            InitializeComponent();
        }

        //void add function 

        private void Add()
        {
            //check empty value
            if( edit_password.Text == "" || edit_username.Text == "" )
            {
                MessageBox.Show("بعض الحقول مطلوبة","بعض الحقول مطلوبة ",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
            else
            {

                Login();

            }

        }


        // add data
        private void Login()
        {

            Main main = new Main();
            try
            {
                db = new DBDMMEntities1();

                tbAdd = db.TB_User.Where(x => x.UserName == edit_username.Text && x.Password==edit_password.Text).FirstOrDefault(); 
                if(tbAdd != null)
                {
                    if (tbAdd.Role == "user" || tbAdd.Role == "مستخدم")
                    {
                        main.btn_reports.Visible = false;
                        main.btn_settings.Visible = false;
                        main.btn_users.Visible = false;

                    }

                    main.text_UserName.Caption = tbAdd.FullName;
                    main.text_role.Caption = tbAdd.Role;


                    main.Show();


                    Hide();
                }
                else
                {
                    MessageBox.Show("هنالك خطأ في معلومات تسجيل الدخول");
                }
               
                                            


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
      

        //add void

        private void btn_add_Click(object sender, EventArgs e)
        {
            Add();
            

        }


       

       

        private void Frm_UserLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}