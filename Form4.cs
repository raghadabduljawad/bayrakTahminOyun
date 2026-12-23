using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace bayrakTahminOyun
{
    public partial class Form4 : Form
    {
        public Form4(int puan)
        {
            InitializeComponent();

            formsPlot1.Plot.Add.Bar(1, puan);
            formsPlot1.Plot.Add.Bar(2, 100 - puan);

            formsPlot1.Plot.Axes.Bottom.SetTicks(
                new double[] { 1, 2 },
                new string[] { "Kazanılan", "Kaybedilen" });

            formsPlot1.Plot.YLabel("Puan");
            formsPlot1.Refresh();
        }
    }
}
