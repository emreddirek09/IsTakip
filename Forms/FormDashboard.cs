using Krypton.Toolkit;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace IsTakip
{
    public partial class FormDashboard : Form
    {
        public FormDashboard()
        {
            InitializeComponent();

            BuildPage();
        }
        // =====================================================
        // COLORS
        // =====================================================

        private readonly Color PageBackground =
            Color.FromArgb(245, 247, 250);

        private readonly Color SecondaryText =
            Color.FromArgb(107, 114, 128);
        private void FormDashboard_Load(object sender, EventArgs e)
        {
            this.ControlBox = false;
        }


        // =====================================================
        // MAIN PAGE
        // =====================================================

        private void BuildPage()
        {
            KryptonPanel pagePanel =
                new KryptonPanel();

            pagePanel.Dock =
                DockStyle.Fill;

            pagePanel.Padding =
                new Padding(32);

            pagePanel.StateCommon.Color1 =
                PageBackground;

            Controls.Add(pagePanel);


            TableLayoutPanel mainLayout =
                new TableLayoutPanel();

            mainLayout.Dock =
                DockStyle.Fill;

            mainLayout.ColumnCount = 1;
            mainLayout.RowCount = 5;

            mainLayout.BackColor =
                PageBackground;

            mainLayout.RowStyles.Add(
                new RowStyle(
                    SizeType.Absolute,
                    85F));

            mainLayout.RowStyles.Add(
                new RowStyle(
                    SizeType.Absolute,
                    110F));

            mainLayout.RowStyles.Add(
                new RowStyle(
                    SizeType.Absolute,
                    155F));

            mainLayout.RowStyles.Add(
                new RowStyle(
                    SizeType.Absolute,
                    285F));

            mainLayout.RowStyles.Add(
                new RowStyle(
                    SizeType.Percent,
                    100F));

            pagePanel.Controls.Add(mainLayout);

            mainLayout.Controls.Add(
                CreateHeader(),
                0,
                0);


        }


        // =====================================================
        // HEADER
        // =====================================================

        private Control CreateHeader()
        {
            Panel dashPanelHeader =
                new Panel();

            dashPanelHeader.Dock =
                DockStyle.Fill;

            dashPanelHeader.BackColor =
                PageBackground;




            KryptonLabel description =
                new KryptonLabel();

            description.Text =
                "İşletmenizin genel durumunu bu bölümde görüntüleyebilirsiniz.";

            description.Location =
                new Point(2, 43);

            description.StateCommon.ShortText.Font =
                new Font(
                    "Segoe UI",
                    10F);

            description.StateCommon.ShortText.Color1 =
                SecondaryText;


            KryptonLabel date =
                new KryptonLabel();

            date.Text =
                DateTime.Now.ToString(
                    "dd MMMM yyyy, dddd");

            date.AutoSize = true;

            date.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Right;

            date.StateCommon.ShortText.Font =
                new Font(
                    "Segoe UI",
                    10F);

            date.StateCommon.ShortText.Color1 =
                SecondaryText;

            dashPanelHeader.Controls.Add(description);
            dashPanelHeader.Controls.Add(date);


            dashPanelHeader.Resize += delegate
            {
                date.Location =
                    new Point(
                        dashPanelHeader.Width -
                        date.Width -
                        5,
                        15);
            };

            return dashPanelHeader;
        }

        private void kryptonLabel4_Click(object sender, EventArgs e)
        {

        }

        private void dashPanelHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void kryptonPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void kryptonPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void kryptonPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void kryptonPanel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void object_4e2cf785_fa24_483a_b7db_fddbda4788da_Paint(object sender, PaintEventArgs e)
        {

        }

        private void kryptonPictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void kryptonLabel1_Click(object sender, EventArgs e)
        {

        }

        private void kryptonLabel2_Click(object sender, EventArgs e)
        {

        }

        private void kryptonLabel3_Click(object sender, EventArgs e)
        {

        }

        private void kryptonPictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void kryptonLabel5_Click(object sender, EventArgs e)
        {

        }

        private void kryptonLabel6_Click(object sender, EventArgs e)
        {

        }

        private void kryptonPictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void kryptonLabel7_Click(object sender, EventArgs e)
        {

        }

        private void kryptonLabel8_Click(object sender, EventArgs e)
        {

        }

        private void kryptonPictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void kryptonDataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
