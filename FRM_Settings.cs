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
using System.IO;



namespace DMM
{
    public partial class FRM_Settings : DevExpress.XtraEditors.XtraForm
    {
        MemoryStream ma;

        DBDMMEntities1 db;

        public FRM_Settings()
        {
            InitializeComponent();
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            savesettings();
        }


        private void setsettings()
        {
            var compname=Properties.Settings.Default.CompanyName;
            var compdes=Properties.Settings.Default.CompanyDes;
           txt_name.Text = compname;
            txt_Des.Text = compdes;


            try
            {


                var imagebyt =Convert.FromBase64String( Properties.Settings.Default.Logo);

                ma=new MemoryStream(imagebyt);

                pic_logo.Image=Image.FromStream( ma );



            }
            catch { }
        }

        private void savesettings()
        {
            Properties.Settings.Default.CompanyName = txt_name.Text;
            Properties.Settings.Default.CompanyDes = txt_Des.Text;
            try
            {
                ma = new MemoryStream();
                pic_logo.Image.Save(ma,System.Drawing.Imaging.ImageFormat.Png);
                Properties.Settings.Default.Logo=Convert.ToBase64String(ma.ToArray());





            }
            catch { }

            Properties.Settings.Default.Save();
            MessageBox.Show("تم حفظ الاعدادات بنجاح");

        }

        private void FRM_Settings_Load(object sender, EventArgs e)
        {
            setsettings();
        }

        private void progressPanel1_Click(object sender, EventArgs e)
        {

        }

        private async void btn_backup_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog folder = new FolderBrowserDialog();

                if (folder.ShowDialog() == DialogResult.OK)
                {
                    pn_progress.Visible = true;

                    bool result = await Task.Run(() => BackupDatabase(folder.SelectedPath));

                    pn_progress.Visible = false;

                    if (result)
                    {
                        MessageBox.Show("تم النسخ الاحتياطي بنجاح");
                    }
                    else
                    {
                        MessageBox.Show("فشل إنشاء النسخة الاحتياطية");
                    }
                }
            }
            catch (Exception ex)
            {
                pn_progress.Visible = false;
                MessageBox.Show(ex.Message);
            }
        }

        private bool BackupDatabase(string folderPath)
        {
            try
            {
                db = new DBDMMEntities1();

                string dbname = db.Database.Connection.Database;
                string dbBackUp = "DMMback_" + DateTime.Now.ToString("yyyyMMddHHmmss");

                string fullpath = System.IO.Path.Combine(
                    folderPath,
                    dbBackUp + ".bak"
                );

                string sqlCommand = $@"
BACKUP DATABASE [{dbname}]
TO DISK = N'{fullpath}'
WITH NOFORMAT, NOINIT,
NAME = N'DMM Backup',
SKIP, NOREWIND, NOUNLOAD, STATS = 10";

                db.Database.ExecuteSqlCommand(
                    System.Data.Entity.TransactionalBehavior.DoNotEnsureTransaction,
                    sqlCommand);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        private async void btn_Restor_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog fileDialog = new OpenFileDialog();
                fileDialog.Filter = "Backup Files (*.bak)|*.bak";

                if (fileDialog.ShowDialog() == DialogResult.OK)
                {
                    pn_progress.Visible = true;

                    bool result = await Task.Run(() => RestoreDatabase(fileDialog.FileName));

                    pn_progress.Visible = false;

                    if (result)
                    {
                        MessageBox.Show("تم إعادة النسخة الاحتياطية بنجاح");
                    }
                    else
                    {
                        MessageBox.Show("فشلت عملية استعادة النسخة الاحتياطية");
                    }
                }
            }
            catch (Exception ex)
            {
                pn_progress.Visible = false;
                MessageBox.Show(ex.Message);
            }
        }

        private bool RestoreDatabase(string backupFile)
        {
            try
            {
                db = new DBDMMEntities1();

                string dbname = db.Database.Connection.Database;

                string sqlCommand = $@"
USE master;
ALTER DATABASE [{dbname}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;

RESTORE DATABASE [{dbname}]
FROM DISK = N'{backupFile}'
WITH REPLACE;

ALTER DATABASE [{dbname}] SET MULTI_USER;";

                db.Database.ExecuteSqlCommand(
                    System.Data.Entity.TransactionalBehavior.DoNotEnsureTransaction,
                    sqlCommand);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

    }
    }
