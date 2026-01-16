using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Identity.Client;
using Microsoft.Data.SqlClient;

using System.Data.SqlClient;

namespace Kaseryacinemax
{
    public partial class Frmfilmkayit : Form
    {
        public Frmfilmkayit()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;initial Catalog=KaseryacinemaVT;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;");


        private void btn6_Click(object sender, EventArgs e)
        {
            this.Close();
            verilerisil();



        }
        void verilerisil()
            {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("delete from Tbl_Secilenler ", baglanti);
            komut.ExecuteNonQuery();
            baglanti.Close();
        }
        string resimYolu = "";
        private void btnResimYukle_Click(object sender, EventArgs e)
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


        private void txtFilmKayit_TextChanged(object sender, EventArgs e)
        {
            int Karaktersayisi = txtFilmDetay.Text.Length;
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

        private void rB1_CheckedChanged(object sender, EventArgs e)
        {
            lblRating.Text = "1";
        }

        private void rB2_CheckedChanged(object sender, EventArgs e)
        {
            lblRating.Text = "2";
        }

        private void rB3_CheckedChanged(object sender, EventArgs e)
        {
            lblRating.Text = "3";
        }

        private void rB4_CheckedChanged(object sender, EventArgs e)
        {
            lblRating.Text = "4";
        }

        private void rB5_CheckedChanged(object sender, EventArgs e)
        {
            lblRating.Text = "5";
        }

        private void rB6_CheckedChanged(object sender, EventArgs e)
        {
            lblRating.Text = "6";
        }

        private void rB7_CheckedChanged(object sender, EventArgs e)
        {
            lblRating.Text = "7";
        }

        private void rB8_CheckedChanged(object sender, EventArgs e)
        {
            lblRating.Text = "8";
        }

        private void rB9_CheckedChanged(object sender, EventArgs e)
        {
            lblRating.Text = "9";
        }

        private void rB10_CheckedChanged(object sender, EventArgs e)
        {
            lblRating.Text = "10";
        }



        private void Frmfilmkayit_Load_1(object sender, EventArgs e)
        {
            oListeGetir();
            yListeGetir();
            bugününTarihi();
            txtFilmAdi.Focus();
        }
        void bugününTarihi()
        {
            nGun.Value = DateTime.Today.Day;
            nAy.Value = DateTime.Today.Month;
            nYil.Value = DateTime.Today.Year;
        }


        void yListeGetir()
        {
            string sorgu = "select * from Tbl_Yonetmenler ORDER BY ADSOYADI ASC";
            fyonPanel.Controls.Clear();
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                {
                    yListeAraci1 arac = new yListeAraci1();
                    arac.lblAdi.Text = dr["ADSOYADI"].ToString();
                    fyonPanel.Controls.Add(arac);

                }
            }
            baglanti.Close();

        }
        void oListeGetir()
        {
            string sorgu = "select * from Tbl_Oyuncular ORDER BY ADSOYAD ASC";
            foyuncuPanel.Controls.Clear();
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                {
                    OlicteAraci arac = new OlicteAraci();
                    arac.lblAdiOyuncu.Text = dr["ADSOYAD"].ToString();
                    foyuncuPanel.Controls.Add(arac);

                }
            }
            baglanti.Close();
        }


