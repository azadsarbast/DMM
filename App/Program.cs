using System.Windows.Forms;

namespace DMM.App;

internal static class Program
{
    [STAThread]
    private static void Main()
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

        using var login = new LoginForm(db);
        if (login.ShowDialog() == DialogResult.OK)
        {
            Application.Run(new MainForm(db, login.CurrentUserFullName, login.CurrentUserRole));
        }
    }
}
