using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ESKAN.Company.Windows;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

internal sealed class MainForm : Form
{
    private readonly Color bg = Color.FromArgb(13, 17, 24);
    private readonly Color panel = Color.FromArgb(24, 30, 40);
    private readonly Color gold = Color.FromArgb(207, 168, 91);
    private readonly Color pale = Color.FromArgb(238, 232, 218);
    private string language = "fa";
    private readonly TabControl tabs = new();
    private Label headerTitle = new();
    private Label headerSub = new();
    private Label homeTitle = new();
    private Label homeText = new();
    private Label servicesTitle = new();
    private Label contactTitle = new();
    private TextBox nameBox = new();
    private TextBox phoneBox = new();
    private TextBox detailsBox = new();
    private ComboBox langBox = new();
    private NumericUpDown areaBox = new();
    private ComboBox typeBox = new();
    private Label estimateResult = new();

    public MainForm()
    {
        Text = "ESKAN COMPANY — Build Better · Live Better";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(900, 620);
        Size = new Size(1120, 760);
        BackColor = bg;
        ForeColor = pale;
        Font = new Font("Segoe UI", 10F);
        BuildShell();
        ApplyLanguage();
    }

    private void BuildShell()
    {
        var top = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Color.FromArgb(8, 11, 17), Padding = new Padding(24, 12, 24, 10) };
        headerTitle = new Label { AutoSize = true, Font = new Font("Segoe UI", 23, FontStyle.Bold), ForeColor = gold, Location = new Point(18, 10) };
        headerSub = new Label { AutoSize = true, Font = new Font("Segoe UI", 9), ForeColor = Color.Silver, Location = new Point(21, 58) };
        langBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150, Location = new Point(Width - 220, 28), Anchor = AnchorStyles.Top | AnchorStyles.Right, BackColor = panel, ForeColor = pale };
        langBox.Items.AddRange(new object[] { "دری", "پښتو", "English" });
        langBox.SelectedIndex = 0;
        langBox.SelectedIndexChanged += (_, _) => { language = langBox.SelectedIndex == 0 ? "fa" : langBox.SelectedIndex == 1 ? "ps" : "en"; ApplyLanguage(); };
        top.Controls.Add(headerTitle); top.Controls.Add(headerSub); top.Controls.Add(langBox);
        Controls.Add(top);

        tabs.Dock = DockStyle.Fill; tabs.Padding = new Point(18, 8); tabs.BackColor = bg;
        Controls.Add(tabs);
        top.BringToFront();

        var home = NewPage();
        homeTitle = AddLabel(home, "", 30, gold, true, new Point(35, 38), 900);
        homeText = AddLabel(home, "", 14, pale, false, new Point(38, 105), 900);
        AddCard(home, "01", "Architecture & Design", "Concept design, drawings and project planning", 38, 205);
        AddCard(home, "02", "Construction & Supervision", "Project coordination and site supervision", 365, 205);
        AddCard(home, "03", "Interior & Visualization", "Interior concepts and 3D presentation", 692, 205);
        AddLabel(home, "ESKAN COMPANY  •  Build Better · Live Better", 11, gold, true, new Point(40, 470), 850);
        AddTab(home, "Home");

        var services = NewPage();
        servicesTitle = AddLabel(services, "", 24, gold, true, new Point(30, 25), 900);
        string[] svc = { "Architectural design", "Engineering drawings", "Facade and elevation", "Interior design", "3D visualization", "Construction services", "Technical consultancy", "Project management" };
        for (int i = 0; i < svc.Length; i++) AddCard(services, (i + 1).ToString("00"), svc[i], "Professional service — scope confirmed after consultation", 30 + (i % 2) * 480, 85 + (i / 2) * 115, 440, 92);
        AddTab(services, "Services");

        var estimate = NewPage();
        AddLabel(estimate, "ESTIMATE CALCULATOR", 22, gold, true, new Point(30, 25), 800);
        AddLabel(estimate, "Project area (m²)", 11, pale, true, new Point(35, 95), 250);
        areaBox = new NumericUpDown { Minimum = 1, Maximum = 100000, Value = 150, Width = 220, Location = new Point(35, 125), BackColor = panel, ForeColor = pale };
        estimate.Controls.Add(areaBox);
        AddLabel(estimate, "Service package", 11, pale, true, new Point(35, 180), 250);
        typeBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 300, Location = new Point(35, 210), BackColor = panel, ForeColor = pale };
        typeBox.Items.AddRange(new object[] { "Design", "Design + Supervision", "Design + Full Execution" }); typeBox.SelectedIndex = 0; estimate.Controls.Add(typeBox);
        var calc = GoldButton("Calculate estimate", new Point(35, 275), 210, 44); calc.Click += (_, _) => CalculateEstimate(); estimate.Controls.Add(calc);
        estimateResult = AddLabel(estimate, "", 16, gold, true, new Point(35, 350), 800);
        AddLabel(estimate, "Illustrative estimate only. Final price requires company review.", 10, Color.Silver, false, new Point(35, 395), 850);
        AddTab(estimate, "Estimate");

        var contact = NewPage();
        contactTitle = AddLabel(contact, "", 24, gold, true, new Point(30, 25), 850);
        AddLabel(contact, "Name", 11, pale, true, new Point(35, 100), 180);
        nameBox = NewTextBox(new Point(35, 128), 360); contact.Controls.Add(nameBox);
        AddLabel(contact, "Phone / WhatsApp", 11, pale, true, new Point(35, 180), 220);
        phoneBox = NewTextBox(new Point(35, 208), 360); contact.Controls.Add(phoneBox);
        AddLabel(contact, "Project details", 11, pale, true, new Point(35, 260), 220);
        detailsBox = new TextBox { Location = new Point(35, 288), Size = new Size(650, 130), Multiline = true, ScrollBars = ScrollBars.Vertical, BackColor = panel, ForeColor = pale, BorderStyle = BorderStyle.FixedSingle };
        contact.Controls.Add(detailsBox);
        var save = GoldButton("Save request on this PC", new Point(35, 445), 240, 44); save.Click += (_, _) => SaveRequest(); contact.Controls.Add(save);
        AddLabel(contact, "Demo mode: request is saved locally on this computer only.", 9, Color.Silver, false, new Point(35, 505), 850);
        AddTab(contact, "Contact");
    }

    private Panel NewPage() => new() { BackColor = bg, AutoScroll = true };
    private void AddTab(Control page, string title) { tabs.TabPages.Add(new TabPage(title) { BackColor = bg, ForeColor = pale, Controls = { page } }); page.Dock = DockStyle.Fill; }
    private Label AddLabel(Control parent, string text, float size, Color color, bool bold, Point location, int width)
    {
        var l = new Label { Text = text, AutoSize = false, Location = location, Size = new Size(width, 55), ForeColor = color, BackColor = Color.Transparent, Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular) };
        parent.Controls.Add(l); return l;
    }
    private void AddCard(Control parent, string no, string title, string desc, int x, int y, int w = 295, int h = 150)
    {
        var box = new Panel { Location = new Point(x, y), Size = new Size(w, h), BackColor = panel, Padding = new Padding(15) };
        var n = new Label { Text = no, Location = new Point(15, 12), AutoSize = true, ForeColor = gold, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
        var t = new Label { Text = title, Location = new Point(15, 42), Size = new Size(w - 35, 30), ForeColor = pale, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
        var d = new Label { Text = desc, Location = new Point(15, 78), Size = new Size(w - 35, h - 85), ForeColor = Color.Silver, Font = new Font("Segoe UI", 9) };
        box.Controls.Add(n); box.Controls.Add(t); box.Controls.Add(d); parent.Controls.Add(box);
    }
    private TextBox NewTextBox(Point p, int width) => new() { Location = p, Width = width, Height = 30, BackColor = panel, ForeColor = pale, BorderStyle = BorderStyle.FixedSingle };
    private Button GoldButton(string text, Point p, int w, int h) => new() { Text = text, Location = p, Size = new Size(w, h), FlatStyle = FlatStyle.Flat, BackColor = gold, ForeColor = Color.FromArgb(20, 20, 20), Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };

    private void CalculateEstimate()
    {
        decimal rate = typeBox.SelectedIndex switch { 1 => 18m, 2 => 120m, _ => 8m };
        decimal total = areaBox.Value * rate;
        estimateResult.Text = (language == "en" ? "Indicative total: " : language == "ps" ? "اټکلي لګښت: " : "هزینهٔ تخمینی: ") + total.ToString("N0") + " USD";
    }
    private void SaveRequest()
    {
        string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ESKAN Requests");
        Directory.CreateDirectory(folder);
        string file = Path.Combine(folder, "Request-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".txt");
        File.WriteAllText(file, $"ESKAN COMPANY\r\nName: {nameBox.Text}\r\nPhone: {phoneBox.Text}\r\nDetails: {detailsBox.Text}\r\nDate: {DateTime.Now}");
        MessageBox.Show("Request saved to Documents\\ESKAN Requests", "ESKAN COMPANY", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
    private void ApplyLanguage()
    {
        bool en = language == "en";
        bool ps = language == "ps";
        RightToLeft = en ? RightToLeft.No : RightToLeft.Yes;
        RightToLeftLayout = !en;
        headerTitle.Text = "ESKAN COMPANY";
        headerSub.Text = "BUILD BETTER  •  LIVE BETTER";
        homeTitle.Text = en ? "Spaces designed for better living." : ps ? "د ښه ژوند لپاره ځایونه جوړوو." : "فضاهایی برای زندگی بهتر می‌سازیم.";
        homeText.Text = en ? "Architecture, design and construction services — from the first idea to project handover." : ps ? "د معمارۍ، ډیزاین او رغونې خدمتونه؛ له لومړني نظر څخه تر پروژې سپارلو پورې." : "خدمات معماری، طراحی و ساختمان؛ از ایدهٔ نخست تا تحویل پروژه.";
        servicesTitle.Text = en ? "Our professional services" : ps ? "زموږ مسلکي خدمتونه" : "خدمات تخصصی ما";
        contactTitle.Text = en ? "Start your next project" : ps ? "خپله راتلونکې پروژه پیل کړئ" : "پروژهٔ بعدی خود را آغاز کنید";
        tabs.TabPages[0].Text = en ? "Home" : ps ? "کور" : "خانه";
        tabs.TabPages[1].Text = en ? "Services" : ps ? "خدمتونه" : "خدمات";
        tabs.TabPages[2].Text = en ? "Estimate" : ps ? "اټکل" : "تخمین هزینه";
        tabs.TabPages[3].Text = en ? "Contact" : ps ? "اړیکه" : "تماس";
        estimateResult.Text = "";
    }
}
