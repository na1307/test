using System.Reflection;

namespace OfficeC2ROfflineInstaller;

internal static class Program {
    public static string SourcePath { get; private set; } = string.Empty;

    public static int OfficeDataMajorVersion { get; private set; }

    public static Version OfficeDataFullVersion { get; private set; } = new();

    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    private static void Main() {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        try {
            SourcePath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!;
            var officeDataDirectory = Directory.GetDirectories(Path.Combine(Path.Combine(SourcePath, "Office"), "Data"))[0];
            var officeFullVersion = Path.GetFileName(officeDataDirectory);

            OfficeDataMajorVersion = officeFullVersion.Substring(0, 2) switch {
                "15" => 15,
                "16" => 16,
                _ => 0
            };

            if (OfficeDataMajorVersion == 0) {
                MessageBox.Show("오피스 설치 파일 버전을 알 수 없습니다!", null, MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            OfficeDataFullVersion = new(officeFullVersion);
        } catch (DirectoryNotFoundException) {
            MessageBox.Show("오피스 설치 파일을 찾을 수 없습니다!", null, MessageBoxButtons.OK, MessageBoxIcon.Error);

            return;
        }

        using MainForm form = new();

        Application.Run(form);
    }
}
