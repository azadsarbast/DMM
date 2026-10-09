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
using System.Data.Entity.Migrations;
using System.Threading;

namespace DMM.AddPages
{
    public partial class Log_Customer : DevExpress.XtraEditors.XtraForm
    {
        // DataBase and Tables
        DBDMMEntities1 db;
        TB_Debit_Customer tbAdd;
        TB_PaymentCustomers tbpayment;

        int id;
        int SupplierID;
        string PyamentValue;

        double Payment;
        double Paymentrs;
        double debit;



        public Log_Customer()
        {
            InitializeComponent();




        }

        //load debit data

        public void LoadDebitData()
        {
            try
            {
                id = Convert.ToInt32(txt_id.Text);
                db = new DBDMMEntities1();
                gridControl1.DataSource = db.TB_Debit_Customer.Where(x => x.ID_Supplier == id).ToList();

            }
            catch
            {

            }

        }

        //load payment data
        private void LoadPaymentData()
        {
            try
            {
                id = Convert.ToInt32(txt_id.Text);
                db = new DBDMMEntities1();
                gridControl2.DataSource = db.TB_PaymentCustomers.Where(x => x.ID_Supplier == id).ToList();

            }
            catch
            {

            }

        }

        private void Log_Suppliers_Load(object sender, EventArgs e)
        {
            LoadPaymentData();
            LoadDebitData();
        }

        private void btn_addDibet_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(txt_id.Text);
            var SupplierName = txt_name.Text;
            DMM.AddPages.Add_DebitCustomer add = new AddPages.Add_DebitCustomer();
            add.id = 0;
            add.btn_add.Text = "اضافة ";
            add.btn_addclose.Text = "اضافة  + غلق ";
            add.page = this;

            add.Supplier_ID = id;
            add.SupplierName = SupplierName;
            add.Show();
        }

