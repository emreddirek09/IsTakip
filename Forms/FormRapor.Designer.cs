using Krypton.Toolkit;

namespace IsTakip.Forms
{
    partial class FormRapor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRapor));
            kryptonPanel5 = new KryptonPanel();
            btnGelirRapor = new KryptonButton();
            kryptonPanel2 = new KryptonPanel();
            btnGiderRapor = new KryptonButton();
            dashPanelHeader = new KryptonPanel();
            tblRaporKartlar = new TableLayoutPanel();
            kryptonDataGridView1 = new KryptonDataGridView();
            btnSonrakiSayfa = new KryptonButton();
            btnOncekiSayfa = new KryptonButton();
            kryptonPanel6 = new KryptonPanel();
            giderPanelFiltre = new KryptonPanel();
            btnGiderTemizle = new KryptonButton();
            btnGiderListele = new KryptonButton();
            kryptonLabel6 = new KryptonLabel();
            kryptonLabel8 = new KryptonLabel();
            kryptonLabel10 = new KryptonLabel();
            txtGiderIcerik = new KryptonTextBox();
            comboGiderOdemeYontemi = new KryptonComboBox();
            comboGiderTuru = new KryptonComboBox();
            kryptonPanel1 = new KryptonPanel();
            btnExcel = new KryptonButton();
            btnToPdf = new KryptonButton();
            lblSayfaBilgi = new KryptonLabel();
            gelirPanelFiltre = new KryptonPanel();
            btnFiltreTemizle = new KryptonButton();
            btnListele = new KryptonButton();
            kryptonLabel9 = new KryptonLabel();
            kryptonLabel5 = new KryptonLabel();
            kryptonLabel7 = new KryptonLabel();
            kryptonLabel3 = new KryptonLabel();
            kryptonLabel2 = new KryptonLabel();
            txtPlaka = new KryptonTextBox();
            txtYapilanIslem = new KryptonTextBox();
            txtMusteri = new KryptonTextBox();
            comboOdemeTuru = new KryptonComboBox();
            comboGelirTuru = new KryptonComboBox();
            lblOzet = new KryptonLabel();
            ((System.ComponentModel.ISupportInitialize)kryptonPanel5).BeginInit();
            kryptonPanel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonPanel2).BeginInit();
            kryptonPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dashPanelHeader).BeginInit();
            dashPanelHeader.SuspendLayout();
            tblRaporKartlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonDataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)kryptonPanel6).BeginInit();
            kryptonPanel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)giderPanelFiltre).BeginInit();
            giderPanelFiltre.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)comboGiderOdemeYontemi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)comboGiderTuru).BeginInit();
            ((System.ComponentModel.ISupportInitialize)kryptonPanel1).BeginInit();
            kryptonPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gelirPanelFiltre).BeginInit();
            gelirPanelFiltre.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)comboOdemeTuru).BeginInit();
            ((System.ComponentModel.ISupportInitialize)comboGelirTuru).BeginInit();
            SuspendLayout();
            // 
            // kryptonPanel5
            // 
            kryptonPanel5.Controls.Add(btnGelirRapor);
            kryptonPanel5.Dock = DockStyle.Fill;
            kryptonPanel5.Location = new Point(16, 12);
            kryptonPanel5.Margin = new Padding(6);
            kryptonPanel5.Name = "kryptonPanel5";
            kryptonPanel5.PanelBackStyle = PaletteBackStyle.GridHeaderRowCustom3;
            kryptonPanel5.Size = new Size(704, 125);
            kryptonPanel5.StateCommon.Color1 = Color.FromArgb(209, 226, 215);
            kryptonPanel5.StateCommon.Color2 = Color.FromArgb(255, 224, 192);
            kryptonPanel5.StateCommon.ColorAlign = PaletteRectangleAlign.Control;
            kryptonPanel5.StateDisabled.Color1 = Color.White;
            kryptonPanel5.StateDisabled.Image = (Image)resources.GetObject("kryptonPanel5.StateDisabled.Image");
            kryptonPanel5.TabIndex = 0;
            // 
            // btnGelirRapor
            // 
            btnGelirRapor.Location = new Point(226, 46);
            btnGelirRapor.Name = "btnGelirRapor";
            btnGelirRapor.Size = new Size(231, 25);
            btnGelirRapor.StateCommon.Back.Color1 = Color.White;
            btnGelirRapor.StateCommon.Back.Color2 = Color.White;
            btnGelirRapor.StateCommon.Border.Color1 = Color.FromArgb(200, 200, 200);
            btnGelirRapor.StateCommon.Border.DrawBorders = PaletteDrawBorders.Top | PaletteDrawBorders.Bottom | PaletteDrawBorders.Left | PaletteDrawBorders.Right;
            btnGelirRapor.StateCommon.Border.Rounding = 6F;
            btnGelirRapor.StateCommon.Border.Width = 1;
            btnGelirRapor.StateCommon.Content.ShortText.Color1 = Color.FromArgb(40, 40, 40);
            btnGelirRapor.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnGelirRapor.StateTracking.Back.Color1 = Color.FromArgb(46, 204, 113);
            btnGelirRapor.StateTracking.Back.Color2 = Color.FromArgb(39, 174, 96);
            btnGelirRapor.StateTracking.Content.ShortText.Color1 = Color.White;
            btnGelirRapor.TabIndex = 0;
            btnGelirRapor.Values.DropDownArrowColor = Color.Empty;
            btnGelirRapor.Values.Text = "Gelir Raporları";
            btnGelirRapor.Click += btnGelirRapor_Click;
            // 
            // kryptonPanel2
            // 
            kryptonPanel2.Controls.Add(btnGiderRapor);
            kryptonPanel2.Dock = DockStyle.Fill;
            kryptonPanel2.Location = new Point(787, 12);
            kryptonPanel2.Margin = new Padding(6);
            kryptonPanel2.Name = "kryptonPanel2";
            kryptonPanel2.PanelBackStyle = PaletteBackStyle.FormCustom3;
            kryptonPanel2.Size = new Size(704, 125);
            kryptonPanel2.StateCommon.Color1 = Color.FromArgb(217, 227, 243);
            kryptonPanel2.TabIndex = 1;
            // 
            // btnGiderRapor
            // 
            btnGiderRapor.Location = new Point(234, 46);
            btnGiderRapor.Name = "btnGiderRapor";
            btnGiderRapor.Size = new Size(231, 25);
            btnGiderRapor.StateCommon.Back.Color1 = Color.White;
            btnGiderRapor.StateCommon.Back.Color2 = Color.White;
            btnGiderRapor.StateCommon.Border.Color1 = Color.FromArgb(200, 200, 200);
            btnGiderRapor.StateCommon.Border.DrawBorders = PaletteDrawBorders.Top | PaletteDrawBorders.Bottom | PaletteDrawBorders.Left | PaletteDrawBorders.Right;
            btnGiderRapor.StateCommon.Border.Rounding = 6F;
            btnGiderRapor.StateCommon.Border.Width = 1;
            btnGiderRapor.StateCommon.Content.ShortText.Color1 = Color.FromArgb(40, 40, 40);
            btnGiderRapor.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnGiderRapor.StateTracking.Back.Color1 = Color.FromArgb(231, 76, 60);
            btnGiderRapor.StateTracking.Back.Color2 = Color.FromArgb(192, 57, 43);
            btnGiderRapor.StateTracking.Content.ShortText.Color1 = Color.White;
            btnGiderRapor.TabIndex = 1;
            btnGiderRapor.Values.DropDownArrowColor = Color.Empty;
            btnGiderRapor.Values.Text = "Gider Raporları";
            btnGiderRapor.Click += btnGiderRapor_Click;
            // 
            // dashPanelHeader
            //
            dashPanelHeader.Controls.Add(tblRaporKartlar);
            dashPanelHeader.Dock = DockStyle.Top;
            dashPanelHeader.Location = new Point(0, 0);
            dashPanelHeader.Margin = new Padding(3, 2, 3, 2);
            dashPanelHeader.Name = "dashPanelHeader";
            dashPanelHeader.Size = new Size(1562, 136);
            dashPanelHeader.StateCommon.Color1 = Color.FromArgb(224, 224, 224);
            dashPanelHeader.StateNormal.Color1 = SystemColors.ButtonFace;
            dashPanelHeader.TabIndex = 1;
            //
            // tblRaporKartlar
            //
            tblRaporKartlar.ColumnCount = 2;
            tblRaporKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblRaporKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblRaporKartlar.Controls.Add(kryptonPanel5, 0, 0);
            tblRaporKartlar.Controls.Add(kryptonPanel2, 1, 0);
            tblRaporKartlar.Dock = DockStyle.Fill;
            tblRaporKartlar.Location = new Point(0, 0);
            tblRaporKartlar.Name = "tblRaporKartlar";
            tblRaporKartlar.Padding = new Padding(10, 6, 10, 6);
            tblRaporKartlar.RowCount = 1;
            tblRaporKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRaporKartlar.Size = new Size(1562, 136);
            tblRaporKartlar.TabIndex = 0;
            // 
            // kryptonDataGridView1
            // 
            kryptonDataGridView1.BorderStyle = BorderStyle.None;
            kryptonDataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            kryptonDataGridView1.Dock = DockStyle.Fill;
            kryptonDataGridView1.Location = new Point(0, 0);
            kryptonDataGridView1.Margin = new Padding(4);
            kryptonDataGridView1.Name = "kryptonDataGridView1";
            kryptonDataGridView1.RowHeadersWidth = 51;
            kryptonDataGridView1.Size = new Size(1319, 514);
            kryptonDataGridView1.TabIndex = 0;
            // 
            // btnSonrakiSayfa
            // 
            btnSonrakiSayfa.Location = new Point(1272, 824);
            btnSonrakiSayfa.Margin = new Padding(3, 2, 3, 2);
            btnSonrakiSayfa.Name = "btnSonrakiSayfa";
            btnSonrakiSayfa.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSonrakiSayfa.Size = new Size(98, 23);
            btnSonrakiSayfa.TabIndex = 5;
            btnSonrakiSayfa.Values.DropDownArrowColor = Color.Empty;
            btnSonrakiSayfa.Values.Text = "Sonraki";
            btnSonrakiSayfa.Click += btnSonrakiSayfa_Click;
            // 
            // btnOncekiSayfa
            // 
            btnOncekiSayfa.Location = new Point(1169, 824);
            btnOncekiSayfa.Margin = new Padding(3, 2, 3, 2);
            btnOncekiSayfa.Name = "btnOncekiSayfa";
            btnOncekiSayfa.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOncekiSayfa.Size = new Size(98, 23);
            btnOncekiSayfa.TabIndex = 4;
            btnOncekiSayfa.Values.DropDownArrowColor = Color.Empty;
            btnOncekiSayfa.Values.Text = "Önceki";
            btnOncekiSayfa.Click += btnOncekiSayfa_Click;
            // 
            // kryptonPanel6
            // 
            kryptonPanel6.Controls.Add(kryptonDataGridView1);
            kryptonPanel6.Location = new Point(51, 291);
            kryptonPanel6.Margin = new Padding(4);
            kryptonPanel6.Name = "kryptonPanel6";
            kryptonPanel6.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            kryptonPanel6.Size = new Size(1319, 513);
            kryptonPanel6.StateNormal.Color1 = Color.MintCream;
            kryptonPanel6.TabIndex = 3;
            // 
            // giderPanelFiltre
            // 
            giderPanelFiltre.Controls.Add(btnGiderTemizle);
            giderPanelFiltre.Controls.Add(btnGiderListele);
            giderPanelFiltre.Controls.Add(kryptonLabel6);
            giderPanelFiltre.Controls.Add(kryptonLabel8);
            giderPanelFiltre.Controls.Add(kryptonLabel10);
            giderPanelFiltre.Controls.Add(txtGiderIcerik);
            giderPanelFiltre.Controls.Add(comboGiderOdemeYontemi);
            giderPanelFiltre.Controls.Add(comboGiderTuru);
            giderPanelFiltre.Location = new Point(95, 164);
            giderPanelFiltre.Name = "giderPanelFiltre";
            giderPanelFiltre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            giderPanelFiltre.Size = new Size(1507, 100);
            giderPanelFiltre.TabIndex = 7;
            // 
            // btnGiderTemizle
            // 
            btnGiderTemizle.Location = new Point(1185, 0);
            btnGiderTemizle.Name = "btnGiderTemizle";
            btnGiderTemizle.Size = new Size(90, 25);
            btnGiderTemizle.TabIndex = 11;
            btnGiderTemizle.Values.DropDownArrowColor = Color.Empty;
            btnGiderTemizle.Values.Text = "Temizle";
            btnGiderTemizle.Click += btnGiderTemizle_Click;
            // 
            // btnGiderListele
            // 
            btnGiderListele.Location = new Point(1185, 27);
            btnGiderListele.Name = "btnGiderListele";
            btnGiderListele.Size = new Size(90, 25);
            btnGiderListele.TabIndex = 10;
            btnGiderListele.Values.DropDownArrowColor = Color.Empty;
            btnGiderListele.Values.Text = "Listele";
            btnGiderListele.Click += btnGiderListele_Click;
            // 
            // kryptonLabel6
            // 
            kryptonLabel6.Location = new Point(500, 3);
            kryptonLabel6.Name = "kryptonLabel6";
            kryptonLabel6.Size = new Size(39, 20);
            kryptonLabel6.TabIndex = 8;
            kryptonLabel6.Values.Text = "İçerik";
            // 
            // kryptonLabel8
            // 
            kryptonLabel8.Location = new Point(250, 3);
            kryptonLabel8.Name = "kryptonLabel8";
            kryptonLabel8.Size = new Size(99, 20);
            kryptonLabel8.TabIndex = 7;
            kryptonLabel8.Values.Text = "Ödeme Yöntemi";
            // 
            // kryptonLabel10
            // 
            kryptonLabel10.Location = new Point(1, 3);
            kryptonLabel10.Name = "kryptonLabel10";
            kryptonLabel10.Size = new Size(68, 20);
            kryptonLabel10.TabIndex = 6;
            kryptonLabel10.Values.Text = "Gider Türü";
            // 
            // txtGiderIcerik
            // 
            txtGiderIcerik.Location = new Point(500, 30);
            txtGiderIcerik.Name = "txtGiderIcerik";
            txtGiderIcerik.Size = new Size(180, 23);
            txtGiderIcerik.TabIndex = 2;
            // 
            // comboGiderOdemeYontemi
            // 
            comboGiderOdemeYontemi.Location = new Point(250, 30);
            comboGiderOdemeYontemi.Name = "comboGiderOdemeYontemi";
            comboGiderOdemeYontemi.Size = new Size(180, 22);
            comboGiderOdemeYontemi.StateCommon.ComboBox.Content.TextH = PaletteRelativeAlign.Near;
            comboGiderOdemeYontemi.TabIndex = 1;
            // 
            // comboGiderTuru
            // 
            comboGiderTuru.Location = new Point(0, 30);
            comboGiderTuru.Name = "comboGiderTuru";
            comboGiderTuru.Size = new Size(180, 22);
            comboGiderTuru.StateCommon.ComboBox.Content.TextH = PaletteRelativeAlign.Near;
            comboGiderTuru.TabIndex = 0;
            // 
            // kryptonPanel1
            // 
            kryptonPanel1.Controls.Add(lblOzet);
            kryptonPanel1.Controls.Add(btnExcel);
            kryptonPanel1.Controls.Add(btnToPdf);
            kryptonPanel1.Controls.Add(giderPanelFiltre);
            kryptonPanel1.Controls.Add(lblSayfaBilgi);
            kryptonPanel1.Controls.Add(gelirPanelFiltre);
            kryptonPanel1.Controls.Add(btnSonrakiSayfa);
            kryptonPanel1.Controls.Add(btnOncekiSayfa);
            kryptonPanel1.Controls.Add(kryptonPanel6);
            kryptonPanel1.Controls.Add(dashPanelHeader);
            kryptonPanel1.Location = new Point(13, 13);
            kryptonPanel1.Margin = new Padding(4);
            kryptonPanel1.Name = "kryptonPanel1";
            kryptonPanel1.Dock = DockStyle.Fill;
            kryptonPanel1.Size = new Size(1562, 945);
            kryptonPanel1.TabIndex = 2;
            // 
            // btnExcel
            // 
            btnExcel.Location = new Point(156, 824);
            btnExcel.Margin = new Padding(3, 2, 3, 2);
            btnExcel.Name = "btnExcel";
            btnExcel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnExcel.Size = new Size(98, 23);
            btnExcel.TabIndex = 9;
            btnExcel.Values.DropDownArrowColor = Color.Empty;
            btnExcel.Values.Text = "Excel";
            btnExcel.Click += btnExcel_Click;
            // 
            // btnToPdf
            // 
            btnToPdf.Location = new Point(53, 824);
            btnToPdf.Margin = new Padding(3, 2, 3, 2);
            btnToPdf.Name = "btnToPdf";
            btnToPdf.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnToPdf.Size = new Size(98, 23);
            btnToPdf.TabIndex = 8;
            btnToPdf.Values.DropDownArrowColor = Color.Empty;
            btnToPdf.Values.Text = "PDF";
            btnToPdf.Click += btnToPdf_Click;
            // 
            // lblOzet
            //
            lblOzet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblOzet.AutoSize = false;
            lblOzet.Location = new Point(280, 828);
            lblOzet.Name = "lblOzet";
            lblOzet.Size = new Size(820, 24);
            lblOzet.StateCommon.ShortText.Color1 = Color.FromArgb(31, 41, 55);
            lblOzet.StateCommon.ShortText.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOzet.TabIndex = 10;
            lblOzet.Values.Text = "Toplam: —     Nakit: —     Kart: —";
            //
            // lblSayfaBilgi
            //           lblSayfaBilgi.Location = new Point(1169, 861);
            lblSayfaBilgi.Name = "lblSayfaBilgi";
            lblSayfaBilgi.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblSayfaBilgi.Size = new Size(6, 2);
            lblSayfaBilgi.TabIndex = 7;
            lblSayfaBilgi.Values.Text = "";
            // 
            // gelirPanelFiltre
            // 
            gelirPanelFiltre.Controls.Add(btnFiltreTemizle);
            gelirPanelFiltre.Controls.Add(btnListele);
            gelirPanelFiltre.Controls.Add(kryptonLabel9);
            gelirPanelFiltre.Controls.Add(kryptonLabel5);
            gelirPanelFiltre.Controls.Add(kryptonLabel7);
            gelirPanelFiltre.Controls.Add(kryptonLabel3);
            gelirPanelFiltre.Controls.Add(kryptonLabel2);
            gelirPanelFiltre.Controls.Add(txtPlaka);
            gelirPanelFiltre.Controls.Add(txtYapilanIslem);
            gelirPanelFiltre.Controls.Add(txtMusteri);
            gelirPanelFiltre.Controls.Add(comboOdemeTuru);
            gelirPanelFiltre.Controls.Add(comboGelirTuru);
            gelirPanelFiltre.Location = new Point(95, 164);
            gelirPanelFiltre.Name = "gelirPanelFiltre";
            gelirPanelFiltre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gelirPanelFiltre.Size = new Size(1507, 100);
            gelirPanelFiltre.TabIndex = 6;
            // 
            // btnFiltreTemizle
            // 
            btnFiltreTemizle.Location = new Point(1185, 0);
            btnFiltreTemizle.Name = "btnFiltreTemizle";
            btnFiltreTemizle.Size = new Size(90, 25);
            btnFiltreTemizle.TabIndex = 11;
            btnFiltreTemizle.Values.DropDownArrowColor = Color.Empty;
            btnFiltreTemizle.Values.Text = "Temizle";
            btnFiltreTemizle.Click += btnFiltreTemizle_Click;
            // 
            // btnListele
            // 
            btnListele.Location = new Point(1185, 27);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(90, 25);
            btnListele.TabIndex = 10;
            btnListele.Values.DropDownArrowColor = Color.Empty;
            btnListele.Values.Text = "Listele";
            btnListele.Click += btnListele_Click;
            // 
            // kryptonLabel9
            // 
            kryptonLabel9.Location = new Point(978, 3);
            kryptonLabel9.Name = "kryptonLabel9";
            kryptonLabel9.Size = new Size(39, 20);
            kryptonLabel9.TabIndex = 8;
            kryptonLabel9.Values.Text = "Plaka";
            // 
            // kryptonLabel5
            // 
            kryptonLabel5.Location = new Point(750, 3);
            kryptonLabel5.Name = "kryptonLabel5";
            kryptonLabel5.Size = new Size(82, 20);
            kryptonLabel5.TabIndex = 9;
            kryptonLabel5.Values.Text = "Yapılan İşlem";
            // 
            // kryptonLabel7
            // 
            kryptonLabel7.Location = new Point(500, 3);
            kryptonLabel7.Name = "kryptonLabel7";
            kryptonLabel7.Size = new Size(77, 20);
            kryptonLabel7.TabIndex = 8;
            kryptonLabel7.Values.Text = "Müşteri İsmi";
            // 
            // kryptonLabel3
            // 
            kryptonLabel3.Location = new Point(250, 3);
            kryptonLabel3.Name = "kryptonLabel3";
            kryptonLabel3.Size = new Size(99, 20);
            kryptonLabel3.TabIndex = 7;
            kryptonLabel3.Values.Text = "Ödeme Yöntemi";
            // 
            // kryptonLabel2
            // 
            kryptonLabel2.Location = new Point(1, 3);
            kryptonLabel2.Name = "kryptonLabel2";
            kryptonLabel2.Size = new Size(63, 20);
            kryptonLabel2.TabIndex = 6;
            kryptonLabel2.Values.Text = "Gelir Türü";
            // 
            // txtPlaka
            // 
            txtPlaka.Location = new Point(978, 30);
            txtPlaka.Name = "txtPlaka";
            txtPlaka.Size = new Size(180, 23);
            txtPlaka.TabIndex = 4;
            // 
            // txtYapilanIslem
            // 
            txtYapilanIslem.Location = new Point(750, 30);
            txtYapilanIslem.Name = "txtYapilanIslem";
            txtYapilanIslem.Size = new Size(180, 23);
            txtYapilanIslem.TabIndex = 3;
            // 
            // txtMusteri
            // 
            txtMusteri.Location = new Point(500, 30);
            txtMusteri.Name = "txtMusteri";
            txtMusteri.Size = new Size(180, 23);
            txtMusteri.TabIndex = 2;
            // 
            // comboOdemeTuru
            // 
            comboOdemeTuru.Location = new Point(250, 30);
            comboOdemeTuru.Name = "comboOdemeTuru";
            comboOdemeTuru.Size = new Size(180, 22);
            comboOdemeTuru.StateCommon.ComboBox.Content.TextH = PaletteRelativeAlign.Near;
            comboOdemeTuru.TabIndex = 1;
            // 
            // comboGelirTuru
            // 
            comboGelirTuru.Location = new Point(0, 30);
            comboGelirTuru.Name = "comboGelirTuru";
            comboGelirTuru.Size = new Size(180, 22);
            comboGelirTuru.StateCommon.ComboBox.Content.TextH = PaletteRelativeAlign.Near;
            comboGelirTuru.TabIndex = 0;
            // 
            // FormRapor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = false;
            ClientSize = new Size(1584, 971);
            Controls.Add(kryptonPanel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormRapor";
            Text = "FormRapor";
            Load += FormRapor_Load;
            ((System.ComponentModel.ISupportInitialize)kryptonPanel5).EndInit();
            kryptonPanel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kryptonPanel2).EndInit();
            kryptonPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dashPanelHeader).EndInit();
            dashPanelHeader.ResumeLayout(false);
            tblRaporKartlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kryptonDataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)kryptonPanel6).EndInit();
            kryptonPanel6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)giderPanelFiltre).EndInit();
            giderPanelFiltre.ResumeLayout(false);
            giderPanelFiltre.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)comboGiderOdemeYontemi).EndInit();
            ((System.ComponentModel.ISupportInitialize)comboGiderTuru).EndInit();
            ((System.ComponentModel.ISupportInitialize)kryptonPanel1).EndInit();
            kryptonPanel1.ResumeLayout(false);
            kryptonPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gelirPanelFiltre).EndInit();
            gelirPanelFiltre.ResumeLayout(false);
            gelirPanelFiltre.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)comboOdemeTuru).EndInit();
            ((System.ComponentModel.ISupportInitialize)comboGelirTuru).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Krypton.Toolkit.KryptonPanel kryptonPanel5;
        private TableLayoutPanel tblRaporKartlar;
        private Krypton.Toolkit.KryptonPanel kryptonPanel2;
        private Krypton.Toolkit.KryptonPanel dashPanelHeader;
        private Krypton.Toolkit.KryptonDataGridView kryptonDataGridView1;
        private Krypton.Toolkit.KryptonButton btnSonrakiSayfa;
        private Krypton.Toolkit.KryptonButton btnOncekiSayfa;
        private Krypton.Toolkit.KryptonPanel kryptonPanel6;
        private Krypton.Toolkit.KryptonPanel kryptonPanel1;
        private Krypton.Toolkit.KryptonPanel gelirPanelFiltre;
        private Krypton.Toolkit.KryptonComboBox comboGelirTuru;
        private KryptonLabel lblOzet;
        private Krypton.Toolkit.KryptonComboBox comboOdemeTuru;
        private Krypton.Toolkit.KryptonTextBox txtMusteri;
        private Krypton.Toolkit.KryptonTextBox txtYapilanIslem;
        private Krypton.Toolkit.KryptonLabel kryptonLabel2;
        private Krypton.Toolkit.KryptonTextBox txtPlaka;
        private Krypton.Toolkit.KryptonButton btnFiltreTemizle;
        private Krypton.Toolkit.KryptonButton btnListele;
        private Krypton.Toolkit.KryptonLabel kryptonLabel9;
        private Krypton.Toolkit.KryptonLabel kryptonLabel5;
        private Krypton.Toolkit.KryptonLabel kryptonLabel7;
        private Krypton.Toolkit.KryptonLabel kryptonLabel3;
        private Krypton.Toolkit.KryptonButton btnGelirRapor;
        private Krypton.Toolkit.KryptonButton btnGiderRapor;
        private KryptonPanel giderPanelFiltre;
        private KryptonButton btnGiderTemizle;
        private KryptonButton btnGiderListele;
        private KryptonLabel lblSayfaBilgi;
        private KryptonLabel kryptonLabel4;
        private KryptonLabel kryptonLabel6;
        private KryptonLabel kryptonLabel8;
        private KryptonLabel kryptonLabel10;
        private KryptonTextBox kryptonTextBox1;
        private KryptonTextBox kryptonTextBox2;
        private KryptonTextBox txtGiderIcerik;
        private KryptonComboBox kryptonComboBox1;
        private KryptonComboBox kryptonComboBox2;
        private KryptonComboBox comboGiderOdemeYontemi;
        private KryptonComboBox comboGiderTuru;
        private KryptonButton btnExcel;
        private KryptonButton btnToPdf;
    }
}