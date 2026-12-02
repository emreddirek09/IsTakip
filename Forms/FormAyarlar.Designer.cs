namespace IsTakip.Forms
{
    partial class FormAyarlar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAyarlar));
            kryptonPanel1 = new Krypton.Toolkit.KryptonPanel();
            tabsAyarlar = new TabControl();
            tabGenel = new TabPage();
            tabDil = new TabPage();
            tabCeviri = new TabPage();
            tblAyarlar = new TableLayoutPanel();
            kullaniciPanel = new Krypton.Toolkit.KryptonPanel();
            DataGridViewKullaniciList = new Krypton.Toolkit.KryptonDataGridView();
            btnKullaniciEkle = new Krypton.Toolkit.KryptonButton();
            txtKullaniciSifre = new Krypton.Toolkit.KryptonTextBox();
            kryptonLabel3 = new Krypton.Toolkit.KryptonLabel();
            txtKullaniciAdi = new Krypton.Toolkit.KryptonTextBox();
            kryptonLabel2 = new Krypton.Toolkit.KryptonLabel();
            comboKullaniciRole = new Krypton.Toolkit.KryptonComboBox();
            kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            gelirPanel = new Krypton.Toolkit.KryptonPanel();
            DataGridViewGelirTuruList = new Krypton.Toolkit.KryptonDataGridView();
            BtnGelirTuruEkle = new Krypton.Toolkit.KryptonButton();
            txtGelirTuruAdi = new Krypton.Toolkit.KryptonTextBox();
            kryptonLabel4 = new Krypton.Toolkit.KryptonLabel();
            giderPanel = new Krypton.Toolkit.KryptonPanel();
            DataGridViewGiderKategriList = new Krypton.Toolkit.KryptonDataGridView();
            btnGiderKategoriEkle = new Krypton.Toolkit.KryptonButton();
            txtGiderKategoriAdi = new Krypton.Toolkit.KryptonTextBox();
            lblGiderKategori = new Krypton.Toolkit.KryptonLabel();
            dashPanelHeader = new Krypton.Toolkit.KryptonPanel();
            tblAyarlarHeader = new TableLayoutPanel();
            kryptonPanel5 = new Krypton.Toolkit.KryptonPanel();
            kryptonButton1 = new Krypton.Toolkit.KryptonButton();
            kryptonPanel2 = new Krypton.Toolkit.KryptonPanel();
            kryptonButton2 = new Krypton.Toolkit.KryptonButton();
            kryptonPanel4 = new Krypton.Toolkit.KryptonPanel();
            kryptonButton3 = new Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)kryptonPanel1).BeginInit();
            kryptonPanel1.SuspendLayout();
            tabsAyarlar.SuspendLayout();
            tabGenel.SuspendLayout();
            tabDil.SuspendLayout();
            tabCeviri.SuspendLayout();
            tblAyarlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kullaniciPanel).BeginInit();
            kullaniciPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridViewKullaniciList).BeginInit();
            ((System.ComponentModel.ISupportInitialize)comboKullaniciRole).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gelirPanel).BeginInit();
            gelirPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridViewGelirTuruList).BeginInit();
            ((System.ComponentModel.ISupportInitialize)giderPanel).BeginInit();
            giderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridViewGiderKategriList).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dashPanelHeader).BeginInit();
            dashPanelHeader.SuspendLayout();
            tblAyarlarHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonPanel5).BeginInit();
            kryptonPanel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonPanel2).BeginInit();
            kryptonPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonPanel4).BeginInit();
            kryptonPanel4.SuspendLayout();
            SuspendLayout();
            // 
            // kryptonPanel1
            // 
            kryptonPanel1.Controls.Add(tabsAyarlar);
            kryptonPanel1.Controls.Add(dashPanelHeader);
            kryptonPanel1.Dock = DockStyle.Fill;
            kryptonPanel1.Location = new Point(0, 0);
            kryptonPanel1.Margin = new Padding(4);
            kryptonPanel1.Name = "kryptonPanel1";
            kryptonPanel1.Size = new Size(1584, 971);
            kryptonPanel1.TabIndex = 1;
            //
            // tabsAyarlar
            //
            tabsAyarlar.Controls.Add(tabGenel);
            tabsAyarlar.Controls.Add(tabDil);
            tabsAyarlar.Controls.Add(tabCeviri);
            tabsAyarlar.Dock = DockStyle.Fill;
            tabsAyarlar.Font = new Font("Segoe UI", 9.5F);
            tabsAyarlar.Location = new Point(0, 128);
            tabsAyarlar.Name = "tabsAyarlar";
            tabsAyarlar.SelectedIndex = 0;
            tabsAyarlar.Size = new Size(1584, 843);
            tabsAyarlar.TabIndex = 3;
            //
            // tabGenel
            //
            tabGenel.Controls.Add(tblAyarlar);
            tabGenel.Location = new Point(4, 26);
            tabGenel.Name = "tabGenel";
            tabGenel.Padding = new Padding(3);
            tabGenel.Size = new Size(1576, 813);
            tabGenel.TabIndex = 0;
            tabGenel.Text = "Kullanıcı ve Kategoriler";
            //
            // tabDil
            //
            tabDil.Location = new Point(4, 26);
            tabDil.Name = "tabDil";
            tabDil.Padding = new Padding(3);
            tabDil.Size = new Size(1576, 813);
            tabDil.TabIndex = 1;
            tabDil.Text = "Dil Yönetimi";
            //
            // tabCeviri
            //
            tabCeviri.Location = new Point(4, 26);
            tabCeviri.Name = "tabCeviri";
            tabCeviri.Padding = new Padding(3);
            tabCeviri.Size = new Size(1576, 813);
            tabCeviri.TabIndex = 2;
            tabCeviri.Text = "Çeviri Yönetimi";
            // 
            // tblAyarlar
            // 
            tblAyarlar.ColumnCount = 3;
            tblAyarlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tblAyarlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tblAyarlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33334F));
            tblAyarlar.Controls.Add(kullaniciPanel, 0, 0);
            tblAyarlar.Controls.Add(gelirPanel, 1, 0);
            tblAyarlar.Controls.Add(giderPanel, 2, 0);
            tblAyarlar.Dock = DockStyle.Fill;
            tblAyarlar.Location = new Point(0, 128);
            tblAyarlar.Name = "tblAyarlar";
            tblAyarlar.Padding = new Padding(10, 14, 10, 14);
            tblAyarlar.RowCount = 1;
            tblAyarlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblAyarlar.Size = new Size(1584, 843);
            tblAyarlar.TabIndex = 3;
            // 
            // kullaniciPanel
            // 
            kullaniciPanel.Controls.Add(DataGridViewKullaniciList);
            kullaniciPanel.Controls.Add(btnKullaniciEkle);
            kullaniciPanel.Controls.Add(txtKullaniciSifre);
            kullaniciPanel.Controls.Add(kryptonLabel3);
            kullaniciPanel.Controls.Add(txtKullaniciAdi);
            kullaniciPanel.Controls.Add(kryptonLabel2);
            kullaniciPanel.Controls.Add(comboKullaniciRole);
            kullaniciPanel.Controls.Add(kryptonLabel1);
            kullaniciPanel.Dock = DockStyle.Fill;
            kullaniciPanel.ImeMode = ImeMode.Off;
            kullaniciPanel.Location = new Point(16, 20);
            kullaniciPanel.Margin = new Padding(6);
            kullaniciPanel.Name = "kullaniciPanel";
            kullaniciPanel.Padding = new Padding(12);
            kullaniciPanel.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.ButtonNavigatorStack;
            kullaniciPanel.Size = new Size(509, 803);
            kullaniciPanel.TabIndex = 3;
            // 
            // DataGridViewKullaniciList
            // 
            DataGridViewKullaniciList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            DataGridViewKullaniciList.BorderStyle = BorderStyle.None;
            DataGridViewKullaniciList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataGridViewKullaniciList.Location = new Point(0, 290);
            DataGridViewKullaniciList.Name = "DataGridViewKullaniciList";
            DataGridViewKullaniciList.Size = new Size(509, 513);
            DataGridViewKullaniciList.TabIndex = 7;
            // 
            // btnKullaniciEkle
            // 
            btnKullaniciEkle.Location = new Point(223, 201);
            btnKullaniciEkle.Name = "btnKullaniciEkle";
            btnKullaniciEkle.Size = new Size(140, 25);
            btnKullaniciEkle.TabIndex = 6;
            btnKullaniciEkle.Values.DropDownArrowColor = Color.Empty;
            btnKullaniciEkle.Values.Text = "Ekle";
            btnKullaniciEkle.Click += btnKullaniciEkle_Click;
            // 
            // txtKullaniciSifre
            // 
            txtKullaniciSifre.Location = new Point(10, 201);
            txtKullaniciSifre.MaxLength = 64;
            txtKullaniciSifre.Name = "txtKullaniciSifre";
            txtKullaniciSifre.PasswordChar = '●';
            txtKullaniciSifre.Size = new Size(184, 23);
            txtKullaniciSifre.TabIndex = 5;
            // 
            // kryptonLabel3
            // 
            kryptonLabel3.Location = new Point(84, 175);
            kryptonLabel3.Name = "kryptonLabel3";
            kryptonLabel3.Size = new Size(35, 20);
            kryptonLabel3.TabIndex = 4;
            kryptonLabel3.Values.Text = "Şifre";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(10, 130);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(184, 23);
            txtKullaniciAdi.TabIndex = 3;
            // 
            // kryptonLabel2
            // 
            kryptonLabel2.Location = new Point(60, 104);
            kryptonLabel2.Name = "kryptonLabel2";
            kryptonLabel2.Size = new Size(77, 20);
            kryptonLabel2.TabIndex = 2;
            kryptonLabel2.Values.Text = "Kullanıcı Adı";
            // 
            // comboKullaniciRole
            // 
            comboKullaniciRole.Location = new Point(10, 60);
            comboKullaniciRole.Name = "comboKullaniciRole";
            comboKullaniciRole.Size = new Size(184, 22);
            comboKullaniciRole.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            comboKullaniciRole.TabIndex = 1;
            // 
            // kryptonLabel1
            // 
            kryptonLabel1.Location = new Point(60, 34);
            kryptonLabel1.Name = "kryptonLabel1";
            kryptonLabel1.Size = new Size(83, 20);
            kryptonLabel1.TabIndex = 0;
            kryptonLabel1.Values.Text = "Kullanıcı Role";
            // 
            // gelirPanel
            // 
            gelirPanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            gelirPanel.Controls.Add(DataGridViewGelirTuruList);
            gelirPanel.Controls.Add(BtnGelirTuruEkle);
            gelirPanel.Controls.Add(txtGelirTuruAdi);
            gelirPanel.Controls.Add(kryptonLabel4);
            gelirPanel.Location = new Point(537, 20);
            gelirPanel.Margin = new Padding(6);
            gelirPanel.Name = "gelirPanel";
            gelirPanel.Padding = new Padding(12);
            gelirPanel.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.ButtonNavigatorStack;
            gelirPanel.Size = new Size(509, 803);
            gelirPanel.TabIndex = 4;
            // 
            // DataGridViewGelirTuruList
            // 
            DataGridViewGelirTuruList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            DataGridViewGelirTuruList.BorderStyle = BorderStyle.None;
            DataGridViewGelirTuruList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataGridViewGelirTuruList.Location = new Point(0, 149);
            DataGridViewGelirTuruList.Name = "DataGridViewGelirTuruList";
            DataGridViewGelirTuruList.Size = new Size(509, 654);
            DataGridViewGelirTuruList.TabIndex = 11;
            // 
            // BtnGelirTuruEkle
            // 
            BtnGelirTuruEkle.Location = new Point(232, 60);
            BtnGelirTuruEkle.Name = "BtnGelirTuruEkle";
            BtnGelirTuruEkle.Size = new Size(140, 25);
            BtnGelirTuruEkle.TabIndex = 10;
            BtnGelirTuruEkle.Values.DropDownArrowColor = Color.Empty;
            BtnGelirTuruEkle.Values.Text = "Ekle";
            BtnGelirTuruEkle.Click += BtnGelirKategoriEkle_Click;
            // 
            // txtGelirTuruAdi
            // 
            txtGelirTuruAdi.Location = new Point(19, 60);
            txtGelirTuruAdi.Name = "txtGelirTuruAdi";
            txtGelirTuruAdi.Size = new Size(184, 23);
            txtGelirTuruAdi.TabIndex = 9;
            // 
            // kryptonLabel4
            // 
            kryptonLabel4.Location = new Point(73, 34);
            kryptonLabel4.Name = "kryptonLabel4";
            kryptonLabel4.Size = new Size(58, 20);
            kryptonLabel4.TabIndex = 8;
            kryptonLabel4.Values.Text = "Gelir Türü";
            // 
            // giderPanel
            // 
            giderPanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            giderPanel.Controls.Add(DataGridViewGiderKategriList);
            giderPanel.Controls.Add(btnGiderKategoriEkle);
            giderPanel.Controls.Add(txtGiderKategoriAdi);
            giderPanel.Controls.Add(lblGiderKategori);
            giderPanel.Location = new Point(1059, 20);
            giderPanel.Margin = new Padding(6);
            giderPanel.Name = "giderPanel";
            giderPanel.Padding = new Padding(12);
            giderPanel.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.ButtonNavigatorStack;
            giderPanel.Size = new Size(509, 803);
            giderPanel.TabIndex = 5;
            // 
            // DataGridViewGiderKategriList
            // 
            DataGridViewGiderKategriList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            DataGridViewGiderKategriList.BorderStyle = BorderStyle.None;
            DataGridViewGiderKategriList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataGridViewGiderKategriList.Location = new Point(-3, 149);
            DataGridViewGiderKategriList.Name = "DataGridViewGiderKategriList";
            DataGridViewGiderKategriList.Size = new Size(512, 654);
            DataGridViewGiderKategriList.TabIndex = 15;
            // 
            // btnGiderKategoriEkle
            // 
            btnGiderKategoriEkle.Location = new Point(236, 60);
            btnGiderKategoriEkle.Name = "btnGiderKategoriEkle";
            btnGiderKategoriEkle.Size = new Size(140, 25);
            btnGiderKategoriEkle.TabIndex = 14;
            btnGiderKategoriEkle.Values.DropDownArrowColor = Color.Empty;
            btnGiderKategoriEkle.Values.Text = "Ekle";
            btnGiderKategoriEkle.Click += btnGiderKategoriEkle_Click;
            // 
            // txtGiderKategoriAdi
            // 
            txtGiderKategoriAdi.Location = new Point(23, 60);
            txtGiderKategoriAdi.Name = "txtGiderKategoriAdi";
            txtGiderKategoriAdi.Size = new Size(184, 23);
            txtGiderKategoriAdi.TabIndex = 13;
            // 
            // lblGiderKategori
            // 
            lblGiderKategori.Location = new Point(77, 34);
            lblGiderKategori.Name = "lblGiderKategori";
            lblGiderKategori.Size = new Size(78, 20);
            lblGiderKategori.TabIndex = 12;
            lblGiderKategori.Values.Text = "Kategori Adı";
            // 
            // dashPanelHeader
            // 
            dashPanelHeader.Controls.Add(tblAyarlarHeader);
            dashPanelHeader.Dock = DockStyle.Top;
            dashPanelHeader.Location = new Point(0, 0);
            dashPanelHeader.Margin = new Padding(3, 2, 3, 2);
            dashPanelHeader.Name = "dashPanelHeader";
            dashPanelHeader.Size = new Size(1584, 128);
            dashPanelHeader.StateCommon.Color1 = Color.FromArgb(224, 224, 224);
            dashPanelHeader.StateNormal.Color1 = SystemColors.ButtonFace;
            dashPanelHeader.TabIndex = 2;
            // 
            // tblAyarlarHeader
            // 
            tblAyarlarHeader.ColumnCount = 3;
            tblAyarlarHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tblAyarlarHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tblAyarlarHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33334F));
            tblAyarlarHeader.Controls.Add(kryptonPanel5, 0, 0);
            tblAyarlarHeader.Controls.Add(kryptonPanel2, 1, 0);
            tblAyarlarHeader.Controls.Add(kryptonPanel4, 2, 0);
            tblAyarlarHeader.Dock = DockStyle.Fill;
            tblAyarlarHeader.Location = new Point(0, 0);
            tblAyarlarHeader.Name = "tblAyarlarHeader";
            tblAyarlarHeader.Padding = new Padding(10, 8, 10, 8);
            tblAyarlarHeader.RowCount = 1;
            tblAyarlarHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblAyarlarHeader.Size = new Size(1584, 128);
            tblAyarlarHeader.TabIndex = 0;
            // 
            // kryptonPanel5
            // 
            kryptonPanel5.Controls.Add(kryptonButton1);
            kryptonPanel5.Dock = DockStyle.Fill;
            kryptonPanel5.Location = new Point(13, 10);
            kryptonPanel5.Margin = new Padding(3, 2, 3, 2);
            kryptonPanel5.Name = "kryptonPanel5";
            kryptonPanel5.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.GridHeaderRowCustom3;
            kryptonPanel5.Size = new Size(515, 108);
            kryptonPanel5.StateCommon.Color1 = Color.FromArgb(209, 226, 215);
            kryptonPanel5.StateCommon.Color2 = Color.FromArgb(255, 224, 192);
            kryptonPanel5.StateCommon.ColorAlign = Krypton.Toolkit.PaletteRectangleAlign.Control;
            kryptonPanel5.StateDisabled.Color1 = Color.White;
            kryptonPanel5.StateDisabled.Image = (Image)resources.GetObject("kryptonPanel5.StateDisabled.Image");
            kryptonPanel5.TabIndex = 0;
            // 
            // kryptonButton1
            // 
            kryptonButton1.Location = new Point(124, 34);
            kryptonButton1.Name = "kryptonButton1";
            kryptonButton1.Size = new Size(250, 25);
            kryptonButton1.TabIndex = 0;
            kryptonButton1.Values.DropDownArrowColor = Color.Empty;
            kryptonButton1.Values.Text = "Kullanıcı Ayarları";
            // 
            // kryptonPanel2
            // 
            kryptonPanel2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            kryptonPanel2.Controls.Add(kryptonButton2);
            kryptonPanel2.Location = new Point(534, 10);
            kryptonPanel2.Margin = new Padding(3, 2, 3, 2);
            kryptonPanel2.Name = "kryptonPanel2";
            kryptonPanel2.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.FormCustom3;
            kryptonPanel2.Size = new Size(515, 108);
            kryptonPanel2.StateCommon.Color1 = Color.FromArgb(217, 227, 243);
            kryptonPanel2.TabIndex = 1;
            // 
            // kryptonButton2
            // 
            kryptonButton2.Location = new Point(136, 34);
            kryptonButton2.Name = "kryptonButton2";
            kryptonButton2.Size = new Size(250, 25);
            kryptonButton2.TabIndex = 1;
            kryptonButton2.Values.DropDownArrowColor = Color.Empty;
            kryptonButton2.Values.Text = "Gelir Türleri";
            // 
            // kryptonPanel4
            // 
            kryptonPanel4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            kryptonPanel4.Controls.Add(kryptonButton3);
            kryptonPanel4.Location = new Point(1056, 10);
            kryptonPanel4.Margin = new Padding(3, 2, 3, 2);
            kryptonPanel4.Name = "kryptonPanel4";
            kryptonPanel4.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.GridHeaderColumnCustom1;
            kryptonPanel4.Size = new Size(515, 108);
            kryptonPanel4.StateCommon.Color1 = Color.FromArgb(237, 229, 217);
            kryptonPanel4.TabIndex = 2;
            // 
            // kryptonButton3
            // 
            kryptonButton3.Location = new Point(138, 34);
            kryptonButton3.Name = "kryptonButton3";
            kryptonButton3.Size = new Size(250, 25);
            kryptonButton3.TabIndex = 2;
            kryptonButton3.Values.DropDownArrowColor = Color.Empty;
            kryptonButton3.Values.Text = "Gider Kategori";
            // 
            // FormAyarlar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1584, 971);
            Controls.Add(kryptonPanel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormAyarlar";
            Load += FormAyarlar_Load;
            ((System.ComponentModel.ISupportInitialize)kryptonPanel1).EndInit();
            kryptonPanel1.ResumeLayout(false);
            tabsAyarlar.ResumeLayout(false);
            tabGenel.ResumeLayout(false);
            tabDil.ResumeLayout(false);
            tabCeviri.ResumeLayout(false);
            tblAyarlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kullaniciPanel).EndInit();
            kullaniciPanel.ResumeLayout(false);
            kullaniciPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridViewKullaniciList).EndInit();
            ((System.ComponentModel.ISupportInitialize)comboKullaniciRole).EndInit();
            ((System.ComponentModel.ISupportInitialize)gelirPanel).EndInit();
            gelirPanel.ResumeLayout(false);
            gelirPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridViewGelirTuruList).EndInit();
            ((System.ComponentModel.ISupportInitialize)giderPanel).EndInit();
            giderPanel.ResumeLayout(false);
            giderPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridViewGiderKategriList).EndInit();
            ((System.ComponentModel.ISupportInitialize)dashPanelHeader).EndInit();
            dashPanelHeader.ResumeLayout(false);
            tblAyarlarHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kryptonPanel5).EndInit();
            kryptonPanel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kryptonPanel2).EndInit();
            kryptonPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kryptonPanel4).EndInit();
            kryptonPanel4.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Krypton.Toolkit.KryptonPanel kryptonPanel1;
        private TabControl tabsAyarlar;
        private TabPage tabGenel;
        private TabPage tabDil;
        private TabPage tabCeviri;
        private TableLayoutPanel tblAyarlar;
        private TableLayoutPanel tblAyarlarHeader;
        private Krypton.Toolkit.KryptonPanel dashPanelHeader;
        private Krypton.Toolkit.KryptonPanel kryptonPanel4;
        private Krypton.Toolkit.KryptonPanel kryptonPanel2;
        private Krypton.Toolkit.KryptonPanel kryptonPanel5;
        private Krypton.Toolkit.KryptonButton kryptonButton1;
        private Krypton.Toolkit.KryptonPanel kullaniciPanel;
        private Krypton.Toolkit.KryptonButton kryptonButton3;
        private Krypton.Toolkit.KryptonButton kryptonButton2;
        private Krypton.Toolkit.KryptonPanel giderPanel;
        private Krypton.Toolkit.KryptonPanel gelirPanel;
        private Krypton.Toolkit.KryptonTextBox txtKullaniciSifre;
        private Krypton.Toolkit.KryptonLabel kryptonLabel3;
        private Krypton.Toolkit.KryptonTextBox txtKullaniciAdi;
        private Krypton.Toolkit.KryptonLabel kryptonLabel2;
        private Krypton.Toolkit.KryptonComboBox comboKullaniciRole;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonDataGridView DataGridViewKullaniciList;
        private Krypton.Toolkit.KryptonButton btnKullaniciEkle;
        private Krypton.Toolkit.KryptonDataGridView DataGridViewGiderKategriList;
        private Krypton.Toolkit.KryptonButton btnGiderKategoriEkle;
        private Krypton.Toolkit.KryptonTextBox txtGiderKategoriAdi;
        private Krypton.Toolkit.KryptonLabel lblGiderKategori;
        private Krypton.Toolkit.KryptonDataGridView DataGridViewGelirTuruList;
        private Krypton.Toolkit.KryptonButton BtnGelirTuruEkle;
        private Krypton.Toolkit.KryptonTextBox txtGelirTuruAdi;
        private Krypton.Toolkit.KryptonLabel kryptonLabel4;
    }
}