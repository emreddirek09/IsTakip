using IsTakip.Enum;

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
        private Krypton.Toolkit.KryptonComboBox comboDil;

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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AnaForm));
            sidebarTransition = new System.Windows.Forms.Timer(components);
            sidebar = new Krypton.Toolkit.KryptonPanel();
            pnlMenuArea = new Krypton.Toolkit.KryptonPanel();
            btnAyarlar = new Krypton.Toolkit.KryptonButton();
            btnSistemKontrol = new Krypton.Toolkit.KryptonButton();
            btnBilgisayarım = new Krypton.Toolkit.KryptonButton();
            pnlActiveIndicator = new Panel();
            btnDashboard = new Krypton.Toolkit.KryptonButton();
            btnGelir = new Krypton.Toolkit.KryptonButton();
            btnGider = new Krypton.Toolkit.KryptonButton();
            btnRapor = new Krypton.Toolkit.KryptonButton();
            btnIletisim = new Krypton.Toolkit.KryptonButton();
            pnlBottomArea = new Krypton.Toolkit.KryptonPanel();
            btnCikis = new Krypton.Toolkit.KryptonButton();
            pnlLogoArea = new Krypton.Toolkit.KryptonPanel();
            btnHam = new Krypton.Toolkit.KryptonButton();
            mainArea = new Krypton.Toolkit.KryptonPanel();
            contentHost = new Panel();
            header = new Krypton.Toolkit.KryptonPanel();
            lblPageTitle = new Krypton.Toolkit.KryptonLabel();
            lblPageSubtitle = new Krypton.Toolkit.KryptonLabel();
            lblDate = new Krypton.Toolkit.KryptonLabel();
            lblUser = new Krypton.Toolkit.KryptonLabel();
            btnUser = new Krypton.Toolkit.KryptonButton();
            comboDil = new Krypton.Toolkit.KryptonComboBox();
            headerBottomBorder = new Panel();
            ((System.ComponentModel.ISupportInitialize)sidebar).BeginInit();
            sidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlMenuArea).BeginInit();
            pnlMenuArea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlBottomArea).BeginInit();
            pnlBottomArea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlLogoArea).BeginInit();
            pnlLogoArea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)mainArea).BeginInit();
            mainArea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)header).BeginInit();
            header.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)comboDil).BeginInit();
            SuspendLayout();
            // 
            // sidebarTransition
            // 
            sidebarTransition.Interval = 15;
            sidebarTransition.Tick += sidebarTransition_Tick;
            // 
            // sidebar
            // 
            sidebar.Controls.Add(pnlMenuArea);
            sidebar.Controls.Add(pnlBottomArea);
            sidebar.Controls.Add(pnlLogoArea);
            sidebar.Dock = DockStyle.Left;
            sidebar.Location = new Point(0, 0);
            sidebar.Name = "sidebar";
            sidebar.Size = new Size(250, 900);
            sidebar.StateCommon.Color1 = Color.FromArgb(17, 24, 39);
            sidebar.StateCommon.Color2 = Color.FromArgb(17, 24, 39);
            sidebar.TabIndex = 0;
            // 
            // pnlMenuArea
            // 
            pnlMenuArea.Controls.Add(btnAyarlar);
            pnlMenuArea.Controls.Add(btnSistemKontrol);
            pnlMenuArea.Controls.Add(btnBilgisayarım);
            pnlMenuArea.Controls.Add(pnlActiveIndicator);
            pnlMenuArea.Controls.Add(btnDashboard);
            pnlMenuArea.Controls.Add(btnGelir);
            pnlMenuArea.Controls.Add(btnGider);
            pnlMenuArea.Controls.Add(btnRapor);
            pnlMenuArea.Controls.Add(btnIletisim);
            pnlMenuArea.Dock = DockStyle.Fill;
            pnlMenuArea.Location = new Point(0, 88);
            pnlMenuArea.Name = "pnlMenuArea";
            pnlMenuArea.Size = new Size(250, 732);
            pnlMenuArea.StateCommon.Color1 = Color.FromArgb(17, 24, 39);
            pnlMenuArea.StateCommon.Color2 = Color.FromArgb(17, 24, 39);
            pnlMenuArea.TabIndex = 0;
            // 
            // btnAyarlar
            // 
            btnAyarlar.IsSelectable = false;
            btnAyarlar.Location = new Point(0, 302);
            btnAyarlar.Name = "btnAyarlar";
            btnAyarlar.Size = new Size(250, 54);
            btnAyarlar.StateCommon.Back.Color1 = Color.FromArgb(17, 24, 39);
            btnAyarlar.StateCommon.Back.Color2 = Color.FromArgb(17, 24, 39);
            btnAyarlar.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            btnAyarlar.StateCommon.Content.ShortText.Color1 = Color.FromArgb(203, 213, 225);
            btnAyarlar.TabIndex = 7;
            btnAyarlar.TabStop = false;
            btnAyarlar.Values.DropDownArrowColor = Color.Empty;
            btnAyarlar.Values.Text = "⚙ Ayarlar";
            btnAyarlar.Click += btnAyarlar_Click;
            //
            // btnSistemKontrol
            //
            btnSistemKontrol.IsSelectable = false;
            btnSistemKontrol.Location = new Point(0, 400);
            btnSistemKontrol.Name = "btnSistemKontrol";
            btnSistemKontrol.Size = new Size(250, 54);
            btnSistemKontrol.StateCommon.Back.Color1 = Color.FromArgb(17, 24, 39);
            btnSistemKontrol.StateCommon.Back.Color2 = Color.FromArgb(17, 24, 39);
            btnSistemKontrol.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            btnSistemKontrol.StateCommon.Content.ShortText.Color1 = Color.FromArgb(203, 213, 225);
            btnSistemKontrol.TabIndex = 9;
            btnSistemKontrol.TabStop = false;
            btnSistemKontrol.Values.DropDownArrowColor = Color.Empty;
            btnSistemKontrol.Values.Text = "🛠 Sistem Kontrol";
            btnSistemKontrol.Click += btnSistemKontrol_Click;
            // 
            // btnBilgisayarım
            // 
            btnBilgisayarım.IsSelectable = false;
            btnBilgisayarım.Location = new Point(3, 242);
            btnBilgisayarım.Name = "btnBilgisayarım";
            btnBilgisayarım.Size = new Size(250, 54);
            btnBilgisayarım.StateCommon.Back.Color1 = Color.FromArgb(17, 24, 39);
            btnBilgisayarım.StateCommon.Back.Color2 = Color.FromArgb(17, 24, 39);
            btnBilgisayarım.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            btnBilgisayarım.StateCommon.Content.ShortText.Color1 = Color.FromArgb(203, 213, 225);
            btnBilgisayarım.TabIndex = 6;
            btnBilgisayarım.TabStop = false;
            btnBilgisayarım.Values.DropDownArrowColor = Color.Empty;
            btnBilgisayarım.Values.Text = "💻 Bilgisayarım";
            btnBilgisayarım.Click += btnBilgisayarım_Click;
            // 
            // pnlActiveIndicator
            // 
            pnlActiveIndicator.BackColor = Color.FromArgb(34, 197, 94);
            pnlActiveIndicator.Location = new Point(0, 14);
            pnlActiveIndicator.Name = "pnlActiveIndicator";
            pnlActiveIndicator.Size = new Size(4, 54);
            pnlActiveIndicator.TabIndex = 0;
            // 
            // btnDashboard
            // 
            btnDashboard.IsSelectable = false;
            btnDashboard.Location = new Point(0, 15);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(250, 54);
            btnDashboard.StateCommon.Back.Color1 = Color.FromArgb(17, 24, 39);
            btnDashboard.StateCommon.Back.Color2 = Color.FromArgb(17, 24, 39);
            btnDashboard.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            btnDashboard.StateCommon.Content.ShortText.Color1 = Color.FromArgb(203, 213, 225);
            btnDashboard.TabIndex = 1;
            btnDashboard.TabStop = false;
            btnDashboard.Values.DropDownArrowColor = Color.Empty;
            btnDashboard.Values.Text = "⌂ Ana Sayfa";
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnGelir
            // 
            btnGelir.IsSelectable = false;
            btnGelir.Location = new Point(0, 70);
            btnGelir.Name = "btnGelir";
            btnGelir.Size = new Size(250, 54);
            btnGelir.StateCommon.Back.Color1 = Color.FromArgb(17, 24, 39);
            btnGelir.StateCommon.Back.Color2 = Color.FromArgb(17, 24, 39);
            btnGelir.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            btnGelir.StateCommon.Content.ShortText.Color1 = Color.FromArgb(203, 213, 225);
            btnGelir.TabIndex = 2;
            btnGelir.TabStop = false;
            btnGelir.Values.DropDownArrowColor = Color.Empty;
            btnGelir.Values.Text = "₺ Gelir";
            btnGelir.Click += btnGelir_Click;
            // 
            // btnGider
            // 
            btnGider.IsSelectable = false;
            btnGider.Location = new Point(0, 126);
            btnGider.Name = "btnGider";
            btnGider.Size = new Size(250, 54);
            btnGider.StateCommon.Back.Color1 = Color.FromArgb(17, 24, 39);
            btnGider.StateCommon.Back.Color2 = Color.FromArgb(17, 24, 39);
            btnGider.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            btnGider.StateCommon.Content.ShortText.Color1 = Color.FromArgb(203, 213, 225);
            btnGider.TabIndex = 3;
            btnGider.TabStop = false;
            btnGider.Values.DropDownArrowColor = Color.Empty;
            btnGider.Values.Text = "− Gider";
            btnGider.Click += btnGider_Click;
            // 
            // btnRapor
            // 
            btnRapor.IsSelectable = false;
            btnRapor.Location = new Point(0, 182);
            btnRapor.Name = "btnRapor";
            btnRapor.Size = new Size(250, 54);
            btnRapor.StateCommon.Back.Color1 = Color.FromArgb(17, 24, 39);
            btnRapor.StateCommon.Back.Color2 = Color.FromArgb(17, 24, 39);
            btnRapor.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            btnRapor.StateCommon.Content.ShortText.Color1 = Color.FromArgb(203, 213, 225);
            btnRapor.TabIndex = 4;
            btnRapor.TabStop = false;
            btnRapor.Values.DropDownArrowColor = Color.Empty;
            btnRapor.Values.Text = "▥ Rapor";
            btnRapor.Click += btnRapor_Click;
            // 
            // btnIletisim
            // 
            btnIletisim.IsSelectable = false;
            btnIletisim.Location = new Point(0, 362);
            btnIletisim.Name = "btnIletisim";
            btnIletisim.Size = new Size(250, 54);
            btnIletisim.StateCommon.Back.Color1 = Color.FromArgb(17, 24, 39);
            btnIletisim.StateCommon.Back.Color2 = Color.FromArgb(17, 24, 39);
            btnIletisim.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            btnIletisim.StateCommon.Content.ShortText.Color1 = Color.FromArgb(203, 213, 225);
            btnIletisim.TabIndex = 5;
            btnIletisim.TabStop = false;
            btnIletisim.Values.DropDownArrowColor = Color.Empty;
            btnIletisim.Values.Text = "☎ İletişim";
            btnIletisim.Click += btnIletisim_Click;
            // 
            // pnlBottomArea
            // 
            pnlBottomArea.Controls.Add(btnCikis);
            pnlBottomArea.Dock = DockStyle.Bottom;
            pnlBottomArea.Location = new Point(0, 820);
            pnlBottomArea.Name = "pnlBottomArea";
            pnlBottomArea.Size = new Size(250, 80);
            pnlBottomArea.StateCommon.Color1 = Color.FromArgb(17, 24, 39);
            pnlBottomArea.StateCommon.Color2 = Color.FromArgb(17, 24, 39);
            pnlBottomArea.TabIndex = 1;
            // 
            // btnCikis
            // 
            btnCikis.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnCikis.IsSelectable = false;
            btnCikis.Location = new Point(3, 0);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(250, 54);
            btnCikis.StateCommon.Back.Color1 = Color.FromArgb(17, 24, 39);
            btnCikis.StateCommon.Back.Color2 = Color.FromArgb(17, 24, 39);
            btnCikis.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            btnCikis.StateCommon.Content.ShortText.Color1 = Color.FromArgb(203, 213, 225);
            btnCikis.TabIndex = 0;
            btnCikis.TabStop = false;
            btnCikis.Values.DropDownArrowColor = Color.Empty;
            btnCikis.Values.Text = "↪ Çıkış";
            btnCikis.Click += btnCikis_Click;
            // 
            // pnlLogoArea
            // 
            pnlLogoArea.Controls.Add(btnHam);
            pnlLogoArea.Dock = DockStyle.Top;
            pnlLogoArea.Location = new Point(0, 0);
            pnlLogoArea.Name = "pnlLogoArea";
            pnlLogoArea.Size = new Size(250, 88);
            pnlLogoArea.StateCommon.Color1 = Color.FromArgb(17, 24, 39);
            pnlLogoArea.StateCommon.Color2 = Color.FromArgb(17, 24, 39);
            pnlLogoArea.TabIndex = 2;
            // 
            // btnHam
            // 
            btnHam.IsSelectable = false;
            btnHam.Location = new Point(11, 17);
            btnHam.Name = "btnHam";
            btnHam.OverrideDefault.Back.Color1 = Color.FromArgb(17, 24, 39);
            btnHam.OverrideDefault.Back.Color2 = Color.FromArgb(17, 24, 39);
            btnHam.OverrideDefault.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            btnHam.OverrideDefault.Content.ShortText.Color1 = Color.White;
            btnHam.Size = new Size(38, 41);
            btnHam.StateCommon.Back.Color1 = Color.FromArgb(17, 24, 39);
            btnHam.StateCommon.Back.Color2 = Color.FromArgb(17, 24, 39);
            btnHam.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            btnHam.StateCommon.Content.ShortText.Color1 = Color.White;
            btnHam.StatePressed.Back.Color1 = Color.FromArgb(38, 49, 67);
            btnHam.StatePressed.Back.Color2 = Color.FromArgb(38, 49, 67);
            btnHam.StatePressed.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            btnHam.StateTracking.Back.Color1 = Color.FromArgb(31, 41, 55);
            btnHam.StateTracking.Back.Color2 = Color.FromArgb(31, 41, 55);
            btnHam.StateTracking.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            btnHam.TabIndex = 0;
            btnHam.TabStop = false;
            btnHam.Values.DropDownArrowColor = Color.Empty;
            btnHam.Values.Text = "☰";
            btnHam.Click += btnHam_Click;
            // 
            // mainArea
            // 
            mainArea.Controls.Add(contentHost);
            mainArea.Controls.Add(header);
            mainArea.Dock = DockStyle.Fill;
            mainArea.Location = new Point(250, 0);
            mainArea.Name = "mainArea";
            mainArea.Size = new Size(1190, 900);
            mainArea.StateCommon.Color1 = Color.FromArgb(245, 247, 250);
            mainArea.TabIndex = 0;
            // 
            // contentHost
            // 
            contentHost.BackColor = Color.FromArgb(245, 247, 250);
            contentHost.Dock = DockStyle.Fill;
            contentHost.Location = new Point(0, 82);
            contentHost.Name = "contentHost";
            contentHost.Size = new Size(1190, 818);
            contentHost.TabIndex = 1;
            // 
            // header
            // 
            header.Controls.Add(lblPageTitle);
            header.Controls.Add(lblPageSubtitle);
            header.Controls.Add(lblDate);
            header.Controls.Add(lblUser);
            header.Controls.Add(btnUser);
            header.Controls.Add(comboDil);
            header.Controls.Add(headerBottomBorder);
            header.Dock = DockStyle.Top;
            header.Location = new Point(0, 0);
            header.Name = "header";
            header.Size = new Size(1190, 82);
            header.StateCommon.Color1 = Color.White;
            header.StateCommon.Color2 = Color.White;
            header.TabIndex = 2;
            // 
            // lblPageTitle
            // 
            lblPageTitle.Location = new Point(27, 11);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(64, 20);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Values.Text = "Ana Sayfa";
            // 
            // lblPageSubtitle
            // 
            lblPageSubtitle.Location = new Point(29, 46);
            lblPageSubtitle.Name = "lblPageSubtitle";
            lblPageSubtitle.Size = new Size(165, 20);
            lblPageSubtitle.TabIndex = 1;
            lblPageSubtitle.Values.Text = "Genel durum ve günlük özet";
            // 
            // lblDate
            // 
            lblDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDate.Location = new Point(181, 30);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(82, 20);
            lblDate.TabIndex = 2;
            lblDate.Values.Text = "";
            // 
            // lblUser
            // 
            lblUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUser.Location = new Point(751, 30);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(56, 20);
            lblUser.TabIndex = 3;
            lblUser.Values.Text = "Kullanıcı";
            // 
            // btnUser
            // 
            btnUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUser.Location = new Point(1090, 19);
            btnUser.Name = "btnUser";
            btnUser.Size = new Size(42, 42);
            btnUser.TabIndex = 4;
            btnUser.TabStop = false;
            btnUser.Values.DropDownArrowColor = Color.Empty;
            btnUser.Values.Text = "●";
            btnUser.Click += btnUser_Click;
            //
            // comboDil
            //
            comboDil.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            comboDil.DropDownStyle = ComboBoxStyle.DropDownList;
            comboDil.Location = new Point(940, 28);
            comboDil.Name = "comboDil";
            comboDil.Size = new Size(130, 22);
            comboDil.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            comboDil.TabIndex = 5;
            comboDil.SelectedIndexChanged += comboDil_SelectedIndexChanged;
            // 
            // headerBottomBorder
            // 
            headerBottomBorder.BackColor = Color.FromArgb(229, 231, 235);
            headerBottomBorder.Dock = DockStyle.Bottom;
            headerBottomBorder.Location = new Point(0, 81);
            headerBottomBorder.Name = "headerBottomBorder";
            headerBottomBorder.Size = new Size(1190, 1);
            headerBottomBorder.TabIndex = 5;
            // 
            // AnaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1440, 900);
            Controls.Add(mainArea);
            Controls.Add(sidebar);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(1100, 700);
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            FormClosing += AnaForm_FormClosing;
            Load += AnaForm_Load;
            ((System.ComponentModel.ISupportInitialize)sidebar).EndInit();
            sidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pnlMenuArea).EndInit();
            pnlMenuArea.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pnlBottomArea).EndInit();
            pnlBottomArea.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pnlLogoArea).EndInit();
            pnlLogoArea.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)mainArea).EndInit();
            mainArea.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)header).EndInit();
            ((System.ComponentModel.ISupportInitialize)comboDil).EndInit();
            header.ResumeLayout(false);
            header.PerformLayout();
            ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlActiveIndicator;
        private Krypton.Toolkit.KryptonButton btnBilgisayarım;
        private Krypton.Toolkit.KryptonButton btnAyarlar;
        private Krypton.Toolkit.KryptonButton btnSistemKontrol;
    }
}