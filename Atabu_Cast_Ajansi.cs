namespace Atabu_Cast_Ajansi
{
    public partial class Atabu_Cast_Ajansi : Form
    {
        public Atabu_Cast_Ajansi()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Yonetmen_Girisi yonetmen_Girisi = new();
            this.Hide();
            yonetmen_Girisi.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Ana_Sayfa menu = new();
            this.Hide();
            menu.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void Atabu_Cast_Ajansi_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Katalog katalog = new();
            this.Hide();
            katalog.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Egitim egitim = new();
            this.Hide();
            egitim.Show();
        }

        private void Atabu_Cast_Ajansi_FormClosed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(0);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Oyuncu_Basvuru_Formu oyuncu_Basvuru_Formu = new();
            this.Hide();
            oyuncu_Basvuru_Formu.Show();
        }
    }
}