using System.Drawing;
using System.Windows.Forms;

namespace DMM.App;

public sealed class LoginForm : Form
{
    private readonly DatabaseService _db;
    private readonly TextBox _txtUser;
    private readonly TextBox _txtPass;
    private readonly Label _lblStatus;

    public string CurrentUserFullName { get; private set; } = string.Empty;
    public string CurrentUserRole { get; private set; } = string.Empty;

    public LoginForm(DatabaseService db)
    {
        _db = db;

        Text = "DMM — تسجيل الدخول";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(760, 440);
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10F);

        // Branding side panel
        var brandPanel = new Panel
        {
            Dock = DockStyle.Right,
            Width = 310,
            BackColor = Color.FromArgb(15, 23, 42),
            Padding = new Padding(28)
        };

        var brandTitle = new Label
        {
            Text = "DMM",
            Font = new Font("Segoe UI", 36F, FontStyle.Bold),
            ForeColor = Color.FromArgb(129, 140, 248),
            Dock = DockStyle.Top,
            Height = 90,
            TextAlign = ContentAlignment.BottomRight
        };

        var brandSub = new Label
        {
            Text = "نظام إدارة الديون والمدفوعات",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = Color.White,
            Dock = DockStyle.Top,
            Height = 60,
            TextAlign = ContentAlignment.TopRight
        };

        var brandDesc = new Label
        {
            Text = "واجهة عصرية متصلة مباشرة بقاعدة بيانات SQL Server (DBDMM) لإدارة العملاء والموردين والديون والدفعات بسهولة وأمان.",
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = Color.FromArgb(148, 163, 184),
            Dock = DockStyle.Top,
            Height = 110,
            TextAlign = ContentAlignment.TopRight
        };

        var brandFooter = new Label
        {
            Text = "SQL Server  •  .NET 8  •  WinForms",
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.FromArgb(100, 116, 139),
            Dock = DockStyle.Bottom,
            Height = 32,
            TextAlign = ContentAlignment.MiddleRight
        };

        brandPanel.Controls.Add(brandFooter);
        brandPanel.Controls.Add(brandDesc);
        brandPanel.Controls.Add(brandSub);
        brandPanel.Controls.Add(brandTitle);

        // Form panel
        var formPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(44, 48, 44, 32)
        };

        var lblHeading = new Label
        {
            Text = "مرحباً بعودتك",
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Dock = DockStyle.Top,
            Height = 46,
            TextAlign = ContentAlignment.MiddleRight
        };

        var lblSub = new Label
        {
            Text = "سجّل دخولك للمتابعة إلى لوحة التحكم",
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = Color.FromArgb(100, 116, 139),
            Dock = DockStyle.Top,
            Height = 32,
            TextAlign = ContentAlignment.TopRight
        };

        var lblUser = new Label
        {
            Text = "اسم المستخدم",
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(51, 65, 85),
            Dock = DockStyle.Top,
            Height = 28,
            Padding = new Padding(0, 6, 0, 0)
        };

        _txtUser = new TextBox
        {
            Dock = DockStyle.Top,
            Font = new Font("Segoe UI", 11F),
            Text = "admin",
            BorderStyle = BorderStyle.FixedSingle
        };

        var spacer1 = new Panel { Dock = DockStyle.Top, Height = 12 };

        var lblPass = new Label
        {
            Text = "كلمة المرور",
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(51, 65, 85),
            Dock = DockStyle.Top,
            Height = 28,
            Padding = new Padding(0, 6, 0, 0)
        };

        _txtPass = new TextBox
        {
            Dock = DockStyle.Top,
            Font = new Font("Segoe UI", 11F),
            UseSystemPasswordChar = true,
            Text = "admin",
            BorderStyle = BorderStyle.FixedSingle
        };

        var spacer2 = new Panel { Dock = DockStyle.Top, Height = 20 };

        var btnLogin = new Button
        {
            Text = "تسجيل الدخول",
            Dock = DockStyle.Top,
            Height = 42,
            BackColor = Color.FromArgb(79, 70, 229),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.Click += OnLoginClick;

        var spacer3 = new Panel { Dock = DockStyle.Top, Height = 10 };

        var btnExit = new Button
        {
            Text = "إلغاء",
            Dock = DockStyle.Top,
            Height = 36,
            BackColor = Color.FromArgb(241, 245, 249),
            ForeColor = Color.FromArgb(71, 85, 105),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnExit.FlatAppearance.BorderSize = 0;
        btnExit.Click += (_, _) => DialogResult = DialogResult.Cancel;

        _lblStatus = new Label
        {
            ForeColor = Color.FromArgb(220, 38, 38),
            Dock = DockStyle.Top,
            Height = 32,
            TextAlign = ContentAlignment.MiddleCenter
        };

        formPanel.Controls.Add(_lblStatus);
        formPanel.Controls.Add(btnExit);
        formPanel.Controls.Add(spacer3);
        formPanel.Controls.Add(btnLogin);
        formPanel.Controls.Add(spacer2);
        formPanel.Controls.Add(_txtPass);
        formPanel.Controls.Add(lblPass);
        formPanel.Controls.Add(spacer1);
        formPanel.Controls.Add(_txtUser);
        formPanel.Controls.Add(lblUser);
        formPanel.Controls.Add(lblSub);
        formPanel.Controls.Add(lblHeading);

        Controls.Add(formPanel);
        Controls.Add(brandPanel);
        AcceptButton = btnLogin;
    }

    private void OnLoginClick(object? sender, EventArgs e)
    {
        var user = _txtUser.Text.Trim();
        var pass = _txtPass.Text;

        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
        {
            _lblStatus.Text = "يرجى إدخال اسم المستخدم وكلمة المرور.";
            return;
        }

        if (_db.ValidateUser(user, pass, out var fullName, out var role))
        {
            CurrentUserFullName = fullName;
            CurrentUserRole = role;
            DialogResult = DialogResult.OK;
        }
        else
        {
            _lblStatus.Text = "بيانات الدخول غير صحيحة.";
        }
    }
}
