using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace IsTakip.Forms
{
    public partial class BaseForm : Form
    {
        public BaseForm()
        {
            InitializeComponent();
        }

        private void BaseForm_Load(object sender, EventArgs e)
        {
            this.Icon = new Icon(
                Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Resources",
                    "eatzy-logo"
                )
            );
        }
    }
}
