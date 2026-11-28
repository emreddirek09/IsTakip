namespace IsTakip.Forms
{
    partial class FormSistemKontrol
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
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
            this.pnlHeader = new Krypton.Toolkit.KryptonPanel();
            this.lblBaslik = new Krypton.Toolkit.KryptonLabel();
            this.lblAlt = new Krypton.Toolkit.KryptonLabel();
            this.lblSonKontrol = new Krypton.Toolkit.KryptonLabel();
            this.pnlToolbar = new Krypton.Toolkit.KryptonPanel();
            this.btnKontrolleriBaslat = new Krypton.Toolkit.KryptonButton();
            this.btnRaporuYenile = new Krypton.Toolkit.KryptonButton();
            this.lblOzet = new Krypton.Toolkit.KryptonLabel();
            this.lblDurum = new Krypton.Toolkit.KryptonLabel();
            this.pnlDurumStrip = new Krypton.Toolkit.KryptonPanel();
            this.pnlDetay = new Krypton.Toolkit.KryptonPanel();
            this.lblDetayBaslik = new Krypton.Toolkit.KryptonLabel();
            this.txtDetay = new Krypton.Toolkit.KryptonTextBox();
            this.lblDetayIpucu = new Krypton.Toolkit.KryptonLabel();
            this.pnlGrid = new Krypton.Toolkit.KryptonPanel();
            this.kryptonDataGridView1 = new Krypton.Toolkit.KryptonDataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.pnlHeader)).BeginInit();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlToolbar)).BeginInit();
            this.pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlDurumStrip)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlDetay)).BeginInit();
            this.pnlDetay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlGrid)).BeginInit();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonDataGridView1)).BeginInit();
            this.SuspendLayout();
            //
            // pnlHeader
            //
            this.pnlHeader.Controls.Add(this.lblSonKontrol);
            this.pnlHeader.Controls.Add(this.lblAlt);
            this.pnlHeader.Controls.Add(this.lblBaslik);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1100, 92);
            this.pnlHeader.StateCommon.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnlHeader.StateCommon.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnlHeader.TabIndex = 0;
            //
            // lblBaslik
            //
            this.lblBaslik.Location = new System.Drawing.Point(26, 18);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(360, 30);
            this.lblBaslik.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblBaslik.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Values.Text = "Sistem Kontrol Merkezi";
            //
            // lblAlt
            //
            this.lblAlt.Location = new System.Drawing.Point(28, 55);
            this.lblAlt.Name = "lblAlt";
            this.lblAlt.Size = new System.Drawing.Size(420, 20);
            this.lblAlt.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblAlt.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAlt.TabIndex = 1;
            this.lblAlt.Values.Text = "Veritabanı, servis ve uygulama sağlığı — canlı kontrol";
            //
            // lblSonKontrol
            //
            this.lblSonKontrol.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSonKontrol.Location = new System.Drawing.Point(790, 36);
            this.lblSonKontrol.Name = "lblSonKontrol";
            this.lblSonKontrol.Size = new System.Drawing.Size(286, 20);
            this.lblSonKontrol.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSonKontrol.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSonKontrol.TabIndex = 2;
            this.lblSonKontrol.Values.Text = "Son kontrol: —";
            //
            // pnlToolbar
            //
            this.pnlToolbar.Controls.Add(this.lblDurum);
            this.pnlToolbar.Controls.Add(this.lblOzet);
            this.pnlToolbar.Controls.Add(this.btnRaporuYenile);
            this.pnlToolbar.Controls.Add(this.btnKontrolleriBaslat);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(0, 92);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(1100, 66);
            this.pnlToolbar.StateCommon.Color1 = System.Drawing.Color.White;
            this.pnlToolbar.StateCommon.Color2 = System.Drawing.Color.White;
            this.pnlToolbar.TabIndex = 1;
            //
            // btnKontrolleriBaslat
            //
            this.btnKontrolleriBaslat.Location = new System.Drawing.Point(26, 16);
            this.btnKontrolleriBaslat.Name = "btnKontrolleriBaslat";
            this.btnKontrolleriBaslat.Size = new System.Drawing.Size(186, 34);
            this.btnKontrolleriBaslat.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(107)))), ((int)(((byte)(79)))));
            this.btnKontrolleriBaslat.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(107)))), ((int)(((byte)(79)))));
            this.btnKontrolleriBaslat.StateCommon.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(107)))), ((int)(((byte)(79)))));
            this.btnKontrolleriBaslat.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.All;
            this.btnKontrolleriBaslat.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnKontrolleriBaslat.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKontrolleriBaslat.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(89)))), ((int)(((byte)(66)))));
            this.btnKontrolleriBaslat.StateTracking.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(89)))), ((int)(((byte)(66)))));
            this.btnKontrolleriBaslat.StateTracking.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnKontrolleriBaslat.TabIndex = 0;
            this.btnKontrolleriBaslat.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnKontrolleriBaslat.Values.Text = "▶  Kontrolleri Başlat";
            this.btnKontrolleriBaslat.Click += new System.EventHandler(this.btnKontrolleriBaslat_Click);
            //
            // btnRaporuYenile
            //
            this.btnRaporuYenile.Location = new System.Drawing.Point(222, 16);
            this.btnRaporuYenile.Name = "btnRaporuYenile";
            this.btnRaporuYenile.Size = new System.Drawing.Size(150, 34);
            this.btnRaporuYenile.StateCommon.Back.Color1 = System.Drawing.Color.White;
            this.btnRaporuYenile.StateCommon.Back.Color2 = System.Drawing.Color.White;
            this.btnRaporuYenile.StateCommon.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnRaporuYenile.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.All;
            this.btnRaporuYenile.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnRaporuYenile.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnRaporuYenile.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnRaporuYenile.StateTracking.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnRaporuYenile.TabIndex = 1;
            this.btnRaporuYenile.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnRaporuYenile.Values.Text = "⟳  Raporu Yenile";
            this.btnRaporuYenile.Click += new System.EventHandler(this.btnRaporuYenile_Click);
            //
            // lblOzet
            //
            this.lblOzet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblOzet.Location = new System.Drawing.Point(560, 24);
            this.lblOzet.Name = "lblOzet";
            this.lblOzet.Size = new System.Drawing.Size(320, 20);
            this.lblOzet.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblOzet.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblOzet.TabIndex = 2;
            this.lblOzet.Values.Text = "Kontroller bekleniyor...";
            //
            // lblDurum
            //
            this.lblDurum.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDurum.Location = new System.Drawing.Point(910, 24);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(164, 20);
            this.lblDurum.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblDurum.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDurum.TabIndex = 3;
            this.lblDurum.Values.Text = "—";
            //
            // pnlDurumStrip
            //
            this.pnlDurumStrip.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlDurumStrip.Location = new System.Drawing.Point(0, 158);
            this.pnlDurumStrip.Name = "pnlDurumStrip";
            this.pnlDurumStrip.Size = new System.Drawing.Size(6, 602);
            this.pnlDurumStrip.StateCommon.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.pnlDurumStrip.StateCommon.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.pnlDurumStrip.TabIndex = 2;
            //
            // pnlDetay
            //
            this.pnlDetay.Controls.Add(this.txtDetay);
            this.pnlDetay.Controls.Add(this.lblDetayIpucu);
            this.pnlDetay.Controls.Add(this.lblDetayBaslik);
            this.pnlDetay.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlDetay.Location = new System.Drawing.Point(740, 158);
            this.pnlDetay.Name = "pnlDetay";
            this.pnlDetay.Padding = new System.Windows.Forms.Padding(18, 14, 18, 16);
            this.pnlDetay.Size = new System.Drawing.Size(360, 602);
            this.pnlDetay.StateCommon.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlDetay.StateCommon.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlDetay.TabIndex = 3;
            //
            // lblDetayBaslik
            //
            this.lblDetayBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDetayBaslik.Location = new System.Drawing.Point(18, 14);
            this.lblDetayBaslik.Name = "lblDetayBaslik";
            this.lblDetayBaslik.Size = new System.Drawing.Size(324, 24);
            this.lblDetayBaslik.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblDetayBaslik.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDetayBaslik.TabIndex = 0;
            this.lblDetayBaslik.Values.Text = "Kontrol Detayı";
            //
            // lblDetayIpucu
            //
            this.lblDetayIpucu.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblDetayIpucu.Location = new System.Drawing.Point(18, 562);
            this.lblDetayIpucu.Name = "lblDetayIpucu";
            this.lblDetayIpucu.Size = new System.Drawing.Size(324, 24);
            this.lblDetayIpucu.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblDetayIpucu.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDetayIpucu.TabIndex = 1;
            this.lblDetayIpucu.Values.Text = "Hata ayıklamak için satırı seçin; ayrıntı burada görünür.";
            //
            // txtDetay
            //
            this.txtDetay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDetay.Location = new System.Drawing.Point(18, 38);
            this.txtDetay.Multiline = true;
            this.txtDetay.Name = "txtDetay";
            this.txtDetay.ReadOnly = true;
            this.txtDetay.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtDetay.Size = new System.Drawing.Size(324, 524);
            this.txtDetay.StateCommon.Back.Color1 = System.Drawing.Color.White;
            this.txtDetay.StateCommon.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.txtDetay.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.All;
            this.txtDetay.StateCommon.Content.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.txtDetay.StateCommon.Content.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtDetay.StateCommon.Content.Padding = new System.Windows.Forms.Padding(8);
            this.txtDetay.TabIndex = 2;
            this.txtDetay.WordWrap = true;
            //
            // pnlGrid
            //
            this.pnlGrid.Controls.Add(this.kryptonDataGridView1);
            this.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrid.Location = new System.Drawing.Point(6, 158);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Padding = new System.Windows.Forms.Padding(20, 12, 12, 16);
            this.pnlGrid.Size = new System.Drawing.Size(734, 602);
            this.pnlGrid.StateCommon.Color1 = System.Drawing.Color.White;
            this.pnlGrid.StateCommon.Color2 = System.Drawing.Color.White;
            this.pnlGrid.TabIndex = 4;
            //
            // kryptonDataGridView1
            //
            this.kryptonDataGridView1.AllowUserToAddRows = false;
            this.kryptonDataGridView1.AllowUserToDeleteRows = false;
            this.kryptonDataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.kryptonDataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.kryptonDataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.kryptonDataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonDataGridView1.Location = new System.Drawing.Point(20, 12);
            this.kryptonDataGridView1.MultiSelect = false;
            this.kryptonDataGridView1.Name = "kryptonDataGridView1";
            this.kryptonDataGridView1.ReadOnly = true;
            this.kryptonDataGridView1.RowHeadersVisible = false;
            this.kryptonDataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.kryptonDataGridView1.Size = new System.Drawing.Size(702, 574);
            this.kryptonDataGridView1.TabIndex = 0;
            //
            // FormSistemKontrol
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 760);
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.pnlDetay);
            this.Controls.Add(this.pnlDurumStrip);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.pnlHeader);
            this.Name = "FormSistemKontrol";
            this.Text = "Sistem Kontrol Merkezi";
            this.Load += new System.EventHandler(this.FormSistemKontrol_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pnlHeader)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlToolbar)).EndInit();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlDurumStrip)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlDetay)).EndInit();
            this.pnlDetay.ResumeLayout(false);
            this.pnlDetay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlGrid)).EndInit();
            this.pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonDataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Krypton.Toolkit.KryptonPanel pnlHeader;
        private Krypton.Toolkit.KryptonLabel lblBaslik;
        private Krypton.Toolkit.KryptonLabel lblAlt;
        private Krypton.Toolkit.KryptonLabel lblSonKontrol;
        private Krypton.Toolkit.KryptonPanel pnlToolbar;
        private Krypton.Toolkit.KryptonButton btnKontrolleriBaslat;
        private Krypton.Toolkit.KryptonButton btnRaporuYenile;
        private Krypton.Toolkit.KryptonLabel lblOzet;
        private Krypton.Toolkit.KryptonLabel lblDurum;
        private Krypton.Toolkit.KryptonPanel pnlDurumStrip;
        private Krypton.Toolkit.KryptonPanel pnlDetay;
        private Krypton.Toolkit.KryptonLabel lblDetayBaslik;
        private Krypton.Toolkit.KryptonTextBox txtDetay;
        private Krypton.Toolkit.KryptonLabel lblDetayIpucu;
        private Krypton.Toolkit.KryptonPanel pnlGrid;
        private Krypton.Toolkit.KryptonDataGridView kryptonDataGridView1;
    }
}
