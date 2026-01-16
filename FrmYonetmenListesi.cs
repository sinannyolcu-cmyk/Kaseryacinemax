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


namespace Kaseryacinemax
{
    public partial class FrmYonetmenListesi : Form
    {
        public FrmYonetmenListesi()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;initial Catalog=KaseryacinemaVT;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;");
        private void btn4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void FrmYonetmenListesi_Load(object sender, EventArgs e)
        {
            ListePaneli.Controls.Clear();
            baglanti.Open();
            string sorgu = "select*from Tbl_Yonetmenler ORDER BY ADSOYADI ASC";
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                YonetmenListesi arac = new YonetmenListesi();
                arac.lblId.Text = dr["ID"].ToString();
                arac.lblAdSoyad.Text = dr["ADSOYADI"].ToString();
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
            SqlCommand ara = new SqlCommand("select*from Tbl_Yonetmenler where ADSOYADI Like '%" + txtArama.Text + "%' ORDER BY ADSOYADI ASC", baglanti);
            SqlDataReader dr = ara.ExecuteReader();
            while (dr.Read())
            {
                YonetmenListesi arac = new YonetmenListesi();
                arac.lblId.Text = dr["ID"].ToString();
                arac.lblAdSoyad.Text = dr["ADSOYADI"].ToString();
                arac.pbResimDetay.ImageLocation = dr["RESIM"].ToString();
                ListePaneli.Controls.Add(arac);
            }
            baglanti.Close();
        }
    }
}
