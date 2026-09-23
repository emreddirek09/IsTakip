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

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            groupBox1 = new GroupBox();
            btnLogout = new Button();
            btnOK = new Button();
            btnGirisYap = new Button();
            button2 = new Button();
            btnDEL = new Button();
            btnNum9 = new Button();
            btnNum8 = new Button();
            btnNum7 = new Button();
            btnNum6 = new Button();
            btnNum5 = new Button();
            btnNum4 = new Button();
            btnNum3 = new Button();
            btnNum2 = new Button();
            btnNum1 = new Button();
            txtNum = new TextBox();
            comboBoxUser = new ComboBox();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Font = new Font("Arial Rounded MT Bold", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tabControl1.Location = new Point(2, 2);
            tabControl1.Margin = new Padding(3, 4, 3, 4);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1839, 1120);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.Gray;
            tabPage1.BackgroundImage = (Image)resources.GetObject("tabPage1.BackgroundImage");
            tabPage1.BackgroundImageLayout = ImageLayout.Center;
            tabPage1.Controls.Add(groupBox1);
            tabPage1.Font = new Font("Times New Roman", 19.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabPage1.ForeColor = Color.Green;
            tabPage1.Location = new Point(4, 41);
            tabPage1.Margin = new Padding(3, 4, 3, 4);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3, 4, 3, 4);
            tabPage1.Size = new Size(1831, 1075);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Eatzy POS Terminal";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnLogout);
            groupBox1.Controls.Add(btnOK);
            groupBox1.Controls.Add(btnGirisYap);
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(btnDEL);
            groupBox1.Controls.Add(btnNum9);
            groupBox1.Controls.Add(btnNum8);
            groupBox1.Controls.Add(btnNum7);
            groupBox1.Controls.Add(btnNum6);
            groupBox1.Controls.Add(btnNum5);
            groupBox1.Controls.Add(btnNum4);
            groupBox1.Controls.Add(btnNum3);
            groupBox1.Controls.Add(btnNum2);
            groupBox1.Controls.Add(btnNum1);
            groupBox1.Controls.Add(txtNum);
            groupBox1.Controls.Add(comboBoxUser);
            groupBox1.Location = new Point(122, 62);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(379, 722);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            // 
            // btnLogout
            // 
            btnLogout.ForeColor = Color.Red;
            btnLogout.Location = new Point(217, 620);
            btnLogout.Margin = new Padding(3, 4, 3, 4);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(130, 76);
            btnLogout.TabIndex = 14;
            btnLogout.Text = "EXIT";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(240, 464);
            btnOK.Margin = new Padding(3, 4, 3, 4);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(97, 76);
            btnOK.TabIndex = 13;
            btnOK.Text = "CE";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // btnGirisYap
            // 
            btnGirisYap.ForeColor = Color.Black;
            btnGirisYap.Location = new Point(20, 620);
            btnGirisYap.Margin = new Padding(3, 4, 3, 4);
            btnGirisYap.Name = "btnGirisYap";
            btnGirisYap.Size = new Size(191, 76);
            btnGirisYap.TabIndex = 4;
            btnGirisYap.Text = "Login";
            btnGirisYap.UseVisualStyleBackColor = true;
            btnGirisYap.Click += btnGirisYap_Click;
            // 
            // button2
            // 
            button2.Location = new Point(137, 464);
            button2.Margin = new Padding(3, 4, 3, 4);
            button2.Name = "button2";
            button2.Size = new Size(97, 76);
            button2.TabIndex = 12;
            button2.Text = "0";
            button2.UseVisualStyleBackColor = true;
            button2.Click += btnGirisYapNumber_Click;
            // 
            // btnDEL
            // 
            btnDEL.Location = new Point(34, 464);
            btnDEL.Margin = new Padding(3, 4, 3, 4);
            btnDEL.Name = "btnDEL";
            btnDEL.Size = new Size(97, 76);
            btnDEL.TabIndex = 11;
            btnDEL.Text = "C";
            btnDEL.UseVisualStyleBackColor = true;
            btnDEL.Click += btnDEL_Click;
            // 
            // btnNum9
            // 
            btnNum9.Location = new Point(240, 380);
            btnNum9.Margin = new Padding(3, 4, 3, 4);
            btnNum9.Name = "btnNum9";
            btnNum9.Size = new Size(97, 76);
            btnNum9.TabIndex = 10;
            btnNum9.Text = "9";
            btnNum9.UseVisualStyleBackColor = true;
            btnNum9.Click += btnGirisYapNumber_Click;
            // 
            // btnNum8
            // 
            btnNum8.Location = new Point(137, 380);
            btnNum8.Margin = new Padding(3, 4, 3, 4);
            btnNum8.Name = "btnNum8";
            btnNum8.Size = new Size(97, 76);
            btnNum8.TabIndex = 9;
            btnNum8.Text = "8";
            btnNum8.UseVisualStyleBackColor = true;
            btnNum8.Click += btnGirisYapNumber_Click;
            // 
            // btnNum7
            // 
            btnNum7.Location = new Point(34, 380);
            btnNum7.Margin = new Padding(3, 4, 3, 4);
            btnNum7.Name = "btnNum7";
            btnNum7.Size = new Size(97, 76);
            btnNum7.TabIndex = 8;
            btnNum7.Text = "7";
            btnNum7.UseVisualStyleBackColor = true;
            btnNum7.Click += btnGirisYapNumber_Click;
            // 
            // btnNum6
            // 
            btnNum6.Location = new Point(240, 296);
            btnNum6.Margin = new Padding(3, 4, 3, 4);
            btnNum6.Name = "btnNum6";
            btnNum6.Size = new Size(97, 76);
            btnNum6.TabIndex = 7;
            btnNum6.Text = "6";
            btnNum6.UseVisualStyleBackColor = true;
            btnNum6.Click += btnGirisYapNumber_Click;
            // 
            // btnNum5
            // 
            btnNum5.Location = new Point(137, 296);
            btnNum5.Margin = new Padding(3, 4, 3, 4);
            btnNum5.Name = "btnNum5";
            btnNum5.Size = new Size(97, 76);
            btnNum5.TabIndex = 6;
            btnNum5.Text = "5";
            btnNum5.UseVisualStyleBackColor = true;
            btnNum5.Click += btnGirisYapNumber_Click;
            // 
            // btnNum4
            // 
            btnNum4.Location = new Point(34, 296);
            btnNum4.Margin = new Padding(3, 4, 3, 4);
            btnNum4.Name = "btnNum4";
            btnNum4.Size = new Size(97, 76);
            btnNum4.TabIndex = 5;
            btnNum4.Text = "4";
            btnNum4.UseVisualStyleBackColor = true;
            btnNum4.Click += btnGirisYapNumber_Click;
            // 
            // btnNum3
            // 
            btnNum3.Location = new Point(240, 212);
            btnNum3.Margin = new Padding(3, 4, 3, 4);
            btnNum3.Name = "btnNum3";
            btnNum3.Size = new Size(97, 76);
            btnNum3.TabIndex = 4;
            btnNum3.Text = "3";
            btnNum3.UseVisualStyleBackColor = true;
            btnNum3.Click += btnGirisYapNumber_Click;
            // 
            // btnNum2
            // 
            btnNum2.Location = new Point(137, 212);
            btnNum2.Margin = new Padding(3, 4, 3, 4);
            btnNum2.Name = "btnNum2";
            btnNum2.Size = new Size(97, 76);
            btnNum2.TabIndex = 3;
            btnNum2.Text = "2";
            btnNum2.UseVisualStyleBackColor = true;
            btnNum2.Click += btnGirisYapNumber_Click;
            // 
            // btnNum1
            // 
            btnNum1.Location = new Point(34, 212);
            btnNum1.Margin = new Padding(3, 4, 3, 4);
            btnNum1.Name = "btnNum1";
            btnNum1.Size = new Size(97, 76);
            btnNum1.TabIndex = 2;
            btnNum1.Text = "1";
            btnNum1.UseVisualStyleBackColor = true;
            btnNum1.Click += btnGirisYapNumber_Click;
            // 
            // txtNum
            // 
            txtNum.Location = new Point(61, 135);
            txtNum.Margin = new Padding(3, 4, 3, 4);
            txtNum.Name = "txtNum";
            txtNum.Size = new Size(251, 45);
            txtNum.TabIndex = 1;
            txtNum.Enter += btnOK_Click;
            txtNum.KeyPress += txtNum_KeyPress;
            // 
            // comboBoxUser
            // 
            comboBoxUser.FormattingEnabled = true;
            comboBoxUser.Items.AddRange(new object[] { "Administrator", "Eatzy", "Emre" });
            comboBoxUser.Location = new Point(61, 55);
            comboBoxUser.Margin = new Padding(3, 4, 3, 4);
            comboBoxUser.Name = "comboBoxUser";
            comboBoxUser.Size = new Size(251, 45);
            comboBoxUser.TabIndex = 0;
            comboBoxUser.Text = "Emre";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1835, 1055);
            Controls.Add(tabControl1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "ReportApp";
            WindowState = FormWindowState.Maximized;
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.Button btnGirisYap;
        public System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox comboBoxUser;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btnDEL;
        private System.Windows.Forms.Button btnNum9;
        private System.Windows.Forms.Button btnNum8;
        private System.Windows.Forms.Button btnNum7;
        private System.Windows.Forms.Button btnNum6;
        private System.Windows.Forms.Button btnNum5;
        private System.Windows.Forms.Button btnNum4;
        private System.Windows.Forms.Button btnNum3;
        private System.Windows.Forms.Button btnNum2;
        private System.Windows.Forms.Button btnNum1;
        private System.Windows.Forms.TextBox txtNum;
        private System.Windows.Forms.Button btnLogout;
    }
}

