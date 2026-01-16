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

using System.Data.SqlClient;

namespace Kaseryacinemax

{
    public partial class FrmBiletOlustur : Form
    {
        public FrmBiletOlustur()
        {
            InitializeComponent();
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;initial Catalog=KaseryacinemaVT;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;");

        private void FrmBiletOlustur_Load(object sender, EventArgs e)
        {
            filmadiGetir();
            biletNolustur();
        }

        void biletNolustur()
        {
            Random rnd = new Random();
            string karakterler = "123456789ABCÇDEFGHIİJKLMNOÖPRSŞTUÜVYZ";
            string kod = "";
            for (int i = 1; i < 11; i++)
            {
                kod += karakterler[rnd.Next(karakterler.Length)];
            }
            txtbiletbarkod.Text = kod.ToString();
        }
        void filmadiGetir()
        {
            string sorgu = "select*from Tbl_Filmler ORDER BY ADI ASC";

            baglanti.Open();

            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                string gelenTarih = dr["TARIH"].ToString();

                DateTime fTarih = Convert.ToDateTime(gelenTarih);
                DateTime bugun = DateTime.Today;

                TimeSpan timespan = fTarih - bugun;

                if (timespan.TotalDays <= 0)
                {
                    cbbiletfilmadi.Items.Add(dr["ADI"].ToString());
                }
            }
            baglanti.Close();
        }

        private void cbbiletfilmadi_SelectedIndexChanged(object sender, EventArgs e)
        {
            cBbilettarih.Items.Clear();
            string sorgu = "select DISTINCT TARIH from Tbl_Kontrol where FILMADI=@filmadi";

            baglanti.Open();

            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@filmadi", cbbiletfilmadi.Text.ToString());
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                cBbilettarih.Items.Add(dr["TARIH"].ToString());
            }
            baglanti.Close();
        }


        void secTiklerimiz()
        {
            txtbiletsecilenkoltuklar.Text = "";
            foreach (string item in LİSTEbelirlenen.Items)
            {
                txtbiletsecilenkoltuklar.Text += "," + item;
            }
            if (txtbiletsecilenkoltuklar.Text.Length > 1)
            {
                txtbiletsecilenkoltuklar.Text = txtbiletsecilenkoltuklar.Text.Substring(1);
            }
        }
        void Biletnosorgolama()
        {
            string sorgu = "select*from Tbl_Biletler where BKOD=@no";
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@no", txtbiletbarkod.Text.ToString());
            SqlDataReader dr = komut.ExecuteReader();

            if (!dr.Read())
            {
                kaydetMETODU();
            }
            else
            {
                biletNolustur();
                baglanti.Close();
                Biletnosorgolama();
            }
            baglanti.Close();

        }


