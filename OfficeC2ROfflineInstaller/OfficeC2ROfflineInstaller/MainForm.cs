using OfficeC2ROfflineInstaller.Resources;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Security;
using System.Xml;

namespace OfficeC2ROfflineInstaller;

internal sealed partial class MainForm : Form {
    private readonly InstalledOffice installedOffice = InstalledOffice.Detect();

    public MainForm() {
        InitializeComponent();

        label3.AutoEllipsis = true;
        label1.Text = string.Format(CultureInfo.CurrentCulture, Strings.SourceVersion, Program.OfficeDataFullVersion);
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
            label3.Text = Strings.OfficeAlreadyInstalled;
            bitBox.Enabled = false;
        } else if (!windows64) {
            label3.Text = Strings.Windows32BitOnly;
            bitBox.Enabled = false;
        }

        if (installedOffice.HasClickToRun16) {
            if (Program.OfficeDataFullVersion.Major == 15) {
                label3.Text = Strings.NewerClickToRunInstalled;
                button1.Enabled = false;
            } else if (installedOffice.Office16Version?.CompareTo(Program.OfficeDataFullVersion) > 0) {
                label3.Text = Strings.OlderSourceVersion;
                button1.Enabled = false;
            }
        }

        if (installedOffice.HasBitnessConflict) {
            bitBox.SelectedIndex = -1;
            label3.Text = Strings.ArchitectureConflict;
            button1.Enabled = false;
        }

        if (Program.OfficeDataFullVersion.Major == 16) {
            channelBox.SelectedIndex = 1;
        } else {
            channelBox.Enabled = false;
            removeMsiBox.Enabled = false;
            cdnFallbackBox.Enabled = false;
        }

        CreateOfficeAppBoxes();
        populateComboBox(officeBox, ProductType.Office);
        populateComboBox(visioBox, ProductType.Visio);
        populateComboBox(projectBox, ProductType.Project);

        officeLanguageBox.Text = CultureInfo.CurrentUICulture.Name.ToLowerInvariant();
        visioLanguageBox.Text = CultureInfo.CurrentUICulture.Name.ToLowerInvariant();
        projectLanguageBox.Text = CultureInfo.CurrentUICulture.Name.ToLowerInvariant();

        static void populateComboBox(ComboBox comboBox, ProductType productType) {
            foreach (var product in Product.Products) {
                if (product.ProductType == productType && product.IsSupported(Program.OfficeDataFullVersion, Environment.OSVersion.Version.Major)) {
                    comboBox.Items.Add(product);
                }
            }

            if (comboBox.Items.Count > 0) {
                comboBox.SelectedIndex = 0;
            }
        }
    }

    private Apps SelectedOfficeApps { get; set; }

    private Apps AvailableOfficeApps => officeBox.SelectedItem is Product product ? product.Apps : Apps.None;

    protected override void OnFormClosing(FormClosingEventArgs e) {
        base.OnFormClosing(e);

        e.Cancel |= backgroundWorker1.IsBusy;
    }

    private static int RunSetup(string path) {
        ProcessStartInfo psi = new() {
            FileName = Path.Combine(Program.SourcePath, "setup.exe"),
            Arguments = $"/configure \"{path}\"",
            CreateNoWindow = true,
            UseShellExecute = false
        };

        using var process = Process.Start(psi) ?? throw new InvalidOperationException(Strings.SetupNotStarted);

        process.WaitForExit();

        return process.ExitCode;
    }

    private void CreateOfficeAppBoxes() {
        officeAppsPanel.SuspendLayout();

        foreach (var app in OfficeApps.Order) {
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

        officeAppCount.Text = string.Format(CultureInfo.CurrentCulture, Strings.SelectedAppCount, count, total);
    }

    private string? ValidateSelection() {
        if (bitBox.SelectedIndex < 0) {
            return Strings.MissingArchitecture;
        }

        if (SelectedOfficeApps == Apps.None) {
            return Strings.NoAppsSelected;
        }

        if (string.IsNullOrEmpty(officeLanguageBox.Text) || officeLanguageBox.Text.Trim().Length == 0) {
            return Strings.NoOfficeLanguage;
        }

        if (visioCheckBox.Checked && (string.IsNullOrEmpty(visioLanguageBox.Text) || visioLanguageBox.Text.Trim().Length == 0)) {
            return Strings.NoVisioLanguage;
        }

        if (projectCheckBox.Checked && (string.IsNullOrEmpty(projectLanguageBox.Text) || projectLanguageBox.Text.Trim().Length == 0)) {
            return Strings.NoProjectLanguage;
        }

        return null;
    }

    private OfficeConfiguration ReadConfiguration() {
        var bitness = bitBox.SelectedIndex == 1 ? 64 : 32;
        var office = readProduct(officeBox, officeLanguageBox);

        return new(Program.SourcePath, Program.OfficeDataFullVersion, bitness, office) {
            Channel = channelBox.SelectedIndex switch {
                0 => "Current",
                1 => "MonthlyEnterprise",
                2 => "SemiAnnual",
                _ => string.Empty
            },
            ExcludedApps = AvailableOfficeApps & ~SelectedOfficeApps,
            Visio = visioCheckBox.Checked ? readProduct(visioBox, visioLanguageBox) : null,
            Project = projectCheckBox.Checked ? readProduct(projectBox, projectLanguageBox) : null,
            AllowCdnFallback = cdnFallbackBox.Checked,
            AcceptEula = eulaBox.Checked,
            RemoveMsi = removeMsiBox.Checked,
            EnableUpdates = updateBox.Checked
        };

        static ProductSelection readProduct(ComboBox box, TextBox languages) => new((Product)box.SelectedItem, languages.Text);
    }

    private void SetInstalling(bool installing) {
        groupBox1.Enabled = !installing;
        groupBox2.Enabled = !installing;
        button1.Enabled = !installing;
        button2.Enabled = !installing;
        button3.Enabled = !installing;
    }

    private void button1_Click(object sender, EventArgs e) {
        if (ValidateSelection() is { } error) {
            label3.Text = error;

            return;
        }

        try {
            // Read the controls here. The worker owns the temporary file for its entire lifetime.
            backgroundWorker1.RunWorkerAsync(ReadConfiguration().ToXmlBytes());
        } catch (Exception ex) when (ex is ArgumentException or XmlException or InvalidOperationException) {
            label3.Text = string.Format(CultureInfo.CurrentCulture, Strings.InstallStartFailed, ex.Message);

            return;
        }

        SetInstalling(true);
        label3.Text = Strings.Installing;
    }

    private void button2_Click(object sender, EventArgs e) => Close();

    private void button3_Click(object sender, EventArgs e) {
        if (ValidateSelection() is { } error) {
            label3.Text = error;

            return;
        }

        if (saveFileDialog1.ShowDialog(this) == DialogResult.OK) {
            SaveConfiguration(saveFileDialog1.FileName);
        }
    }

    private void SaveConfiguration(string path) {
        try {
            File.WriteAllBytes(path, ReadConfiguration().ToXmlBytes());

            label3.Text = Strings.XmlSaved;
        } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SecurityException or ArgumentException
                                         or NotSupportedException or XmlException or InvalidOperationException) {
            label3.Text = string.Format(CultureInfo.CurrentCulture, Strings.XmlSaveFailed, ex.Message);
        }
    }

    private void visioCheckBox_CheckedChanged(object sender, EventArgs e) {
        visioBox.Enabled = visioCheckBox.Checked;
        visioLanguageBox.Enabled = visioCheckBox.Checked;
    }

    private void projectCheckBox_CheckedChanged(object sender, EventArgs e) {
        projectBox.Enabled = projectCheckBox.Checked;
        projectLanguageBox.Enabled = projectCheckBox.Checked;
    }

    private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e) {
        var configuration = (byte[])e.Argument;
        var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        int exitCode;
        string? cleanupWarning = null;

        // Only clean up a file that this run created.
        FileStream file = new(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);

        try {
            using (file) {
                file.Write(configuration, 0, configuration.Length);
            }

            exitCode = RunSetup(path);
        } finally {
            try {
                File.Delete(path);
            } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SecurityException) {
                // A cleanup failure must not replace the setup exception or its exit code.
                cleanupWarning = string.Format(CultureInfo.CurrentCulture, Strings.TempXmlDeleteFailed, path, ex.Message);

                Trace.TraceWarning(cleanupWarning);
            }
        }

        e.Result = new SetupResult(exitCode, cleanupWarning);
    }

    private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e) {
        SetInstalling(false);

        if (e.Error is { } error) {
            label3.Text = error switch {
                Win32Exception => string.Format(CultureInfo.CurrentCulture, Strings.SetupFailed, error.Message),
                IOException or UnauthorizedAccessException or SecurityException => string.Format(CultureInfo.CurrentCulture,
                    Strings.TempXmlCreateFailed, error.Message),
                _ => string.Format(CultureInfo.CurrentCulture, Strings.InstallationFailed, error.Message)
            };

            return;
        }

        if (e.Cancelled) {
            label3.Text = Strings.InstallationCancelled;

            return;
        }

        var result = (SetupResult)e.Result;
        label3.Text = string.Format(CultureInfo.CurrentCulture, Strings.SetupExited, result.ExitCode);

        if (result.CleanupWarning is not null) {
            label3.Text += " " + result.CleanupWarning;
        }
    }

    private readonly record struct SetupResult(int ExitCode, string? CleanupWarning);
}
