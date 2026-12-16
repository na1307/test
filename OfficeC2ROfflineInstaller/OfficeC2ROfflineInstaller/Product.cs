using System.Collections.ObjectModel;
using Names = OfficeC2ROfflineInstaller.Resources.Products;

namespace OfficeC2ROfflineInstaller;

// Product: Only supports retail SKUs. Volume SKUs are not supported.
internal readonly record struct Product(
    string Sku,
    ProductType ProductType,
    string? Name15,
    string? Name16,
    Apps Apps15,
    Apps Apps16,
    bool RequiresNT10,
    int Minimum16Build = 0) {
    public static readonly ReadOnlyCollection<Product> Products = new([
        new("O365HomePremRetail", ProductType.Office, Names.O365HomePremRetail_15, Names.O365HomePremRetail_16, Professional, Professional, false),
        new("O365BusinessRetail", ProductType.Office, Names.O365BusinessRetail_15, Names.O365BusinessRetail_16,
            BaseWithOutlook | Apps.Publisher | Apps.Groove, ProPlus, false),
        new("O365ProPlusRetail", ProductType.Office, Names.O365ProPlusRetail_15, Names.O365ProPlusRetail_16, ProPlus | Apps.InfoPath, ProPlus, false),
        new("HomeStudentRetail", ProductType.Office, Names.HomeStudentRetail_15, Names.HomeStudentRetail_16, BaseApps, BaseApps, false), ////
        new("HomeBusinessRetail", ProductType.Office, Names.HomeBusinessRetail_15, Names.HomeBusinessRetail_16, BaseWithOutlook, BaseWithOutlook,
            false),
        new("StandardRetail", ProductType.Office, Names.StandardRetail_15, Names.StandardRetail_16, BaseWithOutlook | Apps.Publisher | Apps.Groove,
            BaseWithOutlook | Apps.Publisher, false),
        new("ProfessionalRetail", ProductType.Office, Names.ProfessionalRetail_15, Names.ProfessionalRetail_16, Professional, Professional, false),
        new("ProPlusRetail", ProductType.Office, Names.ProPlusRetail_15, Names.ProPlusRetail_16, ProPlus | Apps.InfoPath, ProPlus, false), ////
        new("MondoRetail", ProductType.Office, Names.MondoRetail_15, Names.MondoRetail_16,
            ProPlus | Apps.InfoPath | Apps.Visio | Apps.Project | Apps.SharePointDesigner, ProPlus | Apps.Visio | Apps.Project, false),
        new("HomeStudent2019Retail", ProductType.Office, null, Names.HomeStudent2019Retail_16, Apps.None, BaseApps, true, 10730),
        new("HomeBusiness2019Retail", ProductType.Office, null, Names.HomeBusiness2019Retail_16, Apps.None, BaseWithOutlook, true, 10730), ////
        new("Standard2019Retail", ProductType.Office, null, Names.Standard2019Retail_16, Apps.None, BaseWithOutlook | Apps.Publisher, true, 10730),
        new("Professional2019Retail", ProductType.Office, null, Names.Professional2019Retail_16, Apps.None, Professional, true, 10730),
        new("ProPlus2019Retail", ProductType.Office, null, Names.ProPlus2019Retail_16, Apps.None, ProPlus, true, 10730),
        new("HomeStudent2021Retail", ProductType.Office, null, Names.HomeStudent2021Retail_16, Apps.None, BaseApps, true, 14326),
        new("HomeBusiness2021Retail", ProductType.Office, null, Names.HomeBusiness2021Retail_16, Apps.None, BaseWithOutlook, true, 14326), ////
        new("Standard2021Retail", ProductType.Office, null, Names.Standard2021Retail_16, Apps.None, BaseWithOutlook | Apps.Publisher, true, 14326),
        new("Professional2021Retail", ProductType.Office, null, Names.Professional2021Retail_16, Apps.None, Professional, true, 14326), ////
        new("ProPlus2021Retail", ProductType.Office, null, Names.ProPlus2021Retail_16, Apps.None, Professional, true,
            14326), // 2021 and later does not include Groove for both Retail/Volume, Lync for Retail.
        new("Home2024Retail", ProductType.Office, null, Names.Home2024Retail_16, Apps.None, BaseApps, true, 17928),
        new("HomeBusiness2024Retail", ProductType.Office, null, Names.HomeBusiness2024Retail_16, Apps.None, BaseWithOutlook, true, 17928), ////
        new("ProPlus2024Retail", ProductType.Office, null, Names.ProPlus2024Retail_16, Apps.None, BaseWithOutlook | Apps.Access, true,
            17928), // 2024 and later does not include Publisher.
        new("VisioStdRetail", ProductType.Visio, Names.VisioStdRetail_15, Names.VisioStdRetail_16, Apps.Visio, Apps.Visio, false),
        new("VisioProRetail", ProductType.Visio, Names.VisioProRetail_15, Names.VisioProRetail_16, Apps.Visio, Apps.Visio, false),
        new("VisioStd2019Retail", ProductType.Visio, null, Names.VisioStd2019Retail_16, Apps.None, Apps.Visio, true, 10730),
        new("VisioPro2019Retail", ProductType.Visio, null, Names.VisioPro2019Retail_16, Apps.None, Apps.Visio, true, 10730),
        new("VisioStd2021Retail", ProductType.Visio, null, Names.VisioStd2021Retail_16, Apps.None, Apps.Visio, true, 14326),
        new("VisioPro2021Retail", ProductType.Visio, null, Names.VisioPro2021Retail_16, Apps.None, Apps.Visio, true, 14326),
        new("VisioStd2024Retail", ProductType.Visio, null, Names.VisioStd2024Retail_16, Apps.None, Apps.Visio, true, 17928),
        new("VisioPro2024Retail", ProductType.Visio, null, Names.VisioPro2024Retail_16, Apps.None, Apps.Visio, true, 17928),
        new("ProjectStdRetail", ProductType.Project, Names.ProjectStdRetail_15, Names.ProjectStdRetail_16, Apps.Project, Apps.Project, false), ////
        new("ProjectProRetail", ProductType.Project, Names.ProjectProRetail_15, Names.ProjectProRetail_16, Apps.Project, Apps.Project, false),
        new("ProjectStd2019Retail", ProductType.Project, null, Names.ProjectStd2019Retail_16, Apps.None, Apps.Project, true, 10730),
        new("ProjectPro2019Retail", ProductType.Project, null, Names.ProjectPro2019Retail_16, Apps.None, Apps.Project, true, 10730),
        new("ProjectStd2021Retail", ProductType.Project, null, Names.ProjectStd2021Retail_16, Apps.None, Apps.Project, true, 14326),
        new("ProjectPro2021Retail", ProductType.Project, null, Names.ProjectPro2021Retail_16, Apps.None, Apps.Project, true, 14326),
        new("ProjectStd2024Retail", ProductType.Project, null, Names.ProjectStd2024Retail_16, Apps.None, Apps.Project, true, 17928),
        new("ProjectPro2024Retail", ProductType.Project, null, Names.ProjectPro2024Retail_16, Apps.None, Apps.Project, true, 17928)
    ]);

    private const Apps BaseApps = Apps.Word | Apps.Excel | Apps.PowerPoint | Apps.OneNote;
    private const Apps BaseWithOutlook = BaseApps | Apps.Outlook;
    private const Apps Professional = BaseWithOutlook | Apps.Access | Apps.Publisher;
    private const Apps ProPlus = Professional | Apps.Groove | Apps.Lync;

    public Apps Apps
        => Program.OfficeDataFullVersion.Major switch {
            15 => Apps15,
            16 => Apps16,
            _ => Apps.None
        };

    public bool IsSupported(Version version, int windowsMajor) {
        if (RequiresNT10 && windowsMajor < 10) {
            return false;
        }

        return version.Major switch {
            15 => Name15 is not null,
            16 => Name16 is not null && version.Build >= Minimum16Build,
            _ => false
        };
    }

    public override string ToString() => $"{(Program.OfficeDataFullVersion.Major == 16 ? Name16 : Name15)} ({Sku})";
}
