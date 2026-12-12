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

internal static class AppsName {
    public static string GetName(this Apps apps)
        => apps switch {
            Apps.Groove => "비즈니스용 OneDrive",
            Apps.Lync => "비즈니스용 Skype",
            Apps.SharePointDesigner => "SharePoint Designer",
            _ => apps.ToStringFast()
        };
}
