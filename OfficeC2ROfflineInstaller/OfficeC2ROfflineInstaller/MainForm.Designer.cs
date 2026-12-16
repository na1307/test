namespace OfficeC2ROfflineInstaller;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cdnFallbackBox = new System.Windows.Forms.CheckBox();
            this.removeMsiBox = new System.Windows.Forms.CheckBox();
            this.eulaBox = new System.Windows.Forms.CheckBox();
            this.channelBox = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.updateBox = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.bitBox = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.label10 = new System.Windows.Forms.Label();
            this.projectLanguageBox = new System.Windows.Forms.TextBox();
            this.projectBox = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.projectCheckBox = new System.Windows.Forms.CheckBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label9 = new System.Windows.Forms.Label();
            this.visioLanguageBox = new System.Windows.Forms.TextBox();
            this.visioBox = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.visioCheckBox = new System.Windows.Forms.CheckBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.officeLanguageBox = new System.Windows.Forms.TextBox();
            this.selectAllOfficeApps = new System.Windows.Forms.CheckBox();
            this.officeAppCount = new System.Windows.Forms.Label();
            this.officeAppsDivider = new System.Windows.Forms.Label();
            this.officeAppsPanel = new System.Windows.Forms.TableLayoutPanel();
            this.officeBox = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.button3 = new System.Windows.Forms.Button();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cdnFallbackBox);
            this.groupBox1.Controls.Add(this.removeMsiBox);
            this.groupBox1.Controls.Add(this.eulaBox);
            this.groupBox1.Controls.Add(this.channelBox);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.updateBox);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.bitBox);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(600, 80);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            resources.ApplyResources(this.groupBox1, "groupBox1");
            // 
            // cdnFallbackBox
            // 
            this.cdnFallbackBox.AutoSize = true;
            this.cdnFallbackBox.Location = new System.Drawing.Point(124, 50);
            this.cdnFallbackBox.Name = "cdnFallbackBox";
            this.cdnFallbackBox.Size = new System.Drawing.Size(224, 16);
            this.cdnFallbackBox.TabIndex = 6;
            resources.ApplyResources(this.cdnFallbackBox, "cdnFallbackBox");
            this.cdnFallbackBox.UseVisualStyleBackColor = true;
            // 
            // removeMsiBox
            // 
            this.removeMsiBox.AutoSize = true;
            resources.ApplyResources(this.removeMsiBox, "removeMsiBox");
            this.removeMsiBox.Name = "removeMsiBox";
            this.removeMsiBox.Size = new System.Drawing.Size(142, 16);
            this.removeMsiBox.TabIndex = 3;
            this.removeMsiBox.UseVisualStyleBackColor = true;
            // 
            // eulaBox
            // 
            this.eulaBox.AutoSize = true;
            resources.ApplyResources(this.eulaBox, "eulaBox");
            this.eulaBox.Name = "eulaBox";
            this.eulaBox.Size = new System.Drawing.Size(83, 16);
            this.eulaBox.TabIndex = 3;
            this.eulaBox.UseVisualStyleBackColor = true;
            // 
            // channelBox
            // 
            this.channelBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.channelBox.FormattingEnabled = true;
            this.channelBox.Items.AddRange(new object[] {
            resources.GetString("channelBox.Items"),
            resources.GetString("channelBox.Items1"),
            resources.GetString("channelBox.Items2")});
            resources.ApplyResources(this.channelBox, "channelBox");
            this.channelBox.Name = "channelBox";
            this.channelBox.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(37, 12);
            this.label4.TabIndex = 3;
            // 
            // updateBox
            // 
            this.updateBox.AutoSize = true;
            this.updateBox.Checked = true;
            this.updateBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.updateBox.Location = new System.Drawing.Point(6, 50);
            this.updateBox.Name = "updateBox";
            this.updateBox.Size = new System.Drawing.Size(112, 16);
            this.updateBox.TabIndex = 3;
            resources.ApplyResources(this.updateBox, "updateBox");
            this.updateBox.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 12);
            this.label2.TabIndex = 1;
            // 
            // bitBox
            // 
            this.bitBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.bitBox.FormattingEnabled = true;
            this.bitBox.Items.AddRange(new object[] {
            resources.GetString("bitBox.Items"),
            resources.GetString("bitBox.Items1")});
            resources.ApplyResources(this.bitBox, "bitBox");
            this.bitBox.Name = "bitBox";
            this.bitBox.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 12);
            this.label1.TabIndex = 1;
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Location = new System.Drawing.Point(12, 524);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(357, 30);
            this.label3.TabIndex = 3;
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(456, 524);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 25);
            this.button1.TabIndex = 1;
            resources.ApplyResources(this.button1, "button1");
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(537, 524);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 25);
            this.button2.TabIndex = 2;
            resources.ApplyResources(this.button2, "button2");
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.groupBox5);
            this.groupBox2.Controls.Add(this.groupBox4);
            this.groupBox2.Controls.Add(this.groupBox3);
            this.groupBox2.Location = new System.Drawing.Point(12, 98);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(600, 415);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            resources.ApplyResources(this.groupBox2, "groupBox2");
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.label10);
            this.groupBox5.Controls.Add(this.projectLanguageBox);
            this.groupBox5.Controls.Add(this.projectBox);
            this.groupBox5.Controls.Add(this.label7);
            this.groupBox5.Controls.Add(this.projectCheckBox);
            this.groupBox5.Location = new System.Drawing.Point(6, 340);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(588, 69);
            this.groupBox5.TabIndex = 7;
            this.groupBox5.TabStop = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(6, 45);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(123, 12);
            this.label10.TabIndex = 6;
            resources.ApplyResources(this.label10, "label10");
            // 
            // projectLanguageBox
            // 
            this.projectLanguageBox.Enabled = false;
            resources.ApplyResources(this.projectLanguageBox, "projectLanguageBox");
            this.projectLanguageBox.Name = "projectLanguageBox";
            this.projectLanguageBox.TabIndex = 6;
            // 
            // projectBox
            // 
            this.projectBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.projectBox.Enabled = false;
            this.projectBox.FormattingEnabled = true;
            resources.ApplyResources(this.projectBox, "projectBox");
            this.projectBox.Name = "projectBox";
            this.projectBox.TabIndex = 2;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 22);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(37, 12);
            this.label7.TabIndex = 1;
            resources.ApplyResources(this.label7, "label7");
            // 
            // projectCheckBox
            // 
            this.projectCheckBox.AutoSize = true;
            this.projectCheckBox.Location = new System.Drawing.Point(6, 0);
            this.projectCheckBox.Name = "projectCheckBox";
            this.projectCheckBox.Size = new System.Drawing.Size(72, 16);
            this.projectCheckBox.TabIndex = 0;
            resources.ApplyResources(this.projectCheckBox, "projectCheckBox");
            this.projectCheckBox.UseVisualStyleBackColor = true;
            this.projectCheckBox.CheckedChanged += new System.EventHandler(this.projectCheckBox_CheckedChanged);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.label9);
            this.groupBox4.Controls.Add(this.visioLanguageBox);
            this.groupBox4.Controls.Add(this.visioBox);
            this.groupBox4.Controls.Add(this.label6);
            this.groupBox4.Controls.Add(this.visioCheckBox);
            this.groupBox4.Location = new System.Drawing.Point(6, 265);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(588, 69);
            this.groupBox4.TabIndex = 6;
            this.groupBox4.TabStop = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(6, 45);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(123, 12);
            this.label9.TabIndex = 6;
            resources.ApplyResources(this.label9, "label9");
            // 
            // visioLanguageBox
            // 
            this.visioLanguageBox.Enabled = false;
            resources.ApplyResources(this.visioLanguageBox, "visioLanguageBox");
            this.visioLanguageBox.Name = "visioLanguageBox";
            this.visioLanguageBox.TabIndex = 6;
            // 
            // visioBox
            // 
            this.visioBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.visioBox.Enabled = false;
            this.visioBox.FormattingEnabled = true;
            resources.ApplyResources(this.visioBox, "visioBox");
            this.visioBox.Name = "visioBox";
            this.visioBox.TabIndex = 2;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 22);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(37, 12);
            this.label6.TabIndex = 1;
            resources.ApplyResources(this.label6, "label6");
            // 
            // visioCheckBox
            // 
            this.visioCheckBox.AutoSize = true;
            this.visioCheckBox.Location = new System.Drawing.Point(6, 0);
            this.visioCheckBox.Name = "visioCheckBox";
            this.visioCheckBox.Size = new System.Drawing.Size(60, 16);
            this.visioCheckBox.TabIndex = 0;
            resources.ApplyResources(this.visioCheckBox, "visioCheckBox");
            this.visioCheckBox.UseVisualStyleBackColor = true;
            this.visioCheckBox.CheckedChanged += new System.EventHandler(this.visioCheckBox_CheckedChanged);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.officeLanguageBox);
            this.groupBox3.Controls.Add(this.selectAllOfficeApps);
            this.groupBox3.Controls.Add(this.officeAppCount);
            this.groupBox3.Controls.Add(this.officeAppsDivider);
            this.groupBox3.Controls.Add(this.officeAppsPanel);
            this.groupBox3.Controls.Add(this.officeBox);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Location = new System.Drawing.Point(6, 19);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(588, 240);
            this.groupBox3.TabIndex = 6;
            this.groupBox3.TabStop = false;
            resources.ApplyResources(this.groupBox3, "groupBox3");
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 45);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(123, 12);
            this.label8.TabIndex = 6;
            resources.ApplyResources(this.label8, "label8");
            // 
            // officeLanguageBox
            // 
            resources.ApplyResources(this.officeLanguageBox, "officeLanguageBox");
            this.officeLanguageBox.Name = "officeLanguageBox";
            this.officeLanguageBox.TabIndex = 6;
            // 
            // selectAllOfficeApps
            // 
            this.selectAllOfficeApps.AutoCheck = false;
            this.selectAllOfficeApps.AutoSize = true;
            this.selectAllOfficeApps.Location = new System.Drawing.Point(9, 66);
            this.selectAllOfficeApps.Name = "selectAllOfficeApps";
            this.selectAllOfficeApps.Size = new System.Drawing.Size(76, 16);
            this.selectAllOfficeApps.TabIndex = 5;
            resources.ApplyResources(this.selectAllOfficeApps, "selectAllOfficeApps");
            this.selectAllOfficeApps.UseVisualStyleBackColor = true;
            this.selectAllOfficeApps.Click += new System.EventHandler(this.SelectAllOfficeApps_Click);
            // 
            // officeAppCount
            // 
            this.officeAppCount.Location = new System.Drawing.Point(386, 64);
            this.officeAppCount.Name = "officeAppCount";
            this.officeAppCount.Size = new System.Drawing.Size(196, 20);
            this.officeAppCount.TabIndex = 6;
            this.officeAppCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // officeAppsDivider
            // 
            this.officeAppsDivider.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.officeAppsDivider.Location = new System.Drawing.Point(9, 89);
            this.officeAppsDivider.Name = "officeAppsDivider";
            this.officeAppsDivider.Size = new System.Drawing.Size(570, 2);
            this.officeAppsDivider.TabIndex = 7;
            // 
            // officeAppsPanel
            // 
            resources.ApplyResources(this.officeAppsPanel, "officeAppsPanel");
            this.officeAppsPanel.ColumnCount = 3;
            this.officeAppsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.officeAppsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.officeAppsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.officeAppsPanel.Location = new System.Drawing.Point(6, 94);
            this.officeAppsPanel.Name = "officeAppsPanel";
            this.officeAppsPanel.RowCount = 5;
            this.officeAppsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.officeAppsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.officeAppsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.officeAppsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.officeAppsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.officeAppsPanel.Size = new System.Drawing.Size(576, 140);
            this.officeAppsPanel.TabIndex = 8;
            // 
            // officeBox
            // 
            this.officeBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.officeBox.FormattingEnabled = true;
            resources.ApplyResources(this.officeBox, "officeBox");
            this.officeBox.Name = "officeBox";
            this.officeBox.TabIndex = 2;
            this.officeBox.SelectedIndexChanged += new System.EventHandler(this.OfficeProductChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 22);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(37, 12);
            this.label5.TabIndex = 1;
            resources.ApplyResources(this.label5, "label5");
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(375, 524);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 25);
            this.button3.TabIndex = 6;
            resources.ApplyResources(this.button3, "button3");
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.DefaultExt = "xml";
            resources.ApplyResources(this.saveFileDialog1, "saveFileDialog1");
            // 
            // MainForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(624, 561);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label3);
            resources.ApplyResources(this, "$this");
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

    }

    #endregion

    private GroupBox groupBox1;
    private Label label1;
    private ComboBox bitBox;
    private Label label2;
    private Label label3;
    private Button button1;
    private Button button2;
    private ComboBox channelBox;
    private Label label4;
    private CheckBox updateBox;
    private CheckBox eulaBox;
    private CheckBox removeMsiBox;
    private GroupBox groupBox2;
    private GroupBox groupBox3;
    private CheckBox selectAllOfficeApps;
    private Label officeAppCount;
    private Label officeAppsDivider;
    private TableLayoutPanel officeAppsPanel;
    private Label label5;
    private ComboBox officeBox;
    private GroupBox groupBox4;
    private ComboBox visioBox;
    private Label label6;
    private CheckBox visioCheckBox;
    private GroupBox groupBox5;
    private ComboBox projectBox;
    private Label label7;
    private CheckBox projectCheckBox;
    private System.ComponentModel.BackgroundWorker backgroundWorker1;
    private CheckBox cdnFallbackBox;
    private Label label8;
    private TextBox officeLanguageBox;
    private Label label10;
    private TextBox projectLanguageBox;
    private Label label9;
    private TextBox visioLanguageBox;
    private Button button3;
    private SaveFileDialog saveFileDialog1;
}