        private void txtOyuncuAra_TextChanged(object sender, EventArgs e)
        {
            oyuncuAra();

        }
        void oyuncuAra()
        {

            string sorgu = "SELECT * FROM Tbl_Oyuncular WHERE ADSOYAD LIKE '%" + txtOyuncuAra.Text + "%' ORDER BY ADSOYAD ASC";
            foyuncuPanel.Controls.Clear();
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                OlicteAraci arac = new OlicteAraci();
                arac.lblAdiOyuncu.Text = dr["ADSOYAD"].ToString();
                foyuncuPanel.Controls.Add(arac);
            }
            baglanti.Close();
        }
        private void txtyonetmenara_TextChanged(object sender, EventArgs e)
        {


        }
        void yonetmenAra()
        {

            string sorgu = "SELECT * FROM Tbl_Yonetmenler WHERE ADSOYADI LIKE '%" + txtyonetmenara.Text + "%' ORDER BY ADSOYADI ASC";
            fyonPanel.Controls.Clear();
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                yListeAraci1 arac = new yListeAraci1();
                arac.lblAdi.Text = dr["ADSOYADI"].ToString();
                fyonPanel.Controls.Add(arac);
            }
            baglanti.Close();
        }

        private void txtOyuncuAra_MouseMove(object sender, MouseEventArgs e)
        {
            lblyonetmenara.Visible = true;
        }

        private void txtOyuncuAra_MouseLeave(object sender, EventArgs e)
        {
            lblyonetmenara.Visible = false;
        }

        private void txtyonetmenara_MouseMove(object sender, MouseEventArgs e)
        {
            lblyonetmenara.Visible = true;
        }

        private void txtyonetmenara_MouseLeave(object sender, EventArgs e)
        {
            lblyonetmenara.Visible = false;
        }
        private void txtyonetmenara_TextChanged_1(object sender, EventArgs e)
        {
            yonetmenAra();
        }
        private void lblAksiyon_Click(object sender, EventArgs e)
        {
            if (lblAksiyon.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblAksiyon.ForeColor = Color.FromArgb(249, 164, 26);
            }
            else
            {
                lblAksiyon.ForeColor = Color.FromArgb(84, 110, 122);
            }
        }

        private void lblask_Click(object sender, EventArgs e)
        {
            if (lblask.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblask.ForeColor = Color.FromArgb(249, 164, 26);
            }
            else
            {
                lblask.ForeColor = Color.FromArgb(84, 110, 122);
            }
        }

        private void lblgerilim_Click(object sender, EventArgs e)
        {
            if (lblgerilim.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblgerilim.ForeColor = Color.FromArgb(249, 164, 26);
            }
            else
            {
                lblgerilim.ForeColor = Color.FromArgb(84, 110, 122);
            }
        }

        private void lbldram_Click(object sender, EventArgs e)
        {
            if (lbldram.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lbldram.ForeColor = Color.FromArgb(249, 164, 26);
            }
            else
            {
                lbldram.ForeColor = Color.FromArgb(84, 110, 122);
            }
        }

        private void lblkorku_Click(object sender, EventArgs e)
        {
            if (lblkorku.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblkorku.ForeColor = Color.FromArgb(249, 164, 26);
            }
            else
            {
                lblkorku.ForeColor = Color.FromArgb(84, 110, 122);
            }
        }



        private void lblfozellik4_Click(object sender, EventArgs e)
        {
            if (lblfozellik1.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblfozellik1.ForeColor = Color.FromArgb(249, 164, 26);
                pbfozellik1.ImageLocation = @"C:\\Users\\353685\\Desktop\32.png";
            }
            else
            {
                lblfozellik1.ForeColor = Color.FromArgb(84, 110, 122);
                pbfozellik1.ImageLocation = @"C:\\Users\\353685\\Desktop\57.png";
            }
        }

        private void lblfozellik1_Click(object sender, EventArgs e)
        {
            if (lblfozellik2.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblfozellik2.ForeColor = Color.FromArgb(249, 164, 26);
                pbfozellik2.ImageLocation = @"C:\\Users\\353685\\Desktop\32.png";
            }
            else
            {
                lblfozellik2.ForeColor = Color.FromArgb(84, 110, 122);
                pbfozellik2.ImageLocation = @"C:\\Users\\353685\\Desktop\57.png";
            }
        }

        private void lblfozellik3_Click(object sender, EventArgs e)
        {
            if (lblfozellik3.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblfozellik3.ForeColor = Color.FromArgb(249, 164, 26);
            }
            else
            {
                lblfozellik3.ForeColor = Color.FromArgb(84, 110, 122);
            }
        }

        private void lblfozellik4_Click_1(object sender, EventArgs e)
        {
            if (lblfozellik4.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblfozellik4.ForeColor = Color.FromArgb(249, 164, 26);
            }
            else
            {
                lblfozellik4.ForeColor = Color.FromArgb(84, 110, 122);
            }
        }

        private void lblfozellik5_Click(object sender, EventArgs e)
        {
            if (lblfozellik5.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblfozellik5.ForeColor = Color.FromArgb(249, 164, 26);
            }
            else
            {
                lblfozellik5.ForeColor = Color.FromArgb(84, 110, 122);
            }
        }

        private void lblfilmbcmtr_Click(object sender, EventArgs e)
        {
            if (lblfilmbcmtr.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblfilmbcmtr.ForeColor = Color.FromArgb(249, 164, 26);
            }
            else
            {
                lblfilmbcmtr.ForeColor = Color.FromArgb(84, 110, 122);
            }
        }

        private void lblbcming_Click(object sender, EventArgs e)
        {
            if (lblbcming.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblbcming.ForeColor = Color.FromArgb(249, 164, 26);
            }
            else
            {
                lblbcming.ForeColor = Color.FromArgb(84, 110, 122);
            }
        }

        private void lblbcmaltyazı_Click(object sender, EventArgs e)
        {
            if (lblbcmaltyazı.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblbcmaltyazı.ForeColor = Color.FromArgb(249, 164, 26);
            }
            else
            {
                lblbcmaltyazı.ForeColor = Color.FromArgb(84, 110, 122);
            }
        }

        private void btnfvkontrol_Click(object sender, EventArgs e)
        {
            vizyonTarihi();
        }
        string vTariih = "";
        string durum = "0";
        void vizyonTarihi()
        {

            vTariih = nGun.Value + "-" + nAy.Value + "-" + nYil.Value;
            DateTime dVTarih = Convert.ToDateTime(vTariih);
            DateTime bugununTarihi = DateTime.Today;

            TimeSpan tspan = dVTarih - bugununTarihi;
            if (tspan.TotalDays < 0)
            {
                MessageBox.Show("GEÇMİŞ TARİHLİ EKLEME YAPILAMAZ");
                bugününTarihi();
            }
            else if (tspan.TotalDays == 0)
            {
                MessageBox.Show(txtFilmAdi.Text.ToUpper() + " FİLMİ BUGÜN VİZYONDA");
                durum = "1";
            }
            else
            {
                MessageBox.Show(txtFilmAdi.Text.ToUpper() + " " + tspan.TotalDays.ToString() + " GÜN SONRA VİZYONDA");
                durum = "0";
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbltarih.Text = DateTime.Now.ToShortDateString();
            lblsaat.Text = DateTime.Now.ToShortTimeString();
        }
        string yonetmen = "";
        string oyuncu = "";

        void secilenYonetmen()
        {
            yonetmen = "";
            string sorgu = "select*from Tbl_Secilenler where TUR='YÖNETMEN'";
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            //komut.Parameters.AddWithValue("@p","YÖNETMEN");
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                yonetmen += "," + dr["KISI"].ToString();
            }
            baglanti.Close();
        }
        void secilenOyuncu()
        {
            oyuncu = "";
            string sorgu = "select*from Tbl_Secilenler where TUR='OYUNCU'";
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            //komut.Parameters.AddWithValue("@p","YÖNETMEN");
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                oyuncu += "," + dr["KISI"].ToString();
            }
            baglanti.Close();
        }

        void temizlememetodu()
        {
            this.Controls.Clear();
            this.InitializeComponent();
            txtFilmAdi.Focus();
            verilerisil();
            yListeGetir();
            oListeGetir();
            bugününTarihi();
        }
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            secilenYonetmen();
            secilenOyuncu();

            tur();
            ozellik();
            bicim();

            if (txtFilmAdi.Text!=""&& txtFilmDetay.Text!=""&& yonetmen!=""&& oyuncu!=""&& resimYolu!="" && vTariih!="" &&secilenbicim!="" && secilenozellik!="" && secilenTur!="")
            {





                string sorgu = "INSERT INTO Tbl_Filmler (ADI,TURU,OZELLIKLERI,BICIMI,YONETMEN,OYUNCU,DETAY,PUAN,AFIS,TARIH,DURUM) VALUES (@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10,@p11)";
                baglanti.Open();
                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@p1", txtFilmAdi.Text.ToUpper());
                if (secilenTur.Length > 2)
                {
                    komut.Parameters.AddWithValue("@p2", secilenTur.Substring(1));

                }
                else
                {
                    komut.Parameters.AddWithValue("@p2", secilenTur);

                }
                if (secilenozellik.Length > 2)
                {
                    komut.Parameters.AddWithValue("@p3", secilenozellik.Substring(1));

                }
                else
                {
                    komut.Parameters.AddWithValue("@p3", secilenozellik);

                }
                if (secilenbicim.Length > 2)
                {
                    komut.Parameters.AddWithValue("@p4", secilenbicim.Substring(1));

                }
                else
                {
                    komut.Parameters.AddWithValue("@p4", secilenbicim);

                }
                if (yonetmen.Length > 2)
                {
                    komut.Parameters.AddWithValue("@p5", yonetmen.Substring(1));

                }
                else
                {
                    komut.Parameters.AddWithValue("@p5", yonetmen);

                }
                if (oyuncu.Length > 2)
                {
                    komut.Parameters.AddWithValue("@p6", oyuncu.Substring(1));

                }
                else
                {
                    komut.Parameters.AddWithValue("@p6", oyuncu);

                }




                komut.Parameters.AddWithValue("@p7", txtFilmDetay.Text.ToUpper());
                komut.Parameters.AddWithValue("@p8", lblRating.Text);
                komut.Parameters.AddWithValue("@p9", resimYolu);
                komut.Parameters.AddWithValue("@p10", vTariih);
                komut.Parameters.AddWithValue("@p11", durum);
                komut.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("FİLM KAYDI EKLENDİ");
                temizlememetodu();
            }
            
            else
            {
                MessageBox.Show("LÜTFEN TÜM SEÇİMLERİ TAMAMLAYINIZ");
            }
        }
        string secilenTur = "";
        string secilenozellik = "";
        string secilenbicim = "";
        void tur()
        {

            foreach (Control arac in grbTur.Controls)
            {
                if (arac is Label)
                {
                    if (arac.ForeColor == Color.FromArgb(84, 110, 122))
                    {

                    }
                    else
                    {
                        secilenTur += "," + arac.Text.ToString();
                    }
                }

            }
        }

        void ozellik()
        {

            foreach (Control arac in grbOzellik.Controls)
            {
                if (arac is Label)
                {
                    if (arac.ForeColor == Color.FromArgb(84, 110, 122))
                    {

                    }
                    else
                    {
                        secilenozellik += "," + arac.Text.ToString();
                    }
                }

            }

        }
        void bicim()

        {

            foreach (Control arac in grbbıcım.Controls)
            {
                if (arac is Label)
                {
                    if (arac.ForeColor == Color.FromArgb(84, 110, 122))
                    {

                    }
                    else
                    {
                        secilenbicim += "," + arac.Text.ToString();
                    }
                }

            }

        }

       
    }
}



