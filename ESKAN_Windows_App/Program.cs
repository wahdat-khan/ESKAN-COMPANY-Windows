using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using System.Diagnostics;

namespace ESKANCompany;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

internal sealed class MainForm : Form
{
    private readonly WebView2 browser = new() { Dock = DockStyle.Fill };

    public MainForm()
    {
        Text = "ESKAN COMPANY | Build Better · Live Better";
        Width = 1280;
        Height = 820;
        MinimumSize = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(10, 15, 25);
        Controls.Add(browser);
        Shown += async (_, _) => await LoadAppAsync();
    }

    private async Task LoadAppAsync()
    {
        try
        {
            var userData = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ESKANCompany", "WebView2");
            var environment = await CoreWebView2Environment.CreateAsync(null, userData);
            await browser.EnsureCoreWebView2Async(environment);
            browser.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;
            browser.CoreWebView2.Settings.IsStatusBarEnabled = false;
            browser.CoreWebView2.NavigationStarting += (_, e) =>
            {
                if (Uri.TryCreate(e.Uri, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https" or "mailto" or "tel")
                {
                    e.Cancel = true;
                    try { Process.Start(new ProcessStartInfo(e.Uri) { UseShellExecute = true }); } catch { }
                }
            };
            var page = Path.Combine(AppContext.BaseDirectory, "index.html");
            browser.Source = new Uri(page);
        }
        catch (Exception ex)
        {
            MessageBox.Show("برنامه نتوانست باز شود. لطفاً Microsoft Edge WebView2 Runtime را نصب کنید.\n\n" + ex.Message,
                "ESKAN COMPANY", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
