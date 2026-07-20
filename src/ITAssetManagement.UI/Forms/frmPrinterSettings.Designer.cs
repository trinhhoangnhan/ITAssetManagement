namespace ITAssetManagement.UI.Forms
{
    partial class frmPrinterSettings
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraEditors.GroupControl groupLabelPrinter;
        private DevExpress.XtraEditors.LabelControl lblLabelPrinter;
        private DevExpress.XtraEditors.ComboBoxEdit cboLabelPrinter;
        private DevExpress.XtraEditors.LabelControl lblLabelHint;
        private DevExpress.XtraEditors.GroupControl groupDocumentPrinter;
        private DevExpress.XtraEditors.LabelControl lblDocumentPrinter;
        private DevExpress.XtraEditors.ComboBoxEdit cboDocumentPrinter;
        private DevExpress.XtraEditors.LabelControl lblDocumentTray;
        private DevExpress.XtraEditors.ComboBoxEdit cboDocumentTray;
        private DevExpress.XtraEditors.LabelControl lblDocumentHint;
        private DevExpress.XtraEditors.PanelControl panelBottom;
        private DevExpress.XtraEditors.SimpleButton btnRefresh;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.SimpleButton btnCancel;
        private DevExpress.XtraEditors.LabelControl lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.groupLabelPrinter = new DevExpress.XtraEditors.GroupControl();
            this.lblLabelHint = new DevExpress.XtraEditors.LabelControl();
            this.cboLabelPrinter = new DevExpress.XtraEditors.ComboBoxEdit();
            this.lblLabelPrinter = new DevExpress.XtraEditors.LabelControl();
            this.groupDocumentPrinter = new DevExpress.XtraEditors.GroupControl();
            this.lblDocumentHint = new DevExpress.XtraEditors.LabelControl();
            this.cboDocumentTray = new DevExpress.XtraEditors.ComboBoxEdit();
            this.lblDocumentTray = new DevExpress.XtraEditors.LabelControl();
            this.cboDocumentPrinter = new DevExpress.XtraEditors.ComboBoxEdit();
            this.lblDocumentPrinter = new DevExpress.XtraEditors.LabelControl();
            this.panelBottom = new DevExpress.XtraEditors.PanelControl();
            this.lblStatus = new DevExpress.XtraEditors.LabelControl();
            this.btnRefresh = new DevExpress.XtraEditors.SimpleButton();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
            this.btnCancel = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.groupLabelPrinter)).BeginInit();
            this.groupLabelPrinter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboLabelPrinter.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupDocumentPrinter)).BeginInit();
            this.groupDocumentPrinter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboDocumentTray.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboDocumentPrinter.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelBottom)).BeginInit();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupLabelPrinter
            // 
            this.groupLabelPrinter.Controls.Add(this.lblLabelHint);
            this.groupLabelPrinter.Controls.Add(this.cboLabelPrinter);
            this.groupLabelPrinter.Controls.Add(this.lblLabelPrinter);
            this.groupLabelPrinter.Location = new System.Drawing.Point(16, 16);
            this.groupLabelPrinter.Name = "groupLabelPrinter";
            this.groupLabelPrinter.Size = new System.Drawing.Size(668, 117);
            this.groupLabelPrinter.TabIndex = 0;
            this.groupLabelPrinter.Text = "Máy in nhãn thiết bị";
            // 
            // lblLabelHint
            // 
            this.lblLabelHint.Appearance.ForeColor = System.Drawing.Color.DimGray;
            this.lblLabelHint.Appearance.Options.UseForeColor = true;
            this.lblLabelHint.Location = new System.Drawing.Point(137, 76);
            this.lblLabelHint.Name = "lblLabelHint";
            this.lblLabelHint.Size = new System.Drawing.Size(414, 16);
            this.lblLabelHint.TabIndex = 2;
            this.lblLabelHint.Text = "Dùng để in trực tiếp nhãn thiết bị khổ 50 × 25 mm.";
            // 
            // cboLabelPrinter
            // 
            this.cboLabelPrinter.Location = new System.Drawing.Point(137, 39);
            this.cboLabelPrinter.Name = "cboLabelPrinter";
            this.cboLabelPrinter.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboLabelPrinter.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cboLabelPrinter.Size = new System.Drawing.Size(500, 22);
            this.cboLabelPrinter.TabIndex = 1;
            // 
            // lblLabelPrinter
            // 
            this.lblLabelPrinter.Location = new System.Drawing.Point(24, 42);
            this.lblLabelPrinter.Name = "lblLabelPrinter";
            this.lblLabelPrinter.Size = new System.Drawing.Size(86, 16);
            this.lblLabelPrinter.TabIndex = 0;
            this.lblLabelPrinter.Text = "Chọn máy in:";
            // 
            // groupDocumentPrinter
            // 
            this.groupDocumentPrinter.Controls.Add(this.lblDocumentHint);
            this.groupDocumentPrinter.Controls.Add(this.cboDocumentTray);
            this.groupDocumentPrinter.Controls.Add(this.lblDocumentTray);
            this.groupDocumentPrinter.Controls.Add(this.cboDocumentPrinter);
            this.groupDocumentPrinter.Controls.Add(this.lblDocumentPrinter);
            this.groupDocumentPrinter.Location = new System.Drawing.Point(16, 145);
            this.groupDocumentPrinter.Name = "groupDocumentPrinter";
            this.groupDocumentPrinter.Size = new System.Drawing.Size(668, 164);
            this.groupDocumentPrinter.TabIndex = 1;
            this.groupDocumentPrinter.Text = "Máy in văn bản / biên bản";
            // 
            // lblDocumentHint
            // 
            this.lblDocumentHint.Appearance.ForeColor = System.Drawing.Color.DimGray;
            this.lblDocumentHint.Appearance.Options.UseForeColor = true;
            this.lblDocumentHint.Location = new System.Drawing.Point(137, 121);
            this.lblDocumentHint.Name = "lblDocumentHint";
            this.lblDocumentHint.Size = new System.Drawing.Size(441, 16);
            this.lblDocumentHint.TabIndex = 4;
            this.lblDocumentHint.Text = "Áp dụng cho phiếu cấp phát, thu hồi, bảo trì và ghi nhận sự cố.";
            // 
            // cboDocumentTray
            // 
            this.cboDocumentTray.Location = new System.Drawing.Point(137, 79);
            this.cboDocumentTray.Name = "cboDocumentTray";
            this.cboDocumentTray.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboDocumentTray.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cboDocumentTray.Size = new System.Drawing.Size(500, 22);
            this.cboDocumentTray.TabIndex = 3;
            // 
            // lblDocumentTray
            // 
            this.lblDocumentTray.Location = new System.Drawing.Point(24, 82);
            this.lblDocumentTray.Name = "lblDocumentTray";
            this.lblDocumentTray.Size = new System.Drawing.Size(84, 16);
            this.lblDocumentTray.TabIndex = 2;
            this.lblDocumentTray.Text = "Khay giấy in:";
            // 
            // cboDocumentPrinter
            // 
            this.cboDocumentPrinter.Location = new System.Drawing.Point(137, 39);
            this.cboDocumentPrinter.Name = "cboDocumentPrinter";
            this.cboDocumentPrinter.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboDocumentPrinter.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cboDocumentPrinter.Size = new System.Drawing.Size(500, 22);
            this.cboDocumentPrinter.TabIndex = 1;
            this.cboDocumentPrinter.SelectedIndexChanged += new System.EventHandler(this.cboDocumentPrinter_SelectedIndexChanged);
            // 
            // lblDocumentPrinter
            // 
            this.lblDocumentPrinter.Location = new System.Drawing.Point(24, 42);
            this.lblDocumentPrinter.Name = "lblDocumentPrinter";
            this.lblDocumentPrinter.Size = new System.Drawing.Size(86, 16);
            this.lblDocumentPrinter.TabIndex = 0;
            this.lblDocumentPrinter.Text = "Chọn máy in:";
            // 
            // panelBottom
            // 
            this.panelBottom.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelBottom.Controls.Add(this.lblStatus);
            this.panelBottom.Controls.Add(this.btnRefresh);
            this.panelBottom.Controls.Add(this.btnSave);
            this.panelBottom.Controls.Add(this.btnCancel);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 332);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(702, 69);
            this.panelBottom.TabIndex = 2;
            // 
            // lblStatus
            // 
            this.lblStatus.Appearance.ForeColor = System.Drawing.Color.DimGray;
            this.lblStatus.Appearance.Options.UseForeColor = true;
            this.lblStatus.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblStatus.Location = new System.Drawing.Point(16, 13);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(356, 40);
            this.lblStatus.TabIndex = 0;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(390, 17);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(92, 34);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Tải lại";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(488, 17);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(92, 34);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "Lưu";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(586, 17);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(92, 34);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "Đóng";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // frmPrinterSettings
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(702, 401);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.groupDocumentPrinter);
            this.Controls.Add(this.groupLabelPrinter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPrinterSettings";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cài đặt máy in";
            this.Load += new System.EventHandler(this.frmPrinterSettings_Load);
            ((System.ComponentModel.ISupportInitialize)(this.groupLabelPrinter)).EndInit();
            this.groupLabelPrinter.ResumeLayout(false);
            this.groupLabelPrinter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboLabelPrinter.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupDocumentPrinter)).EndInit();
            this.groupDocumentPrinter.ResumeLayout(false);
            this.groupDocumentPrinter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboDocumentTray.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboDocumentPrinter.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelBottom)).EndInit();
            this.panelBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}
