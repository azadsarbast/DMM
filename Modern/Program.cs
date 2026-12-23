namespace DMM.Modern;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => MessageBox.Show(e.Exception.Message, "حدث خطأ غير متوقع", MessageBoxButtons.OK, MessageBoxIcon.Error);
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception exception)
                MessageBox.Show(exception.Message, "تعذر تشغيل البرنامج", MessageBoxButtons.OK, MessageBoxIcon.Error);
        };

        try
        {
            var store = new DmmStore();
            store.Save();
            Application.Run(new MainForm(store));
        }
        catch (Exception ex)
        {
            MessageBox.Show("تعذر بدء DMM Master.\n\n" + ex.Message, "خطأ في بدء التشغيل", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
