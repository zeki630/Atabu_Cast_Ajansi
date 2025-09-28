using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Atabu_Cast_Ajansi
{
    public partial class Oyuncu_Basvuru_Formu : Form
    {
        string sonDizin;
        string dosyaAdi;
        private bool button2Basıldı = false;
        private bool button1Basıldı = false;

        public Oyuncu_Basvuru_Formu()
        {
            InitializeComponent();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
            {
                radioButton1.BackColor = Color.Pink;
            }
            else
            {
                radioButton1.BackColor = Color.WhiteSmoke;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked == true)
            {
                radioButton2.BackColor = Color.Blue;
            }
            else
            {
                radioButton2.BackColor = Color.WhiteSmoke;
            }
        }

        public byte[] ImageToByteArray(Image resim)
        {
            MemoryStream ms = new();
            resim.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
            return ms.ToArray();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            button1Basıldı = true;

            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "" || textBox5.Text == "" || textBox6.Text == "" || (radioButton1.Checked == false && radioButton2.Checked == false) || comboBox2.SelectedItem == null || pictureBox1.Image == null)
            {
                MessageBox.Show("Bilgiler boş geçilemez!", caption: "HATA", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                if (radioButton1.Checked == true)
                {
                    SqlConnection sqlBaglanti = new("Data Source=.;Initial Catalog=Atabu_Cast_Ajansi;Integrated Security=True");
                    sqlBaglanti.Open();

                    string sorgu = "insert into Cast_Tablosu (Adi, Soyadi, Yasi, Boyu, Kilosu, Telefon_Numarasi, Uyrugu, Cinsiyeti, Fotograf, Cast_Turu) values (@Adi, @Soyadi, @Yasi, @Boyu, @Kilosu, @Telefon_Numarasi, @Uyrugu, @Cinsiyeti, @Fotograf, @Cast_Turu);";

                    using (SqlCommand sqlEmir = new(sorgu, sqlBaglanti))
                    {
                        if ((Convert.ToInt32(textBox3.Text) < 100 && Convert.ToInt32(textBox3.Text) > 0) && (Convert.ToInt32(textBox4.Text) > 0 && Convert.ToInt32(textBox4.Text) < 250) && (Convert.ToInt32(textBox5.Text) > 0 && Convert.ToInt32(textBox5.Text) < 600))
                        {
                            sqlEmir.Parameters.AddWithValue("@Adi", textBox1.Text);
                            sqlEmir.Parameters.AddWithValue("@Soyadi", textBox2.Text);
                            sqlEmir.Parameters.AddWithValue("@Yasi", Convert.ToInt32(textBox3.Text));
                            sqlEmir.Parameters.AddWithValue("@Boyu", Convert.ToInt32(textBox4.Text));
                            sqlEmir.Parameters.AddWithValue("@Kilosu", Convert.ToInt32(textBox5.Text));
                            sqlEmir.Parameters.AddWithValue("@Telefon_Numarasi", maskedTextBox1.Text);
                            sqlEmir.Parameters.AddWithValue("@Uyrugu", textBox6.Text);
                            sqlEmir.Parameters.AddWithValue("@Cinsiyeti", radioButton1.Text);
                            sqlEmir.Parameters.AddWithValue("@Fotograf", ImageToByteArray(pictureBox1.Image));
                            sqlEmir.Parameters.AddWithValue("@Cast_Turu", comboBox2.SelectedItem);
                            sqlEmir.ExecuteReader();

                            MessageBox.Show("Kayıt başarılı bir şekilde eklenmiştir.", caption: "KAYIT", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            Katalog oyuncular = new();
                            this.Close();
                            oyuncular.Show();
                        }
                        else
                        {
                            MessageBox.Show("Yaş 100 ile 0: Boy 250 ile 0 ve Kilo 600 ile 0 arasında olmalıdır!", caption: "YAŞ/BOY/KİLO", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        }
                    }

                    sqlBaglanti.Close();
                }
                if (radioButton2.Checked == true)
                {
                    SqlConnection sqlBaglanti = new("Data Source=.;Initial Catalog=Atabu_Cast_Ajansi;Integrated Security=True");
                    sqlBaglanti.Open();

                    string sorgu = "insert into Cast_Tablosu (Adi, Soyadi, Yasi, Boyu, Kilosu, Telefon_Numarasi, Uyrugu, Cinsiyeti, Fotograf, Cast_Turu) values (@Adi, @Soyadi, @Yasi, @Boyu, @Kilosu, @Telefon_Numarasi, @Uyrugu, @Cinsiyeti, @Fotograf, @Cast_Turu);";

                    using (SqlCommand sqlEmir = new(sorgu, sqlBaglanti))
                    {
                        if ((Convert.ToInt32(textBox3.Text) < 100 && Convert.ToInt32(textBox3.Text) > 0) && (Convert.ToInt32(textBox4.Text) > 0 && Convert.ToInt32(textBox4.Text) < 250) && (Convert.ToInt32(textBox5.Text) > 0 && Convert.ToInt32(textBox5.Text) < 600))
                        {
                            sqlEmir.Parameters.AddWithValue("@Adi", textBox1.Text);
                            sqlEmir.Parameters.AddWithValue("@Soyadi", textBox2.Text);
                            sqlEmir.Parameters.AddWithValue("@Yasi", Convert.ToInt32(textBox3.Text));
                            sqlEmir.Parameters.AddWithValue("@Boyu", Convert.ToInt32(textBox4.Text));
                            sqlEmir.Parameters.AddWithValue("@Kilosu", Convert.ToInt32(textBox5.Text));
                            sqlEmir.Parameters.AddWithValue("@Telefon_Numarasi", maskedTextBox1.Text);
                            sqlEmir.Parameters.AddWithValue("@Uyrugu", textBox6.Text);
                            sqlEmir.Parameters.AddWithValue("@Cinsiyeti", radioButton2.Text);
                            sqlEmir.Parameters.AddWithValue("@Fotograf", ImageToByteArray(pictureBox1.Image));
                            sqlEmir.Parameters.AddWithValue("@Cast_Turu", comboBox2.SelectedItem);
                            sqlEmir.ExecuteReader();

                            MessageBox.Show("Kayıt başarılı bir şekilde eklenmiştir.", caption: "KAYIT", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            Katalog oyuncular = new();
                            this.Close();
                            oyuncular.Show();
                        }
                        else
                        {
                            MessageBox.Show("Yaş 100 ile 0: Boy 250 ile 0 ve Kilo 600 ile 0 arasında olmalıdır!", caption: "YAŞ/BOY/KİLO", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        }
                    }

                    sqlBaglanti.Close();
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            button2Basıldı = true;

            Katalog katalog = new();
            this.Close();
            katalog.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dosyaGezginiAc = new();
            dosyaGezginiAc.Filter = "Image Files(*.png; *.jpg; *.bmp; *.jpeg)|*.png; *.jpg; *.bmp; *.jpeg";

            if (sonDizin == null)
            {
                dosyaGezginiAc.InitialDirectory = @"C:\";
            }
            else
            {
                dosyaGezginiAc.InitialDirectory = sonDizin;
            }

            if (dosyaGezginiAc.ShowDialog() == DialogResult.OK)
            {
                dosyaAdi = Path.GetFullPath(dosyaGezginiAc.FileName);
                sonDizin = dosyaGezginiAc.FileName;
                pictureBox1.Image = new Bitmap(dosyaGezginiAc.FileName);
            }
            else if (dosyaAdi != null)
            {
                Image resim = Image.FromFile(dosyaAdi);
                byte[] byteResim = ImageToByteArray(resim);
            }
        }

        private void Oyuncu_Basvuru_Formu_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (button2Basıldı == false && button1Basıldı == false)
            {
                DialogResult diyalogSonucu = MessageBox.Show("Çıkış yapmak üzeresiniz: Emin misiniz?", caption: "DİKKAT", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (diyalogSonucu == DialogResult.Yes)
                {
                    Katalog katalog = new();
                    katalog.Show();
                }
                else
                {
                    e.Cancel = true;
                }
            }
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

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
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
    }
}
