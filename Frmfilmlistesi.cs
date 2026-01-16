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
    public partial class Frmfilmlistesi : Form
    {
        public Frmfilmlistesi()
        {
            InitializeComponent();
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;initial Catalog=KaseryacinemaVT;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;");

        private void Frmfilmlistesi_Load(object sender, EventArgs e)
        {
            ListePaneli1.Controls.Clear();
            string sorgu = "select*from Tbl_Filmler order by ADI ASC";
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                FilmListesi arac = new FilmListesi();
                arac.lblfilmadi.Text = dr["ADI"].ToString();
                arac.PbResim.ImageLocation = dr["AFIS"].ToString();
                arac.lblIDno.Text = dr["ID"].ToString();
                ListePaneli1.Controls.Add(arac);
            }
            baglanti.Close();
        }

        private void txtAramayap_TextChanged(object sender, EventArgs e)
        {
            ListePaneli1.Controls.Clear();
            baglanti.Open();
            SqlCommand ara = new SqlCommand("select*from Tbl_Filmler where ADI Like '%" + txtAramayap.Text + "%' COLLATE TURKISH_CI_AS ORDER BY ADI ASC", baglanti);
            SqlDataReader dr = ara.ExecuteReader();
            while (dr.Read())
            {
                FilmListesi arac = new FilmListesi();
                arac.lblfilmadi.Text = dr["ADI"].ToString();
                arac.PbResim.ImageLocation = dr["AFIS"].ToString();
                arac.lblIDno.Text = dr["ID"].ToString();
                ListePaneli1.Controls.Add(arac);                
            }
            baglanti.Close();
        }
    }
}
