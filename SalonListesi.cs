using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kaseryacinemax
{
    public partial class SalonListesi : UserControl
    {
        public SalonListesi()
        {
            InitializeComponent();
        }

        
        

        private void GEL(object sender, MouseEventArgs e)
        {
            lblSalonAdi.ForeColor = Color.Orange;
            this.BackColor = Color.Silver;
        }

        private void AYRİL(object sender, EventArgs e)
        {
            lblSalonAdi.ForeColor = Color.FromArgb(84, 110, 122);
            this.BackColor = Color.White;
        }
    }
}
