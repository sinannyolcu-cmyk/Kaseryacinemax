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
using System.Diagnostics;


namespace Kaseryacinemax
{
    public partial class FrmAcilis : Form
    {
        public FrmAcilis()
        {
            InitializeComponent();
        }

        //SqlConnection baglanti=new SqlConnection("Data Source=Veritabanýmýzýn_Yolu;initial Catalog=Veritabanýmýzýn_Adý;Integrated Security=True");
        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;initial Catalog=KaseryacinemaVT;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;");



        private void btnGiris_Click_1(object sender, EventArgs e)
        {
            /*baglanti.Open();

            if (baglanti.State == ConnectionState.Open)
            {
                MessageBox.Show("BAÞARILI!");
            }
            baglanti.Close();*/
            baglanti.Open();
            //SqlCommand sorgula = new SqlCommand("select KADI,KSIFRE from Tbl_Kullanicilar WHERE KADI=@username AND KSIFRE=@password", baglanti);
            SqlCommand sorgula = new SqlCommand("select * from Tbl_Kullanicilar WHERE KADI=@username AND KSIFRE=@password", baglanti);
            sorgula.Parameters.AddWithValue("@username", txtKullaniciAdi.Text);
            sorgula.Parameters.AddWithValue("@password", txtkullaniciSifre.Text);
            SqlDataReader oku = sorgula.ExecuteReader();
            if (oku.Read()) 
            {
                // MessageBox.Show("BAÞARILI");
                FrmAnaform frm = new FrmAnaform();
                frm.kisiAdiSoyadi=oku["ADSOYAD"].ToString();
                frm.Show();
                this.Hide();
            }
            else 
            {
                MessageBox.Show("KULLANICI KAYDI BULUNAMADI");
            
            }
            baglanti.Close();

            txtKullaniciAdi.Text = "";
            txtkullaniciSifre.Text= "";
            txtKullaniciAdi.Focus();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}