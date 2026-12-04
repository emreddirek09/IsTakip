
using IsTakip.Enum;
using IsTakip.Forms;
using IsTakip.Services;
using Krypton.Toolkit;
using Serilog;
using System.Globalization;
using System.Reflection;

namespace IsTakip;

public partial class AnaForm : BaseForm
{
    private Form _activeChildForm;
    private KryptonButton _activeMenuButton;
     
    private string _sayfaBasligi = string.Empty;
    private string _sayfaAltBasligi = string.Empty;
    private bool _dilSecimiIsleniyor;

    private bool _sidebarExpanded = true;
     
    private bool _cikisSuruyor;

    private const int SidebarExpandedWidth = 250;
    private const int SidebarCollapsedWidth = 68;
     
    private const int SidebarAnimationStep = 18;
     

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

    private int ButonIndex = 0; 
    public AnaForm()
    {
        try
        {
            InitializeComponent();

            // Menü metinleri çevrilmeden ÖNCE tasarım metinlerini kaydet.
            // Aksi hâlde çevrilmiş metin "orijinal" sanılır ve çeviri tablosuna
            // yanlış anahtar olarak yazılır.
            DilService.FormuCevir(this);

            ConfigureRendering();
            ConfigureTheme();
            ConfigureMenuButtons();
            ConfigureHamburgerButton();
            Loglama.Baslat();
            lblUser.Text = $"{DilService.Cevir("Hoş geldiniz")}, {KullaniciGorunenAd()}";

        }
        catch (Exception ex)
        {
            SupportService.HataGoster("Uygulama başlatılırken bir hata oluştu.", ex);
        }

    } 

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
     
    private static string KullaniciGorunenAd()
    {
        if (!string.IsNullOrWhiteSpace(Oturum.GorunenAd))
        {
            return Oturum.GorunenAd;
        }

        return Oturum.GorunenAd;
    }

    private static string? KullaniciRole()
    {
        if (!string.IsNullOrWhiteSpace(Oturum.RolAdi))
        {
            return Oturum.RolAdi;
        }

        return null;
    }
     

    private void AnaForm_Load(
        object sender,
        EventArgs e)
    {
        lblDate.Text =
            DateTime.Now.ToString(
                "dd MMMM yyyy, dddd",
                CultureInfo.GetCultureInfo(DilService.AktifDilKodu)
            );

        DilSeciciDoldur();
        OpenGelir();
    }
     
    private void DilSeciciDoldur()
    {
        _dilSecimiIsleniyor = true;

        try
        {
            comboDil.DataSource = DilService.DilleriGetir().ToList();
            comboDil.DisplayMember = nameof(Entities.Dil.Ad);
            comboDil.ValueMember = nameof(Entities.Dil.Kod);
            comboDil.SelectedValue = DilService.AktifDilKodu;
        }
        finally
        {
            _dilSecimiIsleniyor = false;
        }
    }

    private void comboDil_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_dilSecimiIsleniyor || comboDil.SelectedValue is not string kod)
        {
            return;
        }

        if (string.Equals(kod, DilService.AktifDilKodu, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (!DilService.DilDegistir(kod))
        {
            SupportService.HataGoster( DilService.Cevir("Dil değiştirilemedi."));
            return;
        }
         
        UygulaDil();
    }
     
    private void UygulaDil()
    {
        ConfigureMenuButtons();

        if (_sidebarExpanded)
        {
            SetSidebarExpanded();
        }
        else
        {
            SetSidebarCollapsed();
        }

        lblUser.Text = $"{DilService.Cevir("Hoş geldiniz")}, {KullaniciGorunenAd()}";

        lblDate.Text = DateTime.Now.ToString(
            "dd MMMM yyyy, dddd",
            CultureInfo.GetCultureInfo(DilService.AktifDilKodu));
         
        if (_activeChildForm is { IsDisposed: false } aktif)
        {
            // Kaydedilmemiş veri varsa kullanıcıya sor; veri kaybı sessizce olmasın.
            if (!AltFormuYenidenOlusturabilirMi(aktif))
            {
                comboDil.SelectedValue = DilService.AktifDilKodu;
                return;
            }

            Form? yeni = AltFormuYenidenOlustur(aktif);

            if (yeni is not null)
            {
                string mevcutBaslik = _sayfaBasligi;
                string mevcutAltBaslik = _sayfaAltBasligi;

                // Eski form kapatılmazsa OpenChildForm "aynı tür zaten açık"
                // diyerek yeni örneği atar ve metinler çevrilmez.
                CloseActiveChildForm();

                OpenChildForm(yeni);

                SetPageTitle(mevcutBaslik, mevcutAltBaslik);
                return;
            }

            DilService.FormuCevir(aktif);
        }
    }

    /// <summary>
    /// Açık formdaki kontrollerin türüne göre yeni bir örnek üretir.
    /// Desteklenmeyen tür için null döner (mevcut örnek yalnızca çevrilir).
    /// </summary>
    private static Form? AltFormuYenidenOlustur(Form aktif)
    {
        return aktif switch
        {
            FormDashboard => new FormDashboard(),
            FormRapor => new FormRapor(),
            FormAyarlar => new FormAyarlar(),
            FormGelİr => new FormGelİr(),
            FormGilder => new FormGilder(),
            FormBilgisayarım => new FormBilgisayarım(),
            FormSistemKontrol => new FormSistemKontrol(),
            FormIleitis => new FormIleitis(),
            _ => null
        };
    }

    /// <summary>
    /// Formu yeniden oluşturmadan önce kaydedilmemiş veri olup olmadığını denetler.
    /// Veri varsa kullanıcıya sorar; "Hayır" derse dil değişimi iptal edilir.
    /// </summary>
    private static bool AltFormuYenidenOlusturabilirMi(Form aktif)
    {
        if (!KaydedilmemisVeriVarMi(aktif))
        {
            return true;
        }

        return SupportService.OnayAl(
            DilService.Cevir("Bu ekranda kaydedilmemiş bilgiler var.\nDil değiştirilirse ekran yeniden yüklenecek ve girilen bilgiler silinecek.\n\nDevam etmek istiyor musunuz?"),
            DilService.Cevir("Kaydedilmemiş Veri"));
    }

    /// <summary>
    /// Form içindeki giriş alanlarında doldurulmuş veri var mı?
    /// Yalnızca kayıt formları denetlenir; liste/rapor ekranları veri tutmaz.
    /// </summary>
    private static bool KaydedilmemisVeriVarMi(Form form)
    {
        switch (form)
        {
            case GelirKaydi g:
                return g.KaydedilmemisVeriVarMi();
            case GiderKaydi g:
                return g.KaydedilmemisVeriVarMi();
            case FormAyarlar a:
                return a.KaydedilmemisVeriVarMi();
            default:
                return false;
        }
    }
     

    private void ConfigureTheme()
    {
        BackColor =
            PageBackground;

         sidebar.StateCommon.Color1 =
            SidebarBackground;

        sidebar.StateCommon.Color2 =
            SidebarBackground;

         pnlLogoArea.StateCommon.Color1 =
            SidebarBackground;

        pnlLogoArea.StateCommon.Color2 =
            SidebarBackground;

         pnlMenuArea.StateCommon.Color1 =
            SidebarBackground;

        pnlMenuArea.StateCommon.Color2 =
            SidebarBackground;
         
        pnlBottomArea.StateCommon.Color1 =
            SidebarBackground;

        pnlBottomArea.StateCommon.Color2 =
            SidebarBackground;
         
        mainArea.StateCommon.Color1 =
            PageBackground;

        mainArea.StateCommon.Color2 =
            PageBackground;
         
        header.StateCommon.Color1 =
            Color.White;

        header.StateCommon.Color2 =
            Color.White;
         
        contentHost.BackColor =
            PageBackground;
         
        pnlActiveIndicator.BackColor =
            AccentGreen;
         

        ConfigureHamburgerButton();
         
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
     
    private void ConfigureHamburgerButton()
    {
        Color backColor =
            Color.FromArgb(17, 24, 39);

        btnHam.Size =
            new Size(44, 44);

        btnHam.TabStop = false;
        btnHam.IsSelectable = false;
         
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



        btnHam.OverrideDefault.Back.Color1 = backColor;
        btnHam.OverrideDefault.Back.Color2 = backColor;

        btnHam.OverrideDefault.Border.DrawBorders =
            PaletteDrawBorders.None;

        btnHam.OverrideDefault.Content.ShortText.Color1 =
            Color.White;



        btnHam.StateTracking.Back.Color1 = backColor;
        btnHam.StateTracking.Back.Color2 = backColor;

        btnHam.StateTracking.Border.DrawBorders =
            PaletteDrawBorders.None;

        btnHam.StateTracking.Content.ShortText.Color1 =
            Color.White;



        btnHam.StatePressed.Back.Color1 = backColor;
        btnHam.StatePressed.Back.Color2 = backColor;

        btnHam.StatePressed.Border.DrawBorders =
            PaletteDrawBorders.None;

        btnHam.StatePressed.Content.ShortText.Color1 =
            Color.White;
    }


    private void ConfigureMenuButtons()
    {
        // Metodun tekrar çağrılabilir olması için (dil değişimi) sayaç sıfırlanır.
        ButonIndex = 0;

        ConfigureMenuButton(btnDashboard, MenuGetText.Dashboard);
        ConfigureMenuButton(btnGelir, MenuGetText.Gelir);
        ConfigureMenuButton(btnGider, MenuGetText.Gider);
        ConfigureMenuButton(btnRapor, MenuGetText.Rapor);
        ConfigureMenuButton(btnBilgisayarım, MenuGetText.Bilgisayarim);
        ConfigureMenuButton(btnIletisim, MenuGetText.Iletisim);
        ConfigureMenuButton(btnAyarlar, MenuGetText.Ayarlar);
        ConfigureMenuButton(btnSistemKontrol, MenuGetText.Sistem);
        ConfigureMenuButton(btnCikis, MenuGetText.Cikis);
    }

    private void ConfigureMenuButton(
        KryptonButton button,
        string text)
    {
        
        if (KullaniciRole() == RoleEnum.Staff.ToString() || KullaniciRole() == RoleEnum.Employe.ToString())
        {
            switch (text)
            {
                case MenuGetText.Ayarlar:
                    button.Visible = false;
                    return;
                case MenuGetText.Sistem:
                    button.Visible = false;
                    return;
                case MenuGetText.Rapor:
                    button.Visible = false;
                    return;
                case MenuGetText.Dashboard:
                    button.Visible = false;
                    return;
                default:
                    break;
            }
        }

        button.Location = MenuGetText.MenuLocations[ButonIndex];
        if (text == MenuGetText.Cikis)
        {
            button.Location = new Point(3, 0);

        }
        ButonIndex++;


        button.Text =
            DilService.Cevir(text);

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


        button.OverrideDefault.Back.Color1 =
            SidebarBackground;

        button.OverrideDefault.Back.Color2 =
            SidebarBackground;

        button.OverrideDefault.Border.DrawBorders =
            PaletteDrawBorders.None;

        button.OverrideDefault.Content.ShortText.Color1 =
            MenuText;


        button.StateTracking.Back.Color1 =
            SidebarHover;

        button.StateTracking.Back.Color2 =
            SidebarHover;

        button.StateTracking.Border.DrawBorders =
            PaletteDrawBorders.None;

        button.StateTracking.Content.ShortText.Color1 =
            Color.White;


        button.StatePressed.Back.Color1 =
            SidebarActive;

        button.StatePressed.Back.Color2 =
            SidebarActive;

        button.StatePressed.Border.DrawBorders =
            PaletteDrawBorders.None;

        button.StatePressed.Content.ShortText.Color1 =
            Color.White;
    }
     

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

    private void btnHam_Click(
        object sender,
        EventArgs e)
    { 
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

        btnDashboard.Text = DilService.Cevir(MenuGetText.Dashboard);
        btnGelir.Text = DilService.Cevir(MenuGetText.Gelir);
        btnGider.Text = DilService.Cevir(MenuGetText.Gider);
        btnRapor.Text = DilService.Cevir(MenuGetText.Rapor);
        btnIletisim.Text = DilService.Cevir(MenuGetText.Iletisim);
        btnAyarlar.Text = DilService.Cevir(MenuGetText.Ayarlar);
        btnBilgisayarım.Text = DilService.Cevir(MenuGetText.Bilgisayarim);
        btnCikis.Text = DilService.Cevir(MenuGetText.Cikis);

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
     
    private void OpenChildForm(
        Form childForm)
    {
        if (childForm == null)
            return;
         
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
             
            DilService.FormuCevir(childForm);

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
    private void SetPageTitle(
        string title,
        string subtitle)
    {
        _sayfaBasligi = title;
        _sayfaAltBasligi = subtitle;

        lblPageTitle.Text =
            DilService.Cevir(title);

        lblPageSubtitle.Text =
            DilService.Cevir(subtitle);
    }
     
    private void OpenDashboard()
    {
        SelectMenuButton(
            btnGelir
        );

        SetPageTitle(
            "Ana Sayfa",
            "Genel durum ve günlük özet"
        );

        OpenChildForm(
            new FormDashboard()
        );
    }

    private void OpenGelir()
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

    private void btnDashboard_Click(
        object sender,
        EventArgs e)
    {
        OpenDashboard();
    }
     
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
     
    private void btnSistemKontrol_Click(object sender, EventArgs e)
    {
        SelectMenuButton(
            btnSistemKontrol
        );

        SetPageTitle(
            "Sistem Kontrol Merkezi",
            "Veritabanı, servisler ve uygulama sağlığı"
        );

        OpenChildForm(
            new FormSistemKontrol()
        );
    }
     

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
     

    private void btnCikis_Click(
        object sender,
        EventArgs e)
    {
        CikisYap();
    }

    private void btnUser_Click(
        object sender,
        EventArgs e)
    {
        CikisYap();
    }

    private void CikisYap()
    {
        if (_cikisSuruyor)
        {
            return;
        }

        _cikisSuruyor = true;
        CikisLogla();
        Oturum.Bitir();
        CloseActiveChildForm();
        Close();
    }


    protected override void OnFormClosed(
        FormClosedEventArgs e)
    {
        CloseActiveChildForm();
        base.OnFormClosed(e);
        CikisLogla();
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
            btnCikis,
            btnAyarlar,
            btnSistemKontrol
        };

        foreach (KryptonButton button in buttons)
        {
            button.Width = sidebar.Width;
        }
    }
    private void AnaForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        // Oturum temizlenmeden ÖNCE loglanmalı; aksi hâlde kullanıcı adı null yazılır.
        CikisLogla();
        Oturum.Bitir();
    }

    // Çıkışta üç farklı yerden (buton, FormClosing, FormClosed) çağrılabilir.
    // Bayrak sayesinde yalnızca ilk çağrı log yazar; mükerrer satır oluşmaz.
    private bool _cikisLoglandi;

    private void CikisLogla()
    {
        if (_cikisLoglandi || !Oturum.GirisYapildi)
        {
            return;
        }

        _cikisLoglandi = true;

        // Şablon çevrilmez: çeviri süslü parantezleri bozarsa alan adları kaybolur.
        Log.Information("Çıkış yapan kullanıcı: {KullaniciAdi} | Rol: {RolAdi}",
            Oturum.KullaniciAdi, Oturum.RolAdi);
    }
}