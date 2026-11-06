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
            giderPanel = new Krypton.Toolkit.KryptonPanel();
            DataGridViewGiderKategriList = new Krypton.Toolkit.KryptonDataGridView();
            btnGiderKategoriEkle = new Krypton.Toolkit.KryptonButton();
            txtGiderKategoriAdi = new Krypton.Toolkit.KryptonTextBox();
            lblGiderKategori = new Krypton.Toolkit.KryptonLabel();
            gelirPanel = new Krypton.Toolkit.KryptonPanel();
            DataGridViewGelirKategriList = new Krypton.Toolkit.KryptonDataGridView();
            BtnGelirKategoriEkle = new Krypton.Toolkit.KryptonButton();
            txtGelirKategoriAdi = new Krypton.Toolkit.KryptonTextBox();
            kryptonLabel4 = new Krypton.Toolkit.KryptonLabel();
            kullaniciPanel = new Krypton.Toolkit.KryptonPanel();
            DataGridViewKullaniciList = new Krypton.Toolkit.KryptonDataGridView();
            btnKullaniciEkle = new Krypton.Toolkit.KryptonButton();
            txtKullaniciSifre = new Krypton.Toolkit.KryptonTextBox();
            kryptonLabel3 = new Krypton.Toolkit.KryptonLabel();
            txtKullaniciAdi = new Krypton.Toolkit.KryptonTextBox();
            kryptonLabel2 = new Krypton.Toolkit.KryptonLabel();
            comboKullaniciRole = new Krypton.Toolkit.KryptonComboBox();
            kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            dashPanelHeader = new Krypton.Toolkit.KryptonPanel();
            kryptonPanel4 = new Krypton.Toolkit.KryptonPanel();
            kryptonButton3 = new Krypton.Toolkit.KryptonButton();
            kryptonPanel2 = new Krypton.Toolkit.KryptonPanel();
            kryptonButton2 = new Krypton.Toolkit.KryptonButton();
            kryptonPanel5 = new Krypton.Toolkit.KryptonPanel();
            kryptonButton1 = new Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)kryptonPanel1).BeginInit();
            kryptonPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)giderPanel).BeginInit();
            giderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridViewGiderKategriList).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gelirPanel).BeginInit();
            gelirPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridViewGelirKategriList).BeginInit();
            ((System.ComponentModel.ISupportInitialize)kullaniciPanel).BeginInit();
            kullaniciPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridViewKullaniciList).BeginInit();
            ((System.ComponentModel.ISupportInitialize)comboKullaniciRole).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dashPanelHeader).BeginInit();
            dashPanelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonPanel4).BeginInit();
            kryptonPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonPanel2).BeginInit();
            kryptonPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonPanel5).BeginInit();
            kryptonPanel5.SuspendLayout();
            SuspendLayout();
            // 
            // kryptonPanel1
            // 
            kryptonPanel1.Controls.Add(giderPanel);
            kryptonPanel1.Controls.Add(gelirPanel);
            kryptonPanel1.Controls.Add(kullaniciPanel);
            kryptonPanel1.Controls.Add(dashPanelHeader);
            kryptonPanel1.Location = new Point(-8, 3);
            kryptonPanel1.Margin = new Padding(4);
            kryptonPanel1.Name = "kryptonPanel1";
            kryptonPanel1.Size = new Size(1641, 923);
            kryptonPanel1.TabIndex = 1;
            // 
            // giderPanel
            // 
            giderPanel.Controls.Add(DataGridViewGiderKategriList);
            giderPanel.Controls.Add(btnGiderKategoriEkle);
            giderPanel.Controls.Add(txtGiderKategoriAdi);
            giderPanel.Controls.Add(lblGiderKategori);
            giderPanel.Location = new Point(1055, 219);
            giderPanel.Name = "giderPanel";
            giderPanel.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.ButtonNavigatorStack;
            giderPanel.Size = new Size(407, 440);
            giderPanel.TabIndex = 5;
            // 
            // DataGridViewGiderKategriList
            // 
            DataGridViewGiderKategriList.BorderStyle = BorderStyle.None;
            DataGridViewGiderKategriList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataGridViewGiderKategriList.Location = new Point(-3, 149);
            DataGridViewGiderKategriList.Name = "DataGridViewGiderKategriList";
            DataGridViewGiderKategriList.Size = new Size(410, 291);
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
            // gelirPanel
            // 
            gelirPanel.Controls.Add(DataGridViewGelirKategriList);
            gelirPanel.Controls.Add(BtnGelirKategoriEkle);
            gelirPanel.Controls.Add(txtGelirKategoriAdi);
            gelirPanel.Controls.Add(kryptonLabel4);
            gelirPanel.Location = new Point(588, 219);
            gelirPanel.Name = "gelirPanel";
            gelirPanel.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.ButtonNavigatorStack;
            gelirPanel.Size = new Size(407, 440);
            gelirPanel.TabIndex = 4;
            // 
            // DataGridViewGelirKategriList
            // 
            DataGridViewGelirKategriList.BorderStyle = BorderStyle.None;
            DataGridViewGelirKategriList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataGridViewGelirKategriList.Location = new Point(0, 149);
            DataGridViewGelirKategriList.Name = "DataGridViewGelirKategriList";
            DataGridViewGelirKategriList.Size = new Size(407, 291);
            DataGridViewGelirKategriList.TabIndex = 11;
            // 
            // BtnGelirKategoriEkle
            // 
            BtnGelirKategoriEkle.Location = new Point(232, 60);
            BtnGelirKategoriEkle.Name = "BtnGelirKategoriEkle";
            BtnGelirKategoriEkle.Size = new Size(140, 25);
            BtnGelirKategoriEkle.TabIndex = 10;
            BtnGelirKategoriEkle.Values.DropDownArrowColor = Color.Empty;
            BtnGelirKategoriEkle.Values.Text = "Ekle";
            BtnGelirKategoriEkle.Click += BtnGelirKategoriEkle_Click;
            // 
            // txtGelirKategoriAdi
            // 
            txtGelirKategoriAdi.Location = new Point(19, 60);
            txtGelirKategoriAdi.Name = "txtGelirKategoriAdi";
            txtGelirKategoriAdi.Size = new Size(184, 23);
            txtGelirKategoriAdi.TabIndex = 9;
            // 
            // kryptonLabel4
            // 
            kryptonLabel4.Location = new Point(73, 34);
            kryptonLabel4.Name = "kryptonLabel4";
            kryptonLabel4.Size = new Size(78, 20);
            kryptonLabel4.TabIndex = 8;
            kryptonLabel4.Values.Text = "Kategori Adı";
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
            kullaniciPanel.ImeMode = ImeMode.Off;
            kullaniciPanel.Location = new Point(128, 219);
            kullaniciPanel.Name = "kullaniciPanel";
            kullaniciPanel.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.ButtonNavigatorStack;
            kullaniciPanel.Size = new Size(407, 440);
            kullaniciPanel.TabIndex = 3;
            // 
            // DataGridViewKullaniciList
            // 
            DataGridViewKullaniciList.BorderStyle = BorderStyle.None;
            DataGridViewKullaniciList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataGridViewKullaniciList.Location = new Point(0, 290);
            DataGridViewKullaniciList.Name = "DataGridViewKullaniciList";
            DataGridViewKullaniciList.Size = new Size(407, 150);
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
            // dashPanelHeader
            // 
            dashPanelHeader.Controls.Add(kryptonPanel4);
            dashPanelHeader.Controls.Add(kryptonPanel2);
            dashPanelHeader.Controls.Add(kryptonPanel5);
            dashPanelHeader.Dock = DockStyle.Top;
            dashPanelHeader.Location = new Point(0, 0);
            dashPanelHeader.Margin = new Padding(3, 2, 3, 2);
            dashPanelHeader.Name = "dashPanelHeader";
            dashPanelHeader.Size = new Size(1641, 128);
            dashPanelHeader.StateCommon.Color1 = Color.FromArgb(224, 224, 224);
            dashPanelHeader.StateNormal.Color1 = SystemColors.ButtonFace;
            dashPanelHeader.TabIndex = 2;
            // 
            // kryptonPanel4
            // 
            kryptonPanel4.Controls.Add(kryptonButton3);
            kryptonPanel4.Location = new Point(1055, 8);
            kryptonPanel4.Margin = new Padding(3, 2, 3, 2);
            kryptonPanel4.Name = "kryptonPanel4";
            kryptonPanel4.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.GridHeaderColumnCustom1;
            kryptonPanel4.Size = new Size(407, 103);
            kryptonPanel4.StateCommon.Color1 = Color.FromArgb(237, 229, 217);
            kryptonPanel4.TabIndex = 2;
            // 
            // kryptonButton3
            // 
            kryptonButton3.Location = new Point(91, 34);
            kryptonButton3.Name = "kryptonButton3";
            kryptonButton3.Size = new Size(225, 25);
            kryptonButton3.TabIndex = 2;
            kryptonButton3.Values.DropDownArrowColor = Color.Empty;
            kryptonButton3.Values.Text = "Gider Kategori";
            // 
            // kryptonPanel2
            // 
            kryptonPanel2.Controls.Add(kryptonButton2);
            kryptonPanel2.Location = new Point(588, 8);
            kryptonPanel2.Margin = new Padding(3, 2, 3, 2);
            kryptonPanel2.Name = "kryptonPanel2";
            kryptonPanel2.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.FormCustom3;
            kryptonPanel2.Size = new Size(407, 103);
            kryptonPanel2.StateCommon.Color1 = Color.FromArgb(217, 227, 243);
            kryptonPanel2.TabIndex = 1;
            // 
            // kryptonButton2
            // 
            kryptonButton2.Location = new Point(93, 34);
            kryptonButton2.Name = "kryptonButton2";
            kryptonButton2.Size = new Size(225, 25);
            kryptonButton2.TabIndex = 1;
            kryptonButton2.Values.DropDownArrowColor = Color.Empty;
            kryptonButton2.Values.Text = "Gelir Kategori";
            // 
            // kryptonPanel5
            // 
            kryptonPanel5.Controls.Add(kryptonButton1);
            kryptonPanel5.Location = new Point(128, 5);
            kryptonPanel5.Margin = new Padding(3, 2, 3, 2);
            kryptonPanel5.Name = "kryptonPanel5";
            kryptonPanel5.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.GridHeaderRowCustom3;
            kryptonPanel5.Size = new Size(407, 103);
            kryptonPanel5.StateCommon.Color1 = Color.FromArgb(209, 226, 215);
            kryptonPanel5.StateCommon.Color2 = Color.FromArgb(255, 224, 192);
            kryptonPanel5.StateCommon.ColorAlign = Krypton.Toolkit.PaletteRectangleAlign.Control;
            kryptonPanel5.StateDisabled.Color1 = Color.White;
            kryptonPanel5.StateDisabled.Image = (Image)resources.GetObject("kryptonPanel5.StateDisabled.Image");
            kryptonPanel5.TabIndex = 0;
            // 
            // kryptonButton1
            // 
            kryptonButton1.Location = new Point(88, 37);
            kryptonButton1.Name = "kryptonButton1";
            kryptonButton1.Size = new Size(225, 25);
            kryptonButton1.TabIndex = 0;
            kryptonButton1.Values.DropDownArrowColor = Color.Empty;
            kryptonButton1.Values.Text = "Kullanıcı Ayarları";
            // 
            // FormAyarlar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1634, 906);
            Controls.Add(kryptonPanel1);
            Name = "FormAyarlar";
            Load += FormAyarlar_Load;
            ((System.ComponentModel.ISupportInitialize)kryptonPanel1).EndInit();
            kryptonPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)giderPanel).EndInit();
            giderPanel.ResumeLayout(false);
            giderPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridViewGiderKategriList).EndInit();
            ((System.ComponentModel.ISupportInitialize)gelirPanel).EndInit();
            gelirPanel.ResumeLayout(false);
            gelirPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridViewGelirKategriList).EndInit();
            ((System.ComponentModel.ISupportInitialize)kullaniciPanel).EndInit();
            kullaniciPanel.ResumeLayout(false);
            kullaniciPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridViewKullaniciList).EndInit();
            ((System.ComponentModel.ISupportInitialize)comboKullaniciRole).EndInit();
            ((System.ComponentModel.ISupportInitialize)dashPanelHeader).EndInit();
            dashPanelHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kryptonPanel4).EndInit();
            kryptonPanel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kryptonPanel2).EndInit();
            kryptonPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kryptonPanel5).EndInit();
            kryptonPanel5.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Krypton.Toolkit.KryptonPanel kryptonPanel1;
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
        private Krypton.Toolkit.KryptonDataGridView DataGridViewGelirKategriList;
        private Krypton.Toolkit.KryptonButton BtnGelirKategoriEkle;
        private Krypton.Toolkit.KryptonTextBox txtGelirKategoriAdi;
        private Krypton.Toolkit.KryptonLabel kryptonLabel4;
    }
}