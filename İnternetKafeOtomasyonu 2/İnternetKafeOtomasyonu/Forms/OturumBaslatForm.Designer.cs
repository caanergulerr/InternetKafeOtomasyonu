namespace İnternetKafeOtomasyonu.Forms
{
    partial class OturumBaslatForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
            this.lblSure = new DevExpress.XtraEditors.LabelControl();
            this.numSure = new DevExpress.XtraEditors.SpinEdit();
            this.radioGroupSecenek = new DevExpress.XtraEditors.RadioGroup();
            this.btnBaslat = new DevExpress.XtraEditors.SimpleButton();
            this.btnIptal = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
            this.groupControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSure.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupSecenek.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // groupControl1
            // 
            this.groupControl1.Controls.Add(this.lblSure);
            this.groupControl1.Controls.Add(this.numSure);
            this.groupControl1.Controls.Add(this.radioGroupSecenek);
            this.groupControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupControl1.Location = new System.Drawing.Point(0, 0);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new System.Drawing.Size(398, 200);
            this.groupControl1.TabIndex = 0;
            this.groupControl1.Text = "Oturum Seçenekleri";
            // 
            // lblSure
            // 
            this.lblSure.Location = new System.Drawing.Point(23, 155);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new System.Drawing.Size(76, 16);
            this.lblSure.TabIndex = 2;
            this.lblSure.Text = "Süre (Dakika)";
            // 
            // numSure
            // 
            this.numSure.EditValue = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.numSure.Enabled = false;
            this.numSure.Location = new System.Drawing.Point(120, 152);
            this.numSure.Name = "numSure";
            this.numSure.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.numSure.Properties.IsFloatValue = false;
            this.numSure.Properties.Mask.EditMask = "N00";
            this.numSure.Properties.MaxValue = new decimal(new int[] {
            1440,
            0,
            0,
            0});
            this.numSure.Properties.MinValue = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numSure.Size = new System.Drawing.Size(100, 24);
            this.numSure.TabIndex = 1;
            // 
            // radioGroupSecenek
            // 
            this.radioGroupSecenek.Location = new System.Drawing.Point(12, 31);
            this.radioGroupSecenek.Name = "radioGroupSecenek";
            this.radioGroupSecenek.Properties.Columns = 1;
            this.radioGroupSecenek.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(false, "Süresiz Oturum (Saatlik Ücret)"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(true, "Süreli Oturum")});
            this.radioGroupSecenek.Size = new System.Drawing.Size(374, 100);
            this.radioGroupSecenek.TabIndex = 0;
            this.radioGroupSecenek.SelectedIndexChanged += new System.EventHandler(this.radioGroupSecenek_SelectedIndexChanged);
            // 
            // btnBaslat
            // 
            this.btnBaslat.Appearance.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btnBaslat.Appearance.Options.UseFont = true;
            this.btnBaslat.Location = new System.Drawing.Point(90, 220);
            this.btnBaslat.Name = "btnBaslat";
            this.btnBaslat.Size = new System.Drawing.Size(110, 40);
            this.btnBaslat.TabIndex = 1;
            this.btnBaslat.Text = "BAŞLAT";
            this.btnBaslat.Click += new System.EventHandler(this.btnBaslat_Click);
            // 
            // btnIptal
            // 
            this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnIptal.Location = new System.Drawing.Point(220, 220);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(110, 40);
            this.btnIptal.TabIndex = 2;
            this.btnIptal.Text = "İptal";
            // 
            // OturumBaslatForm
            // 
            this.AcceptButton = this.btnBaslat;
            this.CancelButton = this.btnIptal;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(398, 280);
            this.Controls.Add(this.btnIptal);
            this.Controls.Add(this.btnBaslat);
            this.Controls.Add(this.groupControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OturumBaslatForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Oturum Başlat";
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
            this.groupControl1.ResumeLayout(false);
            this.groupControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSure.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupSecenek.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        private DevExpress.XtraEditors.GroupControl groupControl1;
        private DevExpress.XtraEditors.RadioGroup radioGroupSecenek;
        private DevExpress.XtraEditors.SpinEdit numSure;
        private DevExpress.XtraEditors.LabelControl lblSure;
        private DevExpress.XtraEditors.SimpleButton btnBaslat;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
    }
}
