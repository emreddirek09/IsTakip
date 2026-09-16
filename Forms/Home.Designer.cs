namespace IsTakip
{
    partial class Home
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.anaSaydaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gelirİşlemleriToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.giderİşlemleriToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.raporlarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.iletişimToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.güToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.grpGider = new System.Windows.Forms.GroupBox();
            this.cmbGider = new System.Windows.Forms.ComboBox();
            this.btnGiderEkle = new System.Windows.Forms.Button();
            this.txtGiderAdi = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.grpGelir = new System.Windows.Forms.GroupBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.btnGelirEkle = new System.Windows.Forms.Button();
            this.txtGelirAdi = new System.Windows.Forms.TextBox();
            this.lblGelirAdı = new System.Windows.Forms.Label();
            this.menuStrip2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.grpGider.SuspendLayout();
            this.grpGelir.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Location = new System.Drawing.Point(0, 28);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1355, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuStrip2
            // 
            this.menuStrip2.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.anaSaydaToolStripMenuItem,
            this.gelirİşlemleriToolStripMenuItem,
            this.giderİşlemleriToolStripMenuItem,
            this.raporlarToolStripMenuItem,
            this.iletişimToolStripMenuItem,
            this.güToolStripMenuItem});
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(1355, 28);
            this.menuStrip2.TabIndex = 1;
            this.menuStrip2.Text = "menuStrip2";
            // 
            // anaSaydaToolStripMenuItem
            // 
            this.anaSaydaToolStripMenuItem.Name = "anaSaydaToolStripMenuItem";
            this.anaSaydaToolStripMenuItem.Size = new System.Drawing.Size(89, 24);
            this.anaSaydaToolStripMenuItem.Text = "Ana Sayfa";
            this.anaSaydaToolStripMenuItem.Click += new System.EventHandler(this.anaSaydaToolStripMenuItem_Click);
            // 
            // gelirİşlemleriToolStripMenuItem
            // 
            this.gelirİşlemleriToolStripMenuItem.Name = "gelirİşlemleriToolStripMenuItem";
            this.gelirİşlemleriToolStripMenuItem.Size = new System.Drawing.Size(114, 24);
            this.gelirİşlemleriToolStripMenuItem.Text = "Gelir İşlemleri";
            this.gelirİşlemleriToolStripMenuItem.Click += new System.EventHandler(this.gelirİşlemleriToolStripMenuItem_Click);
            // 
            // giderİşlemleriToolStripMenuItem
            // 
            this.giderİşlemleriToolStripMenuItem.Name = "giderİşlemleriToolStripMenuItem";
            this.giderİşlemleriToolStripMenuItem.Size = new System.Drawing.Size(119, 24);
            this.giderİşlemleriToolStripMenuItem.Text = "Gider İşlemleri";
            this.giderİşlemleriToolStripMenuItem.Click += new System.EventHandler(this.giderİşlemleriToolStripMenuItem_Click);
            // 
            // raporlarToolStripMenuItem
            // 
            this.raporlarToolStripMenuItem.Name = "raporlarToolStripMenuItem";
            this.raporlarToolStripMenuItem.Size = new System.Drawing.Size(80, 24);
            this.raporlarToolStripMenuItem.Text = "Raporlar";
            this.raporlarToolStripMenuItem.Click += new System.EventHandler(this.raporlarToolStripMenuItem_Click);
            // 
            // iletişimToolStripMenuItem
            // 
            this.iletişimToolStripMenuItem.Name = "iletişimToolStripMenuItem";
            this.iletişimToolStripMenuItem.Size = new System.Drawing.Size(71, 24);
            this.iletişimToolStripMenuItem.Text = "İletişim";
            // 
            // güToolStripMenuItem
            // 
            this.güToolStripMenuItem.Name = "güToolStripMenuItem";
            this.güToolStripMenuItem.Size = new System.Drawing.Size(106, 24);
            this.güToolStripMenuItem.Text = "Güvenli Çıkış";
            this.güToolStripMenuItem.Click += new System.EventHandler(this.güToolStripMenuItem_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.grpGider);
            this.groupBox1.Controls.Add(this.grpGelir);
            this.groupBox1.Location = new System.Drawing.Point(12, 55);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1113, 632);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            // 
            // grpGider
            // 
            this.grpGider.Controls.Add(this.cmbGider);
            this.grpGider.Controls.Add(this.btnGiderEkle);
            this.grpGider.Controls.Add(this.txtGiderAdi);
            this.grpGider.Controls.Add(this.label1);
            this.grpGider.Location = new System.Drawing.Point(22, 32);
            this.grpGider.Name = "grpGider";
            this.grpGider.Size = new System.Drawing.Size(323, 190);
            this.grpGider.TabIndex = 1;
            this.grpGider.TabStop = false;
            this.grpGider.Text = "Gider Ekle";
            // 
            // cmbGider
            // 
            this.cmbGider.FormattingEnabled = true;
            this.cmbGider.Location = new System.Drawing.Point(22, 139);
            this.cmbGider.Name = "cmbGider";
            this.cmbGider.Size = new System.Drawing.Size(185, 24);
            this.cmbGider.TabIndex = 3;
            // 
            // btnGiderEkle
            // 
            this.btnGiderEkle.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.btnGiderEkle.Font = new System.Drawing.Font("Wide Latin", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGiderEkle.ForeColor = System.Drawing.Color.Black;
            this.btnGiderEkle.Location = new System.Drawing.Point(226, 39);
            this.btnGiderEkle.Name = "btnGiderEkle";
            this.btnGiderEkle.Size = new System.Drawing.Size(91, 70);
            this.btnGiderEkle.TabIndex = 2;
            this.btnGiderEkle.Text = "Ekle";
            this.btnGiderEkle.UseVisualStyleBackColor = false;
            // 
            // txtGiderAdi
            // 
            this.txtGiderAdi.Location = new System.Drawing.Point(22, 87);
            this.txtGiderAdi.Name = "txtGiderAdi";
            this.txtGiderAdi.Size = new System.Drawing.Size(185, 22);
            this.txtGiderAdi.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Wide Latin", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(17, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(174, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "Gider Adı";
            // 
            // grpGelir
            // 
            this.grpGelir.Controls.Add(this.comboBox1);
            this.grpGelir.Controls.Add(this.btnGelirEkle);
            this.grpGelir.Controls.Add(this.txtGelirAdi);
            this.grpGelir.Controls.Add(this.lblGelirAdı);
            this.grpGelir.Location = new System.Drawing.Point(22, 32);
            this.grpGelir.Name = "grpGelir";
            this.grpGelir.Size = new System.Drawing.Size(323, 190);
            this.grpGelir.TabIndex = 0;
            this.grpGelir.TabStop = false;
            this.grpGelir.Text = "Gelir Ekle";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(22, 139);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(185, 24);
            this.comboBox1.TabIndex = 3;
            // 
            // btnGelirEkle
            // 
            this.btnGelirEkle.BackColor = System.Drawing.Color.Lime;
            this.btnGelirEkle.Font = new System.Drawing.Font("Wide Latin", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGelirEkle.ForeColor = System.Drawing.Color.Black;
            this.btnGelirEkle.Location = new System.Drawing.Point(226, 39);
            this.btnGelirEkle.Name = "btnGelirEkle";
            this.btnGelirEkle.Size = new System.Drawing.Size(91, 70);
            this.btnGelirEkle.TabIndex = 2;
            this.btnGelirEkle.Text = "Ekle";
            this.btnGelirEkle.UseVisualStyleBackColor = false;
            this.btnGelirEkle.Click += new System.EventHandler(this.btnGelirEkle_Click);
            // 
            // txtGelirAdi
            // 
            this.txtGelirAdi.Location = new System.Drawing.Point(22, 87);
            this.txtGelirAdi.Name = "txtGelirAdi";
            this.txtGelirAdi.Size = new System.Drawing.Size(185, 22);
            this.txtGelirAdi.TabIndex = 1;
            // 
            // lblGelirAdı
            // 
            this.lblGelirAdı.AutoSize = true;
            this.lblGelirAdı.Font = new System.Drawing.Font("Wide Latin", 12F);
            this.lblGelirAdı.Location = new System.Drawing.Point(17, 39);
            this.lblGelirAdı.Name = "lblGelirAdı";
            this.lblGelirAdı.Size = new System.Drawing.Size(165, 24);
            this.lblGelirAdı.TabIndex = 0;
            this.lblGelirAdı.Text = "Gelir Adı";
            // 
            // Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1355, 724);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.menuStrip2);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Home";
            this.Text = "Home";
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.grpGider.ResumeLayout(false);
            this.grpGider.PerformLayout();
            this.grpGelir.ResumeLayout(false);
            this.grpGelir.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem anaSaydaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gelirİşlemleriToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem giderİşlemleriToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem iletişimToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem güToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem raporlarToolStripMenuItem;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox grpGelir;
        private System.Windows.Forms.Button btnGelirEkle;
        private System.Windows.Forms.TextBox txtGelirAdi;
        private System.Windows.Forms.Label lblGelirAdı;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.GroupBox grpGider;
        private System.Windows.Forms.ComboBox cmbGider;
        private System.Windows.Forms.Button btnGiderEkle;
        private System.Windows.Forms.TextBox txtGiderAdi;
        private System.Windows.Forms.Label label1;
    }
}