namespace İnternetKafeOtomasyonu.Forms
{
    partial class ComputerEditorForm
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
            this.lblName = new DevExpress.XtraEditors.LabelControl();
            this.txtName = new DevExpress.XtraEditors.TextEdit();
            this.lblIp = new DevExpress.XtraEditors.LabelControl();
            this.txtIp = new DevExpress.XtraEditors.TextEdit();
            
            this.lblCpu = new DevExpress.XtraEditors.LabelControl();
            this.txtCpu = new DevExpress.XtraEditors.TextEdit();
            this.lblGpu = new DevExpress.XtraEditors.LabelControl();
            this.txtGpu = new DevExpress.XtraEditors.TextEdit();
            this.lblRam = new DevExpress.XtraEditors.LabelControl();
            this.txtRam = new DevExpress.XtraEditors.TextEdit();
            this.lblMonitor = new DevExpress.XtraEditors.LabelControl();
            this.txtMonitor = new DevExpress.XtraEditors.TextEdit();
            this.lblMouseKb = new DevExpress.XtraEditors.LabelControl();
            this.txtMouseKb = new DevExpress.XtraEditors.TextEdit();

            this.btnManageGames = new DevExpress.XtraEditors.SimpleButton(); 
            this.btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            this.btnIptal = new DevExpress.XtraEditors.SimpleButton();
            
            this.tabControl = new DevExpress.XtraTab.XtraTabControl();
            this.tabHardware = new DevExpress.XtraTab.XtraTabPage();
            this.tabGames = new DevExpress.XtraTab.XtraTabPage();
            this.chkListGames = new DevExpress.XtraEditors.CheckedListBoxControl();

            ((System.ComponentModel.ISupportInitialize)(this.tabControl)).BeginInit();
            this.tabControl.SuspendLayout();
            this.tabHardware.SuspendLayout();
            this.tabGames.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkListGames)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtIp.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCpu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtGpu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRam.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMonitor.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMouseKb.Properties)).BeginInit();
            this.SuspendLayout();

            // 
            // tabControl
            // 
            // 
            // tabControl
            // 
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Top; // Or Anchor
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedTabPage = this.tabHardware;
            this.tabControl.Size = new System.Drawing.Size(480, 360); // Much bigger
            this.tabControl.TabIndex = 0;
            this.tabControl.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.tabHardware,
            this.tabGames});

            // 
            // tabHardware
            // 
            this.tabHardware.Controls.Add(this.txtMouseKb);
            this.tabHardware.Controls.Add(this.lblMouseKb);
            this.tabHardware.Controls.Add(this.txtMonitor);
            this.tabHardware.Controls.Add(this.lblMonitor);
            this.tabHardware.Controls.Add(this.txtRam);
            this.tabHardware.Controls.Add(this.lblRam);
            this.tabHardware.Controls.Add(this.txtGpu);
            this.tabHardware.Controls.Add(this.lblGpu);
            this.tabHardware.Controls.Add(this.txtCpu);
            this.tabHardware.Controls.Add(this.lblCpu);
            this.tabHardware.Controls.Add(this.txtIp);
            this.tabHardware.Controls.Add(this.lblIp);
            this.tabHardware.Controls.Add(this.txtName);
            this.tabHardware.Controls.Add(this.lblName);
            this.tabHardware.Name = "tabHardware";
            this.tabHardware.Text = "Donanım";

            // ...

            // 
            // tabGames
            // 
            this.tabGames.Controls.Add(this.btnManageGames); // Add Management Button
            this.tabGames.Controls.Add(this.chkListGames); // Re-add List
            this.tabGames.Name = "tabGames";
            this.tabGames.Text = "Yüklü Oyunlar";

            // 
            // btnManageGames
            // 
            this.btnManageGames.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnManageGames.Location = new System.Drawing.Point(0, 300);
            this.btnManageGames.Name = "btnManageGames";
            this.btnManageGames.Size = new System.Drawing.Size(478, 30);
            this.btnManageGames.TabIndex = 1;
            this.btnManageGames.Text = "Oyun Kütüphanesini Düzenle";
            this.btnManageGames.Click += new System.EventHandler(this.btnManageGames_Click);

            // 
            // chkListGames
            // 
            this.chkListGames.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkListGames.Location = new System.Drawing.Point(0, 0);
            this.chkListGames.Name = "chkListGames";
            this.chkListGames.Size = new System.Drawing.Size(478, 300); // Leave space for button
            this.chkListGames.TabIndex = 0;
            
            // 
            // lblName
            // 
            this.lblName.Location = new System.Drawing.Point(20, 20);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(49, 16);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Masa Adı:";

            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(120, 17);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(200, 22);
            this.txtName.TabIndex = 1;

            // 
            // lblIp
            // 
            this.lblIp.Location = new System.Drawing.Point(20, 50);
            this.lblIp.Name = "lblIp";
            this.lblIp.Size = new System.Drawing.Size(49, 16);
            this.lblIp.TabIndex = 2;
            this.lblIp.Text = "IP Adresi:";

            // 
            // txtIp
            // 
            this.txtIp.Location = new System.Drawing.Point(120, 47);
            this.txtIp.Name = "txtIp";
            this.txtIp.Size = new System.Drawing.Size(200, 22);
            this.txtIp.TabIndex = 3;

            // 
            // lblCpu
            // 
            this.lblCpu.Location = new System.Drawing.Point(20, 80);
            this.lblCpu.Name = "lblCpu";
            this.lblCpu.Size = new System.Drawing.Size(30, 16);
            this.lblCpu.TabIndex = 4;
            this.lblCpu.Text = "CPU:";

            // 
            // txtCpu
            // 
            this.txtCpu.Location = new System.Drawing.Point(120, 77);
            this.txtCpu.Name = "txtCpu";
            this.txtCpu.Size = new System.Drawing.Size(200, 22);
            this.txtCpu.TabIndex = 5;

            // 
            // lblGpu
            // 
            this.lblGpu.Location = new System.Drawing.Point(20, 110);
            this.lblGpu.Name = "lblGpu";
            this.lblGpu.Size = new System.Drawing.Size(30, 16);
            this.lblGpu.TabIndex = 6;
            this.lblGpu.Text = "GPU:";

            // 
            // txtGpu
            // 
            this.txtGpu.Location = new System.Drawing.Point(120, 107);
            this.txtGpu.Name = "txtGpu";
            this.txtGpu.Size = new System.Drawing.Size(200, 22);
            this.txtGpu.TabIndex = 7;

            // 
            // lblRam
            // 
            this.lblRam.Location = new System.Drawing.Point(20, 140);
            this.lblRam.Name = "lblRam";
            this.lblRam.Size = new System.Drawing.Size(30, 16);
            this.lblRam.TabIndex = 8;
            this.lblRam.Text = "RAM:";

            // 
            // txtRam
            // 
            this.txtRam.Location = new System.Drawing.Point(120, 137);
            this.txtRam.Name = "txtRam";
            this.txtRam.Size = new System.Drawing.Size(200, 22);
            this.txtRam.TabIndex = 9;

            // 
            // lblMonitor
            // 
            this.lblMonitor.Location = new System.Drawing.Point(20, 170);
            this.lblMonitor.Name = "lblMonitor";
            this.lblMonitor.Size = new System.Drawing.Size(43, 16);
            this.lblMonitor.TabIndex = 10;
            this.lblMonitor.Text = "Monitör:";

            // 
            // txtMonitor
            // 
            this.txtMonitor.Location = new System.Drawing.Point(120, 167);
            this.txtMonitor.Name = "txtMonitor";
            this.txtMonitor.Size = new System.Drawing.Size(200, 22);
            this.txtMonitor.TabIndex = 11;

            // 
            // lblMouseKb
            // 
            this.lblMouseKb.Location = new System.Drawing.Point(20, 200);
            this.lblMouseKb.Name = "lblMouseKb";
            this.lblMouseKb.Size = new System.Drawing.Size(65, 16);
            this.lblMouseKb.TabIndex = 12;
            this.lblMouseKb.Text = "Klavye/Mouse:";

            // 
            // txtMouseKb
            // 
            this.txtMouseKb.Location = new System.Drawing.Point(120, 197);
            this.txtMouseKb.Name = "txtMouseKb";
            this.txtMouseKb.Size = new System.Drawing.Size(200, 22);
            this.txtMouseKb.TabIndex = 13;

            // 
            // btnRandomize
            // 


            // Buttons (Adjust Locations)
            this.btnKaydet.Location = new System.Drawing.Point(140, 380);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(100, 40);
            this.btnKaydet.Text = "KAYDET";
            // Click handler already linked

            // 
            // btnIptal
            // 
            this.btnIptal.Location = new System.Drawing.Point(260, 380);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(100, 40);
            this.btnIptal.Text = "İPTAL";
            this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            // 
            // ComputerEditorForm
            // 
            this.AcceptButton = this.btnKaydet;
            this.CancelButton = this.btnIptal;
            this.ClientSize = new System.Drawing.Size(480, 450); // Increased form size
            this.Controls.Add(this.tabControl); 
            this.Controls.Add(this.btnIptal);
            this.Controls.Add(this.btnKaydet);

            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ComputerEditorForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Masa ve Donanım Bilgileri";
            
            ((System.ComponentModel.ISupportInitialize)(this.txtName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtIp.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCpu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtGpu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRam.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMonitor.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMouseKb.Properties)).EndInit();
            
            ((System.ComponentModel.ISupportInitialize)(this.tabControl)).EndInit();
            this.tabControl.ResumeLayout(false);
            this.tabHardware.ResumeLayout(false);
            this.tabHardware.PerformLayout();
            this.tabGames.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chkListGames)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private DevExpress.XtraTab.XtraTabControl tabControl;
        private DevExpress.XtraTab.XtraTabPage tabHardware;
        private DevExpress.XtraTab.XtraTabPage tabGames;
        private DevExpress.XtraEditors.CheckedListBoxControl chkListGames;
        
        private DevExpress.XtraEditors.LabelControl lblName;
        private DevExpress.XtraEditors.TextEdit txtName;
        private DevExpress.XtraEditors.LabelControl lblIp;
        private DevExpress.XtraEditors.TextEdit txtIp;
        private DevExpress.XtraEditors.LabelControl lblCpu;
        private DevExpress.XtraEditors.TextEdit txtCpu;
        private DevExpress.XtraEditors.LabelControl lblGpu;
        private DevExpress.XtraEditors.TextEdit txtGpu;
        private DevExpress.XtraEditors.LabelControl lblRam;
        private DevExpress.XtraEditors.TextEdit txtRam;
        private DevExpress.XtraEditors.LabelControl lblMonitor;
        private DevExpress.XtraEditors.TextEdit txtMonitor;
        private DevExpress.XtraEditors.LabelControl lblMouseKb;
        private DevExpress.XtraEditors.TextEdit txtMouseKb;
        private DevExpress.XtraEditors.SimpleButton btnManageGames;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
    }
}
