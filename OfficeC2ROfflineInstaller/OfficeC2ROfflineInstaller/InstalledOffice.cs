using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace OfficeC2ROfflineInstaller;

internal sealed class InstalledOffice {
    private const string Configuration15 = @"15.0\ClickToRun\Configuration";
    private const string Configuration16 = @"ClickToRun\Configuration";
    private const string LegacyConfiguration16 = @"16.0\ClickToRun\Configuration";
    private const string Inventory16 = @"ClickToRun\Inventory\Office\16.0";

    private static readonly Dictionary<string, string> Applications = new() {
        { "Word", "WINWORD.EXE" },
        { "Excel", "EXCEL.EXE" },
        { "PowerPoint", "POWERPNT.EXE" },
        { "Outlook", "OUTLOOK.EXE" },
        { "Access", "MSACCESS.EXE" },
        { "Visio", "VISIO.EXE" },
        { "MS Project", "WINPROJ.EXE" },
        { "OneNote", "ONENOTE.EXE" },
        { "Publisher", "MSPUB.EXE" }
    };

    private Version? packageVersion;
    private Version? fileVersion;
    private Version? reportedVersion;

    private InstalledOffice() { }

    public int? Bitness { get; private set; }

    public bool HasBitnessConflict { get; private set; }

    public bool HasClickToRun15 { get; private set; }

    public bool HasClickToRun16 { get; private set; }

    public bool ReadFailed { get; private set; }

    public bool Detected => Bitness.HasValue || HasBitnessConflict || HasClickToRun15 || HasClickToRun16;

    // VersionToReport is telemetry. Prefer inventory, then the installed application.
    public Version? Office16Version => packageVersion ?? fileVersion ?? reportedVersion;

    public bool IsReportedVersion => packageVersion is null && fileVersion is null && reportedVersion is not null;

    public static InstalledOffice Detect() {
        OfficeRegistry registry = new();
        InstalledOffice result = new();

        result.ReadView(registry, true);
        result.ReadView(registry, false);
        result.ReadLegacyMsi();

        result.ReadFailed |= registry.ReadFailed;

        return result;
    }

    // Version.TryParse is unavailable on .NET 2.0. Only accept complete Office builds.
    private static Version? ParseVersion(string? value, int major) {
        var parts = value?.Split('.');

        if (parts is null || parts.Length != 4 || parts[0] != major.ToString(CultureInfo.InvariantCulture) || parts[1] != "0" ||
            !int.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out var build) ||
            !int.TryParse(parts[3], NumberStyles.None, CultureInfo.InvariantCulture, out var revision)) {
            return null;
        }

        return new(major, 0, build, revision);
    }

    // Read the native Office executable's PE header directly. GetBinaryTypeW
    // can misreport 32-bit binaries under an AnyCPU CLR 2.0 process.
    private static int? ReadBitness(string path) {
        using FileStream file = new(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using BinaryReader reader = new(file);

        if (file.Length < 64 || reader.ReadUInt16() != 0x5A4D) {
            // MZ
            return null;
        }

        file.Position = 0x3C;
        var pe = reader.ReadInt32();

        if (pe < 64 || pe > file.Length - 26) {
            return null;
        }

        file.Position = pe;

        if (reader.ReadUInt32() != 0x00004550) {
            // PE\0\0
            return null;
        }

        file.Position += 20; // COFF header

        return reader.ReadUInt16() switch {
            0x10B => 32, // PE32
            0x20B => 64, // PE32+
            _ => null
        };
    }

    private void ReadView(OfficeRegistry registry, bool view64) {
        string? read(string path, string name) => registry.Read(view64, path, name);

        // A 15.0\...\InstallRoot key alone can belong to an MSI installation.
        var platform15 = read(Configuration15, "Platform") ?? read(@"15.0\ClickToRun\PropertyBag", "Platform");

        if (read(Configuration15, "ProductReleaseIds") is not null ||
            read(@"15.0\ClickToRun\PropertyBag", "ProductReleaseId") is not null ||
            (platform15 is not null && ParseVersion(read(Configuration15, "VersionToReport"), 15) is not null)) {
            HasClickToRun15 = true;

            AddPlatform(platform15);
        }

        var inventory = ParseVersion(read(Inventory16, "OfficePackageVersion"), 16);
        var hasInventory = inventory is not null || read(Inventory16, "OfficeProductReleaseIds") is not null;

        foreach (var config in new[] { Configuration16, LegacyConfiguration16 }) {
            var platform = read(config, "Platform");
            var reported = ParseVersion(read(config, "VersionToReport"), 16);

            if (!hasInventory && read(config, "ProductReleaseIds") is null && (platform is null || reported is null)) {
                continue;
            }

            HasClickToRun16 = true;
            packageVersion ??= inventory;
            reportedVersion ??= reported;

            AddPlatform(platform);

            break;
        }

        foreach (var major in new[] { 16, 15, 14, 12, 11 }) {
            var prefix = major.ToString(CultureInfo.InvariantCulture) + @".0\";
            var common = read(prefix + @"Common\InstallRoot", "Path");

            foreach (var app in Applications) {
                var root = read(prefix + app.Key + @"\InstallRoot", "Path");

                if (ReadApplication(root, major, app.Value) ||
                    (!string.Equals(common, root, StringComparison.OrdinalIgnoreCase) && ReadApplication(common, major, app.Value))) {
                    break;
                }
            }
        }

        // Windows may still have the application's full path without an Office InstallRoot.
        foreach (var executable in Applications.Values) {
            var path = registry.ReadAppPath(view64, executable);

            if (path is not null && path.EndsWith(@"\" + executable, StringComparison.OrdinalIgnoreCase)) {
                ReadApplication(path, null);
            }
        }
    }

    private void ReadLegacyMsi() {
        const int noMoreItems = 259;
        const int installed = 5; // INSTALLSTATE_DEFAULT, excluding advertised products.
        StringBuilder buffer = new(39);
        var index = 0;
        int error;

        while ((error = NativeMethods.MsiEnumProductsW(index++, buffer)) == 0) {
            var code = buffer.ToString();

            if (LegacyOfficeMsi.GetBitness(code) is { } bits && NativeMethods.MsiQueryProductStateW(code) == installed) {
                AddBitness(bits);
            }
        }

        ReadFailed |= error != noMoreItems;
    }

    private bool ReadApplication(string? root, int? expectedMajor, string? name = null) {
        if (root is null or "") {
            return false;
        }

        try {
            var path = name is null ? root : Path.Combine(root, name);

            if (!File.Exists(path)) {
                return false;
            }

            var info = FileVersionInfo.GetVersionInfo(path);
            var major = info.FileMajorPart;

            if (expectedMajor.HasValue ? major != expectedMajor : major is not (11 or 12 or 14)) {
                return false;
            }

            if (ReadBitness(path) is not int bits) {
                return false;
            }

            AddBitness(bits);

            if (major == 16) {
                fileVersion ??= new(16, info.FileMinorPart, info.FileBuildPart, info.FilePrivatePart);
            }

            return true;
        } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException) {
            ReadFailed = true;

            return false;
        }
    }

    private void AddPlatform(string? platform) {
        switch (platform?.ToLowerInvariant()) {
            case "x86":
                AddBitness(32);

                break;

            case "x64":
            case "arm64":
                AddBitness(64);

                break;
        }
    }

    private void AddBitness(int bits) {
        HasBitnessConflict |= Bitness.HasValue && Bitness.Value != bits;
        Bitness = HasBitnessConflict ? null : bits;
    }
}
