namespace IsTakip.Forms
{
    partial class FormCeviriYonetimi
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new Krypton.Toolkit.KryptonPanel();
            this.lblBaslik = new Krypton.Toolkit.KryptonLabel();
            this.lblAlt = new Krypton.Toolkit.KryptonLabel();
            this.pnlToolbar = new Krypton.Toolkit.KryptonPanel();
            this.txtArama = new Krypton.Toolkit.KryptonTextBox();
            this.chkEksikler = new Krypton.Toolkit.KryptonCheckBox();
            this.btnYeni = new Krypton.Toolkit.KryptonButton();
            this.btnSil = new Krypton.Toolkit.KryptonButton();
            this.btnYenile = new Krypton.Toolkit.KryptonButton();
            this.lblSayi = new Krypton.Toolkit.KryptonLabel();
            this.pnlGrid = new Krypton.Toolkit.KryptonPanel();
            this.gridCeviriler = new Krypton.Toolkit.KryptonDataGridView();
            this.pnlDetay = new Krypton.Toolkit.KryptonPanel();
            this.pnlDetayIcerik = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlDetayButonlar = new Krypton.Toolkit.KryptonPanel();
            this.btnKaydet = new Krypton.Toolkit.KryptonButton();
            this.btnIptal = new Krypton.Toolkit.KryptonButton();
            this.lblDetayBaslik = new Krypton.Toolkit.KryptonLabel();
            ((System.ComponentModel.ISupportInitialize)(this.pnlHeader)).BeginInit();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlToolbar)).BeginInit();
            this.pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlGrid)).BeginInit();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCeviriler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlDetay)).BeginInit();
            this.pnlDetay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlDetayButonlar)).BeginInit();
            this.pnlDetayButonlar.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlHeader
            //
            this.pnlHeader.Controls.Add(this.lblAlt);
            this.pnlHeader.Controls.Add(this.lblBaslik);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1100, 78);
            this.pnlHeader.StateCommon.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnlHeader.StateCommon.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnlHeader.TabIndex = 0;
            //
            // lblBaslik
            //
            this.lblBaslik.Location = new System.Drawing.Point(26, 14);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Size = new System.Drawing.Size(340, 30);
            this.lblBaslik.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblBaslik.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Values.Text = "Çeviri Yönetimi";
            //
            // lblAlt
            //
            this.lblAlt.Location = new System.Drawing.Point(28, 47);
            this.lblAlt.Name = "lblAlt";
            this.lblAlt.AutoSize = true;
            this.lblAlt.Size = new System.Drawing.Size(460, 20);
            this.lblAlt.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblAlt.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAlt.TabIndex = 1;
            this.lblAlt.Values.Text = "Tüm arayüz metinlerinin dil karşılıklarını düzenleyin";
            //
            // pnlToolbar
            //
            this.pnlToolbar.Controls.Add(this.lblSayi);
            this.pnlToolbar.Controls.Add(this.btnYenile);
            this.pnlToolbar.Controls.Add(this.btnSil);
            this.pnlToolbar.Controls.Add(this.btnYeni);
            this.pnlToolbar.Controls.Add(this.chkEksikler);
            this.pnlToolbar.Controls.Add(this.txtArama);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(0, 78);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(1100, 62);
            this.pnlToolbar.StateCommon.Color1 = System.Drawing.Color.White;
            this.pnlToolbar.StateCommon.Color2 = System.Drawing.Color.White;
            this.pnlToolbar.TabIndex = 1;
            //
            // txtArama
            //
            this.txtArama.CueHint.CueHintText = "Ara: anahtar veya çeviri";
            this.txtArama.Location = new System.Drawing.Point(24, 16);
            this.txtArama.Name = "txtArama";
            this.txtArama.Size = new System.Drawing.Size(300, 30);
            this.txtArama.StateCommon.Content.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtArama.TabIndex = 0;
            this.txtArama.TextChanged += new System.EventHandler(this.txtArama_TextChanged);
            //
            // chkEksikler
            //
            this.chkEksikler.Location = new System.Drawing.Point(338, 20);
            this.chkEksikler.Name = "chkEksikler";
            this.chkEksikler.Size = new System.Drawing.Size(150, 22);
            this.chkEksikler.TabIndex = 1;
            this.chkEksikler.Values.Text = "Yalnızca eksikler";
            this.chkEksikler.CheckedChanged += new System.EventHandler(this.chkEksikler_CheckedChanged);
            //
            // btnYeni
            //
            this.btnYeni.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnYeni.Location = new System.Drawing.Point(700, 15);
            this.btnYeni.Name = "btnYeni";
            this.btnYeni.Size = new System.Drawing.Size(120, 32);
            this.btnYeni.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(107)))), ((int)(((byte)(79)))));
            this.btnYeni.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(107)))), ((int)(((byte)(79)))));
            this.btnYeni.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnYeni.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnYeni.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(89)))), ((int)(((byte)(66)))));
            this.btnYeni.StateTracking.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(89)))), ((int)(((byte)(66)))));
            this.btnYeni.StateTracking.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnYeni.TabIndex = 2;
            this.btnYeni.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnYeni.Values.Text = "+ Yeni";
            this.btnYeni.Click += new System.EventHandler(this.btnYeni_Click);
            //
            // btnSil
            //
            this.btnSil.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSil.Location = new System.Drawing.Point(828, 15);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(110, 32);
            this.btnSil.StateCommon.Back.Color1 = System.Drawing.Color.White;
            this.btnSil.StateCommon.Back.Color2 = System.Drawing.Color.White;
            this.btnSil.StateCommon.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnSil.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.All;
            this.btnSil.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.btnSil.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSil.TabIndex = 3;
            this.btnSil.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnSil.Values.Text = "Kaldır";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            //
            // btnYenile
            //
            this.btnYenile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnYenile.Location = new System.Drawing.Point(946, 15);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(110, 32);
            this.btnYenile.StateCommon.Back.Color1 = System.Drawing.Color.White;
            this.btnYenile.StateCommon.Back.Color2 = System.Drawing.Color.White;
            this.btnYenile.StateCommon.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnYenile.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.All;
            this.btnYenile.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnYenile.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnYenile.TabIndex = 4;
            this.btnYenile.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnYenile.Values.Text = "Yenile";
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            //
            // lblSayi
            //
            this.lblSayi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSayi.Location = new System.Drawing.Point(500, 21);
            this.lblSayi.Name = "lblSayi";
            this.lblSayi.AutoSize = true;
            this.lblSayi.Size = new System.Drawing.Size(180, 20);
            this.lblSayi.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblSayi.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSayi.TabIndex = 5;
            this.lblSayi.Values.Text = "";
            //
            // pnlDetay
            //
            this.pnlDetay.Controls.Add(this.pnlDetayIcerik);
            this.pnlDetay.Controls.Add(this.pnlDetayButonlar);
            this.pnlDetay.Controls.Add(this.lblDetayBaslik);
            this.pnlDetay.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlDetay.Location = new System.Drawing.Point(700, 140);
            this.pnlDetay.Name = "pnlDetay";
            this.pnlDetay.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlDetay.Size = new System.Drawing.Size(400, 440);
            this.pnlDetay.StateCommon.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlDetay.StateCommon.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlDetay.TabIndex = 3;
            //
            // lblDetayBaslik
            //
            this.lblDetayBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDetayBaslik.Location = new System.Drawing.Point(16, 12);
            this.lblDetayBaslik.Name = "lblDetayBaslik";
            this.lblDetayBaslik.AutoSize = true;
            this.lblDetayBaslik.Size = new System.Drawing.Size(368, 24);
            this.lblDetayBaslik.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblDetayBaslik.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDetayBaslik.TabIndex = 0;
            this.lblDetayBaslik.Values.Text = "Çeviri Detayı";
            //
            // pnlDetayButonlar
            //
            this.pnlDetayButonlar.Controls.Add(this.btnIptal);
            this.pnlDetayButonlar.Controls.Add(this.btnKaydet);
            this.pnlDetayButonlar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDetayButonlar.Location = new System.Drawing.Point(16, 380);
            this.pnlDetayButonlar.Name = "pnlDetayButonlar";
            this.pnlDetayButonlar.Size = new System.Drawing.Size(368, 48);
            this.pnlDetayButonlar.StateCommon.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlDetayButonlar.StateCommon.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlDetayButonlar.TabIndex = 2;
            //
            // btnKaydet
            //
            this.btnKaydet.Location = new System.Drawing.Point(0, 8);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(180, 34);
            this.btnKaydet.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(107)))), ((int)(((byte)(79)))));
            this.btnKaydet.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(107)))), ((int)(((byte)(79)))));
            this.btnKaydet.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnKaydet.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(89)))), ((int)(((byte)(66)))));
            this.btnKaydet.StateTracking.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(89)))), ((int)(((byte)(66)))));
            this.btnKaydet.StateTracking.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnKaydet.TabIndex = 0;
            this.btnKaydet.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnKaydet.Values.Text = "Kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            //
            // btnIptal
            //
            this.btnIptal.Location = new System.Drawing.Point(188, 8);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(180, 34);
            this.btnIptal.StateCommon.Back.Color1 = System.Drawing.Color.White;
            this.btnIptal.StateCommon.Back.Color2 = System.Drawing.Color.White;
            this.btnIptal.StateCommon.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnIptal.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.All;
            this.btnIptal.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnIptal.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnIptal.TabIndex = 1;
            this.btnIptal.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnIptal.Values.Text = "İptal";
            this.btnIptal.Click += new System.EventHandler(this.btnIptal_Click);
            //
            // pnlDetayIcerik
            //
            this.pnlDetayIcerik.AutoScroll = true;
            this.pnlDetayIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDetayIcerik.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnlDetayIcerik.Location = new System.Drawing.Point(16, 36);
            this.pnlDetayIcerik.Name = "pnlDetayIcerik";
            this.pnlDetayIcerik.Padding = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.pnlDetayIcerik.Size = new System.Drawing.Size(368, 344);
            this.pnlDetayIcerik.TabIndex = 1;
            this.pnlDetayIcerik.WrapContents = false;
            //
            // pnlGrid
            //
            this.pnlGrid.Controls.Add(this.gridCeviriler);
            this.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrid.Location = new System.Drawing.Point(0, 140);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Padding = new System.Windows.Forms.Padding(20, 6, 12, 12);
            this.pnlGrid.Size = new System.Drawing.Size(700, 440);
            this.pnlGrid.StateCommon.Color1 = System.Drawing.Color.White;
            this.pnlGrid.StateCommon.Color2 = System.Drawing.Color.White;
            this.pnlGrid.TabIndex = 2;
            //
            // gridCeviriler
            //
            this.gridCeviriler.AllowUserToAddRows = false;
            this.gridCeviriler.AllowUserToDeleteRows = false;
            this.gridCeviriler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridCeviriler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridCeviriler.ColumnHeadersHeight = 34;
            this.gridCeviriler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridCeviriler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCeviriler.Location = new System.Drawing.Point(20, 6);
            this.gridCeviriler.MultiSelect = false;
            this.gridCeviriler.Name = "gridCeviriler";
            this.gridCeviriler.ReadOnly = true;
            this.gridCeviriler.RowHeadersVisible = false;
            this.gridCeviriler.RowTemplate.Height = 30;
            this.gridCeviriler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridCeviriler.Size = new System.Drawing.Size(668, 422);
            this.gridCeviriler.TabIndex = 0;
            this.gridCeviriler.SelectionChanged += new System.EventHandler(this.gridCeviriler_SelectionChanged);
            //
            // FormCeviriYonetimi
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 580);
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.pnlDetay);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.pnlHeader);
            this.Name = "FormCeviriYonetimi";
            this.Text = "Çeviri Yönetimi";
            this.Load += new System.EventHandler(this.FormCeviriYonetimi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pnlHeader)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlToolbar)).EndInit();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlGrid)).EndInit();
            this.pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridCeviriler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlDetay)).EndInit();
            this.pnlDetay.ResumeLayout(false);
            this.pnlDetay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlDetayButonlar)).EndInit();
            this.pnlDetayButonlar.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private Krypton.Toolkit.KryptonPanel pnlHeader;
        private Krypton.Toolkit.KryptonLabel lblBaslik;
        private Krypton.Toolkit.KryptonLabel lblAlt;
        private Krypton.Toolkit.KryptonPanel pnlToolbar;
        private Krypton.Toolkit.KryptonTextBox txtArama;
        private Krypton.Toolkit.KryptonCheckBox chkEksikler;
        private Krypton.Toolkit.KryptonButton btnYeni;
        private Krypton.Toolkit.KryptonButton btnSil;
        private Krypton.Toolkit.KryptonButton btnYenile;
        private Krypton.Toolkit.KryptonLabel lblSayi;
        private Krypton.Toolkit.KryptonPanel pnlGrid;
        private Krypton.Toolkit.KryptonDataGridView gridCeviriler;
        private Krypton.Toolkit.KryptonPanel pnlDetay;
        private System.Windows.Forms.FlowLayoutPanel pnlDetayIcerik;
        private Krypton.Toolkit.KryptonPanel pnlDetayButonlar;
        private Krypton.Toolkit.KryptonButton btnKaydet;
        private Krypton.Toolkit.KryptonButton btnIptal;
        private Krypton.Toolkit.KryptonLabel lblDetayBaslik;
    }
}
