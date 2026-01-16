namespace Kaseryacinemax
{
    partial class OyuncuListesi1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OyuncuListesi1));
            btnsil = new Button();
            lblcinsiyet = new Label();
            pbCinsiyet = new PictureBox();
            btnResimYukle = new Button();
            pbResimDetay = new PictureBox();
            lblId = new Label();
            lblAdSoyad = new Label();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)pbCinsiyet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbResimDetay).BeginInit();
            SuspendLayout();
            // 
            // btnsil
            // 
            btnsil.BackColor = Color.DimGray;
            btnsil.Cursor = Cursors.Hand;
            btnsil.FlatAppearance.BorderSize = 0;
            btnsil.FlatStyle = FlatStyle.Flat;
            btnsil.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnsil.ForeColor = Color.White;
            btnsil.Location = new Point(663, 37);
            btnsil.Name = "btnsil";
            btnsil.Size = new Size(152, 47);
            btnsil.TabIndex = 17;
            btnsil.Text = "SİL";
            btnsil.UseVisualStyleBackColor = false;
            btnsil.Click += btnsil_Click;
            // 
            // lblcinsiyet
            // 
            lblcinsiyet.AutoSize = true;
            lblcinsiyet.BackColor = Color.White;
            lblcinsiyet.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblcinsiyet.ForeColor = Color.FromArgb(84, 110, 122);
            lblcinsiyet.Location = new Point(316, 0);
            lblcinsiyet.Name = "lblcinsiyet";
            lblcinsiyet.Size = new Size(73, 31);
            lblcinsiyet.TabIndex = 16;
            lblcinsiyet.Text = "label1";
            // 
            // pbCinsiyet
            // 
            pbCinsiyet.Image = (Image)resources.GetObject("pbCinsiyet.Image");
            pbCinsiyet.Location = new Point(127, 0);
            pbCinsiyet.Name = "pbCinsiyet";
            pbCinsiyet.Size = new Size(28, 36);
            pbCinsiyet.SizeMode = PictureBoxSizeMode.StretchImage;
            pbCinsiyet.TabIndex = 15;
            pbCinsiyet.TabStop = false;
            // 
            // btnResimYukle
            // 
            btnResimYukle.BackColor = Color.DarkGray;
            btnResimYukle.Cursor = Cursors.Hand;
            btnResimYukle.FlatAppearance.BorderSize = 0;
            btnResimYukle.FlatStyle = FlatStyle.Flat;
            btnResimYukle.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnResimYukle.ForeColor = Color.White;
            btnResimYukle.Location = new Point(514, 37);
            btnResimYukle.Name = "btnResimYukle";
            btnResimYukle.Size = new Size(143, 47);
            btnResimYukle.TabIndex = 14;
            btnResimYukle.Text = "DETAY";
            btnResimYukle.UseVisualStyleBackColor = false;
            btnResimYukle.Click += btnResimYukle_Click;
            // 
            // pbResimDetay
            // 
            pbResimDetay.Image = (Image)resources.GetObject("pbResimDetay.Image");
            pbResimDetay.Location = new Point(11, 3);
            pbResimDetay.Name = "pbResimDetay";
            pbResimDetay.Size = new Size(110, 81);
            pbResimDetay.SizeMode = PictureBoxSizeMode.StretchImage;
            pbResimDetay.TabIndex = 13;
            pbResimDetay.TabStop = false;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.BackColor = Color.White;
            lblId.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblId.ForeColor = Color.FromArgb(84, 110, 122);
            lblId.Location = new Point(210, 0);
            lblId.Name = "lblId";
            lblId.Size = new Size(73, 31);
            lblId.TabIndex = 12;
            lblId.Text = "label1";
            lblId.Visible = false;
            // 
            // lblAdSoyad
            // 
            lblAdSoyad.AutoSize = true;
            lblAdSoyad.BackColor = Color.White;
            lblAdSoyad.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAdSoyad.ForeColor = Color.FromArgb(84, 110, 122);
            lblAdSoyad.Location = new Point(210, 53);
            lblAdSoyad.Name = "lblAdSoyad";
            lblAdSoyad.Size = new Size(73, 31);
            lblAdSoyad.TabIndex = 11;
            lblAdSoyad.Text = "label1";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(84, 110, 122);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(5, 87);
            panel1.TabIndex = 10;
            // 
            // OyuncuListesi1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            Controls.Add(btnsil);
            Controls.Add(lblcinsiyet);
            Controls.Add(pbCinsiyet);
            Controls.Add(btnResimYukle);
            Controls.Add(pbResimDetay);
            Controls.Add(lblId);
            Controls.Add(lblAdSoyad);
            Controls.Add(panel1);
            ForeColor = SystemColors.ControlText;
            Name = "OyuncuListesi1";
            Size = new Size(815, 87);
            Load += OyuncuListesi1_Load;
            ((System.ComponentModel.ISupportInitialize)pbCinsiyet).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbResimDetay).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnsil;
        public Label lblcinsiyet;
        private PictureBox pbCinsiyet;
        private Button btnResimYukle;
        public PictureBox pbResimDetay;
        public Label lblId;
        public Label lblAdSoyad;
        private Panel panel1;
    }
}
