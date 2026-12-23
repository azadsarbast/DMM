using System.Diagnostics;
using System.Globalization;

namespace DMM.Modern;

internal sealed class MainForm : Form
{
    private static readonly Color Ink = Color.FromArgb(27, 39, 61);
    private static readonly Color Muted = Color.FromArgb(119, 132, 151);
    private static readonly Color Accent = Color.FromArgb(20, 159, 144);
    private static readonly Color Canvas = Color.FromArgb(245, 247, 250);
    private static readonly Color Line = Color.FromArgb(229, 234, 240);
    private readonly DmmStore _store;
    private readonly Panel _content = new() { Dock = DockStyle.Fill, Padding = new Padding(28, 22, 28, 18), BackColor = Canvas };
    private readonly Panel _body = new() { Dock = DockStyle.Fill, BackColor = Canvas };
    private readonly Label _title = new() { AutoSize = true, Font = new Font("Segoe UI", 21, FontStyle.Bold), ForeColor = Ink };
    private readonly Label _subtitle = new() { AutoSize = true, Font = new Font("Segoe UI", 10), ForeColor = Muted };
    private readonly Button _primary = new() { Width = 142, Height = 44, FlatStyle = FlatStyle.Flat, BackColor = Accent, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
    private readonly Label _status = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, ForeColor = Muted, Padding = new Padding(8, 0, 16, 0) };
    private readonly string _currency = "د.ع";
    private string _page = "الرئيسية";
    private TextBox? _partySearch;

    public MainForm(DmmStore store)
    {
        _store = store;
        Text = "DMM Master";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(800, 500);
        Size = new Size(1440, 900);
        WindowState = FormWindowState.Maximized;
        BackColor = Canvas;
        Font = new Font("Segoe UI", 9.5f);
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        FormBorderStyle = FormBorderStyle.Sizable;
        KeyPreview = true;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.F5) RenderPage(); };

        var shell = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Canvas, RightToLeft = RightToLeft.Yes };
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 246));
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        shell.Controls.Add(BuildSidebar(), 0, 0);
        shell.Controls.Add(_content, 1, 0);
        Controls.Add(shell);
        BuildContent();
        RenderPage();
    }

    private Control BuildSidebar()
    {
        var side = new Panel { Dock = DockStyle.Fill, BackColor = Ink, Padding = new Padding(16, 22, 16, 16) };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Ink };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 94));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));

        var brand = new Panel { Dock = DockStyle.Fill, BackColor = Ink };
        var mark = new Label { Text = "D", TextAlign = ContentAlignment.MiddleCenter, BackColor = Accent, ForeColor = Color.White, Font = new Font("Segoe UI", 20, FontStyle.Bold), Size = new Size(44, 44), Location = new Point(164, 4) };
        var brandName = new Label { Text = "DMM MASTER", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.White, Size = new Size(145, 24), Location = new Point(8, 1), TextAlign = ContentAlignment.MiddleLeft };
        var brandSub = new Label { Text = "إدارة أعمالك بوضوح", Font = new Font("Segoe UI", 8.5f), ForeColor = Color.FromArgb(165, 178, 197), Size = new Size(145, 24), Location = new Point(8, 26), TextAlign = ContentAlignment.MiddleLeft };
        brand.Controls.AddRange(new Control[] { mark, brandName, brandSub });

        var nav = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, BackColor = Ink, Padding = new Padding(0, 8, 0, 0) };
        AddNav(nav, "⌂", "الرئيسية");
        AddNav(nav, "♙", "العملاء");
        AddNav(nav, "▣", "الموردون");
        AddNav(nav, "↕", "الحركات المالية");
        AddNav(nav, "▤", "التقارير");
        AddNav(nav, "⚙", "الإعدادات");

        var footer = new Panel { Dock = DockStyle.Fill, BackColor = Ink };
        var line = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Color.FromArgb(67, 79, 100) };
        var local = new Label { Text = "●  حفظ محلي تلقائي", AutoSize = true, ForeColor = Color.FromArgb(167, 193, 190), Font = new Font("Segoe UI", 9), Location = new Point(5, 22) };
        var version = new Label { Text = "DMM Master  ·  الإصدار 2.0", AutoSize = true, ForeColor = Color.FromArgb(145, 158, 179), Font = new Font("Segoe UI", 8), Location = new Point(5, 51) };
        footer.Controls.AddRange(new Control[] { line, local, version });
        layout.Controls.Add(brand, 0, 0);
        layout.Controls.Add(nav, 0, 1);
        layout.Controls.Add(footer, 0, 2);
        side.Controls.Add(layout);
        return side;
    }

    private void AddNav(FlowLayoutPanel nav, string icon, string caption)
    {
        var button = new Button
        {
            Text = icon + "     " + caption,
            Width = 212,
            Height = 48,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(16, 0, 8, 0),
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderSize = 0 },
            BackColor = caption == _page ? Color.FromArgb(44, 59, 83) : Ink,
            ForeColor = caption == _page ? Color.White : Color.FromArgb(194, 204, 217),
            Font = new Font("Segoe UI", 10),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 3, 0, 3),
            RightToLeft = RightToLeft.Yes
        };
        button.Click += (_, _) => { _page = caption; RenderPage(); };
        nav.Controls.Add(button);
    }

    private void BuildContent()
    {
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Canvas };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));

        var header = new Panel { Dock = DockStyle.Fill, BackColor = Canvas, RightToLeft = RightToLeft.Yes };
        var headerLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Canvas, RightToLeft = RightToLeft.Yes };
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
        var heading = new Panel { Dock = DockStyle.Fill, BackColor = Canvas };
        _title.Dock = DockStyle.Top;
        _title.Height = 44;
        _title.TextAlign = ContentAlignment.MiddleRight;
        _subtitle.Dock = DockStyle.Top;
        _subtitle.Height = 28;
        _subtitle.TextAlign = ContentAlignment.MiddleRight;
        heading.Controls.Add(_subtitle);
        heading.Controls.Add(_title);
        _primary.Text = "+  إضافة عميل";
        _primary.FlatAppearance.BorderSize = 0;
        _primary.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        _primary.Click += (_, _) => AddPrimary();
        var actionHost = new Panel { Dock = DockStyle.Fill, BackColor = Canvas };
        _primary.Location = new Point(0, 13);
        actionHost.Controls.Add(_primary);
        headerLayout.Controls.Add(heading, 0, 0);
        headerLayout.Controls.Add(actionHost, 1, 0);
        header.Controls.Add(headerLayout);

        var statusPanel = new Panel { Dock = DockStyle.Fill, BackColor = Canvas };
        var statusLine = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Line };
        _status.Text = "جاهز  ·  البيانات محفوظة على هذا الجهاز";
        statusPanel.Controls.Add(_status);
        statusPanel.Controls.Add(statusLine);

        layout.Controls.Add(header, 0, 0);
        layout.Controls.Add(_body, 0, 1);
        layout.Controls.Add(statusPanel, 0, 2);
        _content.Controls.Add(layout);
    }

    private void RenderPage()
    {
        _body.Controls.Clear();
        _partySearch = null;
        var (description, action) = _page switch
        {
            "الرئيسية" => ("نظرة سريعة على حركة حساباتك", "+  إضافة عميل"),
            "العملاء" => ("ملفات العملاء والأرصدة المستحقة", "+  عميل جديد"),
            "الموردون" => ("الموردون والأرصدة المستحقة لهم", "+  مورد جديد"),
            "الحركات المالية" => ("سجّل الديون والتسديدات وتابعها", "+  حركة مالية"),
            "التقارير" => ("ملخص الأرصدة وتصدير البيانات", "تصدير Excel / CSV"),
            _ => ("اسم الشركة وموقع حفظ البيانات", "نسخ احتياطي")
        };
        _title.Text = _page == "الإعدادات" && !string.IsNullOrWhiteSpace(_store.Data.CompanyName) ? _store.Data.CompanyName : _page;
        _subtitle.Text = description;
        _primary.Text = action;

        if (_page == "الرئيسية") RenderDashboard();
        else if (_page is "العملاء" or "الموردون") RenderParties(_page == "العملاء" ? "عميل" : "مورد");
        else if (_page == "الحركات المالية") RenderEntries();
        else if (_page == "التقارير") RenderReports();
        else RenderSettings();
        RefreshNavigation();
    }

    private void RefreshNavigation()
    {
        foreach (Control control in Controls)
            if (control is TableLayoutPanel shell && shell.GetControlFromPosition(0, 0) is Panel side && side.Controls.Count > 0)
                foreach (Control c in side.Controls[0].Controls)
                    if (c is FlowLayoutPanel flow)
                        foreach (Control item in flow.Controls)
                            if (item is Button b)
                            {
                                var selected = b.Text.Contains(_page, StringComparison.Ordinal);
                                b.BackColor = selected ? Color.FromArgb(44, 59, 83) : Ink;
                                b.ForeColor = selected ? Color.White : Color.FromArgb(194, 204, 217);
                            }
    }

    private void AddPrimary()
    {
        try
        {
            if (_page == "الرئيسية") AddParty("عميل");
            else if (_page == "العملاء") AddParty("عميل");
            else if (_page == "الموردون") AddParty("مورد");
            else if (_page == "الحركات المالية") AddEntry();
            else if (_page == "التقارير") ExportReport();
            else Backup();
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void RenderDashboard()
    {
        var page = VerticalPage();
        var cards = MetricRow(
            MetricCard("العملاء", _store.Data.Parties.Count(x => x.Kind == "عميل").ToString("N0"), "إجمالي الملفات", Color.FromArgb(48, 105, 214)),
            MetricCard("الموردون", _store.Data.Parties.Count(x => x.Kind == "مورد").ToString("N0"), "إجمالي الملفات", Color.FromArgb(148, 96, 211)),
            MetricCard("مستحقات العملاء", Money(_store.TotalCustomerBalances), "بعد التسديد", Accent),
            MetricCard("مستحقات الموردين", Money(_store.TotalSupplierBalances), "بعد التسديد", Color.FromArgb(232, 143, 65)));
        page.Controls.Add(cards);

        var section = Section("آخر الحركات المالية", "تظهر أحدث 8 حركات مسجلة");
        var grid = CreateGrid(new[] { "التاريخ", "الاسم", "التصنيف", "البيان", "المبلغ" });
        var recent = _store.Data.Entries.OrderByDescending(x => x.Date).Take(8).ToList();
        foreach (var entry in recent)
        {
            var party = _store.Data.Parties.FirstOrDefault(x => x.Id == entry.PartyId);
            grid.Rows.Add(entry.Date.ToString("dd/MM/yyyy", CultureInfo.CurrentCulture), party?.Name ?? "ملف محذوف", party?.Kind ?? "—", entry.Kind, Money(entry.Amount));
        }
        if (recent.Count == 0) AddEmptyState(grid, "لا توجد حركات بعد — ابدأ بإضافة عميل أو مورد وحركة مالية.");
        section.Controls.Add(grid, 0, 1);
        page.Controls.Add(section);
        _body.Controls.Add(page);
    }

    private void RenderParties(string kind)
    {
        var page = VerticalPage();
        var toolbar = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Canvas, Padding = new Padding(0, 0, 0, 10) };
        var count = new Label { Text = $"{_store.Data.Parties.Count(x => x.Kind == kind)} {kind} مسجل", Dock = DockStyle.Right, Width = 180, TextAlign = ContentAlignment.MiddleRight, ForeColor = Muted };
        var gridRef = CreateGrid(new[] { "الاسم", "الهاتف", "العنوان", "الرصيد" });
        _partySearch = new TextBox { Width = 280, Height = 36, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle, PlaceholderText = "ابحث بالاسم أو الهاتف...", Dock = DockStyle.Left, RightToLeft = RightToLeft.Yes };
        _partySearch.TextChanged += (_, _) => FillPartyGrid(gridRef!, kind, _partySearch.Text);
        gridRef.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridRef.CellDoubleClick += (_, _) => EditSelected(gridRef, kind);
        toolbar.Controls.Add(count);
        toolbar.Controls.Add(_partySearch);

        var section = Section(kind == "عميل" ? "قائمة العملاء" : "قائمة الموردين", "انقر نقراً مزدوجاً على السجل لتعديله");
        section.Controls.Add(gridRef, 0, 1);
        page.Controls.Add(toolbar);
        page.Controls.Add(section);
        _body.Controls.Add(page);
        FillPartyGrid(gridRef, kind, "");
    }

    private void FillPartyGrid(DataGridView grid, string kind, string query)
    {
        grid.Rows.Clear();
        foreach (var party in _store.Data.Parties.Where(x => x.Kind == kind && (string.IsNullOrWhiteSpace(query) || x.Name.Contains(query, StringComparison.CurrentCultureIgnoreCase) || x.Phone.Contains(query, StringComparison.CurrentCultureIgnoreCase))).OrderBy(x => x.Name))
        {
            var index = grid.Rows.Add(party.Name, party.Phone, party.Address, Money(_store.Balance(party.Id)));
            grid.Rows[index].Tag = party.Id;
        }
        if (grid.Rows.Count == 0) AddEmptyState(grid, "لا توجد سجلات مطابقة. استخدم زر الإضافة لبدء القائمة.");
    }

    private void RenderEntries()
    {
        var page = VerticalPage();
        var toolbar = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Canvas };
        var filter = new ComboBox { Width = 220, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10), Dock = DockStyle.Left };
        filter.Items.AddRange(new object[] { "كل الحركات", "الديون فقط", "التسديدات فقط" });
        filter.SelectedIndex = 0;
        var grid = CreateGrid(new[] { "التاريخ", "الاسم", "النوع", "المبلغ", "ملاحظات" });
        filter.SelectedIndexChanged += (_, _) => FillEntryGrid(grid, filter.SelectedIndex);
        toolbar.Controls.Add(filter);
        var section = Section("سجل الحركات", "الدين يزيد الرصيد المستحق، والتسديد يخصم منه");
        section.Controls.Add(grid, 0, 1);
        page.Controls.Add(toolbar);
        page.Controls.Add(section);
        _body.Controls.Add(page);
        FillEntryGrid(grid, 0);
    }

    private void FillEntryGrid(DataGridView grid, int filterIndex)
    {
        grid.Rows.Clear();
        var entries = _store.Data.Entries.OrderByDescending(x => x.Date).Where(x => filterIndex == 0 || (filterIndex == 1 ? x.Kind == "دين" : x.Kind == "تسديد")).ToList();
        foreach (var entry in entries)
        {
            var party = _store.Data.Parties.FirstOrDefault(x => x.Id == entry.PartyId);
            grid.Rows.Add(entry.Date.ToString("dd/MM/yyyy", CultureInfo.CurrentCulture), party?.Name ?? "ملف محذوف", entry.Kind, Money(entry.Amount), entry.Note);
        }
        if (grid.Rows.Count == 0) AddEmptyState(grid, "لا توجد حركات في هذا العرض.");
    }

    private void RenderReports()
    {
        var page = VerticalPage();
        var cards = MetricRow(
            MetricCard("أرصدة العملاء", Money(_store.TotalCustomerBalances), "بعد التسديد", Accent),
            MetricCard("أرصدة الموردين", Money(_store.TotalSupplierBalances), "بعد التسديد", Color.FromArgb(232, 143, 65)),
            MetricCard("عدد الحركات", _store.Data.Entries.Count.ToString("N0"), "الديون والتسديدات", Color.FromArgb(48, 105, 214)));
        page.Controls.Add(cards);

        var grid = CreateGrid(new[] { "الاسم", "النوع", "الهاتف", "العنوان", "الرصيد" });
        foreach (var party in _store.Data.Parties.OrderBy(x => x.Kind).ThenBy(x => x.Name))
            grid.Rows.Add(party.Name, party.Kind, party.Phone, party.Address, Money(_store.Balance(party.Id)));
        if (grid.Rows.Count == 0) AddEmptyState(grid, "ستظهر ملخصات العملاء والموردين هنا بعد إضافة السجلات.");
        var section = Section("ملخص الأرصدة", "الرصيد الموجب يعني مبلغاً مستحقاً");
        section.Controls.Add(grid, 0, 1);
        page.Controls.Add(section);
        _body.Controls.Add(page);
    }

    private void RenderSettings()
    {
        var page = VerticalPage();
        var section = Section("إعدادات عامة", "تُحفظ بيانات الشركة محلياً على هذا الجهاز");
        var form = new TableLayoutPanel { Dock = DockStyle.Top, Height = 232, ColumnCount = 2, RowCount = 4, Padding = new Padding(26), BackColor = Color.White, RightToLeft = RightToLeft.Yes };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        var company = new TextBox { Text = _store.Data.CompanyName, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10), MaxLength = 80 };
        AddSettingRow(form, 0, "اسم المنشأة", company);
        AddSettingRow(form, 1, "مكان حفظ البيانات", new Label { Text = _store.DataPath, AutoEllipsis = true, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, ForeColor = Muted });
        AddSettingRow(form, 2, "آخر تعديل", new Label { Text = File.GetLastWriteTime(_store.DataPath).ToString("dd/MM/yyyy  HH:mm", CultureInfo.CurrentCulture), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, ForeColor = Muted });
        var save = MakeButton("حفظ الإعدادات", Accent, Color.White);
        save.Width = 145;
        save.Height = 38;
        save.Click += (_, _) =>
        {
            _store.Data.CompanyName = string.IsNullOrWhiteSpace(company.Text) ? "إدارة أعمالي" : company.Text.Trim();
            _store.Save();
            _status.Text = "تم حفظ الإعدادات";
            RenderPage();
        };
        form.Controls.Add(save, 1, 3);
        section.Controls.Add(form, 0, 1);
        page.Controls.Add(section);
        var info = new Label { Text = "لا يحتاج البرنامج إلى خادم SQL أو حساب DevExpress. ملف البيانات محلي ويمكنك إنشاء نسخة احتياطية من زر (نسخ احتياطي).", Dock = DockStyle.Top, Height = 62, ForeColor = Muted, Padding = new Padding(10, 18, 10, 0), Font = new Font("Segoe UI", 9.5f) };
        page.Controls.Add(info);
        _body.Controls.Add(page);
    }

    private static void AddSettingRow(TableLayoutPanel form, int row, string caption, Control value)
    {
        form.Controls.Add(new Label { Text = caption, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, ForeColor = Ink, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) }, 0, row);
        form.Controls.Add(value, 1, row);
    }

    private void AddParty(string kind)
    {
        using var dialog = new PartyDialog(kind);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        _store.Data.Parties.Add(dialog.Result);
        _store.Save();
        _status.Text = $"تمت إضافة {kind}: {dialog.Result.Name}";
        RenderPage();
    }

    private void EditSelected(DataGridView grid, string kind)
    {
        if (grid.CurrentRow?.Tag is not Guid id) return;
        var party = _store.Data.Parties.FirstOrDefault(x => x.Id == id);
        if (party is null) return;
        using var dialog = new PartyDialog(kind, party);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        party.Name = dialog.Result.Name;
        party.Phone = dialog.Result.Phone;
        party.Address = dialog.Result.Address;
        _store.Save();
        _status.Text = "تم تحديث بيانات السجل";
        RenderPage();
    }

    private void AddEntry()
    {
        if (_store.Data.Parties.Count == 0)
        {
            MessageBox.Show(this, "أضف عميلاً أو مورداً أولاً، ثم سجّل الحركة المالية.", "لا توجد ملفات", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var dialog = new EntryDialog(_store.Data.Parties);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        _store.Data.Entries.Add(dialog.Result);
        _store.Save();
        _status.Text = "تم حفظ الحركة المالية";
        RenderPage();
    }

    private void ExportReport()
    {
        using var dialog = new SaveFileDialog { Title = "تصدير تقرير الأرصدة", Filter = "CSV UTF-8 (*.csv)|*.csv", FileName = "DMM-report-" + DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".csv", AddExtension = true };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        _store.ExportCsv(dialog.FileName);
        _status.Text = "تم تصدير التقرير: " + dialog.FileName;
        if (MessageBox.Show(this, "تم حفظ التقرير. هل تريد فتحه الآن؟", "تم التصدير", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
    }

    private void Backup()
    {
        using var dialog = new SaveFileDialog { Title = "إنشاء نسخة احتياطية", Filter = "ملف بيانات DMM (*.json)|*.json", FileName = "DMM-backup-" + DateTime.Now.ToString("yyyyMMdd-HHmm", CultureInfo.InvariantCulture) + ".json", AddExtension = true };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        File.Copy(_store.DataPath, dialog.FileName, overwrite: true);
        _status.Text = "تم إنشاء النسخة الاحتياطية";
        MessageBox.Show(this, "حُفظت النسخة الاحتياطية بنجاح.", "نسخ احتياطي", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private Panel VerticalPage()
    {
        return new Panel { Dock = DockStyle.Fill, BackColor = Canvas };
    }

    private static Panel MetricCard(string label, string value, string hint, Color color)
    {
        var card = new Panel { Dock = DockStyle.Fill, Height = 110, BackColor = Color.White, Margin = new Padding(4, 0, 4, 0), Padding = new Padding(10, 10, 10, 8) };
        var stripe = new Panel { Width = 4, Dock = DockStyle.Right, BackColor = color };
        var l = new Label { Text = label, Dock = DockStyle.Top, Height = 24, ForeColor = Muted, Font = new Font("Segoe UI", 9.5f) };
        var v = new Label { Text = value, Dock = DockStyle.Top, Height = 39, ForeColor = Ink, Font = new Font("Segoe UI", 17, FontStyle.Bold), AutoEllipsis = true };
        var h = new Label { Text = hint, Dock = DockStyle.Fill, ForeColor = Muted, Font = new Font("Segoe UI", 8.5f), AutoEllipsis = true };
        card.Controls.Add(h);
        card.Controls.Add(v);
        card.Controls.Add(l);
        card.Controls.Add(stripe);
        return card;
    }

    private static TableLayoutPanel MetricRow(params Panel[] cards)
    {
        var row = new TableLayoutPanel { Dock = DockStyle.Top, Height = 124, ColumnCount = cards.Length, RowCount = 1, BackColor = Canvas, RightToLeft = RightToLeft.Yes, Padding = new Padding(0, 3, 0, 9) };
        for (var i = 0; i < cards.Length; i++)
        {
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / cards.Length));
            row.Controls.Add(cards[i], i, 0);
        }
        row.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        return row;
    }

    private static TableLayoutPanel Section(string heading, string detail)
    {
        var section = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White, ColumnCount = 1, RowCount = 2, Padding = new Padding(18, 14, 18, 16) };
        section.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        section.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var labels = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        labels.Controls.Add(new Label { Text = heading, AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Ink, Location = new Point(0, 0) });
        labels.Controls.Add(new Label { Text = detail, AutoSize = true, Font = new Font("Segoe UI", 8.5f), ForeColor = Muted, Location = new Point(0, 29) });
        section.Controls.Add(labels, 0, 0);
        return section;
    }

    private static DataGridView CreateGrid(string[] columns)
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = Line,
            RowHeadersVisible = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            ReadOnly = true,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            EnableHeadersVisualStyles = false,
            RightToLeft = RightToLeft.Yes,
            RowTemplate = { Height = 42 },
            Font = new Font("Segoe UI", 9.5f)
        };
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(248, 250, 252), ForeColor = Muted, Font = new Font("Segoe UI", 9, FontStyle.Bold), Alignment = DataGridViewContentAlignment.MiddleRight, Padding = new Padding(8, 0, 8, 0) };
        grid.DefaultCellStyle = new DataGridViewCellStyle { ForeColor = Ink, SelectionBackColor = Color.FromArgb(231, 245, 242), SelectionForeColor = Ink, Padding = new Padding(8, 0, 8, 0), Alignment = DataGridViewContentAlignment.MiddleRight };
        grid.ColumnHeadersHeight = 43;
        foreach (var column in columns) grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = column, SortMode = DataGridViewColumnSortMode.NotSortable });
        return grid;
    }

    private static void AddEmptyState(DataGridView grid, string message)
    {
        var index = grid.Rows.Add(message);
        grid.Rows[index].DefaultCellStyle.ForeColor = Muted;
        grid.Rows[index].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        grid.Rows[index].Height = 64;
    }

    private static Button MakeButton(string text, Color back, Color fore)
    {
        var button = new Button { Text = text, BackColor = back, ForeColor = fore, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Cursor = Cursors.Hand, Height = 38, Padding = new Padding(10, 0, 10, 0) };
        button.FlatAppearance.BorderColor = Line;
        return button;
    }

    private string Money(decimal value) => value.ToString("N0", CultureInfo.CurrentCulture) + " " + _currency;

    private static void ShowError(Exception ex) => MessageBox.Show(ex.Message, "تعذر إكمال العملية", MessageBoxButtons.OK, MessageBoxIcon.Error);
}

internal sealed class PartyDialog : Form
{
    private readonly TextBox _name = new() { MaxLength = 120, Dock = DockStyle.Fill };
    private readonly TextBox _phone = new() { MaxLength = 40, Dock = DockStyle.Fill };
    private readonly TextBox _address = new() { MaxLength = 200, Dock = DockStyle.Fill };
    public Party Result { get; }

    public PartyDialog(string kind, Party? existing = null)
    {
        Result = existing is null ? new Party { Kind = kind } : new Party { Id = existing.Id, Kind = existing.Kind, Name = existing.Name, Phone = existing.Phone, Address = existing.Address };
        Text = existing is null ? "إضافة " + kind : "تعديل بيانات " + kind;
        Size = new Size(470, 360);
        MinimumSize = Size;
        MaximumSize = Size;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        BackColor = Color.White;

        _name.Text = Result.Name;
        _phone.Text = Result.Phone;
        _address.Text = Result.Address;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(24), ColumnCount = 2, RowCount = 5, BackColor = Color.White };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var i = 0; i < 4; i++) layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 47));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        AddRow(layout, 0, "الاسم *", _name);
        AddRow(layout, 1, "الهاتف", _phone);
        AddRow(layout, 2, "العنوان", _address);
        var save = new Button { Text = "حفظ البيانات", Dock = DockStyle.Right, Width = 140, Height = 40, BackColor = Color.FromArgb(20, 159, 144), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Cursor = Cursors.Hand };
        save.FlatAppearance.BorderSize = 0;
        save.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(_name.Text)) { MessageBox.Show(this, "اكتب الاسم للمتابعة.", "بيانات ناقصة", MessageBoxButtons.OK, MessageBoxIcon.Information); _name.Focus(); return; }
            Result.Name = _name.Text.Trim();
            Result.Phone = _phone.Text.Trim();
            Result.Address = _address.Text.Trim();
            DialogResult = DialogResult.OK;
        };
        layout.Controls.Add(save, 1, 4);
        Controls.Add(layout);
        Shown += (_, _) => _name.Focus();
    }

    private static void AddRow(TableLayoutPanel layout, int row, string label, Control control)
    {
        layout.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, ForeColor = Color.FromArgb(27, 39, 61), Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) }, 0, row);
        layout.Controls.Add(control, 1, row);
    }
}

internal sealed class EntryDialog : Form
{
    private readonly ComboBox _party = new() { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _kind = new() { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown _amount = new() { Dock = DockStyle.Left, Width = 190, DecimalPlaces = 0, Maximum = 999999999999m, ThousandsSeparator = true, Minimum = 1 };
    private readonly DateTimePicker _date = new() { Dock = DockStyle.Left, Width = 190, Format = DateTimePickerFormat.Short };
    private readonly TextBox _note = new() { Dock = DockStyle.Fill, MaxLength = 240 };
    public AccountEntry Result { get; } = new();

    public EntryDialog(List<Party> parties)
    {
        Text = "إضافة حركة مالية";
        Size = new Size(500, 410);
        MinimumSize = Size;
        MaximumSize = Size;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        BackColor = Color.White;
        foreach (var party in parties.OrderBy(x => x.Kind).ThenBy(x => x.Name)) _party.Items.Add(new PartyOption(party));
        _party.DisplayMember = nameof(PartyOption.Label);
        _party.SelectedIndex = 0;
        _kind.Items.AddRange(new object[] { "دين", "تسديد" });
        _kind.SelectedIndex = 0;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(24), ColumnCount = 2, RowCount = 6, BackColor = Color.White };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var i = 0; i < 5; i++) layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        AddRow(layout, 0, "العميل / المورد", _party);
        AddRow(layout, 1, "نوع الحركة", _kind);
        AddRow(layout, 2, "المبلغ *", _amount);
        AddRow(layout, 3, "التاريخ", _date);
        AddRow(layout, 4, "ملاحظات", _note);
        var save = new Button { Text = "حفظ الحركة", Dock = DockStyle.Right, Width = 140, Height = 40, BackColor = Color.FromArgb(20, 159, 144), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Cursor = Cursors.Hand };
        save.FlatAppearance.BorderSize = 0;
        save.Click += (_, _) =>
        {
            if (_party.SelectedItem is not PartyOption option) return;
            Result.PartyId = option.Party.Id;
            Result.Kind = _kind.Text;
            Result.Amount = _amount.Value;
            Result.Date = _date.Value.Date;
            Result.Note = _note.Text.Trim();
            DialogResult = DialogResult.OK;
        };
        layout.Controls.Add(save, 1, 5);
        Controls.Add(layout);
    }

    private static void AddRow(TableLayoutPanel layout, int row, string label, Control control)
    {
        layout.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, ForeColor = Color.FromArgb(27, 39, 61), Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) }, 0, row);
        layout.Controls.Add(control, 1, row);
    }

    private sealed class PartyOption(Party party)
    {
        public Party Party { get; } = party;
        public string Label => Party.Name + "  ·  " + Party.Kind;
    }
}
