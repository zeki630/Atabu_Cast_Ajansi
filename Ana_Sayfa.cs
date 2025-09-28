using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Diagnostics;
using Microsoft.Data.SqlClient;

namespace Atabu_Cast_Ajansi
{
    public partial class Ana_Sayfa : Form
    {
        public Ana_Sayfa()
        {
            InitializeComponent();
        }
        private bool linkLabel2Tiklandi = false;
        private bool linkLabel3Tiklandi = false;
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            var ps = new ProcessStartInfo("https://www.youtube.com/channel/UCex-5xOgLKQp-kG1u49R0uw")
            {
                UseShellExecute = true,
                Verb = "open"
            };
            Process.Start(ps);
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            var ps = new ProcessStartInfo("https://www.instagram.com/atabucastajansi/")
            {
                UseShellExecute = true,
                Verb = "open"
            };
            Process.Start(ps);
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            var ps = new ProcessStartInfo("https://tr.pinterest.com/atabucastajansi/")
            {
                UseShellExecute = true,
                Verb = "open"
            };
            Process.Start(ps);
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var ps = new ProcessStartInfo("https://www.instagram.com/atabucastajansi/")
            {
                UseShellExecute = true,
                Verb = "open"
            };
            Process.Start(ps);
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            linkLabel2Tiklandi = true;

            Oyuncu_Basvuru_Formu oyuncuBasvuruFormu = new();
            this.Close();
            oyuncuBasvuruFormu.Show();
        }

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            linkLabel3Tiklandi = true;

            Oyuncu_Basvuru_Formu oyuncuBasvuruFormu = new();
            this.Close();
            oyuncuBasvuruFormu.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox5.Text == "" || textBox6.Text == "" || maskedTextBox1.Text == "" || textBox7.Text == "")
            {
                MessageBox.Show("Önemli bilgileri boş geçmeyin lütfen!", caption: "DİKKAT", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                SqlConnection sqlBaglantisi = new("Data Source=.;Initial Catalog=Atabu_Cast_Ajansi;Integrated Security=True");
                sqlBaglantisi.Open();

                string sorgu = "insert into Sikayet (Ad_Soyad, E_Posta, Telefon, Konu, Mesaj) VALUES (@Ad_Soyad, @E_Posta, @Telefon, @Konu, @Mesaj);";

                if (textBox6.Text.Contains("@email.com"))
                {
                    using (SqlCommand sqlEmir = new(sorgu, sqlBaglantisi))
                    {
                        try
                        {
                            sqlEmir.Parameters.AddWithValue("@Ad_Soyad", textBox5.Text);
                            sqlEmir.Parameters.AddWithValue("@E_Posta", textBox6.Text.ToString());
                            sqlEmir.Parameters.AddWithValue("@Telefon", maskedTextBox1.Text);
                            sqlEmir.Parameters.AddWithValue("@Konu", textBox7.Text);
                            sqlEmir.Parameters.AddWithValue("@Mesaj", textBox8.Text);
                            sqlEmir.ExecuteReader();
                        }
                        catch (Exception)
                        {
                            MessageBox.Show("Hatalı bir değer girdiniz!", caption: "HATA", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            throw;
                        }
                    }
                    MessageBox.Show("Bilgiler başarılı bir şekilde aktarılmıştır!\nEn yakın zamanda geri dönüş sağlanacaktır.", caption: "BAŞARILI", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Atabu_Cast_Ajansi atabu_Cast_ = new();
                    this.Close();
                    atabu_Cast_.Show();
                }
                else
                {
                    MessageBox.Show("Lütfen email adresini dogru giriniz!", caption: "EMAIL", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }

                sqlBaglantisi.Close();
            }
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar)
                && !char.IsSeparator(e.KeyChar);
        }

        private void textBox7_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar)
                && !char.IsSeparator(e.KeyChar);
        }

        private void maskedTextBox1_Enter(object sender, EventArgs e)
        {
            this.BeginInvoke((MethodInvoker)delegate ()
            {
                maskedTextBox1.Select(0, 0);
            });
        }

        private void Ana_Sayfa_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(linkLabel2Tiklandi == false && linkLabel3Tiklandi == false)
            {
                Atabu_Cast_Ajansi atabu_Cast_Ajansi = new();
                atabu_Cast_Ajansi.Show();
            }
        }
    }
}