        private void btn_editDibet_Click(object sender, EventArgs e)
        {
            try
            {
                id = Convert.ToInt32(gridView1.GetFocusedRowCellValue("ID"));
                if (id > 0)
                {
                    db = new DBDMMEntities1();
                    var supplierID = Convert.ToInt32(txt_id.Text);

                    var suppliername = txt_name.Text;
                    DMM.AddPages.Add_DebitCustomer add = new AddPages.Add_DebitCustomer();


                    add.id = id;
                    add.btn_add.Text = "تعديل ";
                    add.btn_addclose.Text = "تعديل  + غلق ";
                    add.page = this;
                    add.Supplier_ID = supplierID;
                    add.SupplierName = suppliername;
                    add.edit_name.Text = Convert.ToString(gridView1.GetFocusedRowCellValue("FullName"));
                    add.edit_debit.Text = Convert.ToString(gridView1.GetFocusedRowCellValue("Debit"));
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

        private void btn_delete_Click(object sender, EventArgs e)
        {
            var rs = MessageBox.Show("هل تريد حذف البيانات لانه لا يمكن استرجاع البيانات", "اجراء حذف ", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (rs == DialogResult.Yes)
            {
                try
                {
                    id = Convert.ToInt32(gridView1.GetFocusedRowCellValue("ID"));
                    if (id > 0)
                    {
                        db = new DBDMMEntities1();
                        tbAdd = db.TB_Debit_Customer.Where(x => x.ID == id).FirstOrDefault();
                        db.Entry(tbAdd).State = EntityState.Deleted;
                        db.SaveChanges();
                        LoadDebitData();

                        DebitPaymentCalculation();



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

        private void btn_pymentadd_Click(object sender, EventArgs e)
        {
            PyamentValue = XtraInputBox.Show("اكتب المبلغ المراد دفعه", "عمل الدفعة", "0");
            if (PyamentValue != "0" && PyamentValue != "")
            {
                //Add payment
                AddPayment();
                LoadPaymentData();
                MessageBox.Show("تم عمل الدفعة بنجاح");


            }
            else
            {
                MessageBox.Show("اكتب المبلغ المراد دفعه اولا ");


            }
        }

        private void AddPayment()
        {
            try
            {
                db = new DBDMMEntities1();
                SupplierID = Convert.ToInt32(txt_id.Text);
                var SupplierName = txt_name.Text;
                var tbpayment = new TB_PaymentCustomers
                {

                    Payment = Convert.ToDouble(PyamentValue),
                    SupplierName = SupplierName,
                    ID_Supplier = SupplierID,
                    DateAndTime = DateTime.Now



                };
                db.Entry(tbpayment).State = System.Data.Entity.EntityState.Added;
                db.SaveChanges();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btn_paymentedit_Click(object sender, EventArgs e)
        {

            string currentvalue = Convert.ToString(gridView2.GetFocusedRowCellValue("Payment"));

            PyamentValue = XtraInputBox.Show("اكتب المبلغ المراد دفعه", "عمل الدفعة", currentvalue);
            if (PyamentValue != "0" && PyamentValue != "")
            {
                //edit payment
                EditPayment();
                LoadPaymentData();
                MessageBox.Show("تم عمل الدفعة بنجاح");


            }
            else
            {
                MessageBox.Show("اكتب المبلغ المراد دفعه اولا ");


            }


        }

        private void EditPayment()
        {
            try
            {

                id = Convert.ToInt32(gridView2.GetFocusedRowCellValue("ID"));
                if (id > 0)
                {
                    db = new DBDMMEntities1();
                    SupplierID = Convert.ToInt32(txt_id.Text);
                    id = Convert.ToInt32(gridView2.GetFocusedRowCellValue("ID"));


                    var SupplierName = txt_name.Text;
                    var tbpayment = new TB_PaymentCustomers
                    {
                        ID = id,
                        Payment = Convert.ToDouble(PyamentValue),
                        SupplierName = SupplierName,
                        ID_Supplier = SupplierID,
                        DateAndTime = DateTime.Now



                    };
                    db.Set<TB_PaymentCustomers>().AddOrUpdate(tbpayment);
                    db.SaveChanges();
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

        private void btn_paymentdelete_Click(object sender, EventArgs e)
        {
            var rs = MessageBox.Show("هل تريد حذف البيانات لانه لا يمكن استرجاع البيانات", "اجراء حذف ", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (rs == DialogResult.Yes)
            {
                try
                {
                    id = Convert.ToInt32(gridView2.GetFocusedRowCellValue("ID"));
                    if (id > 0)
                    {
                        db = new DBDMMEntities1();
                        tbpayment = db.TB_PaymentCustomers.Where(x => x.ID == id).FirstOrDefault();
                        db.Entry(tbpayment).State = EntityState.Deleted;
                        db.SaveChanges();
                        LoadPaymentData();

                        DebitPaymentCalculation();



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

        private void btn_paymentprint_Click(object sender, EventArgs e)
        {
            gridControl2.ShowPrintPreview();

        }



        // cal bet debit and payment

        private void DebitPaymentCalculation()
        {
            try
            {
              id = Convert.ToInt32(txt_id.Text);

                db = new DBDMMEntities1();
                // get debit 
                debit= (double) db.TB_Debit_Customer.Where(x=>x.ID_Supplier == id).Select(x => x.Debit).ToArray().Sum();
                Payment= (double) db.TB_PaymentCustomers.Where(x=>x.ID_Supplier == id).Select(x => x.Payment).ToArray().Sum();
                Paymentrs = debit - Payment;
                //set data 
                txt_debit.Text = "الديون : "+debit.ToString();
                txt_payment.Text = "المدفوع : "+Payment.ToString();
                txt_paymentrs.Text = "المتبقي : "+Paymentrs.ToString();


            }
            catch
            {

            }
        }

        private void Log_Suppliers_Activated(object sender, EventArgs e)
        {
            DebitPaymentCalculation();
        }



      
        private async void simpleButton9_Click(object sender, EventArgs e)
        {
            var rs = MessageBox.Show("هل تريد حذف البيانات لانه لا يمكن استرجاع البيانات", "اجراء حذف ", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (rs == DialogResult.Yes)
            {

                // loading .........
                this.Text = " الرجاء الانتظار بينما يتم تنظيف السجل ";

                Thread.Sleep(2000);

                //clear for debit data
                this.Text = "............تنظيف سجل الديون  ";

                await Task.Run(() => logdebitcleardata());


                //clear for payment data

                this.Text = "............تنظيف سجل الدفع  ";
                await Task.Run(() => logpaymentcleardata());


                MessageBox.Show("تم تنظيف السجل بنجاح");


                this.Text = "سجل العملاء";

                LoadPaymentData();
                LoadDebitData();
            }

        }



        // clear for  debit data
        private void logdebitcleardata()
        {
            
            try
            {
                id= Convert.ToInt16(txt_id.Text) ;
                db=new DBDMMEntities1();
                var debit_list=db.TB_Debit_Customer.Select(x=>x.ID).ToArray();
                for(int i=0;i<debit_list.Length;i++)
                {
                    tbAdd=db.TB_Debit_Customer.Where(x=>x.ID_Supplier==id).FirstOrDefault();
                    db.Entry(tbAdd).State=EntityState.Deleted;
                    db.SaveChanges();
                }

            }
            catch
            {

            }
        }



        // clear for  payment data
        private void logpaymentcleardata()
        {

            try
            {
                id = Convert.ToInt16(txt_id.Text);
                db = new DBDMMEntities1();
                var debit_list = db.TB_PaymentCustomers.Select(x => x.ID).ToArray();
                for (int i = 0; i < debit_list.Length; i++)
                {
                    tbpayment = db.TB_PaymentCustomers.Where(x => x.ID_Supplier == id).FirstOrDefault();
                    db.Entry(tbpayment).State = EntityState.Deleted;
                    db.SaveChanges();
                }

            }
            catch
            {

            }
        }


    }
}