using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Migrations;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace DMM.AddPages
{
    public partial class Add_Suppliers : DevExpress.XtraEditors.XtraForm
    {
        // DataBase and Tables
        DBDMMEntities1 db;
        TB_Suppliers tbAdd;
       public  DMM.Pages.Page_Suppliers page;

        // other var 
        public int id;


        public Add_Suppliers()
        {
            InitializeComponent();
        }

        //void add function 

        private void Add()
        {
            //check empty value
            if(edit_name.Text=="")
            {
                MessageBox.Show("بعض الحقول مطلوبة","بعض الحقول مطلوبة ",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
            else
            {
                //check if add or edit 
                if(id==0)
                {
                    //add 
                    AddData();
                    clearData();
                }
                else
                {
                    //edit
                    EditData();

                }



                //update data 
                page.LoadData() ;


            }

        }


        // add data
        private void AddData()
        {
            try
            {
                db = new DBDMMEntities1();
                tbAdd = new TB_Suppliers
                { 
                    FullName=edit_name.Text,
                    Address=edit_address.Text,
                    PhoneNumber=edit_phone.Text,
                    DateAndTime=DateTime.Now,
                    Debit=0
     

                
                };
                db.Entry(tbAdd).State=System.Data.Entity.EntityState.Added;
                db.SaveChanges();
                toastNotificationsManager1.ShowNotification("81a3426c-fd73-4118-80f9-c1e52ef00086");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        //edit data
        private void EditData()
        {
            try
            {
                db = new DBDMMEntities1();
                tbAdd = new TB_Suppliers
                {
                    ID =id,
                    FullName = edit_name.Text,
                    Address = edit_address.Text,
                    PhoneNumber = edit_phone.Text,
                    DateAndTime = DateTime.Now,
                  




                };
               db.Set<  TB_Suppliers>().AddOrUpdate(tbAdd);
                db.SaveChanges();
                toastNotificationsManager1.ShowNotification("7e1d1696-0d9b-415b-95c3-989098582bdd");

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


        //add and close void 
        private void btn_addclose_Click(object sender, EventArgs e)
        {
            Add();
            this.Close();
        }

        // clear value 
        private void clearData()
        {
            edit_address.Text = edit_name.Text = edit_phone.Text = "";
        }

        private void Add_Suppliers_Click(object sender, EventArgs e)
        {

        }
    }
}