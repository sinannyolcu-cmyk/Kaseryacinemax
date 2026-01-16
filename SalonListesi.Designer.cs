namespace Kaseryacinemax
{
    partial class SalonListesi
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SalonListesi));
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            lblSalonAdi = new Label();
            lblKoltukSayisi = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(84, 110, 122);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(4, 91);
            panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(8, 2);
            pictureBox1.Margin = new Padding(2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(74, 86);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // lblSalonAdi
            // 
            lblSalonAdi.AutoSize = true;
            lblSalonAdi.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSalonAdi.ForeColor = Color.FromArgb(84, 110, 122);
            lblSalonAdi.Location = new Point(86, 9);
            lblSalonAdi.Margin = new Padding(2, 0, 2, 0);
            lblSalonAdi.Name = "lblSalonAdi";
            lblSalonAdi.Size = new Size(80, 35);
            lblSalonAdi.TabIndex = 2;
            lblSalonAdi.Text = "label1";
            lblSalonAdi.MouseLeave += AYRİL;
            lblSalonAdi.MouseMove += GEL;
            // 
            // lblKoltukSayisi
            // 
            lblKoltukSayisi.AutoSize = true;
            lblKoltukSayisi.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblKoltukSayisi.ForeColor = Color.FromArgb(0, 0, 64);
            lblKoltukSayisi.Location = new Point(252, 44);
            lblKoltukSayisi.Margin = new Padding(2, 0, 2, 0);
            lblKoltukSayisi.Name = "lblKoltukSayisi";
            lblKoltukSayisi.Size = new Size(84, 35);
            lblKoltukSayisi.TabIndex = 3;
            lblKoltukSayisi.Text = "label2";
            lblKoltukSayisi.MouseLeave += AYRİL;
            lblKoltukSayisi.MouseMove += GEL;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.Tan;
            label1.Location = new Point(86, 44);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(174, 35);
            label1.TabIndex = 4;
            label1.Text = "Koltuk Sayısı :";
            label1.MouseLeave += AYRİL;
            label1.MouseMove += GEL;
            // 
            // SalonListesi
            // 
            AutoScaleDimensions = new SizeF(6F, 12F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            Controls.Add(label1);
            Controls.Add(lblKoltukSayisi);
            Controls.Add(lblSalonAdi);
            Controls.Add(pictureBox1);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 6F);
            Location = new Point(80, 0);
            Margin = new Padding(2);
            Name = "SalonListesi";
            Size = new Size(336, 91);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        public Label lblSalonAdi;
        public Label lblKoltukSayisi;
        public Label label1;
    }
}
