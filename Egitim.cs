using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Atabu_Cast_Ajansi
{
    public partial class Egitim : Form
    {
        string sonDizin;
        string dosyaAdi;

        public Egitim()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if ((radioButton1.Checked == false && radioButton2.Checked == false) || textBox2.Text == "" || maskedTextBox1.Text == "" || textBox4.Text == "" || comboBox1.SelectedItem == null || pictureBox1.Image == null)
            {
                MessageBox.Show("Bilgiler boş geçilemez!", caption: "HATA", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (radioButton1.Checked == true)
                {
                    SqlConnection sqlBaglanti = new("Data Source=.;Initial Catalog=Atabu_Cast_Ajansi;Integrated Security=True");
                    sqlBaglanti.Open();

                    string sorgu = "insert into DiksiyonEgitimiBasvurusu (Cinsiyet, Ad_Soyad, Dogum_Tarihi, E_Posta, Cep_Telefonu, Adres, Sehir, Resim) values (@Cinsiyet, @Ad_Soyad, @Dogum_Tarihi, @E_Posta, @Cep_Telefonu, @Adres, @Sehir, @Resim);";
                    SqlCommand sqlEmir = new(sorgu, sqlBaglanti);

                    if (textBox3.Text.Contains("@email.com") == true)
                    {
                        sqlEmir.Parameters.AddWithValue("@Cinsiyet", radioButton1.Text);
                        sqlEmir.Parameters.AddWithValue("@Ad_Soyad", textBox2.Text);
                        sqlEmir.Parameters.AddWithValue("@Dogum_Tarihi", dateTimePicker1.Text);
                        sqlEmir.Parameters.AddWithValue("@E_Posta", textBox3.Text);
                        sqlEmir.Parameters.AddWithValue("@Cep_Telefonu", maskedTextBox1.Text);
                        sqlEmir.Parameters.AddWithValue("@Adres", textBox4.Text);
                        sqlEmir.Parameters.AddWithValue("@Sehir", comboBox1.SelectedItem);
                        sqlEmir.Parameters.AddWithValue("@Resim", ImageToByteArray(pictureBox1.Image));
                        sqlEmir.ExecuteReader();

                        MessageBox.Show("Diksiyon Eğitimi başvurunuz başarılı bir şekilde eklenmiştir.", caption: "DİKSİYON", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("E-Posta adresinizi kontrol ediniz!", caption: "E-POSTA", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }

                    sqlBaglanti.Close();
                }
                if (radioButton2.Checked == true)
                {
                    SqlConnection sqlBaglanti = new("Data Source=.;Initial Catalog=Atabu_Cast_Ajansi;Integrated Security=True");
                    sqlBaglanti.Open();

                    string sorgu = "insert into DiksiyonEgitimiBasvurusu (Cinsiyet, Ad_Soyad, Dogum_Tarihi, E_Posta, Cep_Telefonu, Adres, Sehir, Resim) values (@Cinsiyet, @Ad_Soyad, @Dogum_Tarihi, @E_Posta, @Cep_Telefonu, @Adres, @Sehir, @Resim);";
                    SqlCommand sqlEmir = new(sorgu, sqlBaglanti);

                    if (textBox3.Text.Contains("@email.com") == true)
                    {
                        sqlEmir.Parameters.AddWithValue("@Cinsiyet", radioButton2.Text);
                        sqlEmir.Parameters.AddWithValue("@Ad_Soyad", textBox2.Text);
                        sqlEmir.Parameters.AddWithValue("@Dogum_Tarihi", dateTimePicker1.Text);
                        sqlEmir.Parameters.AddWithValue("@E_Posta", textBox3.Text);
                        sqlEmir.Parameters.AddWithValue("@Cep_Telefonu", maskedTextBox1.Text);
                        sqlEmir.Parameters.AddWithValue("@Adres", textBox4.Text);
                        sqlEmir.Parameters.AddWithValue("@Sehir", comboBox1.SelectedItem);
                        sqlEmir.Parameters.AddWithValue("@Resim", ImageToByteArray(pictureBox1.Image));
                        sqlEmir.ExecuteReader();

                        MessageBox.Show("Diksiyon Eğitimi başvurunuz başarılı bir şekilde eklenmiştir.", caption: "DİKSİYON", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("E-Posta adresinizi kontrol ediniz!", caption: "E-POSTA", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                    sqlBaglanti.Close();
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dosyaGezginiAc = new();
            dosyaGezginiAc.Filter = "Image Files(*.png; *.jpg; *.bmp; *jpeg)|*.png; *.jpg; *.bmp; *.jpeg";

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
            if (dosyaAdi != null)
            {
                Image resim = Image.FromFile(dosyaAdi);
                byte[] byteResim = ImageToByteArray(resim);
            }
        }

        public static byte[] ImageToByteArray(Image resim)
        {
            MemoryStream ms = new();
            resim.Save(ms, ImageFormat.Jpeg);
            return ms.ToArray();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                radioButton1.BackColor = Color.Pink;
            }
            else
            {
                radioButton1.BackColor = Color.White;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                radioButton2.BackColor = Color.Blue;
            }
            else
            {
                radioButton2.BackColor = Color.White;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if ((radioButton4.Checked == false && radioButton3.Checked == false) || textBox7.Text == "" || maskedTextBox2.Text == "" || textBox5.Text == "" || comboBox2.SelectedItem == null || pictureBox2.Image == null)
            {
                MessageBox.Show("Bilgiler boş geçilemez!", caption: "HATA", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (radioButton4.Checked == true)
                {
                    SqlConnection sqlBaglanti = new("Data Source=.;Initial Catalog=Atabu_Cast_Ajansi;Integrated Security=True");
                    sqlBaglanti.Open();

                    string sorgu = "insert into OyunculukEgitimiBasvurusu (Cinsiyet, Ad_Soyad, Dogum_Tarihi, E_Posta, Cep_Telefonu, Adres, Sehir, Resim) values (@Cinsiyet, @Ad_Soyad, @Dogum_Tarihi, @E_Posta, @Cep_Telefonu, @Adres, @Sehir, @Resim);";
                    SqlCommand sqlEmir = new(sorgu, sqlBaglanti);

                    if (textBox6.Text.Contains("@email.com") == true)
                    {
                        try
                        {
                            sqlEmir.Parameters.AddWithValue("@Cinsiyet", radioButton4.Text);
                            sqlEmir.Parameters.AddWithValue("@Ad_Soyad", textBox7.Text);
                            sqlEmir.Parameters.AddWithValue("@Dogum_Tarihi", dateTimePicker2.Text);
                            sqlEmir.Parameters.AddWithValue("@E_Posta", textBox6.Text);
                            sqlEmir.Parameters.AddWithValue("@Cep_Telefonu", maskedTextBox2.Text);
                            sqlEmir.Parameters.AddWithValue("@Adres", textBox5.Text);
                            sqlEmir.Parameters.AddWithValue("@Sehir", comboBox2.SelectedItem);
                            sqlEmir.Parameters.AddWithValue("@Resim", ImageToByteArray(pictureBox2.Image));
                            sqlEmir.ExecuteReader();
                        }
                        catch (Exception)
                        {
                            MessageBox.Show("Hatalı bir değer girdiniz!", caption: "HATA", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            throw;
                        }
                        MessageBox.Show("Oyunculuk Eğitimi başvurunuz başarılı bir şekilde eklenmiştir.", caption: "OYUNCULUK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("E-Posta adresinizi kontrol ediniz!", caption: "E-POSTA", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                    sqlBaglanti.Close();
                }
                if (radioButton3.Checked == true)
                {
                    SqlConnection sqlBaglanti = new("Data Source=.;Initial Catalog=Atabu_Cast_Ajansi;Integrated Security=True");
                    sqlBaglanti.Open();

                    string sorgu = "insert into OyunculukEgitimiBasvurusu (Cinsiyet, Ad_Soyad, Dogum_Tarihi, E_Posta, Cep_Telefonu, Adres, Sehir, Resim) values (@Cinsiyet, @Ad_Soyad, @Dogum_Tarihi, @E_Posta, @Cep_Telefonu, @Adres, @Sehir, @Resim);";
                    SqlCommand sqlEmir = new(sorgu, sqlBaglanti);

                    if (textBox6.Text.Contains("@email.com") == true)
                    {
                        sqlEmir.Parameters.AddWithValue("@Cinsiyet", radioButton3.Text);
                        sqlEmir.Parameters.AddWithValue("@Ad_Soyad", textBox7.Text);
                        sqlEmir.Parameters.AddWithValue("@Dogum_Tarihi", dateTimePicker2.Text);
                        sqlEmir.Parameters.AddWithValue("@E_Posta", textBox6.Text);
                        sqlEmir.Parameters.AddWithValue("@Cep_Telefonu", maskedTextBox2.Text);
                        sqlEmir.Parameters.AddWithValue("@Adres", textBox5.Text);
                        sqlEmir.Parameters.AddWithValue("@Sehir", comboBox2.SelectedItem);
                        sqlEmir.Parameters.AddWithValue("@Resim", ImageToByteArray(pictureBox2.Image));
                        sqlEmir.ExecuteReader();

                        MessageBox.Show("Oyunculuk Eğitimi başvurunuz başarılı bir şekilde eklenmiştir.", caption: "OYUNCULUK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("E-Posta adresinizi kontrol ediniz!", caption: "E-POSTA", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                    sqlBaglanti.Close();
                }
            }
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton4.Checked)
            {
                radioButton4.BackColor = Color.Pink;
            }
            else
            {
                radioButton4.BackColor = Color.White;
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton3.Checked)
            {
                radioButton3.BackColor = Color.Blue;
            }
            else
            {
                radioButton3.BackColor = Color.White;
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            OpenFileDialog dosyaGezginiAc = new();
            dosyaGezginiAc.Filter = "Image Files(*.png; *.jpg; *.bmp; *jpeg)|*.png; *.jpg; *.bmp; *.jpeg";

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
                pictureBox2.Image = new Bitmap(dosyaGezginiAc.FileName);
            }
            if (dosyaAdi != null)
            {
                Image resim = Image.FromFile(dosyaAdi);
                byte[] byteResim = ImageToByteArray(resim);
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            OpenFileDialog dosyaGezginiAc = new();
            dosyaGezginiAc.Filter = "Image Files(*.png; *.jpg; *.bmp; *jpeg)|*.png; *.jpg; *.bmp; *.jpeg";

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
                pictureBox3.Image = new Bitmap(dosyaGezginiAc.FileName);
            }
            if (dosyaAdi != null)
            {
                Image resim = Image.FromFile(dosyaAdi);
                byte[] byteResim = ImageToByteArray(resim);
            }
        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton6.Checked)
            {
                radioButton6.BackColor = Color.Pink;
            }
            else
            {
                radioButton6.BackColor = Color.White;
            }
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton5.Checked)
            {
                radioButton5.BackColor = Color.Blue;
            }
            else
            {
                radioButton5.BackColor = Color.White;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if ((radioButton6.Checked == false && radioButton5.Checked == false) || textBox11.Text == "" || maskedTextBox3.Text == "" || textBox9.Text == "" || comboBox3.SelectedItem == null || pictureBox3.Image == null)
            {
                MessageBox.Show("Bilgiler boş geçilemez!", caption: "HATA", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (radioButton6.Checked == true)
                {
                    SqlConnection sqlBaglanti = new("Data Source=.;Initial Catalog=Atabu_Cast_Ajansi;Integrated Security=True");
                    sqlBaglanti.Open();

                    string sorgu = "insert into TiyatroEgitimiBasvurusu (Cinsiyet, Ad_Soyad, Dogum_Tarihi, E_Posta, Cep_Telefonu, Adres, Sehir, Resim) values (@Cinsiyet, @Ad_Soyad, @Dogum_Tarihi, @E_Posta, @Cep_Telefonu, @Adres, @Sehir, @Resim);";
                    SqlCommand sqlEmir = new(sorgu, sqlBaglanti);

                    if (textBox10.Text.Contains("@email.com") == true)
                    {
                        sqlEmir.Parameters.AddWithValue("@Cinsiyet", radioButton6.Text);
                        sqlEmir.Parameters.AddWithValue("@Ad_Soyad", textBox11.Text);
                        sqlEmir.Parameters.AddWithValue("@Dogum_Tarihi", dateTimePicker3.Text);
                        sqlEmir.Parameters.AddWithValue("@E_Posta", textBox10.Text);
                        sqlEmir.Parameters.AddWithValue("@Cep_Telefonu", maskedTextBox3.Text);
                        sqlEmir.Parameters.AddWithValue("@Adres", textBox9.Text);
                        sqlEmir.Parameters.AddWithValue("@Sehir", comboBox3.SelectedItem);
                        sqlEmir.Parameters.AddWithValue("@Resim", ImageToByteArray(pictureBox3.Image));
                        sqlEmir.ExecuteReader();

                        MessageBox.Show("Tiyatro Eğitimi başvurunuz başarılı bir şekilde eklenmiştir.", caption: "TİYATRO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("E-Posta adresinizi kontrol ediniz!", caption: "E-POSTA", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                    sqlBaglanti.Close();
                }
                if (radioButton5.Checked == true)
                {
                    SqlConnection sqlBaglanti = new("Data Source=.;Initial Catalog=Atabu_Cast_Ajansi;Integrated Security=True");
                    sqlBaglanti.Open();

                    string sorgu = "insert into TiyatroEgitimiBasvurusu (Cinsiyet, Ad_Soyad, Dogum_Tarihi, E_Posta, Cep_Telefonu, Adres, Sehir, Resim) values (@Cinsiyet, @Ad_Soyad, @Dogum_Tarihi, @E_Posta, @Cep_Telefonu, @Adres, @Sehir, @Resim);";
                    SqlCommand sqlEmir = new(sorgu, sqlBaglanti);

                    if (textBox10.Text.Contains("@email.com") == true)
                    {
                        sqlEmir.Parameters.AddWithValue("@Cinsiyet", radioButton5.Text);
                        sqlEmir.Parameters.AddWithValue("@Ad_Soyad", textBox11.Text);
                        sqlEmir.Parameters.AddWithValue("@Dogum_Tarihi", dateTimePicker3.Text);
                        sqlEmir.Parameters.AddWithValue("@E_Posta", textBox10.Text);
                        sqlEmir.Parameters.AddWithValue("@Cep_Telefonu", maskedTextBox3.Text);
                        sqlEmir.Parameters.AddWithValue("@Adres", textBox9.Text);
                        sqlEmir.Parameters.AddWithValue("@Sehir", comboBox3.Text);
                        sqlEmir.Parameters.AddWithValue("@Resim", ImageToByteArray(pictureBox3.Image));
                        sqlEmir.ExecuteReader();

                        MessageBox.Show("Tiyatro Eğitimi başvurunuz başarılı bir şekilde eklenmiştir.", caption: "TİYATRO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("E-Posta adresinizi kontrol ediniz!", caption: "E-POSTA", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                    sqlBaglanti.Close();
                }
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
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

        private void textBox7_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar)
                && !char.IsSeparator(e.KeyChar);
        }

        private void maskedTextBox2_Enter(object sender, EventArgs e)
        {
            this.BeginInvoke((MethodInvoker)delegate ()
            {
                maskedTextBox2.Select(0, 0);
            });
        }

        private void textBox11_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar)
                && !char.IsSeparator(e.KeyChar);
        }

        private void maskedTextBox3_Enter(object sender, EventArgs e)
        {
            this.BeginInvoke((MethodInvoker)delegate ()
            {
                maskedTextBox3.Select(0, 0);
            });
        }

        private void Egitim_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult diyalogSonucu = MessageBox.Show("Çıkış yapmak üzeresiniz: Emin misiniz?", caption: "DİKKAT", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (diyalogSonucu == DialogResult.Yes)
            {
                Atabu_Cast_Ajansi atabu_Cast_Ajansi = new();
                atabu_Cast_Ajansi.Show();
            }
            else
            {
                e.Cancel = true;
            }
        }
    }
}
