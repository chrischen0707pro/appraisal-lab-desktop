using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Drawing;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Web.WebView2.Core;

internal static class Program {
    internal static string TestLog;
    internal static void Trace(string value) { if (TestLog != null) File.AppendAllText(TestLog, value + Environment.NewLine); }
    internal static string Root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HowToPayYourDebt", "desktop-v1");
    [DllImport("kernel32.dll", SetLastError=true)] static extern bool SetDllDirectory(string path);
    [STAThread] static void Main(string[] args) {
        try {
            if (args.Length == 2 && args[0] == "--self-test") TestLog = args[1];
            Trace("Starting");
            Directory.CreateDirectory(Root);
            foreach (string name in new [] {"index.html", "tailwind.js", "Microsoft.Web.WebView2.Core.dll", "Microsoft.Web.WebView2.WinForms.dll", "WebView2Loader.dll", "app.ico"}) Extract(name);
            SetDllDirectory(Root);
            AppDomain.CurrentDomain.AssemblyResolve += (sender, e) => {
                string file = Path.Combine(Root, new AssemblyName(e.Name).Name + ".dll");
                return File.Exists(file) ? Assembly.Load(File.ReadAllBytes(file)) : null;
            };
            if (Array.IndexOf(args, "--install-shortcut") >= 0) { CreateShortcut(); return; }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            RunWindow();
        } catch (Exception e) { if (TestLog != null) { Trace(e.ToString()); return; } MessageBox.Show(e.Message, "How To Pay Your Debt", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
    static void Extract(string name) {
        string dest = Path.Combine(Root, name);
        if (File.Exists(dest)) return;
        using (Stream src = Assembly.GetExecutingAssembly().GetManifestResourceStream(name)) {
            if (src == null) throw new Exception("Missing application resource: " + name);
            using (FileStream dst = File.Create(dest)) src.CopyTo(dst);
        }
    }
    static void CreateShortcut() {
        string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        Type t = Type.GetTypeFromProgID("WScript.Shell");
        object shell = Activator.CreateInstance(t);
        object link = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] {Path.Combine(desktop, "How To Pay Your Debt.lnk")});
        Type lt = link.GetType();
        string exe = Assembly.GetExecutingAssembly().Location;
        lt.InvokeMember("TargetPath", BindingFlags.SetProperty, null, link, new object[] {exe});
        lt.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, link, new object[] {Path.GetDirectoryName(exe)});
        lt.InvokeMember("IconLocation", BindingFlags.SetProperty, null, link, new object[] {Path.Combine(Root, "app.ico")});
        lt.InvokeMember("Save", BindingFlags.InvokeMethod, null, link, null);
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static void RunWindow() { Application.Run(new LabWindow()); }
}

internal sealed class LabWindow : Form {
    readonly WebView2 view = new WebView2();
    public LabWindow() {
        Text = "How To Pay Your Debt";
        Size = new Size(1280, 850);
        MinimumSize = new Size(760, 550);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(15, 23, 42);
        Icon = new Icon(Path.Combine(Program.Root, "app.ico"));
        view.Dock = DockStyle.Fill;
        Controls.Add(view);
        Shown += async (s, e) => {
            try {
                Program.Trace("Window shown");
                var env = await CoreWebView2Environment.CreateAsync(null, Path.Combine(Program.Root, Program.TestLog == null ? "user-data" : "test-profile"));
                Program.Trace("Environment created");
                await view.EnsureCoreWebView2Async(env);
                Program.Trace("WebView initialized");
                view.CoreWebView2.SetVirtualHostNameToFolderMapping("debt-lab.local", Program.Root, CoreWebView2HostResourceAccessKind.Deny);
                view.CoreWebView2.Settings.AreDevToolsEnabled = false;
                view.CoreWebView2.NewWindowRequested += (a, b) => { b.Handled = true; };
                view.CoreWebView2.NavigationStarting += (a, b) => { if (!b.Uri.StartsWith("https://debt-lab.local/", StringComparison.OrdinalIgnoreCase)) b.Cancel = true; };
                if (Program.TestLog != null) view.CoreWebView2.NavigationCompleted += async (a, b) => {
                    try {
                        string result = await view.ExecuteScriptAsync("JSON.stringify({title:document.title,ready:document.readyState,items:typeof ITEMS==='undefined'?0:ITEMS.length,style:getComputedStyle(document.body).backgroundColor,storage:(()=>{try{localStorage.setItem('app-test','ok');let x=localStorage.getItem('app-test');localStorage.removeItem('app-test');return x}catch(e){return String(e)}})()})");
                        Program.Trace(result);
                    } catch (Exception ex) { Program.Trace(ex.ToString()); }
                    Close();
                };
                view.Source = new Uri("https://debt-lab.local/index.html");
            } catch (Exception ex) {
                if (Program.TestLog != null) { Program.Trace(ex.ToString()); Close(); return; }
                MessageBox.Show("Microsoft Edge WebView2 Runtime is required.\n\n" + ex.Message, "How To Pay Your Debt", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        };
    }
}
