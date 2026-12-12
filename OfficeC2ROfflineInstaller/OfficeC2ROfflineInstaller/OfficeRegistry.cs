using System.Text;

namespace OfficeC2ROfflineInstaller;

// RegistryView and RegistryKey.OpenBaseKey are unavailable on .NET Framework 2.0.
internal sealed class OfficeRegistry {
    private const int KeyQueryValue = 0x0001;
    private const int KeyWow64_64Key = 0x0100;
    private const int KeyWow64_32Key = 0x0200;
    private const int StringTypes = 0x0002 | 0x0020; // REG_SZ or REG_MULTI_SZ
    private static readonly IntPtr LocalMachine = new(unchecked((int)0x80000002));

    public bool ReadFailed { get; private set; }

    public string? Read(bool view64, string path, string name) =>
        ReadValue(view64, @"SOFTWARE\Microsoft\Office\" + path, name);

    public string? ReadAppPath(bool view64, string executable) =>
        ReadValue(view64, @"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\" + executable, string.Empty)?.Trim('"');

    private string? ReadValue(bool view64, string path, string name) {
        var access = KeyQueryValue | (view64 ? KeyWow64_64Key : KeyWow64_32Key);
        var error = NativeMethods.RegOpenKeyExW(LocalMachine, path, 0, access, out var key);

        if (error != 0) {
            return Missing(error);
        }

        try {
            var data = new byte[512];
            var size = data.Length;
            error = NativeMethods.RegGetValueW(key, null, name, StringTypes, IntPtr.Zero, data, ref size);

            if (error == 234 && size is > 0 and <= 65536) {
                // ERROR_MORE_DATA
                data = new byte[size];
                error = NativeMethods.RegGetValueW(key, null, name, StringTypes, IntPtr.Zero, data, ref size);
            }

            if (error != 0) {
                return Missing(error);
            }

            var value = Encoding.Unicode.GetString(data, 0, size).TrimEnd('\0').Trim();
            return value.Length == 0 ? null : value;
        } finally {
            _ = NativeMethods.RegCloseKey(key);
        }
    }

    private string? Missing(int error) {
        // Missing keys/values are normal. A denied read must not look like a clean PC.
        if (error is not (2 or 3)) {
            ReadFailed = true;
        }

        return null;
    }
}
