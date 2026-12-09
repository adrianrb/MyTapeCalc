namespace CalcTape.App;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        // Classic WinForms bootstrap (.NET Framework). High DPI is configured
        // through app.manifest, matching the old ApplicationHighDpiMode setting.
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        var form = new MainForm();
        if (args.Contains("--smoke"))
        {
            // Startup smoke test: open briefly, then exit with code 0.
            var timer = new System.Windows.Forms.Timer { Interval = 700 };
            timer.Tick += (_, _) =>
            {
                timer.Stop();
                form.Close();
            };
            form.Shown += (_, _) => timer.Start();
        }

        Application.Run(form);
    }
}
