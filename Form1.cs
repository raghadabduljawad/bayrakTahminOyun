using Microsoft.Data.Sqlite;

namespace bayrakTahminOyun
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.BackgroundImageLayout = ImageLayout.Stretch;

            using var baglanti = new SqliteConnection("Data Source=oyun.db");
            baglanti.Open();

            var komut = baglanti.CreateCommand();
            komut.CommandText = "CREATE TABLE IF NOT EXISTS Kullanicilar (KullaniciAdi TEXT PRIMARY KEY, Sifre TEXT)";
            komut.ExecuteNonQuery();
        }
        string kullaniciAdi = "";
        string sifre = "";
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox2.Text.Length < 8)
            {
                MessageBox.Show("Şifre en az 8 karakter olmalıdır!");
                return;
            }
            using var baglanti = new SqliteConnection("Data Source=oyun.db");
            baglanti.Open();

            var komut = baglanti.CreateCommand();
            komut.CommandText = "INSERT OR IGNORE INTO Kullanicilar VALUES (@ad, @sifre)";
            komut.Parameters.AddWithValue("@ad", textBox1.Text);
            komut.Parameters.AddWithValue("@sifre", textBox2.Text);
            if (komut.ExecuteNonQuery() == 0)
            {
                MessageBox.Show("Bu kullanıcı adı zaten kayıtlı!");
                return;
            }

            MessageBox.Show("Kayıt işlemi tamamlandı!");
            textBox1.Clear();
            textBox2.Clear();
            textBox1.Focus();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using var baglanti = new SqliteConnection("Data Source=oyun.db");
            baglanti.Open();

            var komut = baglanti.CreateCommand();
            komut.CommandText = "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @ad AND Sifre = @sifre";
            komut.Parameters.AddWithValue("@ad", textBox1.Text);
            komut.Parameters.AddWithValue("@sifre", textBox2.Text);

            if (Convert.ToInt32(komut.ExecuteScalar()) > 0)
            {
                MessageBox.Show("Giriş başarılı!");
                Form2 oyun = new Form2();
                oyun.FormClosed += (s, args) => this.Close();
                oyun.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre yanlış!");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
