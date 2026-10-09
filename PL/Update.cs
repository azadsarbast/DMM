using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMM.PL
{
    public class Update
    {

        //data base and tables
        DBDMMEntities1 db;
        TB_Suppliers tb_supplier;
        TB_PaymentSupplier tb_payment;
        TB_Debit_Supplier tb_debit;

        //other var 
        int id;

        double Payment;
        double Paymentrs;
        double debit;







        public void supplierdataupdate()
        {
            try
            {
                db = new DBDMMEntities1 ();
                var supplieridlist=db.TB_Suppliers.Select(x=>x.ID).ToArray();
                for (int i = 0; i < supplieridlist.Length; i++)
                {

                    id=supplieridlist[i];
                    
                   
                       

                      
                       
                        debit = (double)db.TB_Debit_Supplier.Where(x => x.ID_Supplier == id).Select(x => x.Debit).ToArray().Sum();
                        Payment = (double)db.TB_PaymentSupplier.Where(x => x.ID_Supplier == id).Select(x => x.Payment).ToArray().Sum();
                        Paymentrs = debit - Payment;

                    tb_supplier=db.TB_Suppliers.Where(x=>x.ID==id).FirstOrDefault();

                    tb_supplier.Debit=Paymentrs;
                    db.Entry(tb_supplier).State=System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                      


                  
                }

            }
            catch { }
        }

        public void Customerdataupdate()
        {
            try
            {
                db = new DBDMMEntities1();
                var supplieridlist = db.TB_Customers.Select(x => x.ID).ToArray();
                for (int i = 0; i < supplieridlist.Length; i++)
                {

                    id = supplieridlist[i];






                    debit = (double)db.TB_Debit_Customer.Where(x => x.ID_Supplier == id).Select(x => x.Debit).ToArray().Sum();
                    Payment = (double)db.TB_PaymentCustomers.Where(x => x.ID_Supplier == id).Select(x => x.Payment).ToArray().Sum();
                    Paymentrs = debit - Payment;

                   var  tb_customer = db.TB_Customers.Where(x => x.ID == id).FirstOrDefault();

                    tb_customer.Debit = Paymentrs;
                    db.Entry(tb_customer).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();




                }

            }
            catch { }
        }



    }
}
