using OfficeC2ROfflineInstaller.Resources;
using System.Collections.ObjectModel;

namespace OfficeC2ROfflineInstaller;

[Bluehill.EnumExtensions]
[Flags]
internal enum Apps {
    None = 0,
    Word = 1 << 0,
    Excel = 1 << 1,
    PowerPoint = 1 << 2,
    Outlook = 1 << 3,
    OneNote = 1 << 4,
    Access = 1 << 5,
    Publisher = 1 << 6,
    InfoPath = 1 << 7,
    Visio = 1 << 8,
    Project = 1 << 9,
    Groove = 1 << 10,
    Lync = 1 << 11,
    SharePointDesigner = 1 << 12
}

internal static class OfficeApps {
    public static readonly ReadOnlyCollection<Apps> Order = new([
        Apps.Word, Apps.Excel, Apps.PowerPoint, Apps.OneNote, Apps.Outlook, Apps.Access, Apps.Publisher, Apps.Groove, Apps.Lync, Apps.Visio,
        Apps.Project, Apps.InfoPath, Apps.SharePointDesigner
    ]);

    public static string GetName(this Apps apps)
        => apps switch {
            Apps.Groove => Strings.OneDriveForBusiness,
            Apps.Lync => Strings.SkypeForBusiness,
            Apps.SharePointDesigner => Strings.SharePointDesigner,
            _ => apps.ToStringFast()
        };
}
