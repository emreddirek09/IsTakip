namespace IsTakip
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            rootPanel = new Krypton.Toolkit.KryptonPanel();
            rightPanel = new Krypton.Toolkit.KryptonPanel();
            centerTable = new TableLayoutPanel();
            pnlForm = new Panel();
            btnTogglePassword = new Krypton.Toolkit.KryptonButton();
            txtKullaniciAdi = new Krypton.Toolkit.KryptonTextBox();
            kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            lblFootnote = new Label();
            btnLogout = new Krypton.Toolkit.KryptonButton();
            footRule = new Panel();
            btnGirisYap = new Krypton.Toolkit.KryptonButton();
            pnlAlert = new Krypton.Toolkit.KryptonPanel();
            lblAlert = new Krypton.Toolkit.KryptonLabel();
            btnDEL = new Krypton.Toolkit.KryptonButton();
            button2 = new Krypton.Toolkit.KryptonButton();
            btnOK = new Krypton.Toolkit.KryptonButton();
            btnNum9 = new Krypton.Toolkit.KryptonButton();
            btnNum8 = new Krypton.Toolkit.KryptonButton();
            btnNum7 = new Krypton.Toolkit.KryptonButton();
            btnNum6 = new Krypton.Toolkit.KryptonButton();
            btnNum5 = new Krypton.Toolkit.KryptonButton();
            btnNum4 = new Krypton.Toolkit.KryptonButton();
            btnNum3 = new Krypton.Toolkit.KryptonButton();
            btnNum2 = new Krypton.Toolkit.KryptonButton();
            btnNum1 = new Krypton.Toolkit.KryptonButton();
            txtNum = new Krypton.Toolkit.KryptonTextBox();
            lblPinHint = new Krypton.Toolkit.KryptonLabel();
            lblPinCaption = new Krypton.Toolkit.KryptonLabel();
            lblFormSub = new Krypton.Toolkit.KryptonLabel();
            lblFormTitle = new Krypton.Toolkit.KryptonLabel();
            brandPanel = new Krypton.Toolkit.KryptonPanel();
            kryptonPictureBox1 = new Krypton.Toolkit.KryptonPictureBox();
            lblFootVersion = new Krypton.Toolkit.KryptonLabel();
            lblFootSep2 = new Panel();
            lblFootServer = new Krypton.Toolkit.KryptonLabel();
            lblFootSep1 = new Panel();
            lblStatus = new Krypton.Toolkit.KryptonLabel();
            lblStatusDot = new Krypton.Toolkit.KryptonLabel();
            brandFootRule = new Panel();
            lblFact3 = new Krypton.Toolkit.KryptonLabel();
            lblFact2 = new Krypton.Toolkit.KryptonLabel();
            lblFact1 = new Krypton.Toolkit.KryptonLabel();
            heroRule = new Panel();
            lblHeroText = new Krypton.Toolkit.KryptonLabel();
            lblHero2 = new Krypton.Toolkit.KryptonLabel();
            lblHero1 = new Krypton.Toolkit.KryptonLabel();
            lblBrandSub = new Krypton.Toolkit.KryptonLabel();
            ((System.ComponentModel.ISupportInitialize)rootPanel).BeginInit();
            rootPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)rightPanel).BeginInit();
            rightPanel.SuspendLayout();
            centerTable.SuspendLayout();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlAlert).BeginInit();
            pnlAlert.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)brandPanel).BeginInit();
            brandPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonPictureBox1).BeginInit();
            SuspendLayout();
            // 
            // rootPanel
            // 
            rootPanel.Controls.Add(rightPanel);
            rootPanel.Controls.Add(brandPanel);
            rootPanel.Dock = DockStyle.Fill;
            rootPanel.Location = new Point(0, 0);
            rootPanel.Name = "rootPanel";
            rootPanel.Size = new Size(1280, 760);
            rootPanel.StateCommon.Color1 = Color.FromArgb(255, 255, 255);
            rootPanel.StateCommon.Color2 = Color.FromArgb(255, 255, 255);
            rootPanel.TabIndex = 0;
            // 
            // rightPanel
            // 
            rightPanel.Controls.Add(centerTable);
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Location = new Point(520, 0);
            rightPanel.Name = "rightPanel";
            rightPanel.Size = new Size(760, 760);
            rightPanel.StateCommon.Color1 = Color.FromArgb(255, 255, 255);
            rightPanel.StateCommon.Color2 = Color.FromArgb(255, 255, 255);
            rightPanel.TabIndex = 1;
            // 
            // centerTable
            // 
            centerTable.ColumnCount = 1;
            centerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            centerTable.Controls.Add(pnlForm, 0, 0);
            centerTable.Dock = DockStyle.Fill;
            centerTable.Location = new Point(0, 0);
            centerTable.Name = "centerTable";
            centerTable.RowCount = 1;
            centerTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            centerTable.Size = new Size(760, 760);
            centerTable.TabIndex = 0;
            // 
            // pnlForm
            // 
            pnlForm.Anchor = AnchorStyles.None;
            pnlForm.BackColor = Color.FromArgb(255, 255, 255);
            pnlForm.Controls.Add(btnTogglePassword);
            pnlForm.Controls.Add(txtKullaniciAdi);
            pnlForm.Controls.Add(kryptonLabel1);
            pnlForm.Controls.Add(lblFootnote);
            pnlForm.Controls.Add(btnLogout);
            pnlForm.Controls.Add(footRule);
            pnlForm.Controls.Add(btnGirisYap);
            pnlForm.Controls.Add(pnlAlert);
            pnlForm.Controls.Add(btnDEL);
            pnlForm.Controls.Add(button2);
            pnlForm.Controls.Add(btnOK);
            pnlForm.Controls.Add(btnNum9);
            pnlForm.Controls.Add(btnNum8);
            pnlForm.Controls.Add(btnNum7);
            pnlForm.Controls.Add(btnNum6);
            pnlForm.Controls.Add(btnNum5);
            pnlForm.Controls.Add(btnNum4);
            pnlForm.Controls.Add(btnNum3);
            pnlForm.Controls.Add(btnNum2);
            pnlForm.Controls.Add(btnNum1);
            pnlForm.Controls.Add(txtNum);
            pnlForm.Controls.Add(lblPinHint);
            pnlForm.Controls.Add(lblPinCaption);
            pnlForm.Controls.Add(lblFormSub);
            pnlForm.Controls.Add(lblFormTitle);
            pnlForm.Location = new Point(194, 40);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(372, 680);
            pnlForm.TabIndex = 0;
            // 
            // btnTogglePassword
            // 
            btnTogglePassword.Location = new Point(333, 200);
            btnTogglePassword.Name = "btnTogglePassword";
            btnTogglePassword.Size = new Size(35, 35);
            btnTogglePassword.TabIndex = 50;
            btnTogglePassword.Values.DropDownArrowColor = Color.Empty;
            btnTogglePassword.Values.Text = "🙈";
             
            btnTogglePassword.StateCommon.Content.Padding = new Padding(0);
            btnTogglePassword.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            btnTogglePassword.StateCommon.Content.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
             
            btnTogglePassword.StateCommon.Content.ShortText.Font = new Font("Segoe UI Emoji", 10F, FontStyle.Regular);
             

            btnTogglePassword.StateNormal.Back.Color1 = Color.Transparent;
            btnTogglePassword.StateNormal.Back.Color2 = Color.Transparent;
            btnTogglePassword.StateNormal.Border.Color1 = Color.Transparent;
            btnTogglePassword.StateNormal.Border.Color2 = Color.Transparent;
            btnTogglePassword.StateNormal.Border.Width = 0;
            btnTogglePassword.StateNormal.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
             btnTogglePassword.StateCommon.Back.Color1 = Color.Transparent;
            btnTogglePassword.StateCommon.Back.Color2 = Color.Transparent;
            btnTogglePassword.StateCommon.Border.Color1 = Color.Transparent;
            btnTogglePassword.StateCommon.Border.Color2 = Color.Transparent;
            btnTogglePassword.StateCommon.Border.Width = 0;
            btnTogglePassword.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;


            btnTogglePassword.Click += btnTogglePassword_Click;
 
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(0, 110);
            txtKullaniciAdi.MaxLength = 50;
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(368, 45);
            txtKullaniciAdi.StateCommon.Back.Color1 = Color.FromArgb(248, 250, 252);
            txtKullaniciAdi.StateCommon.Border.Color1 = Color.FromArgb(203, 213, 225);
            txtKullaniciAdi.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom | Krypton.Toolkit.PaletteDrawBorders.Left | Krypton.Toolkit.PaletteDrawBorders.Right;
            txtKullaniciAdi.StateCommon.Border.Rounding = 8F;
            txtKullaniciAdi.StateCommon.Border.Width = 1;
            txtKullaniciAdi.StateCommon.Content.Color1 = Color.FromArgb(15, 23, 42);
            txtKullaniciAdi.StateCommon.Content.Font = new Font("Segoe UI", 18F);
            txtKullaniciAdi.StateCommon.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            txtKullaniciAdi.StateNormal.Back.Color1 = Color.FromArgb(255, 255, 255);
            txtKullaniciAdi.StateNormal.Border.Color1 = Color.FromArgb(34, 197, 94);
            txtKullaniciAdi.TabIndex = 25;
            txtKullaniciAdi.KeyDown += txtKullaniciAdi_KeyDown;
            // 
            // kryptonLabel1
            // 
            kryptonLabel1.AutoSize = false;
            kryptonLabel1.Location = new Point(0, 84);
            kryptonLabel1.Name = "kryptonLabel1";
            kryptonLabel1.Size = new Size(182, 20);
            kryptonLabel1.StateCommon.ShortText.Color1 = Color.FromArgb(51, 65, 85);
            kryptonLabel1.StateCommon.ShortText.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            kryptonLabel1.TabIndex = 24;
            kryptonLabel1.Values.Text = "Kullanıcı Adı";
            // 
            // lblFootnote
            // 
            lblFootnote.Font = new Font("Segoe UI", 8F);
            lblFootnote.ForeColor = Color.FromArgb(148, 163, 184);
            lblFootnote.Location = new Point(160, 645);
            lblFootnote.Name = "lblFootnote";
            lblFootnote.Size = new Size(212, 18);
            lblFootnote.TabIndex = 23;
            lblFootnote.Text = "Yardım için yöneticinize başvurun";
            lblFootnote.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(0, 640);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(120, 30);
            btnLogout.StateCommon.Back.Color1 = Color.FromArgb(255, 255, 255);
            btnLogout.StateCommon.Back.Color2 = Color.FromArgb(255, 255, 255);
            btnLogout.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            btnLogout.StateCommon.Content.ShortText.Color1 = Color.FromArgb(100, 116, 139);
            btnLogout.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 9F);
            btnLogout.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            btnLogout.StateTracking.Back.Color1 = Color.FromArgb(248, 250, 252);
            btnLogout.StateTracking.Back.Color2 = Color.FromArgb(248, 250, 252);
            btnLogout.TabIndex = 22;
            btnLogout.Values.DropDownArrowColor = Color.Empty;
            btnLogout.Values.Text = "Çıkış";
            btnLogout.Click += btnLogout_Click;
            // 
            // footRule
            // 
            footRule.BackColor = Color.FromArgb(226, 232, 240);
            footRule.Location = new Point(0, 632);
            footRule.Name = "footRule";
            footRule.Size = new Size(372, 1);
            footRule.TabIndex = 21;
            // 
            // btnGirisYap
            // 
            btnGirisYap.Location = new Point(0, 576);
            btnGirisYap.Name = "btnGirisYap";
            btnGirisYap.Size = new Size(372, 48);
            btnGirisYap.StateCommon.Back.Color1 = Color.FromArgb(34, 197, 94);
            btnGirisYap.StateCommon.Back.Color2 = Color.FromArgb(34, 197, 94);
            btnGirisYap.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            btnGirisYap.StateCommon.Content.ShortText.Color1 = Color.FromArgb(6, 36, 15);
            btnGirisYap.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnGirisYap.StatePressed.Back.Color1 = Color.FromArgb(21, 128, 61);
            btnGirisYap.StatePressed.Back.Color2 = Color.FromArgb(21, 128, 61);
            btnGirisYap.StateTracking.Back.Color1 = Color.FromArgb(22, 163, 74);
            btnGirisYap.StateTracking.Back.Color2 = Color.FromArgb(22, 163, 74);
            btnGirisYap.TabIndex = 20;
            btnGirisYap.Values.DropDownArrowColor = Color.Empty;
            btnGirisYap.Values.Text = "Giriş yap";
            btnGirisYap.Click += btnGirisYap_Click;
            // 
            // pnlAlert
            // 
            pnlAlert.Controls.Add(lblAlert);
            pnlAlert.Location = new Point(0, 522);
            pnlAlert.Name = "pnlAlert";
            pnlAlert.Size = new Size(372, 40);
            pnlAlert.StateCommon.Color1 = Color.FromArgb(253, 236, 235);
            pnlAlert.StateCommon.Color2 = Color.FromArgb(253, 236, 235);
            pnlAlert.TabIndex = 19;
            pnlAlert.Visible = false;
            // 
            // lblAlert
            // 
            lblAlert.AutoSize = false;
            lblAlert.Location = new Point(12, 0);
            lblAlert.Name = "lblAlert";
            lblAlert.Size = new Size(348, 40);
            lblAlert.StateCommon.ShortText.Color1 = Color.FromArgb(185, 28, 28);
            lblAlert.StateCommon.ShortText.Font = new Font("Segoe UI", 8.75F);
            lblAlert.TabIndex = 0;
            lblAlert.Values.Text = "Şifre hatalı. Kalan deneme: 3";
            // 
            // btnDEL
            // 
            btnDEL.Location = new Point(254, 455);
            btnDEL.Name = "btnDEL";
            btnDEL.Size = new Size(118, 54);
            btnDEL.StateCommon.Back.Color1 = Color.FromArgb(255, 255, 255);
            btnDEL.StateCommon.Back.Color2 = Color.FromArgb(255, 255, 255);
            btnDEL.StateCommon.Border.Color1 = Color.FromArgb(203, 213, 225);
            btnDEL.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom | Krypton.Toolkit.PaletteDrawBorders.Left | Krypton.Toolkit.PaletteDrawBorders.Right;
            btnDEL.StateCommon.Border.Rounding = 8F;
            btnDEL.StateCommon.Border.Width = 1;
            btnDEL.StateCommon.Content.ShortText.Color1 = Color.FromArgb(100, 116, 139);
            btnDEL.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            btnDEL.StatePressed.Back.Color1 = Color.FromArgb(238, 242, 247);
            btnDEL.StatePressed.Back.Color2 = Color.FromArgb(238, 242, 247);
            btnDEL.StateTracking.Back.Color1 = Color.FromArgb(248, 250, 252);
            btnDEL.StateTracking.Back.Color2 = Color.FromArgb(248, 250, 252);
            btnDEL.TabIndex = 18;
            btnDEL.Values.DropDownArrowColor = Color.Empty;
            btnDEL.Values.Text = "SİL";
            btnDEL.Click += btnDEL_Click;
            // 
            // button2
            // 
            button2.Location = new Point(127, 455);
            button2.Name = "button2";
            button2.Size = new Size(118, 54);
            button2.StateCommon.Back.Color1 = Color.FromArgb(255, 255, 255);
            button2.StateCommon.Back.Color2 = Color.FromArgb(255, 255, 255);
            button2.StateCommon.Border.Color1 = Color.FromArgb(203, 213, 225);
            button2.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom | Krypton.Toolkit.PaletteDrawBorders.Left | Krypton.Toolkit.PaletteDrawBorders.Right;
            button2.StateCommon.Border.Rounding = 8F;
            button2.StateCommon.Border.Width = 1;
            button2.StateCommon.Content.ShortText.Color1 = Color.FromArgb(15, 23, 42);
            button2.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 13.5F);
            button2.StatePressed.Back.Color1 = Color.FromArgb(238, 242, 247);
            button2.StatePressed.Back.Color2 = Color.FromArgb(238, 242, 247);
            button2.StateTracking.Back.Color1 = Color.FromArgb(248, 250, 252);
            button2.StateTracking.Back.Color2 = Color.FromArgb(248, 250, 252);
            button2.TabIndex = 17;
            button2.Values.DropDownArrowColor = Color.Empty;
            button2.Values.Text = "0";
            button2.Click += btnGirisYapNumber_Click;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(0, 455);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(118, 54);
            btnOK.StateCommon.Back.Color1 = Color.FromArgb(255, 255, 255);
            btnOK.StateCommon.Back.Color2 = Color.FromArgb(255, 255, 255);
            btnOK.StateCommon.Border.Color1 = Color.FromArgb(203, 213, 225);
            btnOK.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom | Krypton.Toolkit.PaletteDrawBorders.Left | Krypton.Toolkit.PaletteDrawBorders.Right;
            btnOK.StateCommon.Border.Rounding = 8F;
            btnOK.StateCommon.Border.Width = 1;
            btnOK.StateCommon.Content.ShortText.Color1 = Color.FromArgb(100, 116, 139);
            btnOK.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            btnOK.StatePressed.Back.Color1 = Color.FromArgb(238, 242, 247);
            btnOK.StatePressed.Back.Color2 = Color.FromArgb(238, 242, 247);
            btnOK.StateTracking.Back.Color1 = Color.FromArgb(248, 250, 252);
            btnOK.StateTracking.Back.Color2 = Color.FromArgb(248, 250, 252);
            btnOK.TabIndex = 16;
            btnOK.Values.DropDownArrowColor = Color.Empty;
            btnOK.Values.Text = "TEMİZLE";
            btnOK.Click += btnOK_Click;
            // 
            // btnNum9
            // 
            btnNum9.Location = new Point(254, 392);
            btnNum9.Name = "btnNum9";
            btnNum9.Size = new Size(118, 54);
            btnNum9.StateCommon.Back.Color1 = Color.FromArgb(255, 255, 255);
            btnNum9.StateCommon.Back.Color2 = Color.FromArgb(255, 255, 255);
            btnNum9.StateCommon.Border.Color1 = Color.FromArgb(203, 213, 225);
            btnNum9.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom | Krypton.Toolkit.PaletteDrawBorders.Left | Krypton.Toolkit.PaletteDrawBorders.Right;
            btnNum9.StateCommon.Border.Rounding = 8F;
            btnNum9.StateCommon.Border.Width = 1;
            btnNum9.StateCommon.Content.ShortText.Color1 = Color.FromArgb(15, 23, 42);
            btnNum9.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 13.5F);
            btnNum9.StatePressed.Back.Color1 = Color.FromArgb(238, 242, 247);
            btnNum9.StatePressed.Back.Color2 = Color.FromArgb(238, 242, 247);
            btnNum9.StateTracking.Back.Color1 = Color.FromArgb(248, 250, 252);
            btnNum9.StateTracking.Back.Color2 = Color.FromArgb(248, 250, 252);
            btnNum9.TabIndex = 15;
            btnNum9.Values.DropDownArrowColor = Color.Empty;
            btnNum9.Values.Text = "9";
            btnNum9.Click += btnGirisYapNumber_Click;
            // 
            // btnNum8
            // 
            btnNum8.Location = new Point(127, 392);
            btnNum8.Name = "btnNum8";
            btnNum8.Size = new Size(118, 54);
            btnNum8.StateCommon.Back.Color1 = Color.FromArgb(255, 255, 255);
            btnNum8.StateCommon.Back.Color2 = Color.FromArgb(255, 255, 255);
            btnNum8.StateCommon.Border.Color1 = Color.FromArgb(203, 213, 225);
            btnNum8.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom | Krypton.Toolkit.PaletteDrawBorders.Left | Krypton.Toolkit.PaletteDrawBorders.Right;
            btnNum8.StateCommon.Border.Rounding = 8F;
            btnNum8.StateCommon.Border.Width = 1;
            btnNum8.StateCommon.Content.ShortText.Color1 = Color.FromArgb(15, 23, 42);
            btnNum8.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 13.5F);
            btnNum8.StatePressed.Back.Color1 = Color.FromArgb(238, 242, 247);
            btnNum8.StatePressed.Back.Color2 = Color.FromArgb(238, 242, 247);
            btnNum8.StateTracking.Back.Color1 = Color.FromArgb(248, 250, 252);
            btnNum8.StateTracking.Back.Color2 = Color.FromArgb(248, 250, 252);
            btnNum8.TabIndex = 14;
            btnNum8.Values.DropDownArrowColor = Color.Empty;
            btnNum8.Values.Text = "8";
            btnNum8.Click += btnGirisYapNumber_Click;
            // 
            // btnNum7
            // 
            btnNum7.Location = new Point(0, 392);
            btnNum7.Name = "btnNum7";
            btnNum7.Size = new Size(118, 54);
            btnNum7.StateCommon.Back.Color1 = Color.FromArgb(255, 255, 255);
            btnNum7.StateCommon.Back.Color2 = Color.FromArgb(255, 255, 255);
            btnNum7.StateCommon.Border.Color1 = Color.FromArgb(203, 213, 225);
            btnNum7.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom | Krypton.Toolkit.PaletteDrawBorders.Left | Krypton.Toolkit.PaletteDrawBorders.Right;
            btnNum7.StateCommon.Border.Rounding = 8F;
            btnNum7.StateCommon.Border.Width = 1;
            btnNum7.StateCommon.Content.ShortText.Color1 = Color.FromArgb(15, 23, 42);
            btnNum7.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 13.5F);
            btnNum7.StatePressed.Back.Color1 = Color.FromArgb(238, 242, 247);
            btnNum7.StatePressed.Back.Color2 = Color.FromArgb(238, 242, 247);
            btnNum7.StateTracking.Back.Color1 = Color.FromArgb(248, 250, 252);
            btnNum7.StateTracking.Back.Color2 = Color.FromArgb(248, 250, 252);
            btnNum7.TabIndex = 13;
            btnNum7.Values.DropDownArrowColor = Color.Empty;
            btnNum7.Values.Text = "7";
            btnNum7.Click += btnGirisYapNumber_Click;
            // 
            // btnNum6
            // 
            btnNum6.Location = new Point(254, 329);
            btnNum6.Name = "btnNum6";
            btnNum6.Size = new Size(118, 54);
            btnNum6.StateCommon.Back.Color1 = Color.FromArgb(255, 255, 255);
            btnNum6.StateCommon.Back.Color2 = Color.FromArgb(255, 255, 255);
            btnNum6.StateCommon.Border.Color1 = Color.FromArgb(203, 213, 225);
            btnNum6.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom | Krypton.Toolkit.PaletteDrawBorders.Left | Krypton.Toolkit.PaletteDrawBorders.Right;
            btnNum6.StateCommon.Border.Rounding = 8F;
            btnNum6.StateCommon.Border.Width = 1;
            btnNum6.StateCommon.Content.ShortText.Color1 = Color.FromArgb(15, 23, 42);
            btnNum6.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 13.5F);
            btnNum6.StatePressed.Back.Color1 = Color.FromArgb(238, 242, 247);
            btnNum6.StatePressed.Back.Color2 = Color.FromArgb(238, 242, 247);
            btnNum6.StateTracking.Back.Color1 = Color.FromArgb(248, 250, 252);
            btnNum6.StateTracking.Back.Color2 = Color.FromArgb(248, 250, 252);
            btnNum6.TabIndex = 12;
            btnNum6.Values.DropDownArrowColor = Color.Empty;
            btnNum6.Values.Text = "6";
            btnNum6.Click += btnGirisYapNumber_Click;
            // 
            // btnNum5
            // 
            btnNum5.Location = new Point(127, 329);
            btnNum5.Name = "btnNum5";
            btnNum5.Size = new Size(118, 54);
            btnNum5.StateCommon.Back.Color1 = Color.FromArgb(255, 255, 255);
            btnNum5.StateCommon.Back.Color2 = Color.FromArgb(255, 255, 255);
            btnNum5.StateCommon.Border.Color1 = Color.FromArgb(203, 213, 225);
            btnNum5.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom | Krypton.Toolkit.PaletteDrawBorders.Left | Krypton.Toolkit.PaletteDrawBorders.Right;
            btnNum5.StateCommon.Border.Rounding = 8F;
            btnNum5.StateCommon.Border.Width = 1;
            btnNum5.StateCommon.Content.ShortText.Color1 = Color.FromArgb(15, 23, 42);
            btnNum5.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 13.5F);
            btnNum5.StatePressed.Back.Color1 = Color.FromArgb(238, 242, 247);
            btnNum5.StatePressed.Back.Color2 = Color.FromArgb(238, 242, 247);
            btnNum5.StateTracking.Back.Color1 = Color.FromArgb(248, 250, 252);
            btnNum5.StateTracking.Back.Color2 = Color.FromArgb(248, 250, 252);
            btnNum5.TabIndex = 11;
            btnNum5.Values.DropDownArrowColor = Color.Empty;
            btnNum5.Values.Text = "5";
            btnNum5.Click += btnGirisYapNumber_Click;
            // 
            // btnNum4
            // 
            btnNum4.Location = new Point(0, 329);
            btnNum4.Name = "btnNum4";
            btnNum4.Size = new Size(118, 54);
            btnNum4.StateCommon.Back.Color1 = Color.FromArgb(255, 255, 255);
            btnNum4.StateCommon.Back.Color2 = Color.FromArgb(255, 255, 255);
            btnNum4.StateCommon.Border.Color1 = Color.FromArgb(203, 213, 225);
            btnNum4.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom | Krypton.Toolkit.PaletteDrawBorders.Left | Krypton.Toolkit.PaletteDrawBorders.Right;
            btnNum4.StateCommon.Border.Rounding = 8F;
            btnNum4.StateCommon.Border.Width = 1;
            btnNum4.StateCommon.Content.ShortText.Color1 = Color.FromArgb(15, 23, 42);
            btnNum4.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 13.5F);
            btnNum4.StatePressed.Back.Color1 = Color.FromArgb(238, 242, 247);
            btnNum4.StatePressed.Back.Color2 = Color.FromArgb(238, 242, 247);
            btnNum4.StateTracking.Back.Color1 = Color.FromArgb(248, 250, 252);
            btnNum4.StateTracking.Back.Color2 = Color.FromArgb(248, 250, 252);
            btnNum4.TabIndex = 10;
            btnNum4.Values.DropDownArrowColor = Color.Empty;
            btnNum4.Values.Text = "4";
            btnNum4.Click += btnGirisYapNumber_Click;
            // 
            // btnNum3
            // 
            btnNum3.Location = new Point(254, 266);
            btnNum3.Name = "btnNum3";
            btnNum3.Size = new Size(118, 54);
            btnNum3.StateCommon.Back.Color1 = Color.FromArgb(255, 255, 255);
            btnNum3.StateCommon.Back.Color2 = Color.FromArgb(255, 255, 255);
            btnNum3.StateCommon.Border.Color1 = Color.FromArgb(203, 213, 225);
            btnNum3.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom | Krypton.Toolkit.PaletteDrawBorders.Left | Krypton.Toolkit.PaletteDrawBorders.Right;
            btnNum3.StateCommon.Border.Rounding = 8F;
            btnNum3.StateCommon.Border.Width = 1;
            btnNum3.StateCommon.Content.ShortText.Color1 = Color.FromArgb(15, 23, 42);
            btnNum3.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 13.5F);
            btnNum3.StatePressed.Back.Color1 = Color.FromArgb(238, 242, 247);
            btnNum3.StatePressed.Back.Color2 = Color.FromArgb(238, 242, 247);
            btnNum3.StateTracking.Back.Color1 = Color.FromArgb(248, 250, 252);
            btnNum3.StateTracking.Back.Color2 = Color.FromArgb(248, 250, 252);
            btnNum3.TabIndex = 9;
            btnNum3.Values.DropDownArrowColor = Color.Empty;
            btnNum3.Values.Text = "3";
            btnNum3.Click += btnGirisYapNumber_Click;
            // 
            // btnNum2
            // 
            btnNum2.Location = new Point(127, 266);
            btnNum2.Name = "btnNum2";
            btnNum2.Size = new Size(118, 54);
            btnNum2.StateCommon.Back.Color1 = Color.FromArgb(255, 255, 255);
            btnNum2.StateCommon.Back.Color2 = Color.FromArgb(255, 255, 255);
            btnNum2.StateCommon.Border.Color1 = Color.FromArgb(203, 213, 225);
            btnNum2.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom | Krypton.Toolkit.PaletteDrawBorders.Left | Krypton.Toolkit.PaletteDrawBorders.Right;
            btnNum2.StateCommon.Border.Rounding = 8F;
            btnNum2.StateCommon.Border.Width = 1;
            btnNum2.StateCommon.Content.ShortText.Color1 = Color.FromArgb(15, 23, 42);
            btnNum2.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 13.5F);
            btnNum2.StatePressed.Back.Color1 = Color.FromArgb(238, 242, 247);
            btnNum2.StatePressed.Back.Color2 = Color.FromArgb(238, 242, 247);
            btnNum2.StateTracking.Back.Color1 = Color.FromArgb(248, 250, 252);
            btnNum2.StateTracking.Back.Color2 = Color.FromArgb(248, 250, 252);
            btnNum2.TabIndex = 8;
            btnNum2.Values.DropDownArrowColor = Color.Empty;
            btnNum2.Values.Text = "2";
            btnNum2.Click += btnGirisYapNumber_Click;
            // 
            // btnNum1
            // 
            btnNum1.Location = new Point(0, 266);
            btnNum1.Name = "btnNum1";
            btnNum1.Size = new Size(118, 54);
            btnNum1.StateCommon.Back.Color1 = Color.FromArgb(255, 255, 255);
            btnNum1.StateCommon.Back.Color2 = Color.FromArgb(255, 255, 255);
            btnNum1.StateCommon.Border.Color1 = Color.FromArgb(203, 213, 225);
            btnNum1.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom | Krypton.Toolkit.PaletteDrawBorders.Left | Krypton.Toolkit.PaletteDrawBorders.Right;
            btnNum1.StateCommon.Border.Rounding = 8F;
            btnNum1.StateCommon.Border.Width = 1;
            btnNum1.StateCommon.Content.ShortText.Color1 = Color.FromArgb(15, 23, 42);
            btnNum1.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 13.5F);
            btnNum1.StatePressed.Back.Color1 = Color.FromArgb(238, 242, 247);
            btnNum1.StatePressed.Back.Color2 = Color.FromArgb(238, 242, 247);
            btnNum1.StateTracking.Back.Color1 = Color.FromArgb(248, 250, 252);
            btnNum1.StateTracking.Back.Color2 = Color.FromArgb(248, 250, 252);
            btnNum1.TabIndex = 7;
            btnNum1.Values.DropDownArrowColor = Color.Empty;
            btnNum1.Values.Text = "1";
            btnNum1.Click += btnGirisYapNumber_Click;
            // 
            // txtNum
            // 
            txtNum.Location = new Point(0, 196);
            txtNum.MaxLength = 4;
            txtNum.Name = "txtNum";
            txtNum.PasswordChar = '●';
            txtNum.Size = new Size(332, 45);
            txtNum.StateCommon.Back.Color1 = Color.FromArgb(248, 250, 252);
            txtNum.StateCommon.Border.Color1 = Color.FromArgb(203, 213, 225);
            txtNum.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom | Krypton.Toolkit.PaletteDrawBorders.Left | Krypton.Toolkit.PaletteDrawBorders.Right;
            txtNum.StateCommon.Border.Rounding = 8F;
            txtNum.StateCommon.Border.Width = 1;
            txtNum.StateCommon.Content.Color1 = Color.FromArgb(15, 23, 42);
            txtNum.StateCommon.Content.Font = new Font("Segoe UI", 18F);
            txtNum.StateCommon.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            txtNum.StateNormal.Back.Color1 = Color.FromArgb(255, 255, 255);
            txtNum.StateNormal.Border.Color1 = Color.FromArgb(34, 197, 94);
            txtNum.TabIndex = 6;
            txtNum.KeyPress += txtNum_KeyPress;
            // 
            // lblPinHint
            // 
            lblPinHint.AutoSize = false;
            lblPinHint.Location = new Point(238, 174);
            lblPinHint.Name = "lblPinHint";
            lblPinHint.Size = new Size(130, 20);
            lblPinHint.StateCommon.ShortText.Color1 = Color.FromArgb(100, 116, 139);
            lblPinHint.StateCommon.ShortText.Font = new Font("Segoe UI", 8.25F);
            lblPinHint.StateCommon.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Far;
            lblPinHint.TabIndex = 5;
            lblPinHint.Values.Text = "4 haneli";
            // 
            // lblPinCaption
            // 
            lblPinCaption.AutoSize = false;
            lblPinCaption.Location = new Point(0, 174);
            lblPinCaption.Name = "lblPinCaption";
            lblPinCaption.Size = new Size(120, 20);
            lblPinCaption.StateCommon.ShortText.Color1 = Color.FromArgb(51, 65, 85);
            lblPinCaption.StateCommon.ShortText.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblPinCaption.TabIndex = 4;
            lblPinCaption.Values.Text = "Şifre";
            // 
            // lblFormSub
            // 
            lblFormSub.AutoSize = false;
            lblFormSub.Location = new Point(0, 38);
            lblFormSub.Name = "lblFormSub";
            lblFormSub.Size = new Size(372, 22);
            lblFormSub.StateCommon.ShortText.Color1 = Color.FromArgb(100, 116, 139);
            lblFormSub.StateCommon.ShortText.Font = new Font("Segoe UI", 9F);
            lblFormSub.TabIndex = 1;
            lblFormSub.Values.Text = "Terminali kullanmak için kullanıcı ve PIN girin.";
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = false;
            lblFormTitle.Location = new Point(0, 0);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(372, 34);
            lblFormTitle.StateCommon.ShortText.Color1 = Color.FromArgb(15, 23, 42);
            lblFormTitle.StateCommon.ShortText.Font = new Font("Segoe UI", 16.5F, FontStyle.Bold);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Values.Text = "Oturum aç";
            // 
            // brandPanel
            // 
            brandPanel.Controls.Add(kryptonPictureBox1);
            brandPanel.Controls.Add(lblFootVersion);
            brandPanel.Controls.Add(lblFootSep2);
            brandPanel.Controls.Add(lblFootServer);
            brandPanel.Controls.Add(lblFootSep1);
            brandPanel.Controls.Add(lblStatus);
            brandPanel.Controls.Add(lblStatusDot);
            brandPanel.Controls.Add(brandFootRule);
            brandPanel.Controls.Add(lblFact3);
            brandPanel.Controls.Add(lblFact2);
            brandPanel.Controls.Add(lblFact1);
            brandPanel.Controls.Add(heroRule);
            brandPanel.Controls.Add(lblHeroText);
            brandPanel.Controls.Add(lblHero2);
            brandPanel.Controls.Add(lblHero1);
            brandPanel.Controls.Add(lblBrandSub);
            brandPanel.Dock = DockStyle.Left;
            brandPanel.Location = new Point(0, 0);
            brandPanel.Name = "brandPanel";
            brandPanel.Size = new Size(520, 760);
            brandPanel.StateCommon.Color1 = Color.FromArgb(17, 24, 39);
            brandPanel.StateCommon.Color2 = Color.FromArgb(17, 24, 39);
            brandPanel.TabIndex = 0;
            // 
            // kryptonPictureBox1
            // 
            kryptonPictureBox1.Location = new Point(0, 0);
            kryptonPictureBox1.Name = "kryptonPictureBox1";
            kryptonPictureBox1.Size = new Size(100, 50);
            kryptonPictureBox1.TabIndex = 0;
            kryptonPictureBox1.TabStop = false;
            // 
            // lblFootVersion
            // 
            lblFootVersion.AutoSize = false;
            lblFootVersion.Location = new Point(314, 695);
            lblFootVersion.Name = "lblFootVersion";
            lblFootVersion.Size = new Size(80, 20);
            lblFootVersion.StateCommon.ShortText.Color1 = Color.FromArgb(139, 152, 171);
            lblFootVersion.StateCommon.ShortText.Font = new Font("Consolas", 8.5F);
            lblFootVersion.TabIndex = 16;
            lblFootVersion.Values.Text = "v1.0";
            // 
            // lblFootSep2
            // 
            lblFootSep2.BackColor = Color.FromArgb(38, 49, 67);
            lblFootSep2.Location = new Point(300, 699);
            lblFootSep2.Name = "lblFootSep2";
            lblFootSep2.Size = new Size(1, 12);
            lblFootSep2.TabIndex = 15;
            // 
            // lblFootServer
            // 
            lblFootServer.AutoSize = false;
            lblFootServer.Location = new Point(148, 695);
            lblFootServer.Name = "lblFootServer";
            lblFootServer.Size = new Size(140, 20);
            lblFootServer.StateCommon.ShortText.Color1 = Color.FromArgb(139, 152, 171);
            lblFootServer.StateCommon.ShortText.Font = new Font("Consolas", 8.5F);
            lblFootServer.TabIndex = 14;
            lblFootServer.Values.Text = "Emre Direk";
            // 
            // lblFootSep1
            // 
            lblFootSep1.BackColor = Color.FromArgb(38, 49, 67);
            lblFootSep1.Location = new Point(134, 699);
            lblFootSep1.Name = "lblFootSep1";
            lblFootSep1.Size = new Size(1, 12);
            lblFootSep1.TabIndex = 13;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = false;
            lblStatus.Location = new Point(62, 695);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(60, 20);
            lblStatus.StateCommon.ShortText.Color1 = Color.FromArgb(134, 239, 172);
            lblStatus.StateCommon.ShortText.Font = new Font("Segoe UI", 9F);
            lblStatus.TabIndex = 12;
            lblStatus.Values.Text = "Bağlı";
            // 
            // lblStatusDot
            // 
            lblStatusDot.AutoSize = false;
            lblStatusDot.Location = new Point(46, 696);
            lblStatusDot.Name = "lblStatusDot";
            lblStatusDot.Size = new Size(10, 18);
            lblStatusDot.StateCommon.ShortText.Color1 = Color.FromArgb(34, 197, 94);
            lblStatusDot.StateCommon.ShortText.Font = new Font("Segoe UI", 10F);
            lblStatusDot.TabIndex = 11;
            lblStatusDot.Values.Text = "●";
            // 
            // brandFootRule
            // 
            brandFootRule.BackColor = Color.FromArgb(38, 49, 67);
            brandFootRule.Location = new Point(46, 678);
            brandFootRule.Name = "brandFootRule";
            brandFootRule.Size = new Size(378, 1);
            brandFootRule.TabIndex = 10;
            // 
            // lblFact3
            // 
            lblFact3.AutoSize = false;
            lblFact3.Location = new Point(46, 460);
            lblFact3.Name = "lblFact3";
            lblFact3.Size = new Size(378, 22);
            lblFact3.StateCommon.ShortText.Color1 = Color.FromArgb(169, 184, 202);
            lblFact3.StateCommon.ShortText.Font = new Font("Segoe UI", 9F);
            lblFact3.TabIndex = 9;
            lblFact3.Values.Text = "✓   Günlük ciro ve gider takibi panelde";
            // 
            // lblFact2
            // 
            lblFact2.AutoSize = false;
            lblFact2.Location = new Point(46, 428);
            lblFact2.Name = "lblFact2";
            lblFact2.Size = new Size(378, 22);
            lblFact2.StateCommon.ShortText.Color1 = Color.FromArgb(169, 184, 202);
            lblFact2.StateCommon.ShortText.Font = new Font("Segoe UI", 9F);
            lblFact2.TabIndex = 8;
            lblFact2.Values.Text = "✓   PIN ile hızlı ve güvenli oturum açma";
            // 
            // lblFact1
            // 
            lblFact1.AutoSize = false;
            lblFact1.Location = new Point(46, 396);
            lblFact1.Name = "lblFact1";
            lblFact1.Size = new Size(378, 22);
            lblFact1.StateCommon.ShortText.Color1 = Color.FromArgb(169, 184, 202);
            lblFact1.StateCommon.ShortText.Font = new Font("Segoe UI", 9F);
            lblFact1.TabIndex = 7;
            lblFact1.Values.Text = "✓   Tüm kayıtlar tek veritabanında, anlık raporlarla";
            // 
            // heroRule
            // 
            heroRule.BackColor = Color.FromArgb(38, 49, 67);
            heroRule.Location = new Point(46, 366);
            heroRule.Name = "heroRule";
            heroRule.Size = new Size(378, 1);
            heroRule.TabIndex = 6;
            // 
            // lblHeroText
            // 
            lblHeroText.AutoSize = false;
            lblHeroText.Location = new Point(46, 282);
            lblHeroText.Name = "lblHeroText";
            lblHeroText.Size = new Size(370, 62);
            lblHeroText.StateCommon.ShortText.Color1 = Color.FromArgb(159, 176, 196);
            lblHeroText.StateCommon.ShortText.Font = new Font("Segoe UI", 9.75F);
            lblHeroText.StateCommon.ShortText.MultiLine = Krypton.Toolkit.InheritBool.True;
            lblHeroText.TabIndex = 5;
            lblHeroText.Values.Text = "Gelir, gider, müşteri ve raporlar. Terminale giriş\r\nyaparak kaldığınız yerden devam edin.";
            // 
            // lblHero2
            // 
            lblHero2.AutoSize = false;
            lblHero2.Location = new Point(46, 214);
            lblHero2.Name = "lblHero2";
            lblHero2.Size = new Size(400, 48);
            lblHero2.StateCommon.ShortText.Color1 = Color.FromArgb(74, 222, 128);
            lblHero2.StateCommon.ShortText.Font = new Font("Segoe UI", 21F);
            lblHero2.TabIndex = 4;
            lblHero2.Values.Text = "yönetin.";
            // 
            // lblHero1
            // 
            lblHero1.AutoSize = false;
            lblHero1.Location = new Point(46, 170);
            lblHero1.Name = "lblHero1";
            lblHero1.Size = new Size(400, 46);
            lblHero1.StateCommon.ShortText.Color1 = Color.FromArgb(248, 250, 252);
            lblHero1.StateCommon.ShortText.Font = new Font("Segoe UI", 21F);
            lblHero1.TabIndex = 3;
            lblHero1.Values.Text = "İşinizi tek ekrandan";
            // 
            // lblBrandSub
            // 
            lblBrandSub.AutoSize = false;
            lblBrandSub.Location = new Point(106, 70);
            lblBrandSub.Name = "lblBrandSub";
            lblBrandSub.Size = new Size(260, 18);
            lblBrandSub.StateCommon.ShortText.Color1 = Color.FromArgb(139, 152, 171);
            lblBrandSub.StateCommon.ShortText.Font = new Font("Segoe UI", 8F);
            lblBrandSub.TabIndex = 2;
            lblBrandSub.Values.Text = "İŞ TAKİP TERMİNALİ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(238, 241, 245);
            ClientSize = new Size(1280, 760);
            Controls.Add(rootPanel);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1120, 700);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Oturum Açma";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)rootPanel).EndInit();
            rootPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)rightPanel).EndInit();
            rightPanel.ResumeLayout(false);
            centerTable.ResumeLayout(false);
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pnlAlert).EndInit();
            pnlAlert.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)brandPanel).EndInit();
            brandPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kryptonPictureBox1).EndInit();
            ResumeLayout(false);

        }
 

        private Krypton.Toolkit.KryptonPanel rootPanel;
        private Krypton.Toolkit.KryptonPanel brandPanel;
        private Krypton.Toolkit.KryptonLabel lblBrandSub;
        private Krypton.Toolkit.KryptonLabel lblHero1;
        private Krypton.Toolkit.KryptonLabel lblHero2;
        private Krypton.Toolkit.KryptonLabel lblHeroText;
        private System.Windows.Forms.Panel heroRule;
        private Krypton.Toolkit.KryptonLabel lblFact1;
        private Krypton.Toolkit.KryptonLabel lblFact2;
        private Krypton.Toolkit.KryptonLabel lblFact3;
        private System.Windows.Forms.Panel brandFootRule;
        private Krypton.Toolkit.KryptonLabel lblStatusDot;
        private Krypton.Toolkit.KryptonLabel lblStatus;
        private System.Windows.Forms.Panel lblFootSep1;
        private Krypton.Toolkit.KryptonLabel lblFootServer;
        private System.Windows.Forms.Panel lblFootSep2;
        private Krypton.Toolkit.KryptonLabel lblFootVersion;
        private Krypton.Toolkit.KryptonPanel rightPanel;
        private System.Windows.Forms.TableLayoutPanel centerTable;
        private System.Windows.Forms.Panel pnlForm;
        private Krypton.Toolkit.KryptonLabel lblFormTitle;
        private Krypton.Toolkit.KryptonLabel lblFormSub;
        private Krypton.Toolkit.KryptonLabel lblPinCaption;
        private Krypton.Toolkit.KryptonLabel lblPinHint;
        private Krypton.Toolkit.KryptonTextBox txtNum;
        private Krypton.Toolkit.KryptonButton btnNum1;
        private Krypton.Toolkit.KryptonButton btnNum2;
        private Krypton.Toolkit.KryptonButton btnNum3;
        private Krypton.Toolkit.KryptonButton btnNum4;
        private Krypton.Toolkit.KryptonButton btnNum5;
        private Krypton.Toolkit.KryptonButton btnNum6;
        private Krypton.Toolkit.KryptonButton btnNum7;
        private Krypton.Toolkit.KryptonButton btnNum8;
        private Krypton.Toolkit.KryptonButton btnNum9;
        private Krypton.Toolkit.KryptonButton btnOK;
        private Krypton.Toolkit.KryptonButton button2;
        private Krypton.Toolkit.KryptonButton btnDEL;
        private Krypton.Toolkit.KryptonPanel pnlAlert;
        private Krypton.Toolkit.KryptonLabel lblAlert;
        private Krypton.Toolkit.KryptonButton btnGirisYap;
        private System.Windows.Forms.Panel footRule;
        private Krypton.Toolkit.KryptonButton btnLogout;
        private System.Windows.Forms.Label lblFootnote;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonTextBox txtKullaniciAdi;
        private Krypton.Toolkit.KryptonPictureBox kryptonPictureBox1;
        private Krypton.Toolkit.KryptonButton btnTogglePassword;
    }
}
