using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Atabu_Cast_Ajansi
{
    public partial class Yonetmen_Uye_Girisi : Form
    {
        public Yonetmen_Uye_Girisi()
        {
            InitializeComponent();
        }
        private bool button2Tıklandı = false;

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "" || textBox5.Text == "")
            {
                MessageBox.Show("Bilgiler boş geçilemez!", caption: "HATA", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (textBox4.Text != textBox5.Text)
            {
                MessageBox.Show("Şifre ve Şifre Tekrarı aynı olmalıdır!", caption: "ŞİFRE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                SqlConnection sqlBaglantisi = new("Data Source=.;Initial Catalog=Atabu_Cast_Ajansi;Integrated Security=True");
                sqlBaglantisi.Open();

                string sorgu = "insert into Yonetmenler_Tablosu (Ismi, Soyismi, Yasi) values (@Ismi, @Soyismi, @Yasi);";

                using (SqlCommand sqlEmir = new(sorgu, sqlBaglantisi))
                {
                    sqlEmir.Parameters.AddWithValue("@Ismi", textBox1.Text);
                    sqlEmir.Parameters.AddWithValue("@Soyismi", textBox2.Text);
                    sqlEmir.Parameters.AddWithValue("@Yasi", Convert.ToInt16(textBox3.Text));
                    sqlEmir.ExecuteReader();
                }

                MessageBox.Show("Kayıt başaralı bir şekilde gerçekleşmiştir!", caption: "KAYIT", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Yonetmen_Girisi yonetmen_Girisi = new();
                this.Close();
                yonetmen_Girisi.ShowDialog();

                sqlBaglantisi.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            button2Tıklandı = true;

            Yonetmen_Girisi yonetmen_Girisi = new();
            this.Close();
            yonetmen_Girisi.ShowDialog();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar)
                && !char.IsSeparator(e.KeyChar);
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar)
                && !char.IsSeparator(e.KeyChar);
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void Yonetmen_Uye_Girisi_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (button2Tıklandı == false)
            {
                Yonetmen_Girisi yonetmen_Girisi = new();
                yonetmen_Girisi.Show();
            }
        }
    }
}
