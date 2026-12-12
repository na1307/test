using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Xml;

namespace OfficeC2ROfflineInstaller;

internal sealed partial class MainForm : Form {
    private static readonly Apps[] OfficeAppOrder = [
        Apps.Word, Apps.Excel, Apps.PowerPoint, Apps.OneNote, Apps.Outlook, Apps.Access, Apps.Publisher, Apps.Groove, Apps.Lync, Apps.Visio,
        Apps.Project, Apps.InfoPath, Apps.SharePointDesigner
    ];

    private readonly InstalledOffice installedOffice = InstalledOffice.Detect();
    private int odtExitCode;

    public MainForm() {
        InitializeComponent();

        label1.Text = $"설치 파일 버전: {Program.OfficeDataFullVersion}";
        var windows64 = IntPtr.Size == 8 || !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("PROCESSOR_ARCHITEW6432"));

        if (!windows64) {
            bitBox.Items.RemoveAt(1);
        }

        bitBox.SelectedIndex = installedOffice.Bitness switch {
            64 when windows64 => 1,
            _ when installedOffice is { Detected: false, ReadFailed: false } => windows64 ? 1 : 0,
            _ => 0
        };

        if (windows64 && installedOffice.Detected) {
            label3.Text = "이미 오피스가 설치되어 있습니다. 다른 비트를 설치하려면 설치된 오피스를 제거하세요.";
            bitBox.Enabled = false;
        } else if (!windows64) {
            label3.Text = "32비트 윈도우에는 32비트 오피스만 설치할 수 있습니다.";
            bitBox.Enabled = false;
        }

        if (installedOffice.HasClickToRun16) {
            if (Program.OfficeDataMajorVersion == 15) {
                label3.Text = "설치 불가: 간편 실행 오피스 2016 이상이 설치되어 있으면 간편 실행 오피스 2013을 설치할 수 없습니다.";
                button1.Enabled = false;
            } else if (installedOffice.Office16Version?.CompareTo(Program.OfficeDataFullVersion) > 0) {
                label3.Text = "설치 불가: 이 오피스 설치 파일의 버전이 현재 설치된 오피스 버전보다 낮습니다.";
                button1.Enabled = false;
            }
        }

        if (installedOffice.HasBitnessConflict) {
            bitBox.SelectedIndex = -1;
            label3.Text = "설치 불가: 32비트와 64비트 오피스가 모두 감지되어 설치할 비트 수를 결정할 수 없습니다.";
            button1.Enabled = false;
        }

        if (Program.OfficeDataMajorVersion == 16) {
            channelBox.SelectedIndex = 1;
        } else {
            channelBox.Enabled = false;
            removeMsiBox.Checked = false;
            removeMsiBox.Enabled = false;
        }

        CreateOfficeAppBoxes();
        populateComboBox(officeBox, ProductType.Office);
        populateComboBox(visioBox, ProductType.Visio);
        populateComboBox(projectBox, ProductType.Project);

