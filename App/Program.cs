using System.Windows.Forms;

namespace DMM.App;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        var db = new DatabaseService();
        try
        {
            db.EnsureDatabase();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"تعذر الاتصال بقاعدة البيانات أو إنشاؤها:\n{ex.Message}\n\nتأكد من تشغيل SQL Server LocalDB أو تعديل سلسلة الاتصال في App.config.",
                "خطأ في قاعدة البيانات",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        if (args.Contains("--screenshot"))
        {
            var outDir = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "screenshots");
            Directory.CreateDirectory(outDir);

            using (var loginShot = new LoginForm(db))
            {
                loginShot.Show();
                loginShot.Refresh();
                using var bmp = new System.Drawing.Bitmap(loginShot.Width, loginShot.Height);
                loginShot.DrawToBitmap(bmp, new System.Drawing.Rectangle(0, 0, bmp.Width, bmp.Height));
                bmp.Save(Path.Combine(outDir, "login.png"), System.Drawing.Imaging.ImageFormat.Png);
                loginShot.Close();
            }

            using (var mainShot = new MainForm(db, "Administrator", "مدير"))
            {
                mainShot.Show();
                mainShot.Refresh();
                using var bmp = new System.Drawing.Bitmap(mainShot.Width, mainShot.Height);
                mainShot.DrawToBitmap(bmp, new System.Drawing.Rectangle(0, 0, bmp.Width, bmp.Height));
                bmp.Save(Path.Combine(outDir, "dashboard.png"), System.Drawing.Imaging.ImageFormat.Png);
                mainShot.Close();
            }
            return;
        }

        using var login = new LoginForm(db);
        if (login.ShowDialog() == DialogResult.OK)
        {
            Application.Run(new MainForm(db, login.CurrentUserFullName, login.CurrentUserRole));
        }
    }
}
