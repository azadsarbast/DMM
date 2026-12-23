using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace DMM.App;

public sealed class MainForm : Form
{
    private readonly DatabaseService _db;
    private readonly TabControl _tabs = new();

    private readonly DataGridView _gridCustomers = CreateGrid();
    private readonly DataGridView _gridSuppliers = CreateGrid();
    private readonly DataGridView _gridCustomerDebts = CreateGrid();
    private readonly DataGridView _gridSupplierDebts = CreateGrid();
    private readonly DataGridView _gridCustomerPayments = CreateGrid();
    private readonly DataGridView _gridSupplierPayments = CreateGrid();
    private readonly DataGridView _gridUsers = CreateGrid();

    private readonly Label _lblSummary = new();

    public MainForm(DatabaseService db, string userName, string role)
    {
        _db = db;

        Text = $"نظام إدارة الديون (DMM) - {userName} ({role})";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(960, 620);
        Font = new Font("Segoe UI", 9.5F);
        BackColor = Color.FromArgb(245, 247, 250);

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 64,
            BackColor = Color.FromArgb(30, 58, 138),
            Padding = new Padding(16, 8, 16, 8)
        };

        var title = new Label
        {
            Text = "نظام إدارة الديون (DMM) - SQL Server",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            AutoSize = true,
            Dock = DockStyle.Right,
            TextAlign = ContentAlignment.MiddleRight
        };

        _lblSummary.ForeColor = Color.FromArgb(219, 234, 254);
        _lblSummary.Font = new Font("Segoe UI", 10F);
        _lblSummary.AutoSize = true;
        _lblSummary.Dock = DockStyle.Left;
        _lblSummary.TextAlign = ContentAlignment.MiddleLeft;

        header.Controls.Add(_lblSummary);
        header.Controls.Add(title);

        _tabs.Dock = DockStyle.Fill;
        _tabs.TabPages.Add(BuildCustomersTab());
        _tabs.TabPages.Add(BuildSuppliersTab());
        _tabs.TabPages.Add(BuildDebtTab("ديون العملاء", _gridCustomerDebts, isCustomer: true));
        _tabs.TabPages.Add(BuildDebtTab("ديون الموردين", _gridSupplierDebts, isCustomer: false));
        _tabs.TabPages.Add(BuildPaymentTab("دفعات العملاء", _gridCustomerPayments, isCustomer: true));
        _tabs.TabPages.Add(BuildPaymentTab("دفعات الموردين", _gridSupplierPayments, isCustomer: false));
        _tabs.TabPages.Add(BuildUsersTab());

        Controls.Add(_tabs);
        Controls.Add(header);

        LoadAllData();
    }

    private static DataGridView CreateGrid()
    {
        return new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            RowHeadersVisible = false
        };
    }

    private static Button CreateButton(string text, Color backColor, EventHandler onClick)
    {
        var btn = new Button
        {
            Text = text,
            AutoSize = true,
            Padding = new Padding(12, 5, 12, 5),
            Margin = new Padding(4),
            BackColor = backColor,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.Click += onClick;
        return btn;
    }

    private TabPage BuildCustomersTab()
    {
        var page = new TabPage("العملاء");
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(6) };

        bar.Controls.Add(CreateButton("إضافة عميل", Color.FromArgb(22, 163, 74), (_, _) => AddParty(true)));
        bar.Controls.Add(CreateButton("حذف المحدد", Color.FromArgb(220, 38, 38), (_, _) => DeleteSelected(_gridCustomers, "TB_Customers")));
        bar.Controls.Add(CreateButton("تحديث", Color.FromArgb(37, 99, 235), (_, _) => LoadAllData()));

        page.Controls.Add(_gridCustomers);
        page.Controls.Add(bar);
        return page;
    }

    private TabPage BuildSuppliersTab()
    {
        var page = new TabPage("الموردون");
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(6) };

        bar.Controls.Add(CreateButton("إضافة مورد", Color.FromArgb(22, 163, 74), (_, _) => AddParty(false)));
        bar.Controls.Add(CreateButton("حذف المحدد", Color.FromArgb(220, 38, 38), (_, _) => DeleteSelected(_gridSuppliers, "TB_Suppliers")));
        bar.Controls.Add(CreateButton("تحديث", Color.FromArgb(37, 99, 235), (_, _) => LoadAllData()));

        page.Controls.Add(_gridSuppliers);
        page.Controls.Add(bar);
        return page;
    }

    private TabPage BuildDebtTab(string title, DataGridView grid, bool isCustomer)
    {
        var page = new TabPage(title);
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(6) };

        var table = isCustomer ? "TB_Debit_Customer" : "TB_Debit_Supplier";
        bar.Controls.Add(CreateButton("إضافة دين", Color.FromArgb(22, 163, 74), (_, _) => AddDebt(isCustomer)));
        bar.Controls.Add(CreateButton("حذف المحدد", Color.FromArgb(220, 38, 38), (_, _) => DeleteSelected(grid, table)));
        bar.Controls.Add(CreateButton("تحديث", Color.FromArgb(37, 99, 235), (_, _) => LoadAllData()));

        page.Controls.Add(grid);
        page.Controls.Add(bar);
        return page;
    }

    private TabPage BuildPaymentTab(string title, DataGridView grid, bool isCustomer)
    {
        var page = new TabPage(title);
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(6) };

        var table = isCustomer ? "TB_PaymentCustomers" : "TB_PaymentSupplier";
        bar.Controls.Add(CreateButton("إضافة دفعة", Color.FromArgb(22, 163, 74), (_, _) => AddPayment(isCustomer)));
        bar.Controls.Add(CreateButton("حذف المحدد", Color.FromArgb(220, 38, 38), (_, _) => DeleteSelected(grid, table)));
        bar.Controls.Add(CreateButton("تحديث", Color.FromArgb(37, 99, 235), (_, _) => LoadAllData()));

        page.Controls.Add(grid);
        page.Controls.Add(bar);
        return page;
    }

    private TabPage BuildUsersTab()
    {
        var page = new TabPage("المستخدمون");
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(6) };

        bar.Controls.Add(CreateButton("إضافة مستخدم", Color.FromArgb(22, 163, 74), (_, _) => AddUser()));
        bar.Controls.Add(CreateButton("حذف المحدد", Color.FromArgb(220, 38, 38), (_, _) => DeleteSelected(_gridUsers, "TB_User")));
        bar.Controls.Add(CreateButton("تحديث", Color.FromArgb(37, 99, 235), (_, _) => LoadAllData()));

        page.Controls.Add(_gridUsers);
        page.Controls.Add(bar);
        return page;
    }

    private void LoadAllData()
    {
        _gridCustomers.DataSource = _db.Query("SELECT ID, FullName AS [الاسم الكامل], PhoneNumber AS [الهاتف], Address AS [العنوان], Debit AS [الدين], DateAndTime AS [التاريخ] FROM dbo.TB_Customers ORDER BY ID DESC");
        _gridSuppliers.DataSource = _db.Query("SELECT ID, FullName AS [الاسم الكامل], PhoneNumber AS [الهاتف], Address AS [العنوان], Debit AS [الدين], DateAndTime AS [التاريخ] FROM dbo.TB_Suppliers ORDER BY ID DESC");
        _gridCustomerDebts.DataSource = _db.Query("SELECT ID, SupplierName AS [العميل], FullName AS [الوصف], Debit AS [المبلغ], DateAndTime AS [التاريخ] FROM dbo.TB_Debit_Customer ORDER BY ID DESC");
        _gridSupplierDebts.DataSource = _db.Query("SELECT ID, SupplierName AS [المورد], FullName AS [الوصف], Debit AS [المبلغ], DateAndTime AS [التاريخ] FROM dbo.TB_Debit_Supplier ORDER BY ID DESC");
        _gridCustomerPayments.DataSource = _db.Query("SELECT ID, SupplierName AS [العميل], Payment AS [الدفعة], DateAndTime AS [التاريخ] FROM dbo.TB_PaymentCustomers ORDER BY ID DESC");
        _gridSupplierPayments.DataSource = _db.Query("SELECT ID, SupplierName AS [المورد], Payment AS [الدفعة], DateAndTime AS [التاريخ] FROM dbo.TB_PaymentSupplier ORDER BY ID DESC");
        _gridUsers.DataSource = _db.Query("SELECT ID, FullName AS [الاسم], UserName AS [اسم المستخدم], Role AS [الصلاحية], DateAndTime AS [التاريخ] FROM dbo.TB_User ORDER BY ID DESC");

        var cCount = ((DataTable)_gridCustomers.DataSource).Rows.Count;
        var sCount = ((DataTable)_gridSuppliers.DataSource).Rows.Count;
        _lblSummary.Text = $"العملاء: {cCount}   |   الموردون: {sCount}";
    }

    private void DeleteSelected(DataGridView grid, string tableName)
    {
        if (grid.SelectedRows.Count == 0)
        {
            MessageBox.Show("يرجى تحديد سجل أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var id = Convert.ToInt32(grid.SelectedRows[0].Cells["ID"].Value);
        if (MessageBox.Show("هل أنت متأكد من حذف السجل المحدد؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _db.Execute($"DELETE FROM dbo.{tableName} WHERE ID = @id", new SqlParameter("@id", id));
            LoadAllData();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"تعذر الحذف:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AddParty(bool isCustomer)
    {
        var label = isCustomer ? "عميل" : "مورد";
        var table = isCustomer ? "TB_Customers" : "TB_Suppliers";

        var values = PromptFields($"إضافة {label} جديد", new[] { "الاسم الكامل", "رقم الهاتف", "العنوان", "الدين الابتدائي" });
        if (values is null || string.IsNullOrWhiteSpace(values[0]))
        {
            return;
        }

        double.TryParse(values[3], out var debit);
        _db.Execute(
            $"INSERT INTO dbo.{table} (FullName, PhoneNumber, Address, Debit, DateAndTime) VALUES (@n, @p, @a, @d, GETDATE())",
            new SqlParameter("@n", values[0]),
            new SqlParameter("@p", values[1]),
            new SqlParameter("@a", values[2]),
            new SqlParameter("@d", debit));

        LoadAllData();
    }

    private void AddDebt(bool isCustomer)
    {
        var label = isCustomer ? "عميل" : "مورد";
        var partyTable = isCustomer ? "TB_Customers" : "TB_Suppliers";
        var debtTable = isCustomer ? "TB_Debit_Customer" : "TB_Debit_Supplier";

        var values = PromptFields($"إضافة دين {label}", new[] { $"اسم {label}", "الوصف", "المبلغ" });
        if (values is null || !double.TryParse(values[2], out var amount))
        {
            return;
        }

        var found = _db.Query($"SELECT TOP 1 ID, FullName FROM dbo.{partyTable} WHERE FullName = @n", new SqlParameter("@n", values[0]));
        object idVal = found.Rows.Count > 0 ? found.Rows[0]["ID"] : DBNull.Value;

        _db.Execute(
            $"INSERT INTO dbo.{debtTable} (ID_Supplier, SupplierName, FullName, Debit, DateAndTime) VALUES (@id, @sn, @fn, @d, GETDATE())",
            new SqlParameter("@id", idVal),
            new SqlParameter("@sn", values[0]),
            new SqlParameter("@fn", values[1]),
            new SqlParameter("@d", amount));

        if (idVal is int partyId)
        {
            _db.Execute($"UPDATE dbo.{partyTable} SET Debit = ISNULL(Debit, 0) + @d WHERE ID = @id",
                new SqlParameter("@d", amount), new SqlParameter("@id", partyId));
        }

        LoadAllData();
    }

    private void AddPayment(bool isCustomer)
    {
        var label = isCustomer ? "عميل" : "مورد";
        var partyTable = isCustomer ? "TB_Customers" : "TB_Suppliers";
        var payTable = isCustomer ? "TB_PaymentCustomers" : "TB_PaymentSupplier";

        var values = PromptFields($"إضافة دفعة {label}", new[] { $"اسم {label}", "مبلغ الدفعة" });
        if (values is null || !double.TryParse(values[1], out var amount))
        {
            return;
        }

        var found = _db.Query($"SELECT TOP 1 ID FROM dbo.{partyTable} WHERE FullName = @n", new SqlParameter("@n", values[0]));
        object idVal = found.Rows.Count > 0 ? found.Rows[0]["ID"] : DBNull.Value;

        _db.Execute(
            $"INSERT INTO dbo.{payTable} (ID_Supplier, SupplierName, Payment, DateAndTime) VALUES (@id, @sn, @p, GETDATE())",
            new SqlParameter("@id", idVal),
            new SqlParameter("@sn", values[0]),
            new SqlParameter("@p", amount));

        if (idVal is int partyId)
        {
            _db.Execute($"UPDATE dbo.{partyTable} SET Debit = ISNULL(Debit, 0) - @p WHERE ID = @id",
                new SqlParameter("@p", amount), new SqlParameter("@id", partyId));
        }

        LoadAllData();
    }

    private void AddUser()
    {
        var values = PromptFields("إضافة مستخدم جديد", new[] { "الاسم الكامل", "اسم المستخدم", "كلمة المرور", "الصلاحية" });
        if (values is null || string.IsNullOrWhiteSpace(values[1]) || string.IsNullOrWhiteSpace(values[2]))
        {
            return;
        }

        _db.Execute(
            "INSERT INTO dbo.TB_User (FullName, UserName, Password, Role, DateAndTime) VALUES (@f, @u, @p, @r, GETDATE())",
            new SqlParameter("@f", values[0]),
            new SqlParameter("@u", values[1]),
            new SqlParameter("@p", values[2]),
            new SqlParameter("@r", string.IsNullOrWhiteSpace(values[3]) ? "مستخدم" : values[3]));

        LoadAllData();
    }

    private static string[]? PromptFields(string title, string[] labels)
    {
        using var dialog = new Form
        {
            Text = title,
            RightToLeft = RightToLeft.Yes,
            RightToLeftLayout = true,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            StartPosition = FormStartPosition.CenterParent,
            Size = new Size(420, 120 + labels.Length * 42)
        };

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            ColumnCount = 2,
            RowCount = labels.Length + 1
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));

        var inputs = new TextBox[labels.Length];
        for (var i = 0; i < labels.Length; i++)
        {
            panel.Controls.Add(new Label { Text = labels[i] + ":", AutoSize = true, Anchor = AnchorStyles.Right }, 0, i);
            inputs[i] = new TextBox { Dock = DockStyle.Fill };
            panel.Controls.Add(inputs[i], 1, i);
        }

        var btnOk = new Button { Text = "حفظ", DialogResult = DialogResult.OK, Dock = DockStyle.Fill };
        var btnCancel = new Button { Text = "إلغاء", DialogResult = DialogResult.Cancel, Dock = DockStyle.Fill };
        panel.Controls.Add(btnCancel, 0, labels.Length);
        panel.Controls.Add(btnOk, 1, labels.Length);

        dialog.Controls.Add(panel);
        dialog.AcceptButton = btnOk;
        dialog.CancelButton = btnCancel;

        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return null;
        }

        return inputs.Select(x => x.Text.Trim()).ToArray();
    }
}
