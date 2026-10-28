
using IsTakip.Services;
using System.Windows.Forms.DataVisualization.Charting;

namespace IsTakip;

public partial class FormDashboard : Form
{
    public FormDashboard()
    {
        InitializeComponent();

    }
    private void FormDashboard_Load(object sender, EventArgs e)
    {
        this.ControlBox = false;
        GetRaportDashboard();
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

        var veriler = await dashboardService.GetGiderListByDateRange();
    }
 


    private void kryptonDataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {

    }
    private async Task GelirGrafikYukle()
    {
        var veriler = await dashboardService.GetGelirListByDateRange();

        chart1.Series.Clear();

        var seri = chart1.Series.Add("Günlük Gelir Sayısı");
        seri.ChartType = SeriesChartType.Column;
        seri.MarkerColor = Color.FromArgb(0, 192, 0);
        foreach (var veri in veriler)
        {
            seri.Points.AddXY(
                veri.date,
                 veri.count

            );
        }

        chart1.ChartAreas[0].AxisX.Interval = 1;
        chart1.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
        chart1.ChartAreas[0].AxisY.Minimum = 0;
        chart1.DataBind();
    }
    private void chart1_Click(object sender, EventArgs e)
    {
        chart1.DataBind();
    }
}