        void kaydetMETODU()
        {
            string sorgu = "insert into Tbl_Biletler (BKOD, ADSOYAD, TELNO, KOLTUKNO, FILMADI, TARIH, SAAT, SALON, TUR, ISLEMSAATI) Values (@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10)";
            baglanti.Close();
            baglanti.Open();
            SqlCommand kayit = new SqlCommand(sorgu, baglanti);
            kayit.Parameters.AddWithValue("@p1", txtbiletbarkod.Text.ToString());
            kayit.Parameters.AddWithValue("@p2", txtbiletadsoyad.Text.ToUpper().ToString());
            kayit.Parameters.AddWithValue("@p3", txtbilettelno.Text.ToString());
            kayit.Parameters.AddWithValue("@p4", txtbiletsecilenkoltuklar.Text.ToString());
            kayit.Parameters.AddWithValue("@p5", cbbiletfilmadi.Text.ToString());
            kayit.Parameters.AddWithValue("@p6", cBbilettarih.Text.ToString());
            kayit.Parameters.AddWithValue("@p7", lblsaat.Text.ToString());
            kayit.Parameters.AddWithValue("@p8", cbbiletsalonadi.Text.ToString());
            kayit.Parameters.AddWithValue("@p9", cbbilettürü.Text.ToString());
            kayit.Parameters.AddWithValue("@p10", DateTime.Now.ToString());
            kayit.ExecuteNonQuery();
            baglanti.Close();


            string sorgu2 = "UPDATE Tbl_Kontrol SET KOLTUKLAR=@numara WHERE FILMADI=@filmadi AND TARIH=@tarih AND SAAT=@saat AND SALONADI=@salonadi";
            baglanti.Open();
            SqlCommand guncelle = new SqlCommand(sorgu2, baglanti);
            if (lblGelenKoltuk.Text.ToString() == "")
            {
                guncelle.Parameters.AddWithValue("@numara", txtbiletsecilenkoltuklar.Text.ToString());
            }
            else
            {
                guncelle.Parameters.AddWithValue("@numara", lblGelenKoltuk.Text.ToString() + "," + txtbiletsecilenkoltuklar.Text.ToString());
            }

            guncelle.Parameters.AddWithValue("@filmadi", cbbiletfilmadi.Text.ToString());
            guncelle.Parameters.AddWithValue("@tarih", cBbilettarih.Text.ToString());
            guncelle.Parameters.AddWithValue("@saat", cbbiletsaati.Text.ToString());
            guncelle.Parameters.AddWithValue("@salonadi", cbbiletsalonadi.Text.ToString());
            guncelle.ExecuteNonQuery();
            baglanti.Close();


            MessageBox.Show("BİLET ŞATIŞI BARAŞARILI BİR ŞEKİLDE GERÇEKLEŞTİRİLDİ!");
            salonDurumGeldi();
            lblGelenKoltuk.Text = "";
            listeGelenKoltuk.Text = "";
            LİSTEbelirlenen.Items.Clear();
            txtbiletsecilenkoltuklar.Text = "";

        }
        private void btnbiletolustur_Click(object sender, EventArgs e)
        {
            if (txtbiletadsoyad.Text != "" && txtbiletbarkod.Text != "" && txtbiletsecilenkoltuklar.Text != "" && txtbilettelno.Text != "" && cbbilettürü.Text != "" && cbbiletfilmadi.Text != "" && cbsalonadı.Text != "" && cBbilettarih.Text != "")
            {
                Biletnosorgolama();

            }
            else
            {
                MessageBox.Show("LÜTFEN TÜM ALANLARI DOLDURUNUZ");
            }
        }
        private void Btn_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (btn.ForeColor == Color.Black)
            {
                MessageBox.Show("BU KOLTUK DOLUDUR");
            }
            else
            {
                if (btn.ForeColor == Color.Yellow)
                {
                    btn.Image = (System.Drawing.Image)(Properties.Resources._91);
                    btn.ImageAlign = ContentAlignment.MiddleCenter;
                    btn.ForeColor = Color.Blue;
                    LİSTEbelirlenen.Items.Add(btn.Text);
                    secTiklerimiz();


                }
                else
                {
                    btn.Image = (System.Drawing.Image)(Properties.Resources._90);
                    btn.ImageAlign = ContentAlignment.MiddleCenter;
                    btn.ForeColor = Color.Yellow;
                    LİSTEbelirlenen.Items.Remove(btn.Text);
                    secTiklerimiz();
                }
            }
        }
        private void cBbilettarih_SelectedIndexChanged(object sender, EventArgs e)
        {
            panelbiletsaat.Controls.Clear();
            string saatler = "";

            string sorgu = "SELECT DISTINCT SAAT FROM Tbl_Kontrol WHERE FILMADI=@filmadi AND TARIH=@tarih";

            baglanti.Open();

            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@filmadi", cbbiletfilmadi.Text.ToString());
            komut.Parameters.AddWithValue("@tarih", cBbilettarih.Text.ToString());
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                saatler = dr["SAAT"].ToString();
                RadioButton rnd = new RadioButton();

                rnd.Text = saatler;
                rnd.ForeColor = Color.Red;
                rnd.FlatStyle = FlatStyle.Flat;
                rnd.CheckedChanged += new EventHandler(seansSaatleri);

                panelbiletsaat.Controls.Add(rnd);
            }

            baglanti.Close();
        }
        void seansSaatleri(object sender, EventArgs e)
        {
            foreach (RadioButton item in panelbiletsaat.Controls)
            {
                if (item.Checked)
                {
                    lblsaat.Text = item.Text;
                    cbbiletsalonadi.Items.Clear();


                    string sorgu = "SELECT DISTINCT SALONADI FROM Tbl_Kontrol where FILMADI=@filmadi AND TARIH=@tarih AND SAAT=@saat";

                    baglanti.Open();

                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@filmadi", cbbiletfilmadi.Text.ToString());
                    komut.Parameters.AddWithValue("@tarih", cBbilettarih.Text.ToString());
                    komut.Parameters.AddWithValue("@saat", lblsaat.Text.ToString());
                    SqlDataReader dr = komut.ExecuteReader();
                    while (dr.Read())
                    {
                        cbbiletsalonadi.Items.Add(dr["SALONADI"].ToString());

                    }
                    baglanti.Close();
                }

            }

            //string saatler = "";


        }

        private void cbbiletsalonadi_SelectedIndexChanged(object sender, EventArgs e)
        {
            salonDurumGeldi();
        }
        void salonDurumGeldi()
        {
            string sorgu = "SELECT * FROM Tbl_Salonlar where SALONADI=@SALONADI";

            baglanti.Open();

            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@SALONADI", cbbiletsalonadi.Text.ToString());

            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                lblkoltuksayisi.Text = dr["KOLTUKSAYISI"].ToString();

            }
            baglanti.Close();
            koltukGetir();
            DOLDUR();

        }
        void DOLDUR()
        {
            KoltukPaneli.Controls.Clear();
            int sayi = Convert.ToInt16(lblkoltuksayisi.Text);
            for (int i = 1; i <= sayi; i++)
            {
                Button btn = new Button();
                //.......
                if (i <= 8)
                {
                    btn.Text = "A" + i.ToString();
                    btn.Name = "A" + i.ToString();
                }
                else if (i <= 16)
                {
                    btn.Text = "B" + (i - 8).ToString();
                    btn.Name = "B" + (i - 8).ToString();
                }
                else if (i <= 24)
                {
                    btn.Text = "C" + (i - 16).ToString();
                    btn.Name = "C" + (i - 16).ToString();
                }
                else if (i <= 32)
                {
                    btn.Text = "D" + (i - 24).ToString();
                    btn.Name = "D" + (i - 24).ToString();
                }
                else if (i <= 40)
                {
                    btn.Text = "E" + (i - 32).ToString();
                    btn.Name = "E" + (i - 32).ToString();
                }
                else if (i <= 48)
                {
                    btn.Text = "F" + (i - 40).ToString();
                    btn.Name = "F" + (i - 40).ToString();
                }
                else if (i <= 56)
                {
                    btn.Text = "G" + i.ToString();
                    btn.Name = "G" + i.ToString();
                }
                else if (i <= 64)
                {
                    btn.Text = "H" + i.ToString();
                    btn.Name = "H" + i.ToString();
                }
                //.......
                btn.Width = 50;
                btn.Height = 50;
                btn.BackColor = Color.Red;
                btn.ForeColor = Color.Yellow;
                btn.Click += Btn_Click;

                if (listeGelenKoltuk.Items.Contains(btn.Text))
                {
                    btn.Image = (System.Drawing.Image)(Properties.Resources._89);
                    btn.ImageAlign = ContentAlignment.MiddleCenter;
                    btn.ForeColor = Color.Black;
                    btn.TextAlign = ContentAlignment.MiddleCenter;
                    //btn.BackColor = Color.Red;
                }
                else
                {
                    btn.ImageAlign = ContentAlignment.MiddleCenter;
                    btn.Image = (System.Drawing.Image)(Properties.Resources._90);
                    btn.ForeColor = Color.FromArgb(249, 164, 26);
                    btn.TextAlign = ContentAlignment.MiddleCenter;
                    //btn.BackColor = Color.Blue;
                }

                KoltukPaneli.Controls.Add(btn);

            }

        }


        void koltukGetir()
        {
            lblGelenKoltuk.Text = "";
            string sorgu = "SELECT * FROM Tbl_Kontrol WHERE FILMADI=@filmadi AND TARIH=@tarih AND SAAT=@saat AND SALONADI=@salonadi";

            baglanti.Open();

            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@filmadi", cbbiletfilmadi.Text.ToString());
            komut.Parameters.AddWithValue("@tarih", cBbilettarih.Text.ToString());
            komut.Parameters.AddWithValue("@saat", lblsaat.Text.ToString());
            komut.Parameters.AddWithValue("@salonadi", cbbiletsalonadi.Text.ToString());
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                lblGelenKoltuk.Text += "," + dr["KOLTUKLAR"].ToString();
                if (lblGelenKoltuk.Text.Length > 2)
                {
                    lblGelenKoltuk.Text = lblGelenKoltuk.Text.Substring(2);
                }
                else
                {
                    lblGelenKoltuk.Text = "";
                }
            }

            baglanti.Close();
            koltukAyirma();
        }
        void koltukAyirma()
        {
            listeGelenKoltuk.Items.Clear();
            string no = "";
            string[] sec;
            no = lblGelenKoltuk.Text.ToString();
            sec = no.Split(',');
            foreach (string bulunan in sec)
            {
                listeGelenKoltuk.Items.Add(bulunan);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            lblboskoltuk.Text = "";
            lblkoltuksayisi.Text = "";
            lblGelenKoltuk.Text = "";
            lblsaat.Text = "";
            txtbiletadsoyad.Text = "";
            txtbilettelno.Text = "";
            txtbiletsecilenkoltuklar.Text = "";
            cbbilettürü.Text = "";
            cbbiletsalonadi.Text = "";
            cBbilettarih.Text = "";
            cbbiletfilmadi.Items.Clear();
            cbbiletsalonadi.Items.Clear();
            cBbilettarih.Items.Clear();
            txtbiletbarkod.Text = "";
            cbbilettürü.Items.Clear();
            cBbilettarih.Text = "";
            cbbilettürü.Items.Add("İNDİRİMLİ");
            biletNolustur();
            panelbiletsaat.Controls.Clear();
            KoltukPaneli.Controls.Clear();
            LİSTEbelirlenen.Items.Clear();
            cbbiletfilmadi.Items.Clear();
            listeGelenKoltuk.Items.Clear();
            filmadiGetir();
            txtbiletadsoyad.Focus();

        }

        private void panelbiletsaat_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cbbiletsaati_Enter(object sender, EventArgs e)
        {

        }
    }
}