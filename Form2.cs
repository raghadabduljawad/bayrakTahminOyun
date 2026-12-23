using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace bayrakTahminOyun
{
    public partial class Form2 : Form
    {
        int puan = 0;
        int soru = 1;
        public Form2()
        {
            InitializeComponent();
            BayrakGoster(Properties.Resources.tr,
    "Türkiye", "Fransa", "Almanya", "Tunus");

            button5.Enabled = false;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            CevapKontrol(button1.Text);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CevapKontrol(button2.Text);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            CevapKontrol(button3.Text);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            CevapKontrol(button4.Text);
        }

        private void CevapKontrol(string cevap)
        {
            timer1.Stop();

            if (cevap == dogruCevap)
            {
                puan += 10;
                lblPuan.Text = "Puan: " + puan;
                lblCevap.Text = "Doğru cevap!";
                lblCevap.ForeColor = Color.Green;
            }
            else
            {
                lblCevap.Text = "Yanlış cevap!";
                lblCevap.ForeColor = Color.Red;
            }

            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = true;
        }
        string dogruCevap = "Türkiye";

        private void BayrakGoster(Image resim, string dogru,
            string a, string b, string c)
        {
            lblCevap.Text = "";
            pictureBox1.Image = resim;
            dogruCevap = dogru;

            string[] secenekler = { dogru, a, b, c };
            Random.Shared.Shuffle(secenekler);

            button1.Text = secenekler[0];
            button2.Text = secenekler[1];
            button3.Text = secenekler[2];
            button4.Text = secenekler[3];

            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = true;
            button4.Enabled = true;
            button4.Enabled = true;
            timer1.Stop();
            kalanSure = soru <= 5 ? 10 : 5;
            lblSure.Text = "Süre: " + kalanSure;
            button5.Enabled = false;
            timer1.Start();
        }
        private void button5_Click(object sender, EventArgs e)
        {
            soru++;

            switch (soru)
            {
                case 2:
                    BayrakGoster(Properties.Resources.sy,
                        "Suriye", "Irak", "Mısır", "Ürdün");
                    break;

                case 3:
                    BayrakGoster(Properties.Resources.ps,
                        "Filistin", "Sudan", "Kuveyt", "Lübnan");
                    break;

                case 4:
                    BayrakGoster(Properties.Resources.sa,
                        "Suudi Arabistan", "Pakistan", "İran", "Katar");
                    break;

                case 5:
                    BayrakGoster(Properties.Resources.fr,
                        "Fransa", "İtalya", "Almanya", "Belçika");
                    break;

                case 6:
                    lblSeviye.Text = "Seviye: 2";
                    BayrakGoster(Properties.Resources.ca,
                        "Kanada", "Avusturya", "Peru", "Danimarka");
                    break;

                case 7:
                    BayrakGoster(Properties.Resources.br,
                        "Brezilya", "Arjantin", "Bolivya", "Meksika");
                    break;

                case 8:
                    BayrakGoster(Properties.Resources.it,
                        "İtalya", "İrlanda", "Meksika", "Fransa");
                    break;

                case 9:
                    BayrakGoster(Properties.Resources.jp,
                        "Japonya", "Bangladeş", "Güney Kore", "Çin");
                    break;

                case 10:
                    BayrakGoster(Properties.Resources.macristan,
                        "Macaristan", "Bulgaristan", "İran", "Tacikistan");
                    break;

                default:
                    Form3 sonuc = new Form3(puan);
                    sonuc.Show();
                    this.Hide();
                    break;
            }
        }

        private void lblPuan_Click(object sender, EventArgs e)
        {

        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {

        }

        private void lblSeviye_Click(object sender, EventArgs e)
        {

        }
        int kalanSure = 10;
        private void timer1_Tick(object sender, EventArgs e)
        {
            kalanSure--;
            lblSure.Text = "Süre: " + kalanSure;

            if (kalanSure <= 0)
            {
                timer1.Stop();
                MessageBox.Show("Süre doldu!");
                button5.Enabled = true;
                button5.PerformClick();
            }


        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
