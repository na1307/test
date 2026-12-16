using System.Globalization;
using System.Text;
using System.Xml;

namespace OfficeC2ROfflineInstaller;

internal readonly record struct ProductSelection(Product Product, string Languages);

internal sealed class OfficeConfiguration(string sourcePath, Version version, int bitness, ProductSelection office) {
    public string Channel { get; init; } = string.Empty;

    public Apps ExcludedApps { get; init; }

    public ProductSelection? Visio { get; init; }

    public ProductSelection? Project { get; init; }

    public bool AllowCdnFallback { get; init; }

    public bool AcceptEula { get; init; }

    public bool RemoveMsi { get; init; }

    public bool EnableUpdates { get; init; } = true;

    public byte[] ToXmlBytes() {
        using MemoryStream stream = new();

        XmlWriterSettings settings = new() {
            Encoding = new UTF8Encoding(false),
            Indent = true,
            OmitXmlDeclaration = true
        };

        using (var writer = XmlWriter.Create(stream, settings)) {
            writer.WriteStartElement("Configuration");
            WriteAdd(writer);
            WriteOptions(writer);
            writer.WriteEndElement();
        }

        return stream.ToArray();
    }

    private static List<string> ParseLanguages(string text) {
        List<string> languages = [];

        foreach (var language in text.ToLowerInvariant().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)) {
            if (languages.Contains(language)) {
                continue;
            }

            languages.Add(language);
        }

        return languages;
    }

    private static void WriteLanguages(XmlWriter writer, string text) {
        foreach (var language in ParseLanguages(text)) {
            writer.WriteStartElement("Language");
            writer.WriteAttributeString("ID", language);
            writer.WriteEndElement();
        }
    }

    private static void WriteExcludeApp(XmlWriter writer, string id) {
        writer.WriteStartElement("ExcludeApp");
        writer.WriteAttributeString("ID", id);
        writer.WriteEndElement();
    }

    private void WriteAdd(XmlWriter writer) {
        writer.WriteStartElement("Add");
        writer.WriteAttributeString("OfficeClientEdition", bitness.ToString(CultureInfo.InvariantCulture));

        if (version.Major == 16) {
            writer.WriteAttributeString("Channel", Channel);

            if (AllowCdnFallback) {
                writer.WriteAttributeString("AllowCdnFallback", "True");
            }
        }

        writer.WriteAttributeString("Version", version.ToString());
        writer.WriteAttributeString("SourcePath", sourcePath);
        WriteProduct(writer, office);

        if (Visio is { } visio) {
            WriteProduct(writer, visio);
        }

        if (Project is { } project) {
            WriteProduct(writer, project);
        }

        writer.WriteEndElement();
    }

    private void WriteProduct(XmlWriter writer, ProductSelection selection) {
        writer.WriteStartElement("Product");
        writer.WriteAttributeString("ID", selection.Product.Sku);
        WriteLanguages(writer, selection.Languages);

        if (selection.Product.ProductType == ProductType.Office) {
            foreach (var app in OfficeApps.Order) {
                if (!ExcludedApps.HasFlagFast(app)) {
                    continue;
                }

                WriteExcludeApp(writer, app.ToStringFast());
            }

            if (version.Major == 16) {
                WriteExcludeApp(writer, "OneDrive");
                WriteExcludeApp(writer, "OutlookForWindows");
                WriteExcludeApp(writer, "Teams");
            }
        }

        writer.WriteEndElement();
    }

    private void WriteOptions(XmlWriter writer) {
        writer.WriteStartElement("Display");
        writer.WriteAttributeString("Level", "FULL");

        if (AcceptEula) {
            writer.WriteAttributeString("AcceptEULA", "TRUE");
        }

        writer.WriteEndElement();

        if (version.Major == 16) {
            if (RemoveMsi) {
                writer.WriteStartElement("RemoveMSI");
                writer.WriteEndElement();
            }

            writer.WriteStartElement("Property");
            writer.WriteAttributeString("Name", "PinIconsToTaskbar");
            writer.WriteAttributeString("Value", "FALSE");
            writer.WriteEndElement();
        }

        if (!EnableUpdates) {
            writer.WriteStartElement("Updates");
            writer.WriteAttributeString("Enabled", "FALSE");
            writer.WriteEndElement();
        }
    }
}
