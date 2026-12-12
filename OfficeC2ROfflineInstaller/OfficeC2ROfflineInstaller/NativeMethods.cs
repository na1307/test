using System.Runtime.InteropServices;
using System.Text;

namespace OfficeC2ROfflineInstaller;

internal static class NativeMethods {
    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    internal static extern int RegOpenKeyExW(IntPtr key, string path, int options, int access, out IntPtr result);

    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    internal static extern int RegGetValueW(IntPtr key, string? path, string name, int flags, IntPtr type, [Out] byte[] data, ref int size);

    [DllImport("advapi32.dll")]
    internal static extern int RegCloseKey(IntPtr key);

    [DllImport("msi.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    internal static extern int MsiEnumProductsW(int index, [Out] StringBuilder productCode);

    [DllImport("msi.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    internal static extern int MsiQueryProductStateW(string productCode);
}
