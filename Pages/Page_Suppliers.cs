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
using System.Data.Entity;
using DevExpress.Data.ODataLinq.Helpers;

namespace DMM.Pages
{
    public partial class Page_Suppliers : DevExpress.XtraEditors.XtraUserControl
    {

        // DataBase and Tables
        DBDMMEntities1 db;
        TB_Suppliers tbAdd;
        int id;
        public Page_Suppliers()
        {
            InitializeComponent();
            LoadData();
           
        }


        //load data
        public void LoadData()
        {
            DMM.DBDMMEntities1 dbContext = new DMM.DBDMMEntities1();
            dbContext.TB_Suppliers.LoadAsync().ContinueWith(loadTask =>
            {
                gridControl1.DataSource = dbContext.TB_Suppliers.Local.ToBindingList();
            }, System.Threading.Tasks.TaskScheduler.FromCurrentSynchronizationContext());


        }



        private void Page_Suppliers_Load(object sender, EventArgs e)
        {

        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            DMM.AddPages.Add_Suppliers add=new AddPages.Add_Suppliers();
            add.id = 0;
            add.btn_add.Text = "اضافة ";
            add.btn_addclose.Text = "اضافة  + غلق ";
            add.page = this;
            add.Show();
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void simpleButton3_Click(object sender, EventArgs e)
        {
            try
            {
                id = Convert.ToInt32(gridView1.GetFocusedRowCellValue("ID"));
                if (id > 0)
                {
                    db = new DBDMMEntities1();
                    tbAdd=db.TB_Suppliers.Where(x=>x.ID==id).FirstOrDefault();
                    DMM.AddPages.Add_Suppliers add = new AddPages.Add_Suppliers();
                    add.id = id;
                    add.btn_add.Text = "تعديل ";
                    add.btn_addclose.Text = "تعديل + وغلق";
                    add.edit_name.Text = tbAdd.FullName;
                    add.edit_address.Text = tbAdd.Address;
                    add.edit_phone.Text = tbAdd.PhoneNumber;
                  
                    add.page = this;
                    add.Show();


                }
                else
                {
                    MessageBox.Show("لا يوجد بيانات لتعديلها ");
                }



            }
            catch(Exception ex) 
            {
                MessageBox.Show(ex.Message);

            
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {

            var rs=MessageBox.Show("هل تريد حذف البيانات لانه لا يمكن استرجاع البيانات","اجراء حذف ",MessageBoxButtons.YesNo,MessageBoxIcon.Warning);
            if (rs == DialogResult.Yes)
            {
                try
                {
                    id = Convert.ToInt32(gridView1.GetFocusedRowCellValue("ID"));
                    if (id > 0)
                    {
                        db = new DBDMMEntities1();
                        tbAdd = db.TB_Suppliers.Where(x => x.ID == id).FirstOrDefault();
                        db.Entry(tbAdd).State=EntityState.Deleted;  
                        db.SaveChanges();
                        LoadData();



                    }
                    else
                    {
                        MessageBox.Show("لا يوجد بيانات لحذفها  ");
                    }



                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);


                }
            }

        }

        private void btn_print_Click(object sender, EventArgs e)
        {
            gridControl1.ShowPrintPreview();
        }

        private void btn_log_Click(object sender, EventArgs e)
        {
            try
            {
                id = Convert.ToInt32(gridView1.GetFocusedRowCellValue("ID"));
                if (id > 0)
                {
                    db = new DBDMMEntities1();
                    tbAdd = db.TB_Suppliers.Where(x => x.ID == id).FirstOrDefault();
                    DMM.AddPages.Log_Suppliers add = new AddPages.Log_Suppliers();
                    add.txt_id.Text = id.ToString();
                    add.txt_name.Text = tbAdd.FullName.ToString();
                    add.Show();
                }
                else
                {
                    MessageBox.Show("لا يوجد بيانات لتعديلها ");
                }



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);


            }
        }

        private void gridControl1_Click(object sender, EventArgs e)
        {

        }
    }
}
