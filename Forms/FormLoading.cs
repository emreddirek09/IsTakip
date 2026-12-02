using IsTakip.Services;

namespace IsTakip.Forms;

public partial class FormLoading : Form
{
    private ProgressBar progressBar1;
    private Label lblMesaj;

    public FormLoading(string? mesaj = null)
    {
        InitializeComponent();

        // Varsayılan metin aktif dile göre üretilir.
        BilesenleriOlustur(mesaj ?? DilService.Cevir("Veriler yükleniyor, lütfen bekleyin..."));
    }

    private void BilesenleriOlustur(string mesaj)
    {
        this.ClientSize = new Size(320, 110);
        this.FormBorderStyle = FormBorderStyle.None;
        this.StartPosition = FormStartPosition.Manual;
        this.Location = new Point(800, 450);
        this.BackColor = Color.White;
        this.Padding = new Padding(15);

        this.Paint += (s, e) =>
        {
            using (Pen pen = new Pen(Color.FromArgb(210, 210, 210), 1))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, this.Width - 1, this.Height - 1);
            }
        };

        lblMesaj = new Label();
        lblMesaj.Text = mesaj;
        lblMesaj.ForeColor = Color.FromArgb(60, 60, 60);
        lblMesaj.Location = new Point(20, 25);
        lblMesaj.Size = new Size(280, 25);
        lblMesaj.TextAlign = ContentAlignment.MiddleCenter;
        this.Controls.Add(lblMesaj);

        progressBar1 = new ProgressBar();
        progressBar1.Style = ProgressBarStyle.Marquee;
        progressBar1.MarqueeAnimationSpeed = 30;
        progressBar1.Location = new Point(25, 65);
        progressBar1.Size = new Size(270, 22);
        this.Controls.Add(progressBar1);
    }

    private void FormLoading_Load(object sender, EventArgs e)
    {

    }
}