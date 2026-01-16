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
    public partial class OlicteAraci : UserControl
    {
        public OlicteAraci()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;initial Catalog=KaseryacinemaVT;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;");


        private void lblAdiOyuncu_Click_1(object sender, EventArgs e)
        {
            if (lblAdiOyuncu.ForeColor == Color.FromArgb(17, 28, 43))
            {
                lblAdiOyuncu.ForeColor = Color.FromArgb(249, 164, 26);
                pictureBox1.ImageLocation = @"C:\Users\353685\Desktop\46.png";
                baglanti.Open();
                SqlCommand komut = new SqlCommand("insert into Tbl_Secilenler(KISI, TUR) values (@KISI,@TUR)", baglanti);
                komut.Parameters.AddWithValue("@KISI", lblAdiOyuncu.Text);
                komut.Parameters.AddWithValue("@TUR", "OYUNCU");
                komut.ExecuteNonQuery();
                baglanti.Close();
            }
            else
            {
                lblAdiOyuncu.ForeColor = Color.FromArgb(17, 28, 43);
                pictureBox1.ImageLocation = @"C:\Users\353685\Desktop\46.png";

                baglanti.Open();
                SqlCommand komut = new SqlCommand("delete from Tbl_Secilenler where KISI=@KISI AND TUR=@TUR", baglanti);
                komut.Parameters.AddWithValue("@KISI", lblAdiOyuncu.Text);
                komut.Parameters.AddWithValue("@TUR", "OYUNCU");
                komut.ExecuteNonQuery();
                baglanti.Close();

            }
        }
        private void lblAdiOyuncu_MouseMove(object sender, MouseEventArgs e)
        {
            lblAdiOyuncu.Font = new Font(lblAdiOyuncu.Font.Name, 12, FontStyle.Underline);
        }

        private void lblAdiOyuncu_MouseLeave_1(object sender, EventArgs e)
        {
            lblAdiOyuncu.Font = new Font(lblAdiOyuncu.Font.Name, 12, FontStyle.Regular);
        }

        private void OlicteAraci_Load(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from Tbl_Secilenler where KISI=@KISI AND TUR=@TUR", baglanti);
            komut.Parameters.AddWithValue("@KISI", lblAdiOyuncu.Text);
            komut.Parameters.AddWithValue("@TUR", "OYUNCU");
            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
                lblAdiOyuncu.ForeColor = Color.FromArgb(249, 164, 26);
                pictureBox1.ImageLocation = @"C:\Users\353685\Desktop\46.png";
            }
            else
            {
                lblAdiOyuncu.ForeColor = Color.FromArgb(17, 28, 43);
                pictureBox1.ImageLocation = @"C:\Users\353685\Desktop\46.png";
            }
            baglanti.Close();
        }
    }
}


