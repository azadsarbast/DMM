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

        Text = "تسجيل الدخول - نظام إدارة الديون (DMM)";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(420, 300);
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10F);

        var title = new Label
        {
            Text = "تسجيل الدخول إلى النظام",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 64, 175),
            Dock = DockStyle.Top,
            Height = 56,
            TextAlign = ContentAlignment.MiddleCenter
        };

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24, 8, 24, 16),
            ColumnCount = 2,
            RowCount = 4
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));

        var lblUser = new Label { Text = "اسم المستخدم:", AutoSize = true, Anchor = AnchorStyles.Right };
        _txtUser = new TextBox { Dock = DockStyle.Fill, Text = "admin" };

        var lblPass = new Label { Text = "كلمة المرور:", AutoSize = true, Anchor = AnchorStyles.Right };
        _txtPass = new TextBox { Dock = DockStyle.Fill, UseSystemPasswordChar = true, Text = "admin" };

        var btnLogin = new Button
        {
            Text = "دخول",
            Height = 36,
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(30, 64, 175),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.Click += OnLoginClick;

        var btnExit = new Button
        {
            Text = "إلغاء",
            Height = 36,
            Dock = DockStyle.Fill
        };
        btnExit.Click += (_, _) => DialogResult = DialogResult.Cancel;

        _lblStatus = new Label
        {
            ForeColor = Color.Firebrick,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter
        };

        panel.Controls.Add(lblUser, 0, 0);
        panel.Controls.Add(_txtUser, 1, 0);
        panel.Controls.Add(lblPass, 0, 1);
        panel.Controls.Add(_txtPass, 1, 1);
        panel.Controls.Add(btnLogin, 1, 2);
        panel.Controls.Add(btnExit, 0, 2);
        panel.SetColumnSpan(_lblStatus, 2);
        panel.Controls.Add(_lblStatus, 0, 3);

        Controls.Add(panel);
        Controls.Add(title);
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
