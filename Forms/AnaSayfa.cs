using IsTakip.Context;
using IsTakip.Forms;
using Krypton.Toolkit;
using System.Reflection;

namespace IsTakip
{
    public partial class AnaForm : Form
    {
        private Form _activeChildForm;
        private KryptonButton _activeMenuButton;

        private bool _sidebarExpanded = true;

        private const int SidebarExpandedWidth = 250;
        private const int SidebarCollapsedWidth = 68;

        // Daha az layout işlemi ve daha akıcı animasyon
        private const int SidebarAnimationStep = 18;

        // =========================================================
        // COLORS
        // =========================================================

        private readonly Color SidebarBackground =
            Color.FromArgb(17, 24, 39);

        private readonly Color SidebarHover =
            Color.FromArgb(31, 41, 55);

        private readonly Color SidebarActive =
            Color.FromArgb(38, 49, 67);

        private readonly Color AccentGreen =
            Color.FromArgb(34, 197, 94);

        private readonly Color MenuText =
            Color.FromArgb(203, 213, 225);

        private readonly Color PrimaryText =
            Color.FromArgb(17, 24, 39);

        private readonly Color SecondaryText =
            Color.FromArgb(107, 114, 128);

        private readonly Color PageBackground =
            Color.FromArgb(245, 247, 250);

        private readonly Color HeaderBorder =
            Color.FromArgb(229, 231, 235);

        // =========================================================
        // CONSTRUCTOR
        // =========================================================

        public AnaForm()
        {
            try
            {
                InitializeComponent();
                ConfigureRendering();
                ConfigureTheme();
                ConfigureMenuButtons();
                ConfigureHamburgerButton();

                lblUser.Text = $"Hoş geldiniz, {Environment.UserName}";

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Uygulama başlatılırken bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        // =========================================================
        // FLICKER REDUCTION
        // =========================================================
         
        private void ConfigureRendering()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer,
                true
            );

            DoubleBuffered = true;

            EnableDoubleBuffer(sidebar);
            EnableDoubleBuffer(mainArea);
            EnableDoubleBuffer(header);
            EnableDoubleBuffer(contentHost);
        }

        private void EnableDoubleBuffer(Control control)
        {
            if (control == null)
                return;

            PropertyInfo property =
                typeof(Control).GetProperty(
                    "DoubleBuffered",
                    BindingFlags.Instance |
                    BindingFlags.NonPublic
                );

            if (property != null)
            {
                property.SetValue(
                    control,
                    true,
                    null
                );
            }
        }

        // =========================================================
        // LOAD
        // =========================================================

        private void AnaForm_Load(
            object sender,
            EventArgs e)
        {
            lblDate.Text =
                DateTime.Now.ToString(
                    "dd MMMM yyyy, dddd"
                );

            OpenDashboard();
        }

        // =========================================================
        // THEME
        // =========================================================

        private void ConfigureTheme()
        {
            BackColor =
                PageBackground;

            // Sidebar
            sidebar.StateCommon.Color1 =
                SidebarBackground;

            sidebar.StateCommon.Color2 =
                SidebarBackground;

            // Logo panel
            pnlLogoArea.StateCommon.Color1 =
                SidebarBackground;

            pnlLogoArea.StateCommon.Color2 =
                SidebarBackground;

            // Menu
            pnlMenuArea.StateCommon.Color1 =
                SidebarBackground;

            pnlMenuArea.StateCommon.Color2 =
                SidebarBackground;

            // Bottom
            pnlBottomArea.StateCommon.Color1 =
                SidebarBackground;

            pnlBottomArea.StateCommon.Color2 =
                SidebarBackground;

            // Main area
            mainArea.StateCommon.Color1 =
                PageBackground;

            mainArea.StateCommon.Color2 =
                PageBackground;

            // Header
            header.StateCommon.Color1 =
                Color.White;

            header.StateCommon.Color2 =
                Color.White;

            // Content
            contentHost.BackColor =
                PageBackground;

            // Active line
            pnlActiveIndicator.BackColor =
                AccentGreen;

            // Logo


            ConfigureHamburgerButton();

            // Page title
            lblPageTitle
                .StateCommon
                .ShortText
                .Color1 =
                PrimaryText;

            lblPageTitle
                .StateCommon
                .ShortText
                .Font =
                new Font(
                    "Segoe UI",
                    16F,
                    FontStyle.Bold
                );

            // Subtitle
            lblPageSubtitle
                .StateCommon
                .ShortText
                .Color1 =
                SecondaryText;

            lblPageSubtitle
                .StateCommon
                .ShortText
                .Font =
                new Font(
                    "Segoe UI",
                    9F,
                    FontStyle.Regular
                );

            // Date
            lblDate
                .StateCommon
                .ShortText
                .Color1 =
                SecondaryText;

            lblDate
                .StateCommon
                .ShortText
                .Font =
                new Font(
                    "Segoe UI",
                    9F
                );

            // User
            lblUser
                .StateCommon
                .ShortText
                .Color1 =
                PrimaryText;

            lblUser
                .StateCommon
                .ShortText
                .Font =
                new Font(
                    "Segoe UI",
                    9F,
                    FontStyle.Bold
                );

            // User button
            btnUser.StateCommon.Back.Color1 =
                Color.FromArgb(
                    243,
                    244,
                    246
                );

            btnUser.StateCommon.Back.Color2 =
                Color.FromArgb(
                    243,
                    244,
                    246
                );

            btnUser.StateCommon.Border.Color1 =
                HeaderBorder;

            btnUser.StateCommon.Border.Color2 =
                HeaderBorder;

            btnUser.StateCommon.Border.DrawBorders =
                PaletteDrawBorders.All;

            btnUser.StateCommon.Border.Rounding =
                20;

            btnUser.StateCommon.Content.ShortText.Color1 =
                AccentGreen;

            btnUser.StateTracking.Back.Color1 =
                Color.FromArgb(
                    229,
                    231,
                    235
                );

            btnUser.StateTracking.Back.Color2 =
                Color.FromArgb(
                    229,
                    231,
                    235
                );
        }

