using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace bayrakTahminOyun
{
    public partial class Form3 : Form
    {
        int toplamPuan; public Form3(int puan)
        {
            InitializeComponent();
            toplamPuan = puan;
            lblSonuc.Text = "Puan: " + puan + " / 100";
            System.IO.File.AppendAllText("sonuclar.txt",
    "Puan: " + puan + Environment.NewLine);
        }

        private void btnTekrar_Click(object sender, EventArgs e)
        {
            Form2 oyun = new Form2();
            oyun.Show();
            this.Close();
        }

        private void btnİstatistikleri_Click(object sender, EventArgs e)
        {
            Form4 grafik = new Form4(toplamPuan);
            grafik.Show();

        }

        private void btnIstatistik_Click(object sender, EventArgs e)
        {

        }
    }
}
