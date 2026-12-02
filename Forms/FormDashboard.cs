
using IsTakip.Forms;
using IsTakip.Services;
using System.Windows.Forms.DataVisualization.Charting;

namespace IsTakip;

public partial class FormDashboard : Form
{
    public FormDashboard()
    {
        InitializeComponent();

    }
    private async void FormDashboard_Load(object sender, EventArgs e)
    {
        this.ControlBox = false;
        await GetRaportDashboard();
    }

    DashboardService dashboardService = new DashboardService();
    private async Task GetRaportDashboard()
    {
        lblGunlukGelir.Text =
       $"{await dashboardService.GetTodayTotalGelir():0} ₺";

        lblAylikOrtalamaGelir.Text =
            $"{await dashboardService.GetCountofMonth():0} ₺";

        lblHaftalikGelir.Text =
            $"{await dashboardService.GetCountofWeek():0} ₺";

        lblGunlukGider.Text =
           $"{await dashboardService.GetTodayTotalGider():0} ₺";

        if (Disposing || IsDisposed)
            return;

        using var loading = new FormLoading(DilService.Cevir("Grafikler hazırlanıyor..."));
        loading.Show(this);
        loading.Refresh();

        try
        {
            await GelirGrafikYukle();
            await GiderGrafikYukle();
            await HaftalikNetKar();
            await HaftalikFinansGrafik();
        }
        catch (Exception ex)
        {
            SupportService.HataGoster("Grafikler yüklenirken hata oluştu.", ex);
        }
        finally
        {
            if (!loading.IsDisposed)
            {
                loading.Close();
            }

            if (!Disposing && !IsDisposed)
            {
                this.Enabled = true;
            }
        }

    }


    private async Task GelirGrafikYukle()
    {
        var veriler = await dashboardService.GetGelirListByDateRange();

        chart1.Series.Clear();

        var seri = chart1.Series.Add(DilService.Cevir("Günlük Gelir Kalemi"));

        seri.ChartType = SeriesChartType.SplineArea;
        seri.Color = Color.FromArgb(65, 38, 208, 170);
        seri.BorderColor = Color.FromArgb(38, 208, 170);
        seri.BorderWidth = 4;

        seri.BackGradientStyle = GradientStyle.TopBottom;
        seri.BackSecondaryColor = Color.FromArgb(10, 16, 25);

        seri.MarkerStyle = MarkerStyle.Circle;
        seri.MarkerSize = 9;
        seri.MarkerColor = Color.FromArgb(38, 208, 170);
        seri.MarkerBorderColor = Color.FromArgb(10, 16, 25);
        seri.MarkerBorderWidth = 2;

        seri["LineTension"] = "0.5";

        if (veriler == null || !veriler.Any())
        {
            seri.Points.Clear();
            return;
        }

        foreach (var veri in veriler)
        {
            int index = seri.Points.AddXY(
                veri.date,
                veri.count
            );
            var point = seri.Points[index];

            // Değeri noktanın üzerinde göster
            if (veri.count > 0)
            {
                point.Label = veri.count.ToString();
                point.LabelForeColor = Color.White;
                point.Font = new Font(
                    "Segoe UI", 11, FontStyle.Bold
                );
            }

            point.ToolTip =
                DilService.Cevir("{0}\nGelir İşlemi: {1}", veri.date, veri.count);
        }

        seri.IsValueShownAsLabel = true;
        seri.LabelForeColor = Color.White;
        seri.Font = new Font("Segoe UI", 11, FontStyle.Bold);

        // 0 değerlerini gizle
        foreach (var point in seri.Points)
        {
            if (point.YValues[0] == 0)
            {
                point.IsValueShownAsLabel = false;
                point.Label = "";
            }
        }
        // Genel görünüm
        chart1.BackColor = Color.FromArgb(16, 24, 39);
        chart1.BorderlineWidth = 0;
        chart1.AntiAliasing = AntiAliasingStyles.All;
        chart1.TextAntiAliasingQuality =
            TextAntiAliasingQuality.High;

        var area = chart1.ChartAreas[0];

        area.BackColor = Color.FromArgb(16, 24, 39);
        area.BorderWidth = 0;

        area.Position.Auto = false;
        area.Position.X = 3;
        area.Position.Y = 5;
        area.Position.Width = 94;
        area.Position.Height = 88;

        // X Ekseni
        area.AxisX.Interval = 1;
        area.AxisX.LabelStyle.Angle = 0;
        area.AxisX.LabelStyle.Font =
            new Font("Segoe UI", 9);

        area.AxisX.LabelStyle.ForeColor =
            Color.FromArgb(150, 165, 190);

        area.AxisX.LineColor = Color.Transparent;
        area.AxisX.MajorTickMark.Enabled = false;
        area.AxisX.MajorGrid.Enabled = false;
        area.AxisX.IsMarginVisible = false;

        // Y Ekseni
        area.AxisY.Minimum = 0;
        area.AxisY.LabelStyle.Font =
            new Font("Segoe UI", 9);

        area.AxisY.LabelStyle.ForeColor =
            Color.FromArgb(150, 165, 190);

        area.AxisY.LineColor = Color.Transparent;
        area.AxisY.MajorTickMark.Enabled = false;

        area.AxisY.MajorGrid.Enabled = true;
        area.AxisY.MajorGrid.LineColor =
            Color.FromArgb(42, 54, 73);

        area.AxisY.MajorGrid.LineDashStyle =
            ChartDashStyle.Dash;

        // Legend gizle
        chart1.Legends.Clear();

        // Modern tooltip
        chart1.GetToolTipText -= Chart1_GetToolTipText;
        chart1.GetToolTipText += Chart1_GetToolTipText;

    }

    private void Chart1_GetToolTipText(
        object sender,
        ToolTipEventArgs e)
    {
        if (e.HitTestResult.ChartElementType ==
            ChartElementType.DataPoint)
        {
            var point = e.HitTestResult.Series.Points[
                e.HitTestResult.PointIndex
            ];

            e.Text = DilService.Cevir("{0}\nİşlem: {1}",
                point.AxisLabel, point.YValues[0].ToString("0"));
        }
    }

    private void chart1_Click(object sender, EventArgs e)
    {
        chart1.DataBind();
    }

    private async Task GiderGrafikYukle()
    {
        var veriler = await dashboardService.GetGiderListByDateRange();

        var chart = chart2HaftalikGiderIslemleri;
        chart.Series.Clear();

        // Dikey çubuklar
        var cubuk = chart.Series.Add(DilService.Cevir("Gider Çizgileri"));
        cubuk.ChartType = SeriesChartType.Column;
        cubuk.Color = Color.FromArgb(251, 113, 133);
        cubuk["PointWidth"] = "0.10";
        cubuk.IsVisibleInLegend = false;

        // Yuvarlak noktalar
        var seri = chart.Series.Add(DilService.Cevir("Günlük Gider Kalemi"));
        seri.ChartType = SeriesChartType.Point;
        seri.Color = Color.FromArgb(251, 113, 133);

        seri.MarkerStyle = MarkerStyle.Circle;
        seri.MarkerSize = 13;
        seri.MarkerColor = Color.FromArgb(251, 113, 133);
        seri.MarkerBorderColor = Color.FromArgb(16, 24, 39);
        seri.MarkerBorderWidth = 3;

        seri.IsVisibleInLegend = false;

        foreach (var veri in veriler)
        {
            cubuk.Points.AddXY(veri.date, veri.count);

            int index = seri.Points.AddXY(
                veri.date,
                veri.count
            );

            var point = seri.Points[index];

            point.ToolTip =
                DilService.Cevir("{0}\nGider İşlemi: {1}", veri.date, veri.count);

            // Sadece sıfırdan büyük değerleri göster
            if (veri.count > 0)
            {
                point.Label = veri.count.ToString();
                point.LabelForeColor =
                    Color.FromArgb(255, 190, 200);

                point.Font = new Font(
                    "Segoe UI", 10, FontStyle.Bold);
            }
            else
            {
                point.MarkerStyle = MarkerStyle.None;
            }
        }

        // Genel tasarım
        chart.BackColor = Color.FromArgb(16, 24, 39);
        chart.BorderlineWidth = 0;
        chart.AntiAliasing = AntiAliasingStyles.All;
        chart.TextAntiAliasingQuality =
            TextAntiAliasingQuality.High;

        var area = chart.ChartAreas[0];

        area.BackColor = Color.FromArgb(16, 24, 39);
        area.BorderWidth = 0;

        // X Ekseni
        area.AxisX.Interval = 1;
        area.AxisX.LabelStyle.Angle = 0;
        area.AxisX.LabelStyle.Font =
            new Font("Segoe UI", 9);

        area.AxisX.LabelStyle.ForeColor =
            Color.FromArgb(150, 165, 190);

        area.AxisX.LineColor = Color.Transparent;
        area.AxisX.MajorGrid.Enabled = false;
        area.AxisX.MajorTickMark.Enabled = false;

        // Y Ekseni
        area.AxisY.Minimum = 0;
        area.AxisY.Interval = 1;

        // Küçük değerlere göre otomatik üst limit
        double max = veriler.Any()
            ? veriler.Max(x => (double)x.count)
            : 0;

        area.AxisY.Maximum = Math.Max(3, Math.Ceiling(max * 1.25));

        area.AxisY.LabelStyle.Font =
            new Font("Segoe UI", 9);

        area.AxisY.LabelStyle.ForeColor =
            Color.FromArgb(150, 165, 190);

        area.AxisY.LineColor = Color.Transparent;
        area.AxisY.MajorTickMark.Enabled = false;

        area.AxisY.MajorGrid.Enabled = true;
        area.AxisY.MajorGrid.LineColor =
            Color.FromArgb(42, 54, 73);

        area.AxisY.MajorGrid.LineDashStyle =
            ChartDashStyle.Dash;

        // Legend kaldır
        chart.Legends.Clear();
    }

    private void chart2HaftalikGiderIslemleri_Click(object sender, EventArgs e)
    {
        chart2HaftalikGiderIslemleri.DataBind();
    }

    private async Task HaftalikNetKar()
    {
        var veriler = (await dashboardService.GetWeeklyNetKarList())
            .OrderBy(x => x.date)
            .ToList();

        chartKar.Series.Clear();
        chartKar.ChartAreas.Clear();
        chartKar.Legends.Clear();

        chartKar.BackColor = Color.FromArgb(15, 23, 42);
        chartKar.AntiAliasing = AntiAliasingStyles.All;

        // Grafik alanını sıfırdan oluştur
        var area = new ChartArea("KarArea");

        area.BackColor = Color.FromArgb(15, 23, 42);

        // X ekseni
        area.AxisX.Minimum = 0.5;
        area.AxisX.Maximum = 7.5;
        area.AxisX.Interval = 1;

        area.AxisX.IsMarginVisible = false;
        area.AxisX.MajorGrid.Enabled = false;
        area.AxisX.MajorTickMark.Enabled = false;
        area.AxisX.LineColor = Color.FromArgb(55, 65, 81);

        area.AxisX.LabelStyle.ForeColor = Color.LightGray;
        area.AxisX.LabelStyle.Font = new Font("Segoe UI", 9);

        // Y ekseni
        area.AxisY.Minimum = double.NaN;
        area.AxisY.Maximum = double.NaN;
        area.AxisY.IsStartedFromZero = true;

        area.AxisY.MajorGrid.Enabled = true;
        area.AxisY.MajorGrid.LineColor =
            Color.FromArgb(45, 55, 72);

        area.AxisY.MajorGrid.LineDashStyle =
            ChartDashStyle.Dash;

        area.AxisY.MajorTickMark.Enabled = false;
        area.AxisY.LineColor = Color.Transparent;

        area.AxisY.LabelStyle.ForeColor = Color.LightGray;
        area.AxisY.LabelStyle.Font = new Font("Segoe UI", 9);
        area.AxisY.LabelStyle.Format = "N0";

        chartKar.ChartAreas.Add(area);

        // Seri
        var seri = new Series(DilService.Cevir("Haftalık Net Kâr"));

        seri.ChartType = SeriesChartType.Column;
        seri.ChartArea = "KarArea";

        seri.XValueType = ChartValueType.Int32;
        seri.YValueType = ChartValueType.Double;

        seri["PointWidth"] = "0.45";

        seri.IsValueShownAsLabel = true;
        seri.LabelForeColor = Color.White;
        seri.Font = new Font("Segoe UI", 9, FontStyle.Bold);

        for (int i = 0; i < veriler.Count; i++)
        {
            var veri = veriler[i];

            // Her günün kendi X konumu var
            int index = seri.Points.AddXY(i + 1, veri.netKar);

            var point = seri.Points[index];

            point.AxisLabel = veri.date.ToString("dd.MM");

            point.Color = veri.netKar >= 0
                ? Color.FromArgb(38, 208, 170)
                : Color.FromArgb(255, 99, 132);

            point.ToolTip =
                DilService.Cevir("{0}\nNet Kâr: {1}", veri.date.ToString("dd.MM.yyyy"), veri.netKar.ToString("N2"));

            // Sıfır değerlerinde etiket karmaşasını önle
            if (veri.netKar == 0)
            {
                point.IsValueShownAsLabel = false;
            }
            else
            {
                point.Label = veri.netKar.ToString("N0");
            }
        }

        chartKar.Series.Add(seri);

        // X eksenini sıfır çizgisine taşımadan altta tut
        area.AxisX.Crossing = double.NaN;

        chartKar.Invalidate();
    }
    private void chartKar_Click(object sender, EventArgs e)
    {
        chartKar.DataBind();
    }
    private async Task HaftalikFinansGrafik()
    {
        var ozet = await dashboardService.GetHaftalikFinansOzeti();

        chartFinans.Series.Clear();
        chartFinans.ChartAreas.Clear();
        chartFinans.Legends.Clear();
        chartFinans.Titles.Clear();

        Color arkaPlan = Color.FromArgb(15, 23, 42);
        Color gelirRenk = Color.FromArgb(38, 208, 170);
        Color giderRenk = Color.FromArgb(251, 113, 133);

        chartFinans.BackColor = arkaPlan;
        chartFinans.AntiAliasing = AntiAliasingStyles.All;
        chartFinans.TextAntiAliasingQuality =
            TextAntiAliasingQuality.High;
          
        var area = new ChartArea("FinansArea")
        {
            BackColor = arkaPlan
        };

        chartFinans.ChartAreas.Add(area);
         
        var seri = new Series("Finans")
        {
            ChartType = SeriesChartType.Doughnut,
            ChartArea = "FinansArea",
            IsValueShownAsLabel = false
        };

        seri["DoughnutRadius"] = "65";
        seri["PieLabelStyle"] = "Disabled";
        seri["PieStartAngle"] = "270";

        decimal gelir = Math.Max(0, ozet.ToplamGelir);
        decimal gider = Math.Max(0, ozet.ToplamGider);

        if (gelir + gider > 0)
        {
            int gelirIndex = seri.Points.AddY(gelir);
            seri.Points[gelirIndex].Color = gelirRenk;
            seri.Points[gelirIndex].LegendText = "Gelir";
            seri.Points[gelirIndex].ToolTip =
                $"Toplam Gelir: {ozet.ToplamGelir:N2} ₺";

            int giderIndex = seri.Points.AddY(gider);
            seri.Points[giderIndex].Color = giderRenk;
            seri.Points[giderIndex].LegendText = "Gider";
            seri.Points[giderIndex].ToolTip =
                $"Toplam Gider: {ozet.ToplamGider:N2} ₺";
        }
        else
        {
            int index = seri.Points.AddY(1);
            seri.Points[index].Color =
                Color.FromArgb(55, 65, 81);
            seri.Points[index].LegendText = "Veri Yok";
        }

        chartFinans.Series.Add(seri);

        // Açıklama
        var legend = new Legend("FinansLegend")
        {
            Docking = Docking.Bottom,
            Alignment = StringAlignment.Center,
            BackColor = arkaPlan,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10)
        };

        chartFinans.Legends.Add(legend);
         

        // Net kâr ve kâr marjı
        var altBaslik = new Title
        {
            Text = DilService.Cevir("Net Kâr: {0} ₺    |    Kâr Marjı: %{1}",
                ozet.NetKar.ToString("N2"), ozet.KarMarji.ToString("N1")),
            Docking = Docking.Bottom,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = ozet.NetKar >= 0
                ? gelirRenk
                : giderRenk
        };

        chartFinans.Titles.Add(altBaslik);

        chartFinans.Invalidate();
    }
    private void chartFinans_Click(object sender, EventArgs e)
    {
        chart2HaftalikGiderIslemleri.DataBind();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        base.OnFormClosed(e);
    }
}
