namespace IsTakip.Forms
{
    partial class FormBilgisayarım
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormBilgisayarım));
            kryptonPanel1 = new Krypton.Toolkit.KryptonPanel();
            kryptonPanel6 = new Krypton.Toolkit.KryptonPanel();
            kryptonDataGridView1 = new Krypton.Toolkit.KryptonDataGridView();
            ((System.ComponentModel.ISupportInitialize)kryptonPanel1).BeginInit();
            kryptonPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonPanel6).BeginInit();
            kryptonPanel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonDataGridView1).BeginInit();
            SuspendLayout();
            // 
            // kryptonPanel1
            // 
            kryptonPanel1.Controls.Add(kryptonPanel6);
            kryptonPanel1.Location = new Point(2, 1);
            kryptonPanel1.Margin = new Padding(4);
            kryptonPanel1.Name = "kryptonPanel1";
            kryptonPanel1.Dock = DockStyle.Fill;
            kryptonPanel1.Size = new Size(1685, 1010);
            kryptonPanel1.TabIndex = 3;
            // 
            // kryptonPanel6
            // 
            kryptonPanel6.Controls.Add(kryptonDataGridView1);
            kryptonPanel6.Dock = DockStyle.Fill;
            kryptonPanel6.Location = new Point(0, 0);
            kryptonPanel6.Margin = new Padding(4);
            kryptonPanel6.Name = "kryptonPanel6";
            kryptonPanel6.Size = new Size(1685, 1010);
            kryptonPanel6.StateNormal.Color1 = Color.MintCream;
            kryptonPanel6.TabIndex = 3;
            // 
            // kryptonDataGridView1
            // 
            kryptonDataGridView1.BorderStyle = BorderStyle.None;
            kryptonDataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            kryptonDataGridView1.Location = new Point(4, 0);
            kryptonDataGridView1.Margin = new Padding(4);
            kryptonDataGridView1.Name = "kryptonDataGridView1";
            kryptonDataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            kryptonDataGridView1.RowHeadersWidth = 51;
            kryptonDataGridView1.Size = new Size(1657, 968);
            kryptonDataGridView1.TabIndex = 0;
            // 
            // FormBilgisayarım
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = false;
            ClientSize = new Size(1669, 971);
            Controls.Add(kryptonPanel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormBilgisayarım";
            Load += FormBilgisayarım_Load;
            ((System.ComponentModel.ISupportInitialize)kryptonPanel1).EndInit();
            kryptonPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kryptonPanel6).EndInit();
            kryptonPanel6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kryptonDataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Krypton.Toolkit.KryptonPanel kryptonPanel1;
        private Krypton.Toolkit.KryptonPanel kryptonPanel6;
        private Krypton.Toolkit.KryptonDataGridView kryptonDataGridView1;
    }
}