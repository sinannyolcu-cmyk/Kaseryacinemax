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

namespace Kaseryacinemax
{
    public partial class FrmOyuncuListesi : Form
    {
        public FrmOyuncuListesi()
        {
            InitializeComponent();
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;initial Catalog=KaseryacinemaVT;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;");

        private void FrmOyuncuListesi_Load(object sender, EventArgs e)
        {
            ListePaneli.Controls.Clear();
            baglanti.Open();
            string sorgu = "select*from Tbl_Oyuncular ORDER BY ADSOYAD ASC";
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                OyuncuListesi1 arac = new OyuncuListesi1();
                arac.lblId.Text = dr["ID"].ToString();
                arac.lblAdSoyad.Text = dr["ADSOYAD"].ToString();
                arac.pbResimDetay.ImageLocation = dr["RESIM"].ToString();
                ListePaneli.Controls.Add(arac);
            }
            dr.Close();
            baglanti.Close();
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            ListePaneli.Controls.Clear();
            baglanti.Open();
            SqlCommand ara = new SqlCommand("select*from Tbl_Oyuncular where ADSOYAD Like '%" + txtArama.Text + "%' ORDER BY ADSOYAD ASC", baglanti);
            SqlDataReader dr = ara.ExecuteReader();
            while (dr.Read())
            {
                OyuncuListesi1 arac = new OyuncuListesi1();
                arac.lblId.Text = dr["ID"].ToString();
                arac.lblAdSoyad.Text = dr["ADSOYAD"].ToString();
                arac.pbResimDetay.ImageLocation = dr["RESIM"].ToString();
                ListePaneli.Controls.Add(arac);
            }
            baglanti.Close();
        }
    }
}