        static void populateComboBox(ComboBox comboBox, ProductType productType) {
            foreach (var product in Product.Products) {
                if (product.ProductType != productType) {
                    continue;
                }

                if (Program.OfficeDataMajorVersion == 15 && product.Name15 is null) {
                    continue;
                }

                if (Program.OfficeDataMajorVersion == 16 && product.Name16 is null) {
                    continue;
                }

                if (Environment.OSVersion.Version.Major < 10 && product.RequiresNT10) {
                    continue;
                }

                comboBox.Items.Add(product);
            }

            if (comboBox.Items.Count > 0) {
                comboBox.SelectedIndex = 0;
            }
        }
    }

    internal Apps SelectedOfficeApps { get; private set; }

    private Apps AvailableOfficeApps => officeBox.SelectedItem is Product product ? product.Apps : Apps.None;

    protected override void OnFormClosing(FormClosingEventArgs e) {
        base.OnFormClosing(e);

        e.Cancel = !button2.Enabled;
    }

    private void CreateOfficeAppBoxes() {
        officeAppsPanel.SuspendLayout();

        foreach (var app in OfficeAppOrder) {
            CheckBox box = new() {
                Anchor = AnchorStyles.Left,
                AutoSize = true,
                Checked = true,
                Name = $"office{app}Box",
                TabIndex = officeAppsPanel.Controls.Count,
                Tag = app,
                Text = app.GetName(),
                UseVisualStyleBackColor = true
            };

            box.CheckedChanged += OfficeApp_CheckedChanged;

            officeAppsPanel.Controls.Add(box);
        }

        officeAppsPanel.ResumeLayout();
    }

    private void OfficeProductChanged(object sender, EventArgs e) {
        // Let the table pack visible apps in display order. Hidden boxes retain their check state.
        var available = AvailableOfficeApps;

        officeAppsPanel.SuspendLayout();

        foreach (CheckBox box in officeAppsPanel.Controls) {
            box.Visible = (available & (Apps)box.Tag) != 0;
        }

        officeAppsPanel.ResumeLayout();
        UpdateOfficeSelection();
    }

    private void OfficeApp_CheckedChanged(object sender, EventArgs e) => UpdateOfficeSelection();

    private void SelectAllOfficeApps_Click(object sender, EventArgs e) {
        var check = selectAllOfficeApps.CheckState != CheckState.Checked;
        var available = AvailableOfficeApps;

        foreach (CheckBox box in officeAppsPanel.Controls) {
            if ((available & (Apps)box.Tag) != 0) {
                box.CheckedChanged -= OfficeApp_CheckedChanged;
                box.Checked = check;
                box.CheckedChanged += OfficeApp_CheckedChanged;
            }
        }

        UpdateOfficeSelection();
    }

    private void UpdateOfficeSelection() {
        var available = AvailableOfficeApps;
        var selected = Apps.None;
        var total = 0;
        var count = 0;

        foreach (CheckBox box in officeAppsPanel.Controls) {
            var app = (Apps)box.Tag;

            if ((available & app) == 0) {
                continue;
            }

            total++;

            if (box.Checked) {
                selected |= app;
                count++;
            }
        }

        SelectedOfficeApps = selected;
        selectAllOfficeApps.Enabled = total > 0;

        selectAllOfficeApps.CheckState = count switch {
            0 => CheckState.Unchecked,
            _ when count == total => CheckState.Checked,
            _ => CheckState.Indeterminate
        };

        officeAppCount.Text = $"{count} / {total}개 선택";
    }

    private string? ValidateSelection() {
        if (SelectedOfficeApps == Apps.None) {
            return "설치할 오피스 앱을 하나 이상 선택하세요.";
        }

        if (!officeKorBox.Checked && !officeEngBox.Checked) {
            return "오피스 설치 언어를 하나 이상 선택하세요.";
        }

        if (visioCheckBox.Checked && !visioKorBox.Checked && !visioEngBox.Checked) {
            return "비지오 설치 언어를 하나 이상 선택하세요.";
        }

        if (projectCheckBox.Checked && !projectKorBox.Checked && !projectEngBox.Checked) {
            return "프로젝트 설치 언어를 하나 이상 선택하세요.";
        }

        return null;
    }

    private string BuildConfiguration() {
        StringBuilder sb = new(1000);

        XmlWriterSettings xcs = new() {
            Indent = true,
            OmitXmlDeclaration = true,
        };

        using (var writer = XmlWriter.Create(sb, xcs)) {
            writer.WriteStartElement("Configuration");

            writer.WriteStartElement("Add");
            writer.WriteAttributeString("OfficeClientEdition", bitBox.SelectedIndex == 1 ? "64" : "32");

            if (Program.OfficeDataMajorVersion == 16) {
                writer.WriteAttributeString("Channel", channelBox.SelectedIndex switch {
                    0 => "Current",
                    1 => "MonthlyEnterprise",
                    2 => "SemiAnnual",
                    _ => string.Empty
                });
            }

            writer.WriteAttributeString("Version", Program.OfficeDataFullVersion.ToString());
            writer.WriteAttributeString("SourcePath", Program.SourcePath);

            writer.WriteStartElement("Product");
            writer.WriteAttributeString("ID", ((Product)officeBox.Items[officeBox.SelectedIndex]).Sku);

            if (officeKorBox.Checked) {
                writer.WriteStartElement("Language");
                writer.WriteAttributeString("ID", "ko-kr");
                writer.WriteEndElement();
            }

            if (officeEngBox.Checked) {
                writer.WriteStartElement("Language");
                writer.WriteAttributeString("ID", "en-us");
                writer.WriteEndElement();
            }

            var excludedApps = AvailableOfficeApps & ~SelectedOfficeApps;

            foreach (var app in OfficeAppOrder) {
                if (!excludedApps.HasFlagFast(app)) {
                    continue;
                }

                writer.WriteStartElement("ExcludeApp");
                writer.WriteAttributeString("ID", app.ToStringFast());
                writer.WriteEndElement();
            }

            if (Program.OfficeDataMajorVersion == 16) {
                foreach (var app in (string[])["OneDrive", "OutlookForWindows", "Teams"]) {
                    writer.WriteStartElement("ExcludeApp");
                    writer.WriteAttributeString("ID", app);
                    writer.WriteEndElement();
                }
            }

            writer.WriteEndElement();

            if (visioCheckBox.Checked) {
                writer.WriteStartElement("Product");
                writer.WriteAttributeString("ID", ((Product)visioBox.Items[visioBox.SelectedIndex]).Sku);

                if (visioKorBox.Checked) {
                    writer.WriteStartElement("Language");
                    writer.WriteAttributeString("ID", "ko-kr");
                    writer.WriteEndElement();
                }

                if (visioEngBox.Checked) {
                    writer.WriteStartElement("Language");
                    writer.WriteAttributeString("ID", "en-us");
                    writer.WriteEndElement();
                }

                writer.WriteEndElement();
            }

            if (projectCheckBox.Checked) {
                writer.WriteStartElement("Product");
                writer.WriteAttributeString("ID", ((Product)projectBox.Items[projectBox.SelectedIndex]).Sku);

                if (projectKorBox.Checked) {
                    writer.WriteStartElement("Language");
                    writer.WriteAttributeString("ID", "ko-kr");
                    writer.WriteEndElement();
                }

                if (projectEngBox.Checked) {
                    writer.WriteStartElement("Language");
                    writer.WriteAttributeString("ID", "en-us");
                    writer.WriteEndElement();
                }

                writer.WriteEndElement();
            }

            writer.WriteEndElement();

            writer.WriteStartElement("Display");
            writer.WriteAttributeString("Level", "FULL");

            if (eulaBox.Checked) {
                writer.WriteAttributeString("AcceptEULA", "TRUE");
            }

            writer.WriteEndElement();

            if (Program.OfficeDataMajorVersion == 16) {
                if (removeMsiBox.Checked) {
                    writer.WriteStartElement("RemoveMSI");
                    writer.WriteEndElement();
                }

                writer.WriteStartElement("Property");
                writer.WriteAttributeString("Name", "PinIconsToTaskbar");
                writer.WriteAttributeString("Value", "FALSE");
                writer.WriteEndElement();
            }

            if (!updateBox.Checked) {
                writer.WriteStartElement("Updates");
                writer.WriteAttributeString("Enabled", "FALSE");
                writer.WriteEndElement();
            }

            writer.WriteEndElement();

            writer.Flush();
        }

        var filepath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());

        File.WriteAllBytes(filepath, new UTF8Encoding(false).GetBytes(sb.ToString()));

        return filepath;
    }

    private void button1_Click(object sender, EventArgs e) {
        if (ValidateSelection() is { } error) {
            label3.Text = error;

            return;
        }

        button1.Enabled = false;
        button2.Enabled = false;
        label3.Text = "설치가 진행 중입니다...";

        backgroundWorker1.RunWorkerAsync(BuildConfiguration());
    }

    private void button2_Click(object sender, EventArgs e) => Close();

    private void visioCheckBox_CheckedChanged(object sender, EventArgs e)
        => visioBox.Enabled = visioKorBox.Enabled = visioEngBox.Enabled = visioCheckBox.Checked;

    private void projectCheckBox_CheckedChanged(object sender, EventArgs e)
        => projectBox.Enabled = projectKorBox.Enabled = projectEngBox.Enabled = projectCheckBox.Checked;

    private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e) {
        var path = (string)e.Argument;

        ProcessStartInfo psi = new() {
            FileName = Path.Combine(Program.SourcePath, "setup.exe"),
            Arguments = $"/configure \"{path}\"",
            CreateNoWindow = true,
            UseShellExecute = false
        };

        var process = Process.Start(psi)!;

        process.WaitForExit();

        odtExitCode = process.ExitCode;

        File.Delete(path);
    }

    private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e) {
        button1.Enabled = true;
        button2.Enabled = true;
        label3.Text = $"setup.exe가 종료되었으며 코드는 \"{odtExitCode}\" 입니다.";
    }
}
