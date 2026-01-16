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
    public partial class YonetmenListesi : UserControl
    {
        public YonetmenListesi()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;initial Catalog=KaseryacinemaVT;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;");


        private void YonetmenListesi_Load(object sender, EventArgs e)
        {

            baglanti.Open();
            string sorgu = "select*from Tbl_Yonetmenler WHERE ID=@p1";
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@p1", lblId.Text);
            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
                lblcinsiyet.Text = dr["CINSIYET"].ToString();
            }
            baglanti.Close();
            if (lblcinsiyet.Text == "0")
            {
                pbCinsiyet.ImageLocation = @"C:\\Users\\353685\\Desktop\\FOTO\\m.png";
            }
            else
            {

                pbCinsiyet.ImageLocation = @"C:\\Users\\353685\\Desktop\\FOTO\\k.png";
            }
        }

        private void btnResimYukle_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            string sorgu = "select*from Tbl_Yonetmenler WHERE ID=@p1";
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@p1", lblId.Text);
            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
                MessageBox.Show("BiYOGRAFİ: " + dr["BIYOGRAFI"].ToString(), dr["ADSOYADI"].ToString(), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            baglanti.Close();
        }

        private void btnsil_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand sil = new SqlCommand("delete from Tbl_Yonetmenler where ID = @p1", baglanti);
            sil.Parameters.AddWithValue("@p1", lblId.Text);
            sil.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show(lblAdSoyad.Text + "KAYIT SİLİNDİ");
            this.Hide(); //usercontrol aracını gizler
        }

        private void pbCinsiyet_Click(object sender, EventArgs e)
        {

        }
    }
}
