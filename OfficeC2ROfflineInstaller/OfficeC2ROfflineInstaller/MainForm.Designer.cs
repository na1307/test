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
            this.projectEngBox = new System.Windows.Forms.CheckBox();
            this.projectKorBox = new System.Windows.Forms.CheckBox();
            this.projectBox = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.projectCheckBox = new System.Windows.Forms.CheckBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.visioEngBox = new System.Windows.Forms.CheckBox();
            this.visioKorBox = new System.Windows.Forms.CheckBox();
            this.visioBox = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.visioCheckBox = new System.Windows.Forms.CheckBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.selectAllOfficeApps = new System.Windows.Forms.CheckBox();
            this.officeAppCount = new System.Windows.Forms.Label();
            this.officeAppsDivider = new System.Windows.Forms.Label();
            this.officeAppsPanel = new System.Windows.Forms.TableLayoutPanel();
            this.officeEngBox = new System.Windows.Forms.CheckBox();
            this.officeKorBox = new System.Windows.Forms.CheckBox();
            this.officeBox = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.object_87d2187f_bd25_4121_90fa_fd9eae394d0d = new System.Windows.Forms.GroupBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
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
            this.groupBox1.Text = "기본 정보";
            // 
            // removeMsiBox
            // 
            this.removeMsiBox.AutoSize = true;
            this.removeMsiBox.Checked = true;
            this.removeMsiBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.removeMsiBox.Location = new System.Drawing.Point(406, 50);
            this.removeMsiBox.Name = "removeMsiBox";
            this.removeMsiBox.Size = new System.Drawing.Size(142, 16);
            this.removeMsiBox.TabIndex = 3;
            this.removeMsiBox.Text = "기존 MSI 오피스 제거";
            this.removeMsiBox.UseVisualStyleBackColor = true;
            // 
            // eulaBox
            // 
            this.eulaBox.AutoSize = true;
            this.eulaBox.Location = new System.Drawing.Point(194, 50);
            this.eulaBox.Name = "eulaBox";
            this.eulaBox.Size = new System.Drawing.Size(83, 16);
            this.eulaBox.TabIndex = 3;
            this.eulaBox.Text = "EULA 동의";
            this.eulaBox.UseVisualStyleBackColor = true;
            // 
            // channelBox
            // 
            this.channelBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.channelBox.FormattingEnabled = true;
            this.channelBox.Items.AddRange(new object[] {
            "현재",
            "월간 엔터프라이즈",
            "반기 엔터프라이즈"});
            this.channelBox.Location = new System.Drawing.Point(444, 19);
            this.channelBox.Name = "channelBox";
            this.channelBox.Size = new System.Drawing.Size(150, 20);
            this.channelBox.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(403, 22);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(37, 12);
            this.label4.TabIndex = 3;
            this.label4.Text = "채널: ";
            // 
            // updateBox
            // 
            this.updateBox.AutoSize = true;
            this.updateBox.Checked = true;
            this.updateBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.updateBox.Location = new System.Drawing.Point(9, 49);
            this.updateBox.Name = "updateBox";
            this.updateBox.Size = new System.Drawing.Size(112, 16);
            this.updateBox.TabIndex = 3;
            this.updateBox.Text = "업데이트 활성화";
            this.updateBox.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(191, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 12);
            this.label2.TabIndex = 1;
            this.label2.Text = "비트: ";
            // 
            // bitBox
            // 
            this.bitBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.bitBox.FormattingEnabled = true;
            this.bitBox.Items.AddRange(new object[] {
            "32비트",
            "64비트"});
            this.bitBox.Location = new System.Drawing.Point(232, 19);
            this.bitBox.Name = "bitBox";
            this.bitBox.Size = new System.Drawing.Size(150, 20);
            this.bitBox.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "label1";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Gulim", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 524);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(438, 30);
            this.label3.TabIndex = 3;
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(456, 524);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 25);
            this.button1.TabIndex = 1;
            this.button1.Text = "시작!";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(537, 524);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 25);
            this.button2.TabIndex = 2;
            this.button2.Text = "종료";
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
            this.groupBox2.Text = "제품 선택";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.projectEngBox);
            this.groupBox5.Controls.Add(this.projectKorBox);
            this.groupBox5.Controls.Add(this.projectBox);
            this.groupBox5.Controls.Add(this.label7);
            this.groupBox5.Controls.Add(this.projectCheckBox);
            this.groupBox5.Location = new System.Drawing.Point(6, 340);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(588, 69);
            this.groupBox5.TabIndex = 7;
            this.groupBox5.TabStop = false;
            // 
            // projectEngBox
            // 
            this.projectEngBox.AutoSize = true;
            this.projectEngBox.Enabled = false;
            this.projectEngBox.Location = new System.Drawing.Point(534, 46);
            this.projectEngBox.Name = "projectEngBox";
            this.projectEngBox.Size = new System.Drawing.Size(48, 16);
            this.projectEngBox.TabIndex = 8;
            this.projectEngBox.Text = "영어";
            this.projectEngBox.UseVisualStyleBackColor = true;
            // 
            // projectKorBox
            // 
            this.projectKorBox.AutoSize = true;
            this.projectKorBox.Checked = true;
            this.projectKorBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.projectKorBox.Enabled = false;
            this.projectKorBox.Location = new System.Drawing.Point(469, 46);
            this.projectKorBox.Name = "projectKorBox";
            this.projectKorBox.Size = new System.Drawing.Size(60, 16);
            this.projectKorBox.TabIndex = 3;
            this.projectKorBox.Text = "한국어";
            this.projectKorBox.UseVisualStyleBackColor = true;
            // 
            // projectBox
            // 
            this.projectBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.projectBox.Enabled = false;
            this.projectBox.FormattingEnabled = true;
            this.projectBox.Location = new System.Drawing.Point(47, 19);
            this.projectBox.Name = "projectBox";
            this.projectBox.Size = new System.Drawing.Size(535, 20);
            this.projectBox.TabIndex = 2;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(3, 22);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(37, 12);
            this.label7.TabIndex = 1;
            this.label7.Text = "제품: ";
            // 
            // projectCheckBox
            // 
            this.projectCheckBox.AutoSize = true;
            this.projectCheckBox.Location = new System.Drawing.Point(6, 0);
            this.projectCheckBox.Name = "projectCheckBox";
            this.projectCheckBox.Size = new System.Drawing.Size(72, 16);
            this.projectCheckBox.TabIndex = 0;
            this.projectCheckBox.Text = "프로젝트";
            this.projectCheckBox.UseVisualStyleBackColor = true;
            this.projectCheckBox.CheckedChanged += new System.EventHandler(this.projectCheckBox_CheckedChanged);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.visioEngBox);
            this.groupBox4.Controls.Add(this.visioKorBox);
            this.groupBox4.Controls.Add(this.visioBox);
            this.groupBox4.Controls.Add(this.label6);
            this.groupBox4.Controls.Add(this.visioCheckBox);
            this.groupBox4.Location = new System.Drawing.Point(6, 265);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(588, 69);
            this.groupBox4.TabIndex = 6;
            this.groupBox4.TabStop = false;
            // 
            // visioEngBox
            // 
            this.visioEngBox.AutoSize = true;
            this.visioEngBox.Enabled = false;
            this.visioEngBox.Location = new System.Drawing.Point(534, 46);
            this.visioEngBox.Name = "visioEngBox";
            this.visioEngBox.Size = new System.Drawing.Size(48, 16);
            this.visioEngBox.TabIndex = 4;
            this.visioEngBox.Text = "영어";
            this.visioEngBox.UseVisualStyleBackColor = true;
            // 
            // visioKorBox
            // 
            this.visioKorBox.AutoSize = true;
            this.visioKorBox.Checked = true;
            this.visioKorBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.visioKorBox.Enabled = false;
            this.visioKorBox.Location = new System.Drawing.Point(469, 46);
            this.visioKorBox.Name = "visioKorBox";
            this.visioKorBox.Size = new System.Drawing.Size(60, 16);
            this.visioKorBox.TabIndex = 3;
            this.visioKorBox.Text = "한국어";
            this.visioKorBox.UseVisualStyleBackColor = true;
            // 
            // visioBox
            // 
            this.visioBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.visioBox.Enabled = false;
            this.visioBox.FormattingEnabled = true;
            this.visioBox.Location = new System.Drawing.Point(47, 19);
            this.visioBox.Name = "visioBox";
            this.visioBox.Size = new System.Drawing.Size(535, 20);
            this.visioBox.TabIndex = 2;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 22);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(37, 12);
            this.label6.TabIndex = 1;
            this.label6.Text = "제품: ";
            // 
            // visioCheckBox
            // 
            this.visioCheckBox.AutoSize = true;
            this.visioCheckBox.Location = new System.Drawing.Point(6, 0);
            this.visioCheckBox.Name = "visioCheckBox";
            this.visioCheckBox.Size = new System.Drawing.Size(60, 16);
            this.visioCheckBox.TabIndex = 0;
            this.visioCheckBox.Text = "비지오";
            this.visioCheckBox.UseVisualStyleBackColor = true;
            this.visioCheckBox.CheckedChanged += new System.EventHandler(this.visioCheckBox_CheckedChanged);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.selectAllOfficeApps);
            this.groupBox3.Controls.Add(this.officeAppCount);
            this.groupBox3.Controls.Add(this.officeAppsDivider);
            this.groupBox3.Controls.Add(this.officeAppsPanel);
            this.groupBox3.Controls.Add(this.officeEngBox);
            this.groupBox3.Controls.Add(this.officeKorBox);
            this.groupBox3.Controls.Add(this.officeBox);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Location = new System.Drawing.Point(6, 19);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(588, 240);
            this.groupBox3.TabIndex = 6;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "오피스";
            // 
            // selectAllOfficeApps
            // 
            this.selectAllOfficeApps.AutoCheck = false;
            this.selectAllOfficeApps.AutoSize = true;
            this.selectAllOfficeApps.Location = new System.Drawing.Point(9, 66);
            this.selectAllOfficeApps.Name = "selectAllOfficeApps";
            this.selectAllOfficeApps.Size = new System.Drawing.Size(76, 16);
            this.selectAllOfficeApps.TabIndex = 5;
            this.selectAllOfficeApps.Text = "전체 선택";
            this.selectAllOfficeApps.UseVisualStyleBackColor = true;
            this.selectAllOfficeApps.Click += new System.EventHandler(this.SelectAllOfficeApps_Click);
            // 
            // officeAppCount
            // 
            this.officeAppCount.Location = new System.Drawing.Point(386, 64);
            this.officeAppCount.Name = "officeAppCount";
            this.officeAppCount.Size = new System.Drawing.Size(196, 20);
            this.officeAppCount.TabIndex = 6;
            this.officeAppCount.Text = "0 / 0개 선택";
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
            this.officeAppsPanel.AccessibleName = "설치할 앱";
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
            // officeEngBox
            // 
            this.officeEngBox.AutoSize = true;
            this.officeEngBox.Location = new System.Drawing.Point(534, 46);
            this.officeEngBox.Name = "officeEngBox";
            this.officeEngBox.Size = new System.Drawing.Size(48, 16);
            this.officeEngBox.TabIndex = 4;
            this.officeEngBox.Text = "영어";
            this.officeEngBox.UseVisualStyleBackColor = true;
            // 
            // officeKorBox
            // 
            this.officeKorBox.AutoSize = true;
            this.officeKorBox.Checked = true;
            this.officeKorBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.officeKorBox.Location = new System.Drawing.Point(469, 46);
            this.officeKorBox.Name = "officeKorBox";
            this.officeKorBox.Size = new System.Drawing.Size(60, 16);
            this.officeKorBox.TabIndex = 3;
            this.officeKorBox.Text = "한국어";
            this.officeKorBox.UseVisualStyleBackColor = true;
            // 
            // officeBox
            // 
            this.officeBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.officeBox.FormattingEnabled = true;
            this.officeBox.Location = new System.Drawing.Point(47, 19);
            this.officeBox.Name = "officeBox";
            this.officeBox.Size = new System.Drawing.Size(535, 20);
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
            this.label5.Text = "제품: ";
            // 
            // object_87d2187f_bd25_4121_90fa_fd9eae394d0d
            // 
            this.object_87d2187f_bd25_4121_90fa_fd9eae394d0d.Location = new System.Drawing.Point(12, 98);
            this.object_87d2187f_bd25_4121_90fa_fd9eae394d0d.Name = "object_87d2187f_bd25_4121_90fa_fd9eae394d0d";
            this.object_87d2187f_bd25_4121_90fa_fd9eae394d0d.Size = new System.Drawing.Size(600, 460);
            this.object_87d2187f_bd25_4121_90fa_fd9eae394d0d.TabIndex = 5;
            this.object_87d2187f_bd25_4121_90fa_fd9eae394d0d.TabStop = false;
            this.object_87d2187f_bd25_4121_90fa_fd9eae394d0d.Visible = false;
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            // 
            // MainForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(624, 561);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label3);
            this.Font = new System.Drawing.Font("Gulim", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Microsoft Office C2R Offline Installer";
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
    private CheckBox officeEngBox;
    private CheckBox officeKorBox;
    private ComboBox officeBox;
    private GroupBox groupBox4;
    private CheckBox visioKorBox;
    private ComboBox visioBox;
    private Label label6;
    private CheckBox visioCheckBox;
    private CheckBox visioEngBox;
    private GroupBox groupBox5;
    private CheckBox projectEngBox;
    private CheckBox projectKorBox;
    private ComboBox projectBox;
    private Label label7;
    private CheckBox projectCheckBox;
    private GroupBox object_87d2187f_bd25_4121_90fa_fd9eae394d0d;
    private System.ComponentModel.BackgroundWorker backgroundWorker1;
}
