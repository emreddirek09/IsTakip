namespace IsTakip.Forms
{
    partial class FormDilYonetimi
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
            pnlHeader = new Krypton.Toolkit.KryptonPanel();
            lblAlt = new Krypton.Toolkit.KryptonLabel();
            lblBaslik = new Krypton.Toolkit.KryptonLabel();
            pnlEdit = new Krypton.Toolkit.KryptonPanel();
            tblEdit = new TableLayoutPanel();
            lblKod = new Krypton.Toolkit.KryptonLabel();
            txtKod = new Krypton.Toolkit.KryptonTextBox();
            lblAd = new Krypton.Toolkit.KryptonLabel();
            txtAd = new Krypton.Toolkit.KryptonTextBox();
            btnKaydet = new Krypton.Toolkit.KryptonButton();
            btnVazgec = new Krypton.Toolkit.KryptonButton();
            pnlActions = new Krypton.Toolkit.KryptonPanel();
            btnYenile = new Krypton.Toolkit.KryptonButton();
            btnVarsayilan = new Krypton.Toolkit.KryptonButton();
            btnDurum = new Krypton.Toolkit.KryptonButton();
            btnSil = new Krypton.Toolkit.KryptonButton();
            pnlGrid = new Krypton.Toolkit.KryptonPanel();
            gridDiller = new Krypton.Toolkit.KryptonDataGridView();
            ((System.ComponentModel.ISupportInitialize)pnlHeader).BeginInit();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlEdit).BeginInit();
            pnlEdit.SuspendLayout();
            tblEdit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlActions).BeginInit();
            pnlActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlGrid).BeginInit();
            pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridDiller).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblAlt);
            pnlHeader.Controls.Add(lblBaslik);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1100, 78);
            pnlHeader.StateCommon.Color1 = Color.FromArgb(17, 24, 39);
            pnlHeader.StateCommon.Color2 = Color.FromArgb(17, 24, 39);
            pnlHeader.TabIndex = 0;
            // 
            // lblAlt
            // 
            lblAlt.Location = new Point(28, 47);
            lblAlt.Name = "lblAlt";
            lblAlt.Size = new Size(223, 20);
            lblAlt.StateCommon.ShortText.Color1 = Color.FromArgb(203, 213, 225);
            lblAlt.StateCommon.ShortText.Font = new Font("Segoe UI", 9F);
            lblAlt.TabIndex = 1;
            lblAlt.Values.Text = "Dil ekleyin, kodlarını ve adlarını yönetin";
            // 
            // lblBaslik
            // 
            lblBaslik.Location = new Point(26, 14);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(133, 32);
            lblBaslik.StateCommon.ShortText.Color1 = Color.White;
            lblBaslik.StateCommon.ShortText.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblBaslik.TabIndex = 0;
            lblBaslik.Values.Text = "Dil Yönetimi";
            // 
            // pnlEdit
            // 
            pnlEdit.Controls.Add(tblEdit);
            pnlEdit.Dock = DockStyle.Top;
            pnlEdit.Location = new Point(0, 78);
            pnlEdit.Name = "pnlEdit";
            pnlEdit.Size = new Size(1100, 84);
            pnlEdit.StateCommon.Color1 = Color.White;
            pnlEdit.StateCommon.Color2 = Color.White;
            pnlEdit.TabIndex = 1;
            // 
            // tblEdit
            // 
            tblEdit.ColumnCount = 6;
            tblEdit.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50F));
            tblEdit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tblEdit.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 45F));
            tblEdit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tblEdit.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            tblEdit.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tblEdit.Controls.Add(lblKod, 0, 0);
            tblEdit.Controls.Add(txtKod, 1, 0);
            tblEdit.Controls.Add(lblAd, 2, 0);
            tblEdit.Controls.Add(txtAd, 3, 0);
            tblEdit.Controls.Add(btnKaydet, 4, 0);
            tblEdit.Controls.Add(btnVazgec, 5, 0);
            tblEdit.Dock = DockStyle.Fill;
            tblEdit.Location = new Point(0, 0);
            tblEdit.Name = "tblEdit";
            tblEdit.Padding = new Padding(20, 22, 20, 22);
            tblEdit.RowCount = 1;
            tblEdit.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblEdit.Size = new Size(1100, 84);
            tblEdit.TabIndex = 0;
            // 
            // lblKod
            // 
            lblKod.Dock = DockStyle.Fill;
            lblKod.Location = new Point(23, 25);
            lblKod.Name = "lblKod";
            lblKod.Size = new Size(44, 34);
            lblKod.TabIndex = 0;
            lblKod.Values.Text = "Kod";
            // 
            // txtKod
            // 
            txtKod.CharacterCasing = CharacterCasing.Lower;
            txtKod.Dock = DockStyle.Fill;
            txtKod.Location = new Point(73, 25);
            txtKod.Name = "txtKod";
            txtKod.Size = new Size(280, 24);
            txtKod.StateCommon.Content.Font = new Font("Segoe UI", 9.5F);
            txtKod.TabIndex = 1;
            // 
            // lblAd
            // 
            lblAd.Dock = DockStyle.Fill;
            lblAd.Location = new Point(359, 25);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(39, 34);
            lblAd.TabIndex = 2;
            lblAd.Values.Text = "Ad";
            // 
            // txtAd
            // 
            txtAd.Dock = DockStyle.Fill;
            txtAd.Location = new Point(404, 25);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(423, 24);
            txtAd.StateCommon.Content.Font = new Font("Segoe UI", 9.5F);
            txtAd.TabIndex = 3;
            // 
            // btnKaydet
            // 
            btnKaydet.Dock = DockStyle.Fill;
            btnKaydet.Location = new Point(833, 25);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(134, 34);
            btnKaydet.StateCommon.Back.Color1 = Color.FromArgb(47, 107, 79);
            btnKaydet.StateCommon.Back.Color2 = Color.FromArgb(47, 107, 79);
            btnKaydet.StateCommon.Content.ShortText.Color1 = Color.White;
            btnKaydet.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnKaydet.StateTracking.Back.Color1 = Color.FromArgb(38, 89, 66);
            btnKaydet.StateTracking.Back.Color2 = Color.FromArgb(38, 89, 66);
            btnKaydet.StateTracking.Content.ShortText.Color1 = Color.White;
            btnKaydet.TabIndex = 4;
            btnKaydet.Values.DropDownArrowColor = Color.Empty;
            btnKaydet.Values.Text = "Ekle";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnVazgec
            // 
            btnVazgec.Dock = DockStyle.Fill;
            btnVazgec.Location = new Point(973, 25);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(104, 34);
            btnVazgec.StateCommon.Back.Color1 = Color.White;
            btnVazgec.StateCommon.Back.Color2 = Color.White;
            btnVazgec.StateCommon.Border.Color1 = Color.FromArgb(209, 213, 219);
            btnVazgec.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom | Krypton.Toolkit.PaletteDrawBorders.Left | Krypton.Toolkit.PaletteDrawBorders.Right;
            btnVazgec.StateCommon.Content.ShortText.Color1 = Color.FromArgb(31, 41, 55);
            btnVazgec.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 9.5F);
            btnVazgec.TabIndex = 5;
            btnVazgec.Values.DropDownArrowColor = Color.Empty;
            btnVazgec.Values.Text = "Vazgeç";
            btnVazgec.Click += btnVazgec_Click;
            // 
            // pnlActions
            // 
            pnlActions.Controls.Add(btnYenile);
            pnlActions.Controls.Add(btnVarsayilan);
            pnlActions.Controls.Add(btnDurum);
            pnlActions.Controls.Add(btnSil);
            pnlActions.Dock = DockStyle.Bottom;
            pnlActions.Location = new Point(0, 522);
            pnlActions.Name = "pnlActions";
            pnlActions.Size = new Size(1100, 58);
            pnlActions.StateCommon.Color1 = Color.White;
            pnlActions.StateCommon.Color2 = Color.White;
            pnlActions.TabIndex = 3;
            // 
            // btnYenile
            // 
            btnYenile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYenile.Location = new Point(994, 13);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(90, 32);
            btnYenile.StateCommon.Back.Color1 = Color.White;
            btnYenile.StateCommon.Back.Color2 = Color.White;
            btnYenile.StateCommon.Border.Color1 = Color.FromArgb(209, 213, 219);
            btnYenile.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom | Krypton.Toolkit.PaletteDrawBorders.Left | Krypton.Toolkit.PaletteDrawBorders.Right;
            btnYenile.StateCommon.Content.ShortText.Color1 = Color.FromArgb(31, 41, 55);
            btnYenile.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 9F);
            btnYenile.TabIndex = 3;
            btnYenile.Values.DropDownArrowColor = Color.Empty;
            btnYenile.Values.Text = "Yenile";
            btnYenile.Click += btnYenile_Click;
            // 
            // btnVarsayilan
            // 
            btnVarsayilan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnVarsayilan.Location = new Point(848, 13);
            btnVarsayilan.Name = "btnVarsayilan";
            btnVarsayilan.Size = new Size(140, 32);
            btnVarsayilan.StateCommon.Back.Color1 = Color.White;
            btnVarsayilan.StateCommon.Back.Color2 = Color.White;
            btnVarsayilan.StateCommon.Border.Color1 = Color.FromArgb(209, 213, 219);
            btnVarsayilan.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom | Krypton.Toolkit.PaletteDrawBorders.Left | Krypton.Toolkit.PaletteDrawBorders.Right;
            btnVarsayilan.StateCommon.Content.ShortText.Color1 = Color.FromArgb(31, 41, 55);
            btnVarsayilan.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 9F);
            btnVarsayilan.TabIndex = 2;
            btnVarsayilan.Values.DropDownArrowColor = Color.Empty;
            btnVarsayilan.Values.Text = "Varsayılan Yap";
            btnVarsayilan.Click += btnVarsayilan_Click;
            // 
            // btnDurum
            // 
            btnDurum.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDurum.Location = new Point(712, 13);
            btnDurum.Name = "btnDurum";
            btnDurum.Size = new Size(130, 32);
            btnDurum.StateCommon.Back.Color1 = Color.White;
            btnDurum.StateCommon.Back.Color2 = Color.White;
            btnDurum.StateCommon.Border.Color1 = Color.FromArgb(209, 213, 219);
            btnDurum.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom | Krypton.Toolkit.PaletteDrawBorders.Left | Krypton.Toolkit.PaletteDrawBorders.Right;
            btnDurum.StateCommon.Content.ShortText.Color1 = Color.FromArgb(31, 41, 55);
            btnDurum.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 9F);
            btnDurum.TabIndex = 1;
            btnDurum.Values.DropDownArrowColor = Color.Empty;
            btnDurum.Values.Text = "Aktif / Pasif";
            btnDurum.Click += btnDurum_Click;
            // 
            // btnSil
            // 
            btnSil.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSil.Location = new Point(596, 13);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(110, 32);
            btnSil.StateCommon.Back.Color1 = Color.White;
            btnSil.StateCommon.Back.Color2 = Color.White;
            btnSil.StateCommon.Border.Color1 = Color.FromArgb(209, 213, 219);
            btnSil.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom | Krypton.Toolkit.PaletteDrawBorders.Left | Krypton.Toolkit.PaletteDrawBorders.Right;
            btnSil.StateCommon.Content.ShortText.Color1 = Color.FromArgb(179, 38, 30);
            btnSil.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 9F);
            btnSil.TabIndex = 0;
            btnSil.Values.DropDownArrowColor = Color.Empty;
            btnSil.Values.Text = "Kaldır";
            btnSil.Click += btnSil_Click;
            // 
            // pnlGrid
            // 
            pnlGrid.Controls.Add(gridDiller);
            pnlGrid.Dock = DockStyle.Fill;
            pnlGrid.Location = new Point(0, 162);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Padding = new Padding(20, 6, 20, 6);
            pnlGrid.Size = new Size(1100, 360);
            pnlGrid.StateCommon.Color1 = Color.White;
            pnlGrid.StateCommon.Color2 = Color.White;
            pnlGrid.TabIndex = 2;
            // 
            // gridDiller
            // 
            gridDiller.AllowUserToAddRows = false;
            gridDiller.AllowUserToDeleteRows = false;
            gridDiller.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridDiller.BorderStyle = BorderStyle.None;
            gridDiller.ColumnHeadersHeight = 34;
            gridDiller.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gridDiller.Dock = DockStyle.Fill;
            gridDiller.Location = new Point(20, 6);
            gridDiller.MultiSelect = false;
            gridDiller.Name = "gridDiller";
            gridDiller.ReadOnly = true;
            gridDiller.RowHeadersVisible = false;
            gridDiller.RowTemplate.Height = 30;
            gridDiller.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridDiller.Size = new Size(1060, 348);
            gridDiller.TabIndex = 0;
            gridDiller.SelectionChanged += gridDiller_SelectionChanged;
            // 
            // FormDilYonetimi
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1100, 580);
            Controls.Add(pnlGrid);
            Controls.Add(pnlActions);
            Controls.Add(pnlEdit);
            Controls.Add(pnlHeader);
            Name = "FormDilYonetimi";
            Text = "Dil Yönetimi";
            Load += FormDilYonetimi_Load;
            ((System.ComponentModel.ISupportInitialize)pnlHeader).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pnlEdit).EndInit();
            pnlEdit.ResumeLayout(false);
            tblEdit.ResumeLayout(false);
            tblEdit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pnlActions).EndInit();
            pnlActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pnlGrid).EndInit();
            pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridDiller).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Krypton.Toolkit.KryptonPanel pnlHeader;
        private Krypton.Toolkit.KryptonLabel lblBaslik;
        private Krypton.Toolkit.KryptonLabel lblAlt;
        private Krypton.Toolkit.KryptonPanel pnlEdit;
        private TableLayoutPanel tblEdit;
        private Krypton.Toolkit.KryptonLabel lblKod;
        private Krypton.Toolkit.KryptonTextBox txtKod;
        private Krypton.Toolkit.KryptonLabel lblAd;
        private Krypton.Toolkit.KryptonTextBox txtAd;
        private Krypton.Toolkit.KryptonButton btnKaydet;
        private Krypton.Toolkit.KryptonButton btnVazgec;
        private Krypton.Toolkit.KryptonPanel pnlActions;
        private Krypton.Toolkit.KryptonButton btnSil;
        private Krypton.Toolkit.KryptonButton btnDurum;
        private Krypton.Toolkit.KryptonButton btnVarsayilan;
        private Krypton.Toolkit.KryptonButton btnYenile;
        private Krypton.Toolkit.KryptonPanel pnlGrid;
        private Krypton.Toolkit.KryptonDataGridView gridDiller;
    }
}
