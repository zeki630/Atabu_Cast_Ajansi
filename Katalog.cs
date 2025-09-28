using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic;

namespace Atabu_Cast_Ajansi
{
    public partial class Katalog : Form
    {
        public Katalog()
        {
            InitializeComponent();
        }

        private void Oyuncular_Load(object sender, EventArgs e)
        {
            SqlConnection baglanti = new("Data Source=.;Initial Catalog=Atabu_Cast_Ajansi;Integrated Security=True");
            baglanti.Open();

            SqlDataAdapter sqlVeriCekici = new("Select * From Oyuncular", baglanti);
            DataSet veriSeti = new();
            sqlVeriCekici.Fill(veriSeti, "Oyuncular");
            dataGridView1.DataSource = veriSeti.Tables["Oyuncular"];
            dataGridView1.AutoResizeColumns();
            dataGridView1.AutoResizeRows();

            SqlDataAdapter sqlVeriCekici2 = new("Select * from Diyaloglular", baglanti);
            DataSet veriSeti2 = new();
            sqlVeriCekici2.Fill(veriSeti2, "Diyaloglular");
            dataGridView2.DataSource = veriSeti2.Tables["Diyaloglular"];

            SqlDataAdapter sqlVeriCekici3 = new("Select * from Modeller", baglanti);
            DataSet veriSeti3 = new();
            sqlVeriCekici3.Fill(veriSeti3, "Modeller");
            dataGridView3.DataSource = veriSeti3.Tables["Modeller"];

            SqlDataAdapter sqlVeriCekici4 = new("Select * from Mankenler", baglanti);
            DataSet veriSeti4 = new();
            sqlVeriCekici4.Fill(veriSeti4, "Mankenler");
            dataGridView4.DataSource = veriSeti4.Tables["Mankenler"];

            SqlDataAdapter sqlVeriCekici5 = new("Select * from OzelYuzler", baglanti);
            DataSet veriSeti5 = new();
            sqlVeriCekici5.Fill(veriSeti5, "OzelYuzler");
            dataGridView5.DataSource = veriSeti5.Tables["OzelYuzler"];

            baglanti.Close();

            button1.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult diyalogSonucu = MessageBox.Show("Kiralamaya emin misinizi?", caption: "KİRALAMA", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (diyalogSonucu == DialogResult.Yes)
            {
                foreach (DataGridViewRow row1 in dataGridView1.SelectedRows)
                {
                    dataGridView1.Rows.RemoveAt(row1.Index);
                }

                SqlConnection sqlBaglantisi = new("Data Source=.;Initial Catalog=Atabu_Cast_Ajansi;Integrated Security=True");
                sqlBaglantisi.Open();

                DataGridViewRow row2 = this.dataGridView1.CurrentRow;
                string secilenDeger = row2.Cells["Telefon_Numarasi"].Value.ToString();
                string sorgu = "delete from Cast_Tablosu where Telefon_Numarasi = '" + secilenDeger + "';";
                SqlCommand sqlEmir = new(sorgu, sqlBaglantisi);
                sqlEmir.ExecuteReader();

                MessageBox.Show("Kiralama işi başarılı!", caption: "KİRALAMA", MessageBoxButtons.OK, MessageBoxIcon.Information);

                sqlBaglantisi.Close();
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            dataGridView2.AutoResizeColumns();
            dataGridView2.AutoResizeRows();
            dataGridView3.AutoResizeColumns();
            dataGridView3.AutoResizeRows();
            dataGridView4.AutoResizeColumns();
            dataGridView4.AutoResizeRows();
            dataGridView5.AutoResizeColumns();
            dataGridView5.AutoResizeRows();

            int index = tabControl1.SelectedIndex;

            switch (index)
            {
                case -1:
                    button1.Enabled = false;
                    button2.Enabled = false;
                    button3.Enabled = false;
                    button4.Enabled = false;
                    button5.Enabled = false;
                    break;
                case 0:
                    button1.Enabled = true;
                    button2.Enabled = false;
                    button3.Enabled = false;
                    button4.Enabled = false;
                    button5.Enabled = false;
                    break;
                case 1:
                    button2.Enabled = true;
                    button1.Enabled = false;
                    button3.Enabled = false;
                    button4.Enabled = false;
                    button5.Enabled = false;
                    break;
                case 2:
                    button3.Enabled = true;
                    button1.Enabled = false;
                    button2.Enabled = false;
                    button4.Enabled = false;
                    button5.Enabled = false;
                    break;
                case 3:
                    button4.Enabled = true;
                    button1.Enabled = false;
                    button3.Enabled = false;
                    button2.Enabled = false;
                    button5.Enabled = false;
                    break;
                case 4:
                    button5.Enabled = true;
                    button1.Enabled = false;
                    button3.Enabled = false;
                    button4.Enabled = false;
                    button2.Enabled = false;
                    break;
                default:
                    break;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            DialogResult diyalogSonucu = MessageBox.Show("Kiralamaya emin misinizi?", caption: "KİRALAMA", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (diyalogSonucu == DialogResult.Yes)
            {
                foreach (DataGridViewRow row1 in dataGridView1.SelectedRows)
                {
                    dataGridView1.Rows.RemoveAt(row1.Index);
                }

                SqlConnection sqlBaglantisi = new("Data Source=.;Initial Catalog=Atabu_Cast_Ajansi;Integrated Security=True");
                sqlBaglantisi.Open();

                DataGridViewRow row2 = this.dataGridView1.CurrentRow;
                string secilenDeger = row2.Cells["Telefon_Numarasi"].Value.ToString();
                string sorgu = "delete from Cast_Tablosu where Telefon_Numarasi = '" + secilenDeger + "';";
                SqlCommand sqlEmir = new(sorgu, sqlBaglantisi);
                sqlEmir.ExecuteReader();

                MessageBox.Show("Kiralama işi başarılı!", caption: "KİRALAMA", MessageBoxButtons.OK, MessageBoxIcon.Information);

                sqlBaglantisi.Close();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

            DialogResult diyalogSonucu = MessageBox.Show("Kiralamaya emin misinizi?", caption: "KİRALAMA", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (diyalogSonucu == DialogResult.Yes)
            {
                foreach (DataGridViewRow row1 in dataGridView1.SelectedRows)
                {
                    dataGridView1.Rows.RemoveAt(row1.Index);
                }

                SqlConnection sqlBaglantisi = new("Data Source=.;Initial Catalog=Atabu_Cast_Ajansi;Integrated Security=True");
                sqlBaglantisi.Open();

                DataGridViewRow row2 = this.dataGridView1.CurrentRow;
                string secilenDeger = row2.Cells["Telefon_Numarasi"].Value.ToString();
                string sorgu = "delete from Cast_Tablosu where Telefon_Numarasi = '" + secilenDeger + "';";
                SqlCommand sqlEmir = new(sorgu, sqlBaglantisi);
                sqlEmir.ExecuteReader();

                MessageBox.Show("Kiralama işi başarılı!", caption: "KİRALAMA", MessageBoxButtons.OK, MessageBoxIcon.Information);

                sqlBaglantisi.Close();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

            DialogResult diyalogSonucu = MessageBox.Show("Kiralamaya emin misinizi?", caption: "KİRALAMA", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (diyalogSonucu == DialogResult.Yes)
            {
                foreach (DataGridViewRow row1 in dataGridView1.SelectedRows)
                {
                    dataGridView1.Rows.RemoveAt(row1.Index);
                }

                SqlConnection sqlBaglantisi = new("Data Source=.;Initial Catalog=Atabu_Cast_Ajansi;Integrated Security=True");
                sqlBaglantisi.Open();

                DataGridViewRow row2 = this.dataGridView1.CurrentRow;
                string secilenDeger = row2.Cells["Telefon_Numarasi"].Value.ToString();
                string sorgu = "delete from Cast_Tablosu where Telefon_Numarasi = '" + secilenDeger + "';";
                SqlCommand sqlEmir = new(sorgu, sqlBaglantisi);
                sqlEmir.ExecuteReader();

                MessageBox.Show("Kiralama işi başarılı!", caption: "KİRALAMA", MessageBoxButtons.OK, MessageBoxIcon.Information);

                sqlBaglantisi.Close();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {

            DialogResult diyalogSonucu = MessageBox.Show("Kiralamaya emin misinizi?", caption: "KİRALAMA", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (diyalogSonucu == DialogResult.Yes)
            {
                foreach (DataGridViewRow row1 in dataGridView1.SelectedRows)
                {
                    dataGridView1.Rows.RemoveAt(row1.Index);
                }

                SqlConnection sqlBaglantisi = new("Data Source=.;Initial Catalog=Atabu_Cast_Ajansi;Integrated Security=True");
                sqlBaglantisi.Open();

                DataGridViewRow row2 = this.dataGridView1.CurrentRow;
                string secilenDeger = row2.Cells["Telefon_Numarasi"].Value.ToString();
                string sorgu = "delete from Cast_Tablosu where Telefon_Numarasi = '" + secilenDeger + "';";
                SqlCommand sqlEmir = new(sorgu, sqlBaglantisi);
                sqlEmir.ExecuteReader();

                MessageBox.Show("Kiralama işi başarılı!", caption: "KİRALAMA", MessageBoxButtons.OK, MessageBoxIcon.Information);

                sqlBaglantisi.Close();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Oyuncu_Basvuru_Formu oyuncu_Basvuru_Formu = new();
            this.Hide();
            oyuncu_Basvuru_Formu.Show();
        }

        private void Katalog_FormClosing(object sender, FormClosingEventArgs e)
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
