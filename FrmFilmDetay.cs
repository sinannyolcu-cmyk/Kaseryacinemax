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
    public partial class FrmFilmDetay : Form
    {
        public FrmFilmDetay()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;initial Catalog=KaseryacinemaVT;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;");

        public string idNo = "";
        private void FrmFilmDetay_Load(object sender, EventArgs e)
        {
            string sorgu = "select*from Tbl_Filmler where ID =@p1";
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@p1", idNo);
            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
                pBResim.ImageLocation = dr["AFIS"].ToString();
                lblbicim.Text = dr["BICIMI"].ToString();
                lblozellik.Text = dr["OZELLIKLERI"].ToString();
                lbltur.Text = dr["TURU"].ToString();
                lbloyuncular.Text = dr["OYUNCU"].ToString();
                lblyonetmen.Text = dr["YONETMEN"].ToString();
                lblvizyontarihi.Text = dr["TARIH"].ToString();
                lbldurum.Text = dr["DURUM"].ToString();
                lbldetay.Text = dr["DETAY"].ToString();
                lblpuan.Text = dr["PUAN"].ToString();

            }

            baglanti.Close();

            if (lbldurum.Text == "0")
            {
                lbldurum.Text = "FİLM VİZYONDA";
            }

            else
                {
                lbldurum.Text = "FİLM VİZYONA GİRMEDİ";
            }

        }


        private void btn6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblyonetmen_Click(object sender, EventArgs e)
        {

        }

        private void lblvizyontarihi_Click(object sender, EventArgs e)
        {

        }

        private void lbltur_Click(object sender, EventArgs e)
        {

        }

        private void lblFilmadi_Click(object sender, EventArgs e)
        {

        }
    }
}
