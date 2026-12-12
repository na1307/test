using System.Collections.ObjectModel;

namespace OfficeC2ROfflineInstaller;

// Product: Only supports retail SKUs. Volume SKUs are not supported.
internal readonly record struct Product(
    string Sku,
    ProductType ProductType,
    string? Name15,
    string? Name16,
    Apps Apps15,
    Apps Apps16,
    bool RequiresNT10) {
    public static readonly ReadOnlyCollection<Product> Products = new([
        new("O365HomePremRetail", ProductType.Office, "Office 365", "Microsoft 365", Professional, Professional, false), ////
        new("O365BusinessRetail", ProductType.Office, "Office 365 Business", "비즈니스용 Microsoft 365 앱", BaseWithOutlook | Apps.Publisher | Apps.Groove,
            ProPlus, false),
        new("O365ProPlusRetail", ProductType.Office, "Office 365 ProPlus", "엔터프라이즈용 Microsoft 365 앱", ProPlus | Apps.InfoPath, ProPlus, false),
        new("HomeStudentRetail", ProductType.Office, "Office Home and Student 2013", "Office Home and Student 2016", BaseApps, BaseApps, false), ////
        new("HomeBusinessRetail", ProductType.Office, "Office Home and Business 2013", "Office Home and Business 2016", BaseWithOutlook,
            BaseWithOutlook, false),
        new("ProfessionalRetail", ProductType.Office, "Office Professional 2013", "Office Professional 2016", Professional, Professional, false), ////
        new("ProPlusRetail", ProductType.Office, "Office Professional Plus 2013", "Office Professional Plus 2016", ProPlus | Apps.InfoPath, ProPlus,
            false),
        new("MondoRetail", ProductType.Office, "Office Mondo 2013", "Office Mondo 2016",
            ProPlus | Apps.InfoPath | Apps.Visio | Apps.Project | Apps.SharePointDesigner, ProPlus | Apps.Visio | Apps.Project, false),
        new("VisioStdRetail", ProductType.Visio, "Visio Standard 2013", "Visio Standard 2016", Apps.Visio, Apps.Visio, false), ////
        new("VisioProRetail", ProductType.Visio, "Visio Professional 2013 또는 Visio Pro for Office 365", "Visio Professional 2016 또는 Visio 플랜 2",
            Apps.Visio, Apps.Visio, false),
        new("ProjectStdRetail", ProductType.Project, "Project Standard 2013", "Project Standard 2016", Apps.Project, Apps.Project, false), ////
        new("ProjectProRetail", ProductType.Project, "Project Professional 2013 또는 Project Pro for Office 365",
            "Project Professional 2016 또는 Project 데스크톱 클라이언트", Apps.Project, Apps.Project, false)
    ]);

    private const Apps BaseApps = Apps.Word | Apps.Excel | Apps.PowerPoint | Apps.OneNote;
    private const Apps BaseWithOutlook = BaseApps | Apps.Outlook;
    private const Apps Professional = BaseWithOutlook | Apps.Access | Apps.Publisher;
    private const Apps ProPlus = Professional | Apps.Groove | Apps.Lync;

    public Apps Apps
        => Program.OfficeDataMajorVersion switch {
            15 => Apps15,
            16 => Apps16,
            _ => Apps.None
        };

    public override string ToString() => $"{(Program.OfficeDataMajorVersion == 16 ? Name16 : Name15)} ({Sku})";
}
