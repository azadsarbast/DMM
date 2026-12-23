using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace DMM.App;

public sealed class MainForm : Form
{
    private readonly DatabaseService _db;
    private readonly Panel _contentArea = new() { Dock = DockStyle.Fill, Padding = new Padding(20), BackColor = Color.FromArgb(241, 245, 249) };
    private readonly Label _lblPageTitle = new();
    private readonly List<Button> _navButtons = new();

    private readonly DataGridView _gridCustomers = CreateGrid();
    private readonly DataGridView _gridSuppliers = CreateGrid();
    private readonly DataGridView _gridCustomerDebts = CreateGrid();
    private readonly DataGridView _gridSupplierDebts = CreateGrid();
    private readonly DataGridView _gridCustomerPayments = CreateGrid();
    private readonly DataGridView _gridSupplierPayments = CreateGrid();
    private readonly DataGridView _gridUsers = CreateGrid();

    private readonly Label _cardCustomersVal = CreateCardValueLabel();
    private readonly Label _cardSuppliersVal = CreateCardValueLabel();
    private readonly Label _cardCustDebitVal = CreateCardValueLabel();
    private readonly Label _cardSuppDebitVal = CreateCardValueLabel();

    private readonly Dictionary<string, Control> _views = new();

    private static readonly Color SidebarBg = Color.FromArgb(15, 23, 42);
    private static readonly Color SidebarHover = Color.FromArgb(30, 41, 59);
    private static readonly Color Accent = Color.FromArgb(79, 70, 229);
    private static readonly Color Emerald = Color.FromArgb(5, 150, 105);
    private static readonly Color Rose = Color.FromArgb(220, 38, 38);
    private static readonly Color SlateText = Color.FromArgb(15, 23, 42);

    public MainForm(DatabaseService db, string userName, string role)
    {
        _db = db;

        Text = $"DMM — نظام إدارة الديون ({userName})";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        Size = new Size(1280, 760);
        MinimumSize = new Size(1000, 640);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5F);
        BackColor = Color.FromArgb(241, 245, 249);

        // Sidebar
        var sidebar = new Panel
        {
            Dock = DockStyle.Right,
            Width = 230,
            BackColor = SidebarBg,
            Padding = new Padding(12, 16, 12, 16)
        };

        var logo = new Label
        {
            Text = "DMM Master",
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = Color.FromArgb(129, 140, 248),
            Dock = DockStyle.Top,
            Height = 44,
            TextAlign = ContentAlignment.MiddleCenter
        };

        var subLogo = new Label
        {
            Text = $"{userName}  •  {role}",
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.FromArgb(148, 163, 184),
            Dock = DockStyle.Top,
            Height = 28,
            TextAlign = ContentAlignment.TopCenter
        };

