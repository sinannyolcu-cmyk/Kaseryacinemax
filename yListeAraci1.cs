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
    public partial class yListeAraci1 : UserControl
    {
        public yListeAraci1()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;initial Catalog=KaseryacinemaVT;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;");


        private void lblAdi_Click_1(object sender, EventArgs e)
        {
            if (lblAdi.ForeColor == Color.FromArgb(17, 28, 43))
            {
                lblAdi.ForeColor = Color.FromArgb(249, 164, 26);
                pictureBox1.ImageLocation = @"C:\Users\353685\Desktop\46.png";
                baglanti.Open();
                SqlCommand komut = new SqlCommand("insert into Tbl_Secilenler(KISI, TUR) values (@KISI,@TUR)", baglanti);
                komut.Parameters.AddWithValue("@KISI", lblAdi.Text);
                komut.Parameters.AddWithValue("@TUR", "YÖNETMEN");
                komut.ExecuteNonQuery();
                baglanti.Close();
            }
            else
            {
                lblAdi.ForeColor = Color.FromArgb(17, 28, 43);
                pictureBox1.ImageLocation = @"C:\Users\353685\Desktop\46.png";

                baglanti.Open();
                SqlCommand komut = new SqlCommand("delete from Tbl_Secilenler where KISI=@KISI AND TUR=@TUR", baglanti);
                komut.Parameters.AddWithValue("@KISI", lblAdi.Text);
                komut.Parameters.AddWithValue("@TUR", "YÖNETMEN");
                komut.ExecuteNonQuery();
                baglanti.Close();

            }
            baglanti.Close();
        }
        private void lblAdi_MouseMove(object sender, MouseEventArgs e)
        {
            lblAdi.Font = new Font(lblAdi.Font.Name, 12, FontStyle.Underline);
        }

        private void lblAdi_MouseLeave(object sender, EventArgs e)
        {
            lblAdi.Font = new Font(lblAdi.Font.Name, 12, FontStyle.Regular);
        }

        private void yListeAraci1_Load(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut=new SqlCommand("select * from Tbl_Secilenler where KISI=@KISI AND TUR=@TUR",baglanti);
            komut.Parameters.AddWithValue("@KISI",lblAdi.Text);
            komut.Parameters.AddWithValue("@TUR","YÖNETMEN");
            SqlDataReader dr=komut.ExecuteReader();
            if(dr.Read())
            {
                lblAdi.ForeColor = Color.FromArgb(249, 164, 26);
                pictureBox1.ImageLocation = @"C:\Users\353685\Desktop\46.png";
            }
            else
            {
                lblAdi.ForeColor = Color.FromArgb(17, 28, 43);
                pictureBox1.ImageLocation = @"C:\Users\353685\Desktop\46.png";
            }
            baglanti.Close();
        }
    }
}
    

