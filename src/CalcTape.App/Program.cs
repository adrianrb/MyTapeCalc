namespace CalcTape.App;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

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