        var navPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(0, 12, 0, 0)
        };

        navPanel.Controls.Add(CreateNavButton("العملاء", "customers"));
        navPanel.Controls.Add(CreateNavButton("الموردون", "suppliers"));
        navPanel.Controls.Add(CreateNavButton("ديون العملاء", "cust_debts"));
        navPanel.Controls.Add(CreateNavButton("ديون الموردين", "supp_debts"));
        navPanel.Controls.Add(CreateNavButton("دفعات العملاء", "cust_pay"));
        navPanel.Controls.Add(CreateNavButton("دفعات الموردين", "supp_pay"));
        navPanel.Controls.Add(CreateNavButton("المستخدمون", "users"));

        var footer = new Label
        {
            Text = "SQL Server: DBDMM",
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.FromArgb(100, 116, 139),
            Dock = DockStyle.Bottom,
            Height = 28,
            TextAlign = ContentAlignment.MiddleCenter
        };

        sidebar.Controls.Add(navPanel);
        sidebar.Controls.Add(footer);
        sidebar.Controls.Add(subLogo);
        sidebar.Controls.Add(logo);

        // Top header bar
        var topBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 64,
            BackColor = Color.White,
            Padding = new Padding(24, 12, 24, 12)
        };
        _lblPageTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        _lblPageTitle.ForeColor = SlateText;
        _lblPageTitle.Dock = DockStyle.Right;
        _lblPageTitle.AutoSize = true;
        _lblPageTitle.TextAlign = ContentAlignment.MiddleRight;

        var btnRefreshTop = CreateActionButton("تحديث البيانات", Accent, (_, _) => LoadAllData());
        btnRefreshTop.Dock = DockStyle.Left;

        topBar.Controls.Add(btnRefreshTop);
        topBar.Controls.Add(_lblPageTitle);

        // Summary KPI Cards row
        var cardsRow = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 96,
            ColumnCount = 4,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 16),
            Padding = new Padding(0, 0, 0, 12)
        };
        for (var i = 0; i < 4; i++)
        {
            cardsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        }

        cardsRow.Controls.Add(CreateSummaryCard("إجمالي العملاء", _cardCustomersVal, Color.FromArgb(79, 70, 229)), 0, 0);
        cardsRow.Controls.Add(CreateSummaryCard("إجمالي الموردين", _cardSuppliersVal, Color.FromArgb(14, 165, 233)), 1, 0);
        cardsRow.Controls.Add(CreateSummaryCard("ديون العملاء", _cardCustDebitVal, Color.FromArgb(220, 38, 38)), 2, 0);
        cardsRow.Controls.Add(CreateSummaryCard("ديون الموردين", _cardSuppDebitVal, Color.FromArgb(217, 119, 6)), 3, 0);

        // Build Views
        _views["customers"] = BuildTableCard("العملاء", _gridCustomers, "TB_Customers", "إضافة عميل", () => AddParty(true));
        _views["suppliers"] = BuildTableCard("الموردون", _gridSuppliers, "TB_Suppliers", "إضافة مورد", () => AddParty(false));
        _views["cust_debts"] = BuildTableCard("ديون العملاء", _gridCustomerDebts, "TB_Debit_Customer", "إضافة دين عميل", () => AddDebt(true));
        _views["supp_debts"] = BuildTableCard("ديون الموردين", _gridSupplierDebts, "TB_Debit_Supplier", "إضافة دين مورد", () => AddDebt(false));
        _views["cust_pay"] = BuildTableCard("دفعات العملاء", _gridCustomerPayments, "TB_PaymentCustomers", "إضافة دفعة عميل", () => AddPayment(true));
        _views["supp_pay"] = BuildTableCard("دفعات الموردين", _gridSupplierPayments, "TB_PaymentSupplier", "إضافة دفعة مورد", () => AddPayment(false));
        _views["users"] = BuildTableCard("المستخدمون", _gridUsers, "TB_User", "إضافة مستخدم", AddUser);

        var mainContainer = new Panel { Dock = DockStyle.Fill };
        var bodyHost = new Panel { Dock = DockStyle.Fill };
        foreach (var view in _views.Values)
        {
            view.Dock = DockStyle.Fill;
            view.Visible = false;
            bodyHost.Controls.Add(view);
        }

        _contentArea.Controls.Add(bodyHost);
        _contentArea.Controls.Add(cardsRow);

        mainContainer.Controls.Add(_contentArea);
        mainContainer.Controls.Add(topBar);

        Controls.Add(mainContainer);
        Controls.Add(sidebar);

        LoadAllData();
        SwitchView("customers", "العملاء");
    }

    private Button CreateNavButton(string text, string key)
    {
        var btn = new Button
        {
            Text = text,
            Tag = key,
            Width = 204,
            Height = 44,
            FlatStyle = FlatStyle.Flat,
            BackColor = SidebarBg,
            ForeColor = Color.FromArgb(203, 213, 225),
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleRight,
            Padding = new Padding(12, 0, 14, 0),
            Margin = new Padding(0, 2, 0, 2),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = SidebarHover;
        btn.Click += (_, _) => SwitchView(key, text);
        _navButtons.Add(btn);
        return btn;
    }

    private void SwitchView(string key, string title)
    {
        foreach (var kv in _views)
        {
            kv.Value.Visible = kv.Key == key;
        }
        foreach (var btn in _navButtons)
        {
            var isActive = (string?)btn.Tag == key;
            btn.BackColor = isActive ? Accent : SidebarBg;
            btn.ForeColor = isActive ? Color.White : Color.FromArgb(203, 213, 225);
        }
        _lblPageTitle.Text = title;
    }

    private static Label CreateCardValueLabel() => new()
    {
        Text = "0",
        Font = new Font("Segoe UI", 18F, FontStyle.Bold),
        ForeColor = SlateText,
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleRight
    };

    private static Panel CreateSummaryCard(string title, Label valueLabel, Color accentColor)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(6, 0, 6, 0),
            Padding = new Padding(16, 10, 16, 10)
        };

        var strip = new Panel
        {
            Dock = DockStyle.Right,
            Width = 5,
            BackColor = accentColor
        };

        var lbl = new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(100, 116, 139),
            Dock = DockStyle.Top,
            Height = 24,
            TextAlign = ContentAlignment.MiddleRight
        };

        card.Controls.Add(valueLabel);
        card.Controls.Add(lbl);
        card.Controls.Add(strip);
        return card;
    }

    private Panel BuildTableCard(string title, DataGridView grid, string tableName, string addText, Action onAdd)
    {
        var card = new Panel
        {
            BackColor = Color.White,
            Padding = new Padding(16)
        };

        var bar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 48,
            Padding = new Padding(0, 0, 0, 10)
        };

        var lbl = new Label
        {
            Text = $"قائمة {title}",
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = SlateText,
            Dock = DockStyle.Right,
            AutoSize = true,
            TextAlign = ContentAlignment.MiddleRight
        };

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Left,
            AutoSize = true,
            WrapContents = false
        };

        actions.Controls.Add(CreateActionButton(addText, Emerald, (_, _) => onAdd()));
        actions.Controls.Add(CreateActionButton("حذف المحدد", Rose, (_, _) => DeleteSelected(grid, tableName)));

        bar.Controls.Add(actions);
        bar.Controls.Add(lbl);

        card.Controls.Add(grid);
        card.Controls.Add(bar);
        return card;
    }

    private static DataGridView CreateGrid()
    {
        var g = new DataGridView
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
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = Color.FromArgb(226, 232, 240),
            RowHeadersVisible = false,
            EnableHeadersVisualStyles = false,
            RowTemplate = { Height = 36 }
        };

        g.ColumnHeadersHeight = 40;
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

        g.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        g.DefaultCellStyle.ForeColor = SlateText;
        g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 231, 255);
        g.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 27, 75);
        g.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

        return g;
    }

    private static Button CreateActionButton(string text, Color backColor, EventHandler onClick)
    {
        var btn = new Button
        {
            Text = text,
            AutoSize = true,
            Height = 36,
            Padding = new Padding(14, 4, 14, 4),
            Margin = new Padding(4, 0, 4, 0),
            BackColor = backColor,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.Click += onClick;
        return btn;
    }

    private void LoadAllData()
    {
        var customers = _db.Query("SELECT ID, FullName AS [الاسم الكامل], PhoneNumber AS [الهاتف], Address AS [العنوان], Debit AS [الدين], DateAndTime AS [التاريخ] FROM dbo.TB_Customers ORDER BY ID DESC");
        var suppliers = _db.Query("SELECT ID, FullName AS [الاسم الكامل], PhoneNumber AS [الهاتف], Address AS [العنوان], Debit AS [الدين], DateAndTime AS [التاريخ] FROM dbo.TB_Suppliers ORDER BY ID DESC");

        _gridCustomers.DataSource = customers;
        _gridSuppliers.DataSource = suppliers;
        _gridCustomerDebts.DataSource = _db.Query("SELECT ID, SupplierName AS [العميل], FullName AS [الوصف], Debit AS [المبلغ], DateAndTime AS [التاريخ] FROM dbo.TB_Debit_Customer ORDER BY ID DESC");
        _gridSupplierDebts.DataSource = _db.Query("SELECT ID, SupplierName AS [المورد], FullName AS [الوصف], Debit AS [المبلغ], DateAndTime AS [التاريخ] FROM dbo.TB_Debit_Supplier ORDER BY ID DESC");
        _gridCustomerPayments.DataSource = _db.Query("SELECT ID, SupplierName AS [العميل], Payment AS [الدفعة], DateAndTime AS [التاريخ] FROM dbo.TB_PaymentCustomers ORDER BY ID DESC");
        _gridSupplierPayments.DataSource = _db.Query("SELECT ID, SupplierName AS [المورد], Payment AS [الدفعة], DateAndTime AS [التاريخ] FROM dbo.TB_PaymentSupplier ORDER BY ID DESC");
        _gridUsers.DataSource = _db.Query("SELECT ID, FullName AS [الاسم], UserName AS [اسم المستخدم], Role AS [الصلاحية], DateAndTime AS [التاريخ] FROM dbo.TB_User ORDER BY ID DESC");

        double custDebtSum = 0;
        foreach (DataRow row in customers.Rows)
            if (row["الدين"] != DBNull.Value) custDebtSum += Convert.ToDouble(row["الدين"]);

        double suppDebtSum = 0;
        foreach (DataRow row in suppliers.Rows)
            if (row["الدين"] != DBNull.Value) suppDebtSum += Convert.ToDouble(row["الدين"]);

        _cardCustomersVal.Text = customers.Rows.Count.ToString();
        _cardSuppliersVal.Text = suppliers.Rows.Count.ToString();
        _cardCustDebitVal.Text = custDebtSum.ToString("N2");
        _cardSuppDebitVal.Text = suppDebtSum.ToString("N2");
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
            return;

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
            return;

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
            return;

        var found = _db.Query($"SELECT TOP 1 ID FROM dbo.{partyTable} WHERE FullName = @n", new SqlParameter("@n", values[0]));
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
            return;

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
            return;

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
            BackColor = Color.White,
            Size = new Size(440, 140 + labels.Length * 44)
        };

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            ColumnCount = 2,
            RowCount = labels.Length + 1
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));

        var inputs = new TextBox[labels.Length];
        for (var i = 0; i < labels.Length; i++)
        {
            panel.Controls.Add(new Label { Text = labels[i] + ":", AutoSize = true, Anchor = AnchorStyles.Right, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) }, 0, i);
            inputs[i] = new TextBox { Dock = DockStyle.Fill, BorderStyle = BorderStyle.FixedSingle };
            panel.Controls.Add(inputs[i], 1, i);
        }

        var btnOk = CreateActionButton("حفظ", Emerald, (_, _) => dialog.DialogResult = DialogResult.OK);
        var btnCancel = CreateActionButton("إلغاء", Color.FromArgb(100, 116, 139), (_, _) => dialog.DialogResult = DialogResult.Cancel);
        btnOk.Dock = DockStyle.Fill;
        btnCancel.Dock = DockStyle.Fill;
        panel.Controls.Add(btnCancel, 0, labels.Length);
        panel.Controls.Add(btnOk, 1, labels.Length);

        dialog.Controls.Add(panel);
        dialog.AcceptButton = btnOk;
        dialog.CancelButton = btnCancel;

        if (dialog.ShowDialog() != DialogResult.OK)
            return null;

        return inputs.Select(x => x.Text.Trim()).ToArray();
    }
}
