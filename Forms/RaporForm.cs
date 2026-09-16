using Krypton.Toolkit;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace IsTakip
{
    public partial class RaptorForm : KryptonForm
    {
        // =====================================================
        // COLORS
        // =====================================================

        private readonly Color PageBackground =
            Color.FromArgb(245, 247, 250);

        private readonly Color CardBackground =
            Color.White;

        private readonly Color PrimaryText =
            Color.FromArgb(17, 24, 39);

        private readonly Color SecondaryText =
            Color.FromArgb(107, 114, 128);

        private readonly Color BorderColor =
            Color.FromArgb(229, 231, 235);

        private readonly Color PrimaryGreen =
            Color.FromArgb(22, 163, 74);

        private readonly Color PrimaryBlue =
            Color.FromArgb(37, 99, 235);

        private readonly Color PrimaryOrange =
            Color.FromArgb(234, 88, 12);

        private readonly Color PrimaryPurple =
            Color.FromArgb(124, 58, 237);


        // =====================================================
        // CONTROLS
        // =====================================================

        private KryptonDateTimePicker dtStart;
        private KryptonDateTimePicker dtEnd;

        private KryptonComboBox cmbReportType;
        private KryptonButton btnReport;

        private KryptonLabel lblTotalSales;
        private KryptonLabel lblOrderCount;
        private KryptonLabel lblCashTotal;
        private KryptonLabel lblCardTotal;

        private KryptonDataGridView dgvReports;


        // =====================================================
        // CONSTRUCTOR
        // =====================================================

        public RaptorForm()
        {
            InitializeForm();
            BuildPage();
        }


        // =====================================================
        // FORM
        // =====================================================

        private void InitializeForm()
        {
            Text = "Eatzy POS - Raporlar";

            StartPosition =
                FormStartPosition.CenterScreen;

            WindowState =
                FormWindowState.Maximized;

            MinimumSize =
                new Size(1200, 750);

            Size =
                new Size(1440, 900);

            BackColor =
                PageBackground;

            AutoScaleMode =
                AutoScaleMode.Dpi;

            Font =
                new Font("Segoe UI", 9F);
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

            mainLayout.Controls.Add(
                CreateFilterSection(),
                0,
                1);

            mainLayout.Controls.Add(
                CreateSummarySection(),
                0,
                2);

            mainLayout.Controls.Add(
                CreateChartsSection(),
                0,
                3);

            mainLayout.Controls.Add(
                CreateGridSection(),
                0,
                4);
        }


        // =====================================================
        // HEADER
        // =====================================================

        private Control CreateHeader()
        {
            Panel panel =
                new Panel();

            panel.Dock =
                DockStyle.Fill;

            panel.BackColor =
                PageBackground;


            KryptonLabel title =
                new KryptonLabel();

            title.Text =
                "Raporlar";

            title.Location =
                new Point(0, 2);

            title.StateCommon.ShortText.Font =
                new Font(
                    "Segoe UI",
                    22F,
                    FontStyle.Bold);

            title.StateCommon.ShortText.Color1 =
                PrimaryText;


            KryptonLabel description =
                new KryptonLabel();

            description.Text =
                "Satış performansını, ödeme dağılımını ve işlem detaylarını görüntüleyin.";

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

            panel.Controls.Add(title);
            panel.Controls.Add(description);
            panel.Controls.Add(date);


            panel.Resize += delegate
            {
                date.Location =
                    new Point(
                        panel.Width -
                        date.Width -
                        5,
                        15);
            };

            return panel;
        }


        // =====================================================
        // FILTER
        // =====================================================

        private Control CreateFilterSection()
        {
            KryptonPanel card =
                CreateCard();

            card.Padding =
                new Padding(20);


            TableLayoutPanel layout =
                new TableLayoutPanel();

            layout.Dock =
                DockStyle.Fill;

            layout.ColumnCount = 5;
            layout.RowCount = 2;

            layout.BackColor =
                CardBackground;

            layout.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    22F));

            layout.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    22F));

            layout.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    26F));

            layout.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    15F));

            layout.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    15F));

            layout.RowStyles.Add(
                new RowStyle(
                    SizeType.Absolute,
                    27F));

            layout.RowStyles.Add(
                new RowStyle(
                    SizeType.Percent,
                    100F));

            card.Controls.Add(layout);


            KryptonLabel lblStart =
                CreateSmallLabel(
                    "Başlangıç Tarihi");

            KryptonLabel lblEnd =
                CreateSmallLabel(
                    "Bitiş Tarihi");

            KryptonLabel lblReport =
                CreateSmallLabel(
                    "Rapor Türü");


            dtStart =
                new KryptonDateTimePicker();

            dtStart.Dock =
                DockStyle.Fill;

            dtStart.Format =
                DateTimePickerFormat.Custom;

            dtStart.CustomFormat =
                "dd MMMM yyyy";

            dtStart.Value =
                DateTime.Today.AddDays(-7);

            dtStart.Margin =
                new Padding(0, 3, 15, 3);


            dtEnd =
                new KryptonDateTimePicker();

            dtEnd.Dock =
                DockStyle.Fill;

            dtEnd.Format =
                DateTimePickerFormat.Custom;

            dtEnd.CustomFormat =
                "dd MMMM yyyy";

            dtEnd.Value =
                DateTime.Today;

            dtEnd.Margin =
                new Padding(0, 3, 15, 3);


            cmbReportType =
                new KryptonComboBox();

            cmbReportType.Dock =
                DockStyle.Fill;

            cmbReportType.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbReportType.Margin =
                new Padding(0, 3, 15, 3);

            cmbReportType.Items.Add(
                "Genel Satış Raporu");

            cmbReportType.Items.Add(
                "Ödeme Yöntemleri");

            cmbReportType.Items.Add(
                "Ürün Satışları");

            cmbReportType.Items.Add(
                "Saatlik Satış");

            cmbReportType.Items.Add(
                "Aylık Özet");

            cmbReportType.SelectedIndex = 0;


            btnReport =
                new KryptonButton();

            btnReport.Text =
                "Raporu Getir";

            btnReport.Dock =
                DockStyle.Fill;

            btnReport.Margin =
                new Padding(0, 3, 15, 3);

            StylePrimaryButton(
                btnReport);


            KryptonButton btnClear =
                new KryptonButton();

            btnClear.Text =
                "Temizle";

            btnClear.Dock =
                DockStyle.Fill;

            btnClear.Margin =
                new Padding(0, 3, 0, 3);

            StyleSecondaryButton(
                btnClear);


            btnReport.Click +=
                BtnReport_Click;

            btnClear.Click +=
                BtnClear_Click;


            layout.Controls.Add(
                lblStart,
                0,
                0);

            layout.Controls.Add(
                lblEnd,
                1,
                0);

            layout.Controls.Add(
                lblReport,
                2,
                0);


            layout.Controls.Add(
                dtStart,
                0,
                1);

            layout.Controls.Add(
                dtEnd,
                1,
                1);

            layout.Controls.Add(
                cmbReportType,
                2,
                1);

            layout.Controls.Add(
                btnReport,
                3,
                1);

            layout.Controls.Add(
                btnClear,
                4,
                1);


            return card;
        }


        // =====================================================
        // SUMMARY CARDS
        // =====================================================

        private Control CreateSummarySection()
        {
            TableLayoutPanel layout =
                new TableLayoutPanel();

            layout.Dock =
                DockStyle.Fill;

            layout.ColumnCount = 4;
            layout.RowCount = 1;

            layout.BackColor =
                PageBackground;

            layout.Padding =
                new Padding(
                    0,
                    15,
                    0,
                    15);


            for (int i = 0; i < 4; i++)
            {
                layout.ColumnStyles.Add(
                    new ColumnStyle(
                        SizeType.Percent,
                        25F));
            }


            KryptonPanel totalCard =
                CreateSummaryCard(
                    "Toplam Satış",
                    "₺ 24.580,40",
                    PrimaryGreen,
                    out lblTotalSales);

            KryptonPanel ordersCard =
                CreateSummaryCard(
                    "Toplam Sipariş",
                    "186",
                    PrimaryPurple,
                    out lblOrderCount);

            KryptonPanel cashCard =
                CreateSummaryCard(
                    "Nakit",
                    "₺ 9.240,20",
                    PrimaryOrange,
                    out lblCashTotal);

            KryptonPanel cardCard =
                CreateSummaryCard(
                    "Kart",
                    "₺ 15.340,20",
                    PrimaryBlue,
                    out lblCardTotal);


            layout.Controls.Add(
                totalCard,
                0,
                0);

            layout.Controls.Add(
                ordersCard,
                1,
                0);

            layout.Controls.Add(
                cashCard,
                2,
                0);

            layout.Controls.Add(
                cardCard,
                3,
                0);


            return layout;
        }


        private KryptonPanel CreateSummaryCard(
            string title,
            string value,
            Color accentColor,
            out KryptonLabel valueLabel)
        {
            KryptonPanel card =
                CreateCard();

            card.Margin =
                new Padding(
                    0,
                    0,
                    15,
                    0);


            Panel accent =
                new Panel();

            accent.Width = 4;

            accent.Dock =
                DockStyle.Left;

            accent.BackColor =
                accentColor;


            KryptonLabel titleLabel =
                new KryptonLabel();

            titleLabel.Text =
                title;

            titleLabel.Location =
                new Point(22, 19);

            titleLabel.StateCommon.ShortText.Font =
                new Font(
                    "Segoe UI",
                    10F);

            titleLabel.StateCommon.ShortText.Color1 =
                SecondaryText;


            valueLabel =
                new KryptonLabel();

            valueLabel.Text =
                value;

            valueLabel.Location =
                new Point(20, 49);

            valueLabel.StateCommon.ShortText.Font =
                new Font(
                    "Segoe UI",
                    20F,
                    FontStyle.Bold);

            valueLabel.StateCommon.ShortText.Color1 =
                PrimaryText;


            KryptonLabel subtitle =
                new KryptonLabel();

            subtitle.Text =
                "Seçili tarih aralığı";

            subtitle.Location =
                new Point(22, 88);

            subtitle.StateCommon.ShortText.Font =
                new Font(
                    "Segoe UI",
                    8.5F);

            subtitle.StateCommon.ShortText.Color1 =
                SecondaryText;


            card.Controls.Add(accent);
            card.Controls.Add(titleLabel);
            card.Controls.Add(valueLabel);
            card.Controls.Add(subtitle);


            return card;
        }


        // =====================================================
        // CHART PLACEHOLDERS
        // =====================================================

        private Control CreateChartsSection()
        {
            TableLayoutPanel layout =
                new TableLayoutPanel();

            layout.Dock =
                DockStyle.Fill;

            layout.ColumnCount = 2;
            layout.RowCount = 1;

            layout.BackColor =
                PageBackground;

            layout.Padding =
                new Padding(
                    0,
                    0,
                    0,
                    15);

            layout.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    40F));

            layout.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    60F));


            KryptonPanel paymentChart =
                CreateChartPlaceholder(
                    "Ödeme Dağılımı",
                    "Nakit ve kart satışlarının dağılımı",
                    "DONUT GRAFİK ALANI");

            paymentChart.Margin =
                new Padding(
                    0,
                    0,
                    15,
                    0);


            KryptonPanel salesChart =
                CreateChartPlaceholder(
                    "Günlük Satış",
                    "Seçili tarih aralığındaki günlük satış performansı",
                    "ÇİZGİ GRAFİK ALANI");

            salesChart.Margin =
                new Padding(
                    0);


            layout.Controls.Add(
                paymentChart,
                0,
                0);

            layout.Controls.Add(
                salesChart,
                1,
                0);


            return layout;
        }


        private KryptonPanel CreateChartPlaceholder(
            string title,
            string description,
            string placeholder)
        {
            KryptonPanel card =
                CreateCard();

            card.Padding =
                new Padding(20);


            KryptonLabel titleLabel =
                new KryptonLabel();

            titleLabel.Text =
                title;

            titleLabel.Location =
                new Point(17, 13);

            titleLabel.StateCommon.ShortText.Font =
                new Font(
                    "Segoe UI",
                    12F,
                    FontStyle.Bold);

            titleLabel.StateCommon.ShortText.Color1 =
                PrimaryText;


            KryptonLabel descriptionLabel =
                new KryptonLabel();

            descriptionLabel.Text =
                description;

            descriptionLabel.Location =
                new Point(18, 41);

            descriptionLabel.StateCommon.ShortText.Font =
                new Font(
                    "Segoe UI",
                    8.5F);

            descriptionLabel.StateCommon.ShortText.Color1 =
                SecondaryText;


            KryptonPanel chartArea =
                new KryptonPanel();

            chartArea.Location =
                new Point(20, 78);

            chartArea.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            chartArea.Size =
                new Size(
                    card.Width - 40,
                    card.Height - 98);

            chartArea.StateCommon.Color1 =
                Color.FromArgb(
                    249,
                    250,
                    251);


            KryptonLabel placeholderLabel =
                new KryptonLabel();

            placeholderLabel.Text =
                placeholder;

            placeholderLabel.AutoSize =
                true;

            placeholderLabel.StateCommon.ShortText.Font =
                new Font(
                    "Segoe UI",
                    9F,
                    FontStyle.Bold);

            placeholderLabel.StateCommon.ShortText.Color1 =
                Color.FromArgb(
                    156,
                    163,
                    175);

            chartArea.Controls.Add(
                placeholderLabel);


            chartArea.Resize += delegate
            {
                placeholderLabel.Location =
                    new Point(
                        Math.Max(
                            0,
                            (chartArea.Width -
                             placeholderLabel.Width) / 2),

                        Math.Max(
                            0,
                            (chartArea.Height -
                             placeholderLabel.Height) / 2));
            };


            card.Controls.Add(titleLabel);
            card.Controls.Add(descriptionLabel);
            card.Controls.Add(chartArea);


            return card;
        }


        // =====================================================
        // GRID
        // =====================================================

        private Control CreateGridSection()
        {
            KryptonPanel card =
                CreateCard();

            card.Padding =
                new Padding(20);


            TableLayoutPanel layout =
                new TableLayoutPanel();

            layout.Dock =
                DockStyle.Fill;

            layout.ColumnCount = 1;
            layout.RowCount = 2;

            layout.BackColor =
                CardBackground;

            layout.RowStyles.Add(
                new RowStyle(
                    SizeType.Absolute,
                    48F));

            layout.RowStyles.Add(
                new RowStyle(
                    SizeType.Percent,
                    100F));

            card.Controls.Add(layout);


            Panel titlePanel =
                new Panel();

            titlePanel.Dock =
                DockStyle.Fill;

            titlePanel.BackColor =
                CardBackground;


            KryptonLabel title =
                new KryptonLabel();

            title.Text =
                "Satış Detayları";

            title.Location =
                new Point(0, 3);

            title.StateCommon.ShortText.Font =
                new Font(
                    "Segoe UI",
                    13F,
                    FontStyle.Bold);

            title.StateCommon.ShortText.Color1 =
                PrimaryText;


            KryptonLabel subtitle =
                new KryptonLabel();

            subtitle.Text =
                "Seçili tarih aralığındaki işlem özeti";

            subtitle.Location =
                new Point(0, 27);

            subtitle.StateCommon.ShortText.Font =
                new Font(
                    "Segoe UI",
                    8.5F);

            subtitle.StateCommon.ShortText.Color1 =
                SecondaryText;


            titlePanel.Controls.Add(title);
            titlePanel.Controls.Add(subtitle);


            dgvReports =
                new KryptonDataGridView();

            dgvReports.Dock =
                DockStyle.Fill;

            dgvReports.ReadOnly =
                true;

            dgvReports.AllowUserToAddRows =
                false;

            dgvReports.AllowUserToDeleteRows =
                false;

            dgvReports.AllowUserToResizeRows =
                false;

            dgvReports.RowHeadersVisible =
                false;

            dgvReports.MultiSelect =
                false;

            dgvReports.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvReports.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvReports.BackgroundColor =
                Color.White;

            dgvReports.BorderStyle =
                BorderStyle.None;

            dgvReports.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvReports.ColumnHeadersHeight =
                44;

            dgvReports.RowTemplate.Height =
                42;


            ConfigureGridStyle();
            ConfigureGridColumns();

            layout.Controls.Add(
                titlePanel,
                0,
                0);

            layout.Controls.Add(
                dgvReports,
                0,
                1);


            LoadDemoData();

            return card;
        }


        private void ConfigureGridColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.Columns.Add(
                CreateColumn(
                    "Tarih",
                    120));

            dgvReports.Columns.Add(
                CreateColumn(
                    "Sipariş",
                    100));

            dgvReports.Columns.Add(
                CreateColumn(
                    "Nakit",
                    100));

            dgvReports.Columns.Add(
                CreateColumn(
                    "Kart",
                    100));

            dgvReports.Columns.Add(
                CreateColumn(
                    "İndirim",
                    100));

            dgvReports.Columns.Add(
                CreateColumn(
                    "Toplam",
                    120));
        }


        private DataGridViewTextBoxColumn CreateColumn(
            string title,
            int minimumWidth)
        {
            DataGridViewTextBoxColumn column =
                new DataGridViewTextBoxColumn();

            column.HeaderText =
                title;

            column.MinimumWidth =
                minimumWidth;

            column.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            return column;
        }


        private void ConfigureGridStyle()
        {
            dgvReports.EnableHeadersVisualStyles =
                false;


            dgvReports.ColumnHeadersDefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor =
                        Color.FromArgb(
                            249,
                            250,
                            251),

                    ForeColor =
                        SecondaryText,

                    Font =
                        new Font(
                            "Segoe UI",
                            9F,
                            FontStyle.Bold),

                    SelectionBackColor =
                        Color.FromArgb(
                            249,
                            250,
                            251),

                    SelectionForeColor =
                        SecondaryText,

                    Padding =
                        new Padding(
                            8,
                            0,
                            8,
                            0)
                };


            dgvReports.DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor =
                        Color.White,

                    ForeColor =
                        PrimaryText,

                    Font =
                        new Font(
                            "Segoe UI",
                            9.5F),

                    SelectionBackColor =
                        Color.FromArgb(
                            239,
                            246,
                            255),

                    SelectionForeColor =
                        PrimaryText,

                    Padding =
                        new Padding(
                            8,
                            0,
                            8,
                            0)
                };


            dgvReports.GridColor =
                BorderColor;
        }


        // =====================================================
        // SAMPLE DATA
        // =====================================================

        private void LoadDemoData()
        {
            dgvReports.Rows.Clear();

            dgvReports.Rows.Add(
                "02.09.2026",
                "24",
                "₺ 1.240,00",
                "₺ 2.180,00",
                "₺ 120,00",
                "₺ 3.300,00");

            dgvReports.Rows.Add(
                "03.09.2026",
                "31",
                "₺ 1.580,00",
                "₺ 2.540,00",
                "₺ 180,00",
                "₺ 3.940,00");

            dgvReports.Rows.Add(
                "04.09.2026",
                "28",
                "₺ 1.310,20",
                "₺ 2.320,20",
                "₺ 90,00",
                "₺ 3.540,40");

            dgvReports.Rows.Add(
                "05.09.2026",
                "35",
                "₺ 1.820,00",
                "₺ 2.850,00",
                "₺ 210,00",
                "₺ 4.460,00");

            dgvReports.Rows.Add(
                "06.09.2026",
                "30",
                "₺ 1.560,00",
                "₺ 2.410,00",
                "₺ 130,00",
                "₺ 3.840,00");

            dgvReports.Rows.Add(
                "07.09.2026",
                "38",
                "₺ 1.730,00",
                "₺ 3.040,00",
                "₺ 290,00",
                "₺ 4.480,00");
        }


        // =====================================================
        // EVENTS
        // =====================================================

        private void BtnReport_Click(
            object sender,
            EventArgs e)
        {
            DateTime start =
                dtStart.Value.Date;

            DateTime end =
                dtEnd.Value.Date;


            if (start > end)
            {
                KryptonMessageBox.Show(
                    "Başlangıç tarihi bitiş tarihinden büyük olamaz.",
                    "Geçersiz Tarih",
                    KryptonMessageBoxButtons.OK,
                    KryptonMessageBoxIcon.Warning);

                return;
            }


            /*
             * Buraya daha sonra database sorgusu gelecek.
             *
             * Örnek:
             *
             * LoadReport(
             *     start,
             *     end,
             *     cmbReportType.Text);
             */
        }


        private void BtnClear_Click(
            object sender,
            EventArgs e)
        {
            dtStart.Value =
                DateTime.Today.AddDays(-7);

            dtEnd.Value =
                DateTime.Today;

            cmbReportType.SelectedIndex =
                0;
        }


        // =====================================================
        // HELPER METHODS
        // =====================================================

        private KryptonPanel CreateCard()
        {
            KryptonPanel panel =
                new KryptonPanel();

            panel.Dock =
                DockStyle.Fill;

            panel.StateCommon.Color1 =
                CardBackground;

            return panel;
        }


        private KryptonLabel CreateSmallLabel(
            string text)
        {
            KryptonLabel label =
                new KryptonLabel();

            label.Text =
                text;

            label.Dock =
                DockStyle.Fill;

            label.StateCommon.ShortText.Font =
                new Font(
                    "Segoe UI",
                    9F);

            label.StateCommon.ShortText.Color1 =
                SecondaryText;

            return label;
        }


        private void StylePrimaryButton(
            KryptonButton button)
        {
            button.StateCommon.Back.Color1 =
                PrimaryGreen;

            button.StateCommon.Back.Color2 =
                PrimaryGreen;

            button.StateCommon.Content.ShortText.Color1 =
                Color.White;

            button.StateCommon.Content.ShortText.Font =
                new Font(
                    "Segoe UI",
                    9.5F,
                    FontStyle.Bold);

            button.StateCommon.Border.Color1 =
                PrimaryGreen;

            button.StateCommon.Border.Color2 =
                PrimaryGreen;

            button.StateCommon.Border.DrawBorders =
                PaletteDrawBorders.All;

            button.StateCommon.Border.Rounding =
                6;
        }


        private void StyleSecondaryButton(
            KryptonButton button)
        {
            button.StateCommon.Back.Color1 =
                Color.White;

            button.StateCommon.Back.Color2 =
                Color.White;

            button.StateCommon.Content.ShortText.Color1 =
                PrimaryText;

            button.StateCommon.Content.ShortText.Font =
                new Font(
                    "Segoe UI",
                    9.5F,
                    FontStyle.Bold);

            button.StateCommon.Border.Color1 =
                BorderColor;

            button.StateCommon.Border.Color2 =
                BorderColor;

            button.StateCommon.Border.DrawBorders =
                PaletteDrawBorders.All;

            button.StateCommon.Border.Rounding =
                6;
        }

        private void RaptorForm_Load(object sender, EventArgs e)
        {

        }
    }
}