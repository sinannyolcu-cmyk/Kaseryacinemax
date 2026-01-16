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
    public partial class FrmBiletDetay : Form
    {
        public FrmBiletDetay()
        {
            InitializeComponent();
        }
        public string biletNo = "";
        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;initial Catalog=KaseryacinemaVT;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;");

        private void FrmBiletDetay_Load(object sender, EventArgs e)
        {
            lblbiletno.Text = biletNo;
            lblbiletno1.Text = biletNo;
            barkodNolustur();
            bilgiGetir();
        }
        void barkodNolustur()
        {
            Random rnd = new Random();
            string karakterler = "123456789ABCÇDEFGHIİJKLMNOÖPRSŞTUÜVYZ";
            string kod = "";
            for (int i = 1; i < 11; i++)
            {
                kod += karakterler[rnd.Next(karakterler.Length)];
            }
            lblbarkod1.Text = kod.ToString();
            lblbarkod2.Text = kod.ToString();
           
        }

        void bilgiGetir()
        {
            string sorgu = "select*from Tbl_Biletler  where BKOD=@kod";
            baglanti.Open();
            SqlCommand getir=new SqlCommand(sorgu,baglanti);
            getir.Parameters.AddWithValue("kod",biletNo);
            SqlDataReader dr=getir.ExecuteReader();
            if(dr.Read())
            {
                lblfilmadi.Text=dr["FILMADI"].ToString();
                lblfilmadi2.Text = dr["FILMADI"].ToString();
                lbl1.Text = dr["ADSOYAD"].ToString();
                lbl2.Text = dr["TELNO"].ToString();
                lbl3.Text = dr["TARIH"].ToString() + " " + dr["SAAT"].ToString();
                lbl4.Text = dr["SALON"].ToString();
                lbl5.Text = dr["TUR"].ToString();
                lblSalonAdi.Text = dr["SALON"].ToString();
                lblTarihSaat.Text = dr["TARIH"].ToString() +" " + dr["SAAT"].ToString();
                lblkoltuklar.Text= dr["KOLTUKNO"].ToString();
                lblkoltuklar1.Text = dr["KOLTUKNO"].ToString();
                lblBugun.Text= dr["ISLEMSAATI"].ToString();



            }
            baglanti.Close();
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }
    }
}
