using OfficeC2ROfflineInstaller.Resources;
using System.Globalization;
using System.Reflection;

namespace OfficeC2ROfflineInstaller;

internal static class Program {
    public static string SourcePath { get; private set; } = string.Empty;

    public static Version OfficeDataFullVersion { get; private set; } = new();

    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    private static void Main(string[] args) {
        ApplyLanguage(args);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        try {
            SourcePath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!;
            OfficeDataFullVersion = new(Path.GetFileName(Directory.GetDirectories(Path.Combine(Path.Combine(SourcePath, "Office"), "Data"))[0]));

            if (OfficeDataFullVersion.Major is not 15 and not 16) {
                MessageBox.Show(Strings.UnknownSourceVersion, null, MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }
        } catch (DirectoryNotFoundException) {
            MessageBox.Show(Strings.SourceNotFound, null, MessageBoxButtons.OK, MessageBoxIcon.Error);

            return;
        }

        using MainForm form = new();

        Application.Run(form);
    }

    private static void ApplyLanguage(string[] args) {
        foreach (var arg in args) {
            if (arg.Equals("/ko", StringComparison.OrdinalIgnoreCase)) {
                Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("ko-KR");
            } else if (arg.Equals("/en", StringComparison.OrdinalIgnoreCase)) {
                Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
            }
        }

        // BackgroundWorker threads on CLR 2.0 can have a different UI culture.
        Strings.Culture = CultureInfo.CurrentUICulture;
    }
}
