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
    public partial class FrmSalonKayit : Form
    {
        public FrmSalonKayit()
        {
            InitializeComponent();
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;initial Catalog=KaseryacinemaVT;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;");

        private void btnsalonkaydet_Click(object sender, EventArgs e)
        {
            if (txtSalonAdi.Text != "" && cbKoltukSayisi1.Text != "")
            {
                baglanti.Open();
                SqlCommand kaydet = new SqlCommand("insert into Tbl_salonlar(SALONADI,KOLTUKSAYISI) values (@p1,@p2) ", baglanti);
                kaydet.Parameters.AddWithValue("@p1", txtSalonAdi.Text.ToUpper());
                kaydet.Parameters.AddWithValue("@p2", cbKoltukSayisi1.Text);
                kaydet.ExecuteNonQuery();

                baglanti.Close();

                MessageBox.Show("SALONA KAYDEDİLDİ");
                txtSalonAdi.Text = " ";
                cbKoltukSayisi1.Text = " ";
                txtSalonAdi.Focus();
                ListeGetir();
            }
            else
            {
                MessageBox.Show("LÜTFEN BİR DEĞER GİRİNİZ");
            }
        }

        private void FrmSalonKayit_Load(object sender, EventArgs e)
        {
            ListeGetir();
            
        }

        

        void ListeGetir()
        {
            panelsalon.Controls.Clear();
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select*from Tbl_Salonlar ORDER BY SALONADI ASC", baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                SalonListesi arac = new SalonListesi();
                arac.lblSalonAdi.Text = dr["SALONADI"].ToString();
                arac.lblKoltukSayisi.Text = dr["KOLTUKSAYISI"].ToString();
                panelsalon.Controls.Add(arac);


            }

            baglanti.Close();
        }

        private void FrmSalonKayit_Load_1(object sender, EventArgs e)
        {
            kOlustur();
        }
        void kOlustur()
        {
            

            for (int i = 1; i <= 200; i++)
            {
                cbKoltukSayisi1.Items.Add(i);
            }
        }
    }
}
