using Microsoft.Data.SqlClient;
using Microsoft.Data.SqlClient.Server;
using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Atabu_Cast_Ajansi
{
    public partial class Yonetmen_Girisi : Form
    {
        public Yonetmen_Girisi()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection sqlBaglantisi = new("Data Source=.;Initial Catalog=Atabu_Cast_Ajansi;Integrated Security=True");
            sqlBaglantisi.Open();
            string sorgu = "select count(*) from Yonetmenler_Tablosu where Ismi = '" + textBox1.Text + "' and " + " Soyismi = '" + textBox2.Text + "' and Yasi = '" + textBox3.Text.ToString() + "';";
            SqlCommand sqlEmir = new(sorgu, sqlBaglantisi);
            int sonuc = (int)sqlEmir.ExecuteScalar();

            if (sonuc > 0)
            {
                Katalog oyuncular = new();
                this.Close();
                oyuncular.Show();
            }
            else
            {
                DialogResult dialogSonucu = MessageBox.Show("Bu isimde bir yönetmen kayıtlı değildir!\nKayıt olmak ister misiniz?", caption: "HATA", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (dialogSonucu == DialogResult.No)
                {
                    Atabu_Cast_Ajansi atabu_Cast_Ajansi = new();
                    this.Close();
                    atabu_Cast_Ajansi.Show();
                }
                else
                {
                    Yonetmen_Uye_Girisi yonetmen_Uye_Girisi = new();
                    this.Close();
                    yonetmen_Uye_Girisi.Show();
                }
            }

            sqlBaglantisi.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Atabu_Cast_Ajansi atabu_Cast_Ajansi = new();
            this.Close();
            atabu_Cast_Ajansi.Show();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Yonetmen_Uye_Girisi yonetmen_Uye_Girisi = new();
            this.Close();
            yonetmen_Uye_Girisi.Show();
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
    }
}
