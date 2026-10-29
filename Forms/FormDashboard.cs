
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
        await GelirGrafikYukle();
        await GiderGrafikYukle();
    }



    private void kryptonDataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {

    }
    //private async Task GelirGrafikYukle()
    //{
    //    var veriler = await dashboardService.GetGelirListByDateRange();

    //    chart1.Series.Clear();

    //    var seri = chart1.Series.Add("Günlük Gelir Kalemi");
    //    seri.ChartType = SeriesChartType.Column;
    //    seri.MarkerColor = Color.FromArgb(0, 192, 0);
    //    foreach (var veri in veriler)
    //    {
    //        seri.Points.AddXY(
    //            veri.date,
    //             veri.count

    //        );
    //    }

    //    chart1.ChartAreas[0].AxisX.Interval = 1;
    //    chart1.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
    //    chart1.ChartAreas[0].AxisY.Minimum = 0;

    //}

    private async Task GelirGrafikYukle()
    {
        try
        {
            var veriler = await dashboardService.GetGelirListByDateRange();

            chart1.Series.Clear();

            var seri = chart1.Series.Add("Günlük Gelir Kalemi");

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
                    $"{veri.date}\nGelir İşlemi: {veri.count}";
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
        catch (Exception)
        {

            throw;
        }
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

            e.Text = $"{point.AxisLabel}\n" +
                     $"İşlem: {point.YValues[0]:0}";
        }
    }

    private void chart1_Click(object sender, EventArgs e)
    {
        chart1.DataBind();
    }
    //private async Task GiderGrafikYukle()
    //{
    //    var veriler = await dashboardService.GetGiderListByDateRange();

    //    chart2HaftalikGiderIslemleri.Series.Clear();

    //    var seri = chart2HaftalikGiderIslemleri.Series.Add("Günlük Gider Kalemi");
    //    seri.ChartType = SeriesChartType.Column;
    //    seri.MarkerColor = Color.FromArgb(0, 192, 0);
    //    foreach (var veri in veriler)
    //    {
    //        seri.Points.AddXY(
    //            veri.date,
    //             veri.count

    //        );
    //    }

    //    chart2HaftalikGiderIslemleri.ChartAreas[0].AxisX.Interval = 1;
    //    chart2HaftalikGiderIslemleri.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
    //    chart2HaftalikGiderIslemleri.ChartAreas[0].AxisY.Minimum = 0;

    //}


    private async Task GiderGrafikYukle()
    {
        var veriler = await dashboardService.GetGiderListByDateRange();

        var chart = chart2HaftalikGiderIslemleri;
        chart.Series.Clear();

        // Dikey çubuklar
        var cubuk = chart.Series.Add("Gider Çizgileri");
        cubuk.ChartType = SeriesChartType.Column;
        cubuk.Color = Color.FromArgb(251, 113, 133);
        cubuk["PointWidth"] = "0.10";
        cubuk.IsVisibleInLegend = false;

        // Yuvarlak noktalar
        var seri = chart.Series.Add("Günlük Gider Kalemi");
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
                $"{veri.date}\nGider İşlemi: {veri.count}";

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
}
