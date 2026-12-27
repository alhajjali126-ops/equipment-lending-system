using System.Globalization;
using LabEquipmentSystem.Models;
using LabEquipmentSystem.Services;

namespace LabEquipmentSystem.UI;

public class MainForm : Form
{
    // ---------- الألوان ----------
    private static readonly Color Navy = ColorTranslator.FromHtml("#1F3A5F");
    private static readonly Color Blue = ColorTranslator.FromHtml("#1D4ED8"); // أزرق ملكي
    private static readonly Color Orange = ColorTranslator.FromHtml("#C2410C");
    private static readonly Color Green = ColorTranslator.FromHtml("#15803D");
    private static readonly Color Ink = ColorTranslator.FromHtml("#111827");
    private static readonly Color Selected = ColorTranslator.FromHtml("#DCE8F8");
    private static readonly Color Gray = ColorTranslator.FromHtml("#F4F6F8");
    private static readonly Color OkBack = ColorTranslator.FromHtml("#E6F4EA");
    private static readonly Color OkText = ColorTranslator.FromHtml("#1E6B37");
    private static readonly Color ErrorBack = ColorTranslator.FromHtml("#FEE2E2");
    private static readonly Color ErrorText = ColorTranslator.FromHtml("#991B1B");
    private static readonly Color WarnBack = ColorTranslator.FromHtml("#FFF2D6");
    private static readonly Color WarnText = ColorTranslator.FromHtml("#8A5A00");

    private readonly LabService _service = new();

    // ---------- عناصر الإعارة ----------
    private readonly ComboBox _students = NewCombo();
    private readonly ComboBox _equipments = NewCombo();
    private readonly Label _loanMessage = NewMessage();
    private readonly DataGridView _equipmentGrid = NewGrid("الرمز", "الجهاز", "الحالة", "طابور الانتظار");

    // ---------- عناصر التسجيل ----------
    private readonly TextBox _studentName = new();
    private readonly TextBox _studentId = new() { RightToLeft = RightToLeft.No };
    private readonly TextBox _studentPhone = new() { RightToLeft = RightToLeft.No };
    private readonly TextBox _equipmentName = new();
    private readonly TextBox _equipmentCode = new() { RightToLeft = RightToLeft.No, PlaceholderText = "EQ-001" };
    private readonly Label _registerMessage = NewMessage();
    private readonly DataGridView _studentGrid = NewGrid("الرقم الجامعي", "الاسم", "الهاتف");

    // ---------- عناصر التقرير ----------
    private readonly Label _reportMessage = NewMessage();
    private readonly DataGridView _loanGrid = NewGrid("الطالب", "رمز الجهاز", "موعد الإرجاع", "الحالة");

    // عنصر في القائمة المنسدلة: المفتاح للخدمة والنص للمستخدم
    private record Choice(string Key, string Text)
    {
        public override string ToString() => Text;
    }

    public MainForm()
    {
        Text = "نظام إعارة تجهيزات المخبر";
        Font = new Font("Arial", 12F);
        ForeColor = Ink;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        ClientSize = new Size(1000, 680);
        MinimumSize = new Size(860, 600);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Gray;

        var tabs = new TabControl { Dock = DockStyle.Fill, RightToLeftLayout = true, Padding = new Point(24, 9) };
        tabs.TabPages.Add(BuildLoanTab());
        tabs.TabPages.Add(BuildRegisterTab());
        tabs.TabPages.Add(BuildReportTab());
        tabs.SelectedIndexChanged += (_, _) => RefreshData();

        var header = new Label
        {
            Text = "نظام إعارة تجهيزات المخبر",
            Dock = DockStyle.Top,
            Height = 76,
            BackColor = Navy,
            ForeColor = Color.White,
            Font = new Font("Arial", 20F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        };

        Controls.Add(tabs);   // العنصر المالئ يضاف أولاً
        Controls.Add(new Panel { Dock = DockStyle.Top, Height = 4, BackColor = Orange }); // شريط مميز تحت العنوان
        Controls.Add(header);

        SeedData(_service);
        RefreshData();
    }

    // ---------- البيانات التجريبية ----------
    private static void SeedData(LabService service)
    {
        // أعضاء الفريق
        service.RegisterStudent("علي الحاج", "1001", "0933100101");
        service.RegisterStudent("يحيى بدور", "1002", "0933100102");
        service.RegisterStudent("شهد الصالح", "1003", "0933100103");
        service.RegisterStudent("ريم ديبو", "1004", "0933100104");
        service.RegisterStudent("أميرة الطرشان", "1005", "0933100105");

        service.RegisterEquipment("راسم الإشارة", "EQ-001");
        service.RegisterEquipment("مولد الإشارة", "EQ-002");
        service.RegisterEquipment("مقياس متعدد رقمي", "EQ-003");
        service.RegisterEquipment("وحدة تغذية مستمرة", "EQ-004");

        service.LoanEquipment("1001", "EQ-001");                              // إعارة نشطة
        service.LoanEquipment("1002", "EQ-002", DateTime.Now.AddDays(-12));   // متأخرة 5 أيام
        service.LoanEquipment("1003", "EQ-001");                              // طالب في الانتظار
    }

    // ---------- بناء التبويبات ----------
    private TabPage BuildLoanTab()
    {
        var actions = NewBar();
        actions.Controls.AddRange(new Control[]
        {
            NewLabel("الطالب"), _students,
            NewLabel("الجهاز"), _equipments,
            NewButton("إعارة", Blue, LoanClicked),
            NewButton("إرجاع", Orange, (_, _) => ReturnDevice(SelectedKey(_equipments), _loanMessage))
        });

        return NewPage("الإعارة والانتظار", _equipmentGrid, actions, _loanMessage);
    }

    private TabPage BuildRegisterTab()
    {
        var cards = new TableLayoutPanel { AutoSize = true, ColumnCount = 2 };
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        cards.Controls.Add(NewCard("تسجيل طالب", "تسجيل الطالب", RegisterStudentClicked,
            ("الاسم", _studentName), ("الرقم الجامعي", _studentId), ("رقم الهاتف", _studentPhone)), 0, 0);
        cards.Controls.Add(NewCard("تسجيل تجهيز", "تسجيل التجهيز", RegisterEquipmentClicked,
            ("اسم التجهيز", _equipmentName), ("رمز التجهيز", _equipmentCode)), 1, 0);

        return NewPage("التسجيل", _studentGrid, cards, _registerMessage);
    }

    private TabPage BuildReportTab()
    {
        _loanGrid.Columns.Add(new DataGridViewButtonColumn
        {
            Name = "return",
            HeaderText = "إجراء",
            Text = "إرجاع",
            FlatStyle = FlatStyle.Flat,
            UseColumnTextForButtonValue = true
        });
        _loanGrid.CellContentClick += (_, e) =>
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == _loanGrid.Columns["return"]!.Index)
                ReturnDevice((string)_loanGrid.Rows[e.RowIndex].Cells[1].Value!, _reportMessage);
        };

        var bar = NewBar();
        bar.Controls.Add(NewButton("تحديث التقرير", Blue, (_, _) => RefreshData()));

        return NewPage("الإعارات النشطة", _loanGrid, bar, _reportMessage);
    }

    // ---------- العمليات ----------
    private void LoanClicked(object? sender, EventArgs e)
    {
        string id = SelectedKey(_students);
        string code = SelectedKey(_equipments);

        if (id == "" || code == "")
        {
            ShowMessage(_loanMessage, "اختر الطالب والجهاز أولاً.", ErrorBack, ErrorText);
            return;
        }

        var result = _service.LoanEquipment(id, code);

        // أصفر إذا انتهى الطلب بإضافة الطالب إلى طابور الانتظار
        bool queued = _service.Equipments.Any(x =>
            x.Code == code && x.WaitingQueue.Any(s => s.UniversityId == id));

        ShowResult(_loanMessage, result, queued);
        RefreshData();
    }

    private void ReturnDevice(string code, Label target)
    {
        if (code == "")
        {
            ShowMessage(target, "اختر الجهاز أولاً.", ErrorBack, ErrorText);
            return;
        }

        bool late = _service.GetActiveLoans().Any(l => l.IsOverdue && l.EquipmentCode == code);
        var result = _service.ReturnEquipment(code);

        if (result.Success && _service.Equipments.Any(x => x.Code == code && x.WaitingQueue.Count > 0))
            result.Message += " الجهاز محجوز لصاحب الدور.";

        ShowResult(target, result, late);
        RefreshData();
    }

    private void RegisterStudentClicked(object? sender, EventArgs e)
    {
        var result = _service.RegisterStudent(_studentName.Text, _studentId.Text, _studentPhone.Text);
        ShowResult(_registerMessage, result);

        if (result.Success)
        {
            _studentName.Clear();
            _studentId.Clear();
            _studentPhone.Clear();
            RefreshData();
        }
    }

    private void RegisterEquipmentClicked(object? sender, EventArgs e)
    {
        var result = _service.RegisterEquipment(_equipmentName.Text, _equipmentCode.Text);
        ShowResult(_registerMessage, result);

        if (result.Success)
        {
            _equipmentName.Clear();
            _equipmentCode.Clear();
            RefreshData();
        }
    }

    // ---------- تحديث البيانات ----------
    private void RefreshData()
    {
        var students = _service.Students.OrderBy(s => s.UniversityId).ToList();
        var equipments = _service.Equipments.OrderBy(x => x.Code).ToList();

        FillCombo(_students, students.Select(s => new Choice(s.UniversityId, $"{s.UniversityId} - {s.Name}")));
        FillCombo(_equipments, equipments.Select(x => new Choice(x.Code, $"{x.Code} - {x.Name}")));

        _studentGrid.Rows.Clear();
        foreach (Student s in students)
            _studentGrid.Rows.Add(s.UniversityId, s.Name, "\u200E" + s.PhoneNumber); // \u200E يبقي علامة + في مكانها

        _equipmentGrid.Rows.Clear();
        foreach (Equipment x in equipments)
        {
            bool hasQueue = x.WaitingQueue.Count > 0;
            string status = !x.IsAvailable ? "معار" : hasQueue ? "محجوز" : "متاح";
            string queue = hasQueue
                ? string.Join("، ", x.WaitingQueue.Select((s, i) => $"{i + 1}) {s.Name}"))
                : "لا يوجد";

            int row = _equipmentGrid.Rows.Add(x.Code, x.Name, status, queue);
            if (hasQueue) PaintRow(_equipmentGrid.Rows[row], WarnBack, Ink);
        }

        _loanGrid.Rows.Clear();
        foreach (ActiveLoanInfo loan in _service.GetActiveLoans())
        {
            int row = _loanGrid.Rows.Add(loan.StudentName, loan.EquipmentCode,
                loan.ExpectedReturnDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                loan.IsOverdue ? "متأخرة" : "نشطة");
            _loanGrid.Rows[row].Cells["return"].Style = ReturnButtonStyle(); // نمط الخلية يتغلب على لون الصف
            if (loan.IsOverdue) PaintRow(_loanGrid.Rows[row], ErrorBack, ErrorText, keepOnSelect: true);
        }
    }

    private static void FillCombo(ComboBox combo, IEnumerable<Choice> choices)
    {
        string selected = SelectedKey(combo);
        combo.Items.Clear();

        foreach (Choice choice in choices)
        {
            combo.Items.Add(choice);
            if (choice.Key == selected) combo.SelectedItem = choice;
        }
    }

    private static string SelectedKey(ComboBox combo) => (combo.SelectedItem as Choice)?.Key ?? "";

    private static void PaintRow(DataGridViewRow row, Color back, Color fore, bool keepOnSelect = false)
    {
        row.DefaultCellStyle.BackColor = back;
        row.DefaultCellStyle.ForeColor = fore;
        row.DefaultCellStyle.SelectionBackColor = keepOnSelect ? back : Selected;
        row.DefaultCellStyle.SelectionForeColor = keepOnSelect ? fore : Ink;
    }

    private static DataGridViewCellStyle ReturnButtonStyle() => new()
    {
        BackColor = Orange,
        ForeColor = Color.White,
        SelectionBackColor = Orange,
        SelectionForeColor = Color.White,
        Alignment = DataGridViewContentAlignment.MiddleCenter
    };

    private static void ShowResult(Label label, (bool Success, string Message) result, bool warning = false)
    {
        if (!result.Success) ShowMessage(label, result.Message, ErrorBack, ErrorText);
        else if (warning) ShowMessage(label, result.Message, WarnBack, WarnText);
        else ShowMessage(label, result.Message, OkBack, OkText);
    }

    private static void ShowMessage(Label label, string text, Color back, Color fore)
    {
        label.Text = text;
        label.BackColor = back;
        label.ForeColor = fore;
    }

    // ---------- مصانع العناصر ----------
    private static TabPage NewPage(string title, Control fill, params Control[] tops)
    {
        var page = new TabPage(title) { BackColor = Gray, Padding = new Padding(14) };
        page.Controls.Add(fill);

        // الإضافة بالعكس: آخر عنصر يضاف يظهر في الأعلى
        foreach (Control control in tops.Reverse<Control>())
        {
            control.Dock = DockStyle.Top;
            page.Controls.Add(control);
        }
        return page;
    }

    private static FlowLayoutPanel NewBar() => new()
    {
        AutoSize = true,
        BackColor = Color.White,
        Padding = new Padding(10)
    };

    private static TableLayoutPanel NewCard(string title, string buttonText, EventHandler click,
        params (string Label, TextBox Box)[] fields)
    {
        var card = new TableLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            BackColor = Color.White,
            Padding = new Padding(14),
            Margin = new Padding(6)
        };
        card.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var heading = NewLabel(title);
        heading.ForeColor = Navy;
        heading.Font = new Font("Arial", 15F, FontStyle.Bold);
        card.Controls.Add(heading);
        card.SetColumnSpan(heading, 2);

        foreach (var (label, box) in fields)
        {
            box.Dock = DockStyle.Fill;
            card.Controls.Add(NewLabel(label));
            card.Controls.Add(box);
        }

        var button = NewButton(buttonText, Green, click);
        card.Controls.Add(button);
        card.SetColumnSpan(button, 2);
        return card;
    }

    private static Label NewLabel(string text) =>
        new() { Text = text, AutoSize = true, Margin = new Padding(6, 9, 6, 6) };

    private static Label NewMessage() =>
        new() { Height = 56, TextAlign = ContentAlignment.MiddleCenter };

    private static ComboBox NewCombo()
    {
        var combo = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            DrawMode = DrawMode.OwnerDrawFixed, // لنتحكم بالارتفاع والألوان
            Font = new Font("Arial", 12F),
            Width = 260,
            Margin = new Padding(3, 6, 14, 3)
        };
        combo.ItemHeight = combo.Font.Height + 10;
        combo.DrawItem += (_, e) =>
        {
            bool selected = (e.State & DrawItemState.Selected) != 0;
            using var back = new SolidBrush(selected ? Selected : Color.White);
            e.Graphics.FillRectangle(back, e.Bounds);

            if (e.Index >= 0)
                TextRenderer.DrawText(e.Graphics, combo.Items[e.Index]!.ToString(), combo.Font, e.Bounds, Ink,
                    TextFormatFlags.Right | TextFormatFlags.RightToLeft | TextFormatFlags.VerticalCenter);
        };
        return combo;
    }

    private static Button NewButton(string text, Color color, EventHandler click)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            MinimumSize = new Size(130, 42),
            Font = new Font("Arial", 12F, FontStyle.Bold),
            BackColor = color,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        // أغمق عند المرور والضغط حتى يبقى النص الأبيض واضحاً
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(color.R * 82 / 100, color.G * 82 / 100, color.B * 82 / 100);
        button.FlatAppearance.MouseDownBackColor = Color.FromArgb(color.R * 65 / 100, color.G * 65 / 100, color.B * 65 / 100);
        button.Click += click;
        return button;
    }

    private static DataGridView NewGrid(params string[] headers)
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeight = 46,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = ColorTranslator.FromHtml("#CBD5E1"),
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        };
        grid.ColumnHeadersDefaultCellStyle.BackColor = Navy;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Navy;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12F, FontStyle.Bold);
        grid.DefaultCellStyle.Font = new Font("Arial", 12F);
        grid.DefaultCellStyle.BackColor = Color.White;
        grid.DefaultCellStyle.ForeColor = Ink;
        grid.DefaultCellStyle.SelectionBackColor = Selected;
        grid.DefaultCellStyle.SelectionForeColor = Ink;
        grid.DefaultCellStyle.Padding = new Padding(6);
        grid.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F8FAFC");
        grid.RowTemplate.MinimumHeight = 40;

        foreach (string header in headers)
            grid.Columns.Add(header, header);
        return grid;
    }
}
