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
using System.Diagnostics.Eventing.Reader;

namespace Kaseryacinemax
{
    public partial class FrmSalonatama : Form
    {
        public FrmSalonatama()
        {
            InitializeComponent();
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;initial Catalog=KaseryacinemaVT;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;");

        private void FrmSalonatama_Load(object sender, EventArgs e)
        {
            bugününTarihi();
            filmadiGetir();
            SalonadiGetir();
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
        void SalonadiGetir()
        {
            string sorgu = "select*from Tbl_Salonlar ORDER BY SALONADI ASC";

            baglanti.Open();

            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                cbbiletsalonadi.Items.Add(dr["SALONADI"].ToString());

            }
            baglanti.Close();
        }
        void bugününTarihi()
        {
            nGun.Value = DateTime.Today.Day;
            nAy.Value = DateTime.Today.Month;
            nYil.Value = DateTime.Today.Year;
        }

        private void btnbiletolustur_Click(object sender, EventArgs e)
        {
            if (btnbiletolustur.Text == "TAMAMLA")
            {
                string tarih = nGun.Value + "-" + nAy.Value + "-" + nYil.Value;
                string sorgu = " select DISTINCT SAAT FROM Tbl_Kontrol where TARIH =@tarih AND SALONADI=@salonadi";
                baglanti.Open();
                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@tarih", tarih);
                komut.Parameters.AddWithValue("@salonadi", cbbiletsalonadi.Text.ToString());
                SqlDataReader dr = komut.ExecuteReader();
                while (dr.Read())
                {
                    cbDolusaatler.Items.Add(dr["SAAT"].ToString());
                }
                baglanti.Close();

                seanskontrol();
                btnbiletolustur.Text = "OLUŞTUR";
                btnbiletolustur.BackColor = Color.FromArgb(128, 128, 255);

            }
            else
            {
                kaydet();
                temizle();
                btnbiletolustur.Text = "TAMAMLA";
                btnbiletolustur.BackColor = Color.FromArgb(249, 164, 26);
            }

        }
        void kaydet()
        {
            string sorgu = "insert into Tbl_Kontrol (FILMADI,TARIH,SAAT,SALONADI) values(@filmadi,@tarih,@saat,@salonadi)";
            string tarih = nGun.Value + "-" + nAy.Value + "-" + nYil.Value;
            baglanti.Open() ;
            SqlCommand ekle = new SqlCommand(sorgu , baglanti);
            ekle.Parameters.AddWithValue("@filmadi", cbbiletfilmadi.Text);
            ekle.Parameters.AddWithValue("@tarih", tarih);
            ekle.Parameters.AddWithValue("@saat", lblsecilen5.Text);
            ekle.Parameters.AddWithValue("@salonadi", cbsalonadı.Text);
            ekle.ExecuteNonQuery();
            baglanti.Close() ;
            MessageBox.Show("SALON ATAMA İŞLEMİ TAMAMDIR");
        }

        private void seansSaatleri(object sender, EventArgs e)
        {
            foreach(RadioButton item in panelseans.Controls)
            {
                if (item.Checked)
                {
                    lblsecilen5.Text = item.Text.ToString();
                }
            }
        }
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            temizle();
        }
        void temizle()
        {
            cbbiletfilmadi.Items.Clear();
            cbbiletsalonadi.Items.Clear();
            cbDolusaatler.Items.Clear();
            lblsecilen5.Text = "";
            bugününTarihi();
            filmadiGetir();
            SalonadiGetir();
            panelseans.Controls.Clear();
            btnbiletolustur.Text = "TAMAMLA";
        }
        void seanskontrol()
        {
            panelseans.Controls.Clear();
            for (int i = 10; i <= 22; i++)
            {
                for (int j = 0; j <= 30; j += 30)
                {
                    RadioButton rnd = new RadioButton();

                    rnd.Width = 80;
                    rnd.ForeColor = Color.Red;
                    rnd.FlatStyle = FlatStyle.Flat;
                    rnd.CheckedChanged += new EventHandler(seansSaatleri);
                    if (j == 0)
                    {
                        rnd.Text = i.ToString() + ":" + j.ToString() + "0";
                    }
                    else
                    {
                        rnd.Text = i.ToString() + ":" + j.ToString();
                    }
                    if (cbDolusaatler.Items.Contains(rnd.Text))
                    {
                        rnd.Visible = false;

                    }
                    panelseans.Controls.Add(rnd);
                }
            }
        }
    }
}