        // =========================================================
        // HAMBURGER
        // =========================================================

        private void ConfigureHamburgerButton()
        {
            Color backColor =
                Color.FromArgb(17, 24, 39);

            btnHam.Size =
                new Size(44, 44);

            btnHam.TabStop = false;
            btnHam.IsSelectable = false;

            // NORMAL
            btnHam.StateCommon.Back.Color1 = backColor;
            btnHam.StateCommon.Back.Color2 = backColor;

            btnHam.StateCommon.Border.DrawBorders =
                PaletteDrawBorders.None;

            btnHam.StateCommon.Content.ShortText.Color1 =
                Color.White;

            btnHam.StateCommon.Content.ShortText.Color2 =
                Color.White;

            btnHam.StateCommon.Content.ShortText.Font =
                new Font(
                    "Segoe UI",
                    18F,
                    FontStyle.Regular
                );

            btnHam.StateCommon.Content.ShortText.TextH =
                PaletteRelativeAlign.Center;

            btnHam.StateCommon.Content.ShortText.TextV =
                PaletteRelativeAlign.Center;


            // DEFAULT
            btnHam.OverrideDefault.Back.Color1 = backColor;
            btnHam.OverrideDefault.Back.Color2 = backColor;

            btnHam.OverrideDefault.Border.DrawBorders =
                PaletteDrawBorders.None;

            btnHam.OverrideDefault.Content.ShortText.Color1 =
                Color.White;


            // MOUSE ÜZERİNDE
            btnHam.StateTracking.Back.Color1 = backColor;
            btnHam.StateTracking.Back.Color2 = backColor;

            btnHam.StateTracking.Border.DrawBorders =
                PaletteDrawBorders.None;

            btnHam.StateTracking.Content.ShortText.Color1 =
                Color.White;


            // TIKLANDIĞINDA
            btnHam.StatePressed.Back.Color1 = backColor;
            btnHam.StatePressed.Back.Color2 = backColor;

            btnHam.StatePressed.Border.DrawBorders =
                PaletteDrawBorders.None;

            btnHam.StatePressed.Content.ShortText.Color1 =
                Color.White;
        }
        // =========================================================
        // MENU BUTTONS
        // =========================================================

        private void ConfigureMenuButtons()
        {
            ConfigureMenuButton(
                btnDashboard,
                "⌂     Ana Sayfa"
            );

            ConfigureMenuButton(
                btnGelir,
                "₺     Gelir"
            );

            ConfigureMenuButton(
                btnGider,
                "−     Gider"
            );

            ConfigureMenuButton(
                btnRapor,
                "▥     Rapor"
            );

            ConfigureMenuButton(
               btnBilgisayarım,
               "💻     Bilgisayarım"
           );

            ConfigureMenuButton(
                btnIletisim,
                "☎     İletişim"
            );

            ConfigureMenuButton(
                btnAyarlar,
                "⚙     Ayarlar"
            );

            ConfigureMenuButton(
                btnCikis,
                "↪     Çıkış"
            );
        }

        private void ConfigureMenuButton(
            KryptonButton button,
            string text)
        {
            button.Text =
                text;

            button.IsSelectable =
                false;

            button.TabStop =
                false;

            button.StateCommon.Back.Color1 =
                SidebarBackground;

            button.StateCommon.Back.Color2 =
                SidebarBackground;

            button.StateCommon.Border.DrawBorders =
                PaletteDrawBorders.None;

            button.StateCommon.Content.ShortText.Color1 =
                MenuText;

            button.StateCommon.Content.ShortText.Color2 =
                MenuText;

            button.StateCommon.Content.ShortText.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Regular
                );

            button.StateCommon.Content.ShortText.TextH =
                PaletteRelativeAlign.Near;

            button.StateCommon.Content.ShortText.TextV =
                PaletteRelativeAlign.Center;

            button.StateCommon.Content.Padding =
                new Padding(
                    20,
                    0,
                    0,
                    0
                );

            // Default/focus durumunda beyazlama engellenir
            button.OverrideDefault.Back.Color1 =
                SidebarBackground;

            button.OverrideDefault.Back.Color2 =
                SidebarBackground;

            button.OverrideDefault.Border.DrawBorders =
                PaletteDrawBorders.None;

            button.OverrideDefault.Content.ShortText.Color1 =
                MenuText;

            // Hover
            button.StateTracking.Back.Color1 =
                SidebarHover;

            button.StateTracking.Back.Color2 =
                SidebarHover;

            button.StateTracking.Border.DrawBorders =
                PaletteDrawBorders.None;

            button.StateTracking.Content.ShortText.Color1 =
                Color.White;

            // Pressed
            button.StatePressed.Back.Color1 =
                SidebarActive;

            button.StatePressed.Back.Color2 =
                SidebarActive;

            button.StatePressed.Border.DrawBorders =
                PaletteDrawBorders.None;

            button.StatePressed.Content.ShortText.Color1 =
                Color.White;
        }

        // =========================================================
        // ACTIVE MENU
        // =========================================================

        private void SelectMenuButton(
            KryptonButton button)
        {
            if (_activeMenuButton != null &&
                _activeMenuButton != button)
            {
                SetMenuInactive(
                    _activeMenuButton
                );
            }

            _activeMenuButton =
                button;

            SetMenuActive(
                button
            );

            pnlActiveIndicator.Visible =
                true;

            pnlActiveIndicator.Top =
                button.Top;

            pnlActiveIndicator.Height =
                button.Height;

            pnlActiveIndicator.BringToFront();
        }

        private void SetMenuActive(
            KryptonButton button)
        {
            button.StateCommon.Back.Color1 =
                SidebarActive;

            button.StateCommon.Back.Color2 =
                SidebarActive;

            button.StateCommon.Content.ShortText.Color1 =
                Color.White;

            button.StateCommon.Content.ShortText.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold
                );

            button.OverrideDefault.Back.Color1 =
                SidebarActive;

            button.OverrideDefault.Back.Color2 =
                SidebarActive;

            button.OverrideDefault.Content.ShortText.Color1 =
                Color.White;

            button.StateTracking.Back.Color1 =
                SidebarActive;

            button.StateTracking.Back.Color2 =
                SidebarActive;
        }

        private void SetMenuInactive(
            KryptonButton button)
        {
            button.StateCommon.Back.Color1 =
                SidebarBackground;

            button.StateCommon.Back.Color2 =
                SidebarBackground;

            button.StateCommon.Content.ShortText.Color1 =
                MenuText;

            button.StateCommon.Content.ShortText.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Regular
                );

            button.OverrideDefault.Back.Color1 =
                SidebarBackground;

            button.OverrideDefault.Back.Color2 =
                SidebarBackground;

            button.OverrideDefault.Content.ShortText.Color1 =
                MenuText;

            button.StateTracking.Back.Color1 =
                SidebarHover;

            button.StateTracking.Back.Color2 =
                SidebarHover;
        }

        // =========================================================
        // SIDEBAR ANIMATION
        // =========================================================

        private void btnHam_Click(
            object sender,
            EventArgs e)
        {
            // Focus kesinlikle butonda kalmasın
            ActiveControl =
                null;

            ConfigureHamburgerButton();

            if (!sidebarTransition.Enabled)
            {
                sidebarTransition.Start();
            }
        }

        private void sidebarTransition_Tick(
    object sender,
    EventArgs e)
        {
            int newWidth;

            if (_sidebarExpanded)
            {
                newWidth =
                    sidebar.Width -
                    SidebarAnimationStep;

                if (newWidth <=
                    SidebarCollapsedWidth)
                {
                    newWidth =
                        SidebarCollapsedWidth;

                    sidebar.Width =
                        newWidth;

                    UpdateSidebarButtonWidths();

                    _sidebarExpanded =
                        false;

                    sidebarTransition.Stop();

                    SetSidebarCollapsed();

                    return;
                }
            }
            else
            {
                newWidth =
                    sidebar.Width +
                    SidebarAnimationStep;

                if (newWidth >=
                    SidebarExpandedWidth)
                {
                    newWidth =
                        SidebarExpandedWidth;

                    sidebar.Width =
                        newWidth;

                    UpdateSidebarButtonWidths();

                    _sidebarExpanded =
                        true;

                    sidebarTransition.Stop();

                    SetSidebarExpanded();

                    return;
                }
            }

            sidebar.Width =
                newWidth;

            UpdateSidebarButtonWidths();
        }
        private void SetSidebarCollapsed()
        {
            btnDashboard.Text = "⌂";
            btnGelir.Text = "₺";
            btnGider.Text = "−";
            btnRapor.Text = "▥";
            btnIletisim.Text = "☎";
            btnAyarlar.Text = "⚙";
            btnBilgisayarım.Text = "💻";
            btnCikis.Text = "↪";

            UpdateSidebarButtonWidths();

            SetMenuAlignment(
                PaletteRelativeAlign.Center
            );

            SetMenuPadding(0);

            ConfigureHamburgerButton();
        }
        private void SetSidebarExpanded()
        {

            btnDashboard.Text =
                "⌂     Ana Sayfa";

            btnGelir.Text =
                "₺     Gelir";

            btnGider.Text =
                "−     Gider";

            btnRapor.Text =
                "▥     Rapor";

            btnIletisim.Text =
                "☎     İletişim";

            btnAyarlar.Text =
                "⚙     Ayarlar";

            btnBilgisayarım.Text =
                "💻    Bilgisayarım";

            btnCikis.Text =
                "↪     Çıkış";

            UpdateSidebarButtonWidths();

            SetMenuAlignment(
                PaletteRelativeAlign.Near
            );

            SetMenuPadding(20);

            ConfigureHamburgerButton();
        }

        private void SetMenuPadding(int left)
        {
            KryptonButton[] buttons =
            {
        btnDashboard,
        btnGelir,
        btnGider,
        btnRapor,
        btnIletisim,
        btnAyarlar,
        btnBilgisayarım,
        btnCikis
    };

            foreach (KryptonButton button in buttons)
            {
                button.StateCommon.Content.Padding =
                    new Padding(
                        left,
                        0,
                        0,
                        0
                    );
            }
        }
        private void SetMenuAlignment(
            PaletteRelativeAlign alignment)
        {
            KryptonButton[] buttons =
            {
                btnDashboard,
                btnGelir,
                btnGider,
                btnRapor,
                btnIletisim,
                btnAyarlar,
                btnBilgisayarım,
                btnCikis
            };

            foreach (
                KryptonButton button
                in buttons)
            {
                button.StateCommon
                    .Content
                    .ShortText
                    .TextH =
                    alignment;
            }
        }

        // =========================================================
        // CHILD FORM HOST
        // =========================================================

        private void OpenChildForm(
            Form childForm)
        {
            if (childForm == null)
                return;

            // Aynı form zaten açıksa tekrar oluşturma
            if (_activeChildForm != null &&
                !_activeChildForm.IsDisposed &&
                _activeChildForm.GetType() ==
                childForm.GetType())
            {
                childForm.Dispose();

                _activeChildForm.BringToFront();

                return;
            }



            contentHost.SuspendLayout();

            try
            {
                CloseActiveChildForm();

                _activeChildForm =
                    childForm;

                childForm.TopLevel =
                    false;

                childForm.FormBorderStyle =
                    FormBorderStyle.None;

                childForm.Dock =
                    DockStyle.Fill;

                childForm.ShowInTaskbar =
                    false;

                childForm.FormClosed +=
                    ActiveChildForm_FormClosed;

                EnableDoubleBuffer(
                    childForm
                );

                contentHost.Controls.Clear();

                contentHost.Controls.Add(
                    childForm
                );

                childForm.Show();

                childForm.BringToFront();
            }
            finally
            {
                contentHost.ResumeLayout(
                    true
                );
            }
        }

        private void CloseActiveChildForm()
        {
            if (_activeChildForm == null)
                return;


            Form oldForm =
                _activeChildForm;

            _activeChildForm =
                null;

            oldForm.FormClosed -=
                ActiveChildForm_FormClosed;

            if (!oldForm.IsDisposed)
            {
                oldForm.Close();

                if (!oldForm.IsDisposed)
                {
                    oldForm.Dispose();
                }
            }

            contentHost.Controls.Clear();
        }

        private void ActiveChildForm_FormClosed(
            object sender,
            FormClosedEventArgs e)
        {
            if (ReferenceEquals(
                sender,
                _activeChildForm))
            {
                _activeChildForm =
                    null;
            }
        }

        // =========================================================
        // HEADER
        // =========================================================

        private void SetPageTitle(
            string title,
            string subtitle)
        {
            lblPageTitle.Text =
                title;

            lblPageSubtitle.Text =
                subtitle;
        }

        // =========================================================
        // DASHBOARD
        // =========================================================

        private void OpenDashboard()
        {
            SelectMenuButton(
                btnDashboard
            );

            SetPageTitle(
                "Ana Sayfa",
                "Genel durum ve günlük özet"
            );

            OpenChildForm(
                new FormDashboard()
            );
        }



        private void btnDashboard_Click(
            object sender,
            EventArgs e)
        {
            OpenDashboard();
        }

        // =========================================================
        // GELİR
        // =========================================================

        private void btnGelir_Click(
            object sender,
            EventArgs e)
        {
            SelectMenuButton(
                btnGelir
            );

            SetPageTitle(
                "Gelir",
                "Gelir işlemleri ve satış kayıtları"
            );

            OpenChildForm(
                new FormGelİr()
            );
        }

        // =========================================================
        // GİDER
        // =========================================================

        private void btnGider_Click(
            object sender,
            EventArgs e)
        {
            SelectMenuButton(
                btnGider
            );

            SetPageTitle(
                "Gider",
                "Gider ve masraf işlemleri"
            );

            OpenChildForm(
                new FormGilder()
            );
        }

        // =========================================================
        // RAPOR
        // =========================================================

        private void btnRapor_Click(
            object sender,
            EventArgs e)
        {
            SelectMenuButton(
                btnRapor
            );

            SetPageTitle(
                "Raporlar",
                "Satış ve ödeme performansı"
            );

            OpenChildForm(
                new FormRapor()
            );
        }
        // =========================================================
        // BİLGİSAYARIM
        // =========================================================

        private void btnBilgisayarım_Click(
            object sender,
            EventArgs e)
        {
            SelectMenuButton(
                btnBilgisayarım
            );

            SetPageTitle(
                "Bilgisayarım",
                "Bilgisayar bilgileri ve ayarlar"
            );

            OpenChildForm(
                new FormBilgisayarım()
            );
        }
        // =========================================================
        // Ayarlar
        // =========================================================
        private void btnAyarlar_Click(object sender, EventArgs e)
        {
            SelectMenuButton(
                btnAyarlar
            );

            SetPageTitle(
                "Ayarlar",
                "Sistem ayarları ve yapılandırmalar"
            );

            OpenChildForm(
                new FormAyarlar()
            );

        }

        // =========================================================
        // İLETİŞİM
        // =========================================================

        private void btnIletisim_Click(
            object sender,
            EventArgs e)
        {
            SelectMenuButton(
                btnIletisim
            );

            SetPageTitle(
                "İletişim",
                "İletişim ve destek bilgileri"
            );

            OpenChildForm(
                new FormIleitis()
            );
        }

        // =========================================================
        // EXIT
        // =========================================================

        private void btnCikis_Click(
            object sender,
            EventArgs e)
        {
            OpenLoginForm();
        }

        private void btnUser_Click(
            object sender,
            EventArgs e)
        {
            OpenLoginForm();
        }

        private void OpenLoginForm()
        {
            CloseActiveChildForm();

            Form1 loginForm =
                new Form1();

            loginForm.Show();

            Hide();
        }

        // =========================================================
        // FORM CLOSE
        // =========================================================

        protected override void OnFormClosed(
            FormClosedEventArgs e)
        {
            CloseActiveChildForm();

            base.OnFormClosed(e);
        }
        private void UpdateSidebarButtonWidths()
        {
            KryptonButton[] buttons =
            {
                btnDashboard,
                btnGelir,
                btnGider,
                btnRapor,
                btnIletisim,
                btnBilgisayarım,
                btnCikis
            };

            foreach (KryptonButton button in buttons)
            {
                button.Width = sidebar.Width;
            }
        }
        private void AnaForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Environment.SetEnvironmentVariable(
                "USERNAME",
                null,
                EnvironmentVariableTarget.Process
            );
        }

    }
}