namespace IsTakip
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer components = null;

        private Krypton.Toolkit.KryptonPanel sidebar;
        private Krypton.Toolkit.KryptonPanel pnlLogoArea;
        private Krypton.Toolkit.KryptonPanel pnlMenuArea;
        private Krypton.Toolkit.KryptonPanel pnlBottomArea;

        private Krypton.Toolkit.KryptonPanel mainArea;
        private Krypton.Toolkit.KryptonPanel header;

        private System.Windows.Forms.Panel contentHost;
        private System.Windows.Forms.Panel headerBottomBorder;

        private Krypton.Toolkit.KryptonButton btnHam;
        private Krypton.Toolkit.KryptonButton btnDashboard;
        private Krypton.Toolkit.KryptonButton btnGelir;
        private Krypton.Toolkit.KryptonButton btnGider;
        private Krypton.Toolkit.KryptonButton btnRapor;
        private Krypton.Toolkit.KryptonButton btnIletisim;
        private Krypton.Toolkit.KryptonButton btnCikis;
        private Krypton.Toolkit.KryptonButton btnUser;

        private Krypton.Toolkit.KryptonLabel lblPageTitle;
        private Krypton.Toolkit.KryptonLabel lblPageSubtitle;
        private Krypton.Toolkit.KryptonLabel lblDate;
        private Krypton.Toolkit.KryptonLabel lblUser;

        private System.Windows.Forms.Timer sidebarTransition;

        protected override void Dispose(
            bool disposing)
        {
            if (disposing &&
                components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AnaForm));
            this.sidebarTransition = new System.Windows.Forms.Timer(this.components);
            this.sidebar = new Krypton.Toolkit.KryptonPanel();
            this.pnlMenuArea = new Krypton.Toolkit.KryptonPanel();
            this.pnlActiveIndicator = new System.Windows.Forms.Panel();
            this.btnDashboard = new Krypton.Toolkit.KryptonButton();
            this.btnGelir = new Krypton.Toolkit.KryptonButton();
            this.btnGider = new Krypton.Toolkit.KryptonButton();
            this.btnRapor = new Krypton.Toolkit.KryptonButton();
            this.btnIletisim = new Krypton.Toolkit.KryptonButton();
            this.pnlBottomArea = new Krypton.Toolkit.KryptonPanel();
            this.btnCikis = new Krypton.Toolkit.KryptonButton();
            this.pnlLogoArea = new Krypton.Toolkit.KryptonPanel();
            this.btnHam = new Krypton.Toolkit.KryptonButton();
            this.mainArea = new Krypton.Toolkit.KryptonPanel();
            this.contentHost = new System.Windows.Forms.Panel();
            this.header = new Krypton.Toolkit.KryptonPanel();
            this.lblPageTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblPageSubtitle = new Krypton.Toolkit.KryptonLabel();
            this.lblDate = new Krypton.Toolkit.KryptonLabel();
            this.lblUser = new Krypton.Toolkit.KryptonLabel();
            this.btnUser = new Krypton.Toolkit.KryptonButton();
            this.headerBottomBorder = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.sidebar)).BeginInit();
            this.sidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlMenuArea)).BeginInit();
            this.pnlMenuArea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlBottomArea)).BeginInit();
            this.pnlBottomArea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlLogoArea)).BeginInit();
            this.pnlLogoArea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mainArea)).BeginInit();
            this.mainArea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.header)).BeginInit();
            this.header.SuspendLayout();
            this.SuspendLayout();
            // 
            // sidebarTransition
            // 
            this.sidebarTransition.Interval = 15;
            this.sidebarTransition.Tick += new System.EventHandler(this.sidebarTransition_Tick);
            // 
            // sidebar
            // 
            this.sidebar.Controls.Add(this.pnlMenuArea);
            this.sidebar.Controls.Add(this.pnlBottomArea);
            this.sidebar.Controls.Add(this.pnlLogoArea);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.Location = new System.Drawing.Point(0, 0);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(286, 960);
            this.sidebar.StateCommon.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.sidebar.StateCommon.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.sidebar.TabIndex = 0;
            // 
            // pnlMenuArea
            // 
            this.pnlMenuArea.Controls.Add(this.pnlActiveIndicator);
            this.pnlMenuArea.Controls.Add(this.btnDashboard);
            this.pnlMenuArea.Controls.Add(this.btnGelir);
            this.pnlMenuArea.Controls.Add(this.btnGider);
            this.pnlMenuArea.Controls.Add(this.btnRapor);
            this.pnlMenuArea.Controls.Add(this.btnIletisim);
            this.pnlMenuArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMenuArea.Location = new System.Drawing.Point(0, 94);
            this.pnlMenuArea.Name = "pnlMenuArea";
            this.pnlMenuArea.Size = new System.Drawing.Size(286, 781);
            this.pnlMenuArea.StateCommon.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnlMenuArea.StateCommon.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnlMenuArea.TabIndex = 0;
            // 
            // pnlActiveIndicator
            // 
            this.pnlActiveIndicator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.pnlActiveIndicator.Location = new System.Drawing.Point(0, 15);
            this.pnlActiveIndicator.Name = "pnlActiveIndicator";
            this.pnlActiveIndicator.Size = new System.Drawing.Size(5, 58);
            this.pnlActiveIndicator.TabIndex = 0;
            // 
            // btnDashboard
            // 
            this.btnDashboard.IsSelectable = false;
            this.btnDashboard.Location = new System.Drawing.Point(0, 15);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(286, 58);
            this.btnDashboard.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnDashboard.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnDashboard.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            this.btnDashboard.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnDashboard.TabIndex = 1;
            this.btnDashboard.TabStop = false;
            this.btnDashboard.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnDashboard.Values.Text = "⌂     Ana Sayfa";
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // btnGelir
            // 
            this.btnGelir.IsSelectable = false;
            this.btnGelir.Location = new System.Drawing.Point(0, 75);
            this.btnGelir.Name = "btnGelir";
            this.btnGelir.Size = new System.Drawing.Size(286, 58);
            this.btnGelir.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnGelir.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnGelir.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            this.btnGelir.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnGelir.TabIndex = 2;
            this.btnGelir.TabStop = false;
            this.btnGelir.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnGelir.Values.Text = "₺     Gelir";
            this.btnGelir.Click += new System.EventHandler(this.btnGelir_Click);
            // 
            // btnGider
            // 
            this.btnGider.IsSelectable = false;
            this.btnGider.Location = new System.Drawing.Point(0, 134);
            this.btnGider.Name = "btnGider";
            this.btnGider.Size = new System.Drawing.Size(286, 58);
            this.btnGider.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnGider.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnGider.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            this.btnGider.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnGider.TabIndex = 3;
            this.btnGider.TabStop = false;
            this.btnGider.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnGider.Values.Text = "−     Gider";
            this.btnGider.Click += new System.EventHandler(this.btnGider_Click);
            // 
            // btnRapor
            // 
            this.btnRapor.IsSelectable = false;
            this.btnRapor.Location = new System.Drawing.Point(0, 194);
            this.btnRapor.Name = "btnRapor";
            this.btnRapor.Size = new System.Drawing.Size(286, 58);
            this.btnRapor.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnRapor.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnRapor.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            this.btnRapor.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnRapor.TabIndex = 4;
            this.btnRapor.TabStop = false;
            this.btnRapor.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnRapor.Values.Text = "▥     Rapor";
            this.btnRapor.Click += new System.EventHandler(this.btnRapor_Click);
            // 
            // btnIletisim
            // 
            this.btnIletisim.IsSelectable = false;
            this.btnIletisim.Location = new System.Drawing.Point(0, 254);
            this.btnIletisim.Name = "btnIletisim";
            this.btnIletisim.Size = new System.Drawing.Size(286, 58);
            this.btnIletisim.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnIletisim.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnIletisim.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            this.btnIletisim.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnIletisim.TabIndex = 5;
            this.btnIletisim.TabStop = false;
            this.btnIletisim.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnIletisim.Values.Text = "☎     İletişim";
            this.btnIletisim.Click += new System.EventHandler(this.btnIletisim_Click);
            // 
            // pnlBottomArea
            // 
            this.pnlBottomArea.Controls.Add(this.btnCikis);
            this.pnlBottomArea.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottomArea.Location = new System.Drawing.Point(0, 875);
            this.pnlBottomArea.Name = "pnlBottomArea";
            this.pnlBottomArea.Size = new System.Drawing.Size(286, 85);
            this.pnlBottomArea.StateCommon.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnlBottomArea.StateCommon.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnlBottomArea.TabIndex = 1;
            // 
            // btnCikis
            // 
            this.btnCikis.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCikis.IsSelectable = false;
            this.btnCikis.Location = new System.Drawing.Point(0, 15);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(286, 58);
            this.btnCikis.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnCikis.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnCikis.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            this.btnCikis.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnCikis.TabIndex = 0;
            this.btnCikis.TabStop = false;
            this.btnCikis.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnCikis.Values.Text = "↪     Çıkış";
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // pnlLogoArea
            // 
            this.pnlLogoArea.Controls.Add(this.btnHam);
            this.pnlLogoArea.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLogoArea.Location = new System.Drawing.Point(0, 0);
            this.pnlLogoArea.Name = "pnlLogoArea";
            this.pnlLogoArea.Size = new System.Drawing.Size(286, 94);
            this.pnlLogoArea.StateCommon.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnlLogoArea.StateCommon.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnlLogoArea.TabIndex = 2;
            // 
            // btnHam
            // 
            this.btnHam.IsSelectable = false;
            this.btnHam.Location = new System.Drawing.Point(13, 18);
            this.btnHam.Name = "btnHam";
            this.btnHam.OverrideDefault.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnHam.OverrideDefault.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnHam.OverrideDefault.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            this.btnHam.OverrideDefault.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnHam.Size = new System.Drawing.Size(44, 44);
            this.btnHam.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnHam.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnHam.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            this.btnHam.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnHam.StatePressed.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(49)))), ((int)(((byte)(67)))));
            this.btnHam.StatePressed.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(49)))), ((int)(((byte)(67)))));
            this.btnHam.StatePressed.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            this.btnHam.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnHam.StateTracking.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnHam.StateTracking.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            this.btnHam.TabIndex = 0;
            this.btnHam.TabStop = false;
            this.btnHam.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnHam.Values.Text = "☰";
            this.btnHam.Click += new System.EventHandler(this.btnHam_Click);
            // 
            // mainArea
            // 
            this.mainArea.Controls.Add(this.contentHost);
            this.mainArea.Controls.Add(this.header);
            this.mainArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainArea.Location = new System.Drawing.Point(286, 0);
            this.mainArea.Name = "mainArea";
            this.mainArea.Size = new System.Drawing.Size(1360, 960);
            this.mainArea.StateCommon.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.mainArea.TabIndex = 0;
            // 
            // contentHost
            // 
            this.contentHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.contentHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentHost.Location = new System.Drawing.Point(0, 87);
            this.contentHost.Name = "contentHost";
            this.contentHost.Size = new System.Drawing.Size(1360, 873);
            this.contentHost.TabIndex = 1;
            // 
            // header
            // 
            this.header.Controls.Add(this.lblPageTitle);
            this.header.Controls.Add(this.lblPageSubtitle);
            this.header.Controls.Add(this.lblDate);
            this.header.Controls.Add(this.lblUser);
            this.header.Controls.Add(this.btnUser);
            this.header.Controls.Add(this.headerBottomBorder);
            this.header.Dock = System.Windows.Forms.DockStyle.Top;
            this.header.Location = new System.Drawing.Point(0, 0);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(1360, 87);
            this.header.StateCommon.Color1 = System.Drawing.Color.White;
            this.header.StateCommon.Color2 = System.Drawing.Color.White;
            this.header.TabIndex = 2;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.Location = new System.Drawing.Point(31, 12);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(79, 24);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Values.Text = "Ana Sayfa";
            // 
            // lblPageSubtitle
            // 
            this.lblPageSubtitle.Location = new System.Drawing.Point(33, 49);
            this.lblPageSubtitle.Name = "lblPageSubtitle";
            this.lblPageSubtitle.Size = new System.Drawing.Size(205, 24);
            this.lblPageSubtitle.TabIndex = 1;
            this.lblPageSubtitle.Values.Text = "Genel durum ve günlük özet";
            // 
            // lblDate
            // 
            this.lblDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDate.Location = new System.Drawing.Point(643, 32);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(101, 24);
            this.lblDate.TabIndex = 2;
            this.lblDate.Values.Text = "08 Eylül 2026";
            // 
            // lblUser
            // 
            this.lblUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUser.Location = new System.Drawing.Point(1031, 32);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(68, 24);
            this.lblUser.TabIndex = 3;
            this.lblUser.Values.Text = "Kullanıcı";
            // 
            // btnUser
            // 
            this.btnUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUser.Location = new System.Drawing.Point(1246, 20);
            this.btnUser.Name = "btnUser";
            this.btnUser.Size = new System.Drawing.Size(48, 45);
            this.btnUser.TabIndex = 4;
            this.btnUser.TabStop = false;
            this.btnUser.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnUser.Values.Text = "●";
            this.btnUser.Click += new System.EventHandler(this.btnUser_Click);
            // 
            // headerBottomBorder
            // 
            this.headerBottomBorder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.headerBottomBorder.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.headerBottomBorder.Location = new System.Drawing.Point(0, 86);
            this.headerBottomBorder.Name = "headerBottomBorder";
            this.headerBottomBorder.Size = new System.Drawing.Size(1360, 1);
            this.headerBottomBorder.TabIndex = 5;
            // 
            // AnaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1646, 960);
            this.Controls.Add(this.mainArea);
            this.Controls.Add(this.sidebar);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(1255, 744);
            this.Name = "AnaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.AnaForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.sidebar)).EndInit();
            this.sidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlMenuArea)).EndInit();
            this.pnlMenuArea.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlBottomArea)).EndInit();
            this.pnlBottomArea.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlLogoArea)).EndInit();
            this.pnlLogoArea.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.mainArea)).EndInit();
            this.mainArea.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.header)).EndInit();
            this.header.ResumeLayout(false);
            this.header.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlActiveIndicator;
    }
}