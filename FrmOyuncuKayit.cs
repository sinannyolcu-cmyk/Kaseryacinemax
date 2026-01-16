using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Kaseryacinemax
{
    public partial class FrmOyuncuKayit : Form
    {
        public FrmOyuncuKayit()
        {
            InitializeComponent();
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public string resimYolu = "";
        private void btnResimYukle1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "RESİM SEÇME EKRANI";
            ofd.Filter = "PNG |*.png|JPG- JPEG |*.jpg *.jpeg| All Files|*.*";
            ofd.FilterIndex = 3;

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pBResim.Image = new Bitmap(ofd.FileName);
                resimYolu = ofd.FileName;

            }
        }
        public string cinsiyet = "0";
        private void rbErkek_CheckedChanged(object sender, EventArgs e)
        {
            cinsiyet = "1";
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        public string byas = "00";
        void yasHesaplama()
        {
            string dogum = nGun.Value.ToString() + "-" + nAy.Value.ToString() + "-" + nYil.Value.ToString();

            DateTime dogumTarihi = Convert.ToDateTime(dogum);
            DateTime bugun = DateTime.Today;
            int yas = bugun.Year - dogumTarihi.Year;
            byas = yas.ToString();
        }
        private void txtBiyografi_TextChanged(object sender, EventArgs e)
        {
            int Karaktersayisi = txtBiyografi.Text.Length;
            //MessageBox.Show(Karaktersayisi.ToString());
            int geri = 300 - Karaktersayisi;
            lblKarakter.Text = geri.ToString();
            if (geri > 20)
            {
                lblKarakter.ForeColor = Color.Green;
            }
            if (geri <= 20)
            {
                lblKarakter.ForeColor = Color.Purple;
            }
            if (geri <= 10)
            {
                lblKarakter.ForeColor = Color.Red;
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void rbKadin_CheckedChanged(object sender, EventArgs e)
        {
            int Karaktersayisi = txtBiyografi.Text.Length;
            //MessageBox.Show(Karaktersayisi.ToString());
            int geri = 300 - Karaktersayisi;
            lblKarakter.Text = geri.ToString();
            if (geri > 20)
            {
                lblKarakter.ForeColor = Color.Green;
            }
            if (geri <= 20)
            {
                lblKarakter.ForeColor = Color.Purple;
            }
            if (geri <= 10)
            {
                lblKarakter.ForeColor = Color.Red;
            }
        }
        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;initial Catalog=KaseryacinemaVT;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;");

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (txtAd.Text != "" && txtSoyad.Text != "" && txtBiyografi.Text != "" && resimYolu != "")
            {
                yasHesaplama();
                string adsoyad = txtAd.Text.ToString().ToUpper() + " " + txtSoyad.Text.ToString().ToUpper();
                baglanti.Open();
                SqlCommand kayit = new SqlCommand("insert into Tbl_Oyuncular (ADSOYAD,CINSİYET,YAS,BIYOGRAFI,RESIM) VALUES (@p1,@p2,@p3,@p4,@p5)", baglanti);
                kayit.Parameters.AddWithValue("@p1", adsoyad);
                kayit.Parameters.AddWithValue("@p2", cinsiyet);
                kayit.Parameters.AddWithValue("@p3", int.Parse(byas));
                kayit.Parameters.AddWithValue("@p4", txtBiyografi.Text.ToString());
                kayit.Parameters.AddWithValue("@p5", resimYolu);
                kayit.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("KAYIT BAŞARILI");
                aracTemizle();
            }
            else
            {
                MessageBox.Show("BOŞ ALAN VAR KONTROL EDİNİZ");
            }

        }
        void aracTemizle()
        {
            txtAd.Text = "";
            txtSoyad.Text = "";
            txtBiyografi.Text = "";
            nGun.Value = 1;
            nAy.Value = 1;
            nYil.Value = 2025;
            rbErkek.Checked = true;
            rbKadin.Checked = true;
            lblKarakter.Text = "300";
            cinsiyet = "0";
            byas = "0";
            txtAd.Focus();
            pBResim.ImageLocation = @"C:\Users\353685\Desktop\noim.JPG";
        }
        
    }


}
