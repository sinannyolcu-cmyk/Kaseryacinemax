namespace Kaseryacinemax
{
    partial class YonetmenListesi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(YonetmenListesi));
            panel1 = new Panel();
            lblAdSoyad = new Label();
            lblId = new Label();
            pbResimDetay = new PictureBox();
            btnResimYukle = new Button();
            pbCinsiyet = new PictureBox();
            lblcinsiyet = new Label();
            btnsil = new Button();
            ((System.ComponentModel.ISupportInitialize)pbResimDetay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbCinsiyet).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(84, 110, 122);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(5, 87);
            panel1.TabIndex = 0;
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
            lblAdSoyad.TabIndex = 1;
            lblAdSoyad.Text = "label1";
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
            lblId.TabIndex = 2;
            lblId.Text = "label1";
            lblId.Visible = false;
            // 
            // pbResimDetay
            // 
            pbResimDetay.Image = (Image)resources.GetObject("pbResimDetay.Image");
            pbResimDetay.Location = new Point(11, 3);
            pbResimDetay.Name = "pbResimDetay";
            pbResimDetay.Size = new Size(110, 81);
            pbResimDetay.SizeMode = PictureBoxSizeMode.StretchImage;
            pbResimDetay.TabIndex = 3;
            pbResimDetay.TabStop = false;
            // 
            // btnResimYukle
            // 
            btnResimYukle.BackColor = Color.DarkOliveGreen;
            btnResimYukle.Cursor = Cursors.Hand;
            btnResimYukle.FlatAppearance.BorderSize = 0;
            btnResimYukle.FlatStyle = FlatStyle.Flat;
            btnResimYukle.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnResimYukle.ForeColor = Color.White;
            btnResimYukle.Location = new Point(514, 37);
            btnResimYukle.Name = "btnResimYukle";
            btnResimYukle.Size = new Size(143, 47);
            btnResimYukle.TabIndex = 6;
            btnResimYukle.Text = "DETAY";
            btnResimYukle.UseVisualStyleBackColor = false;
            btnResimYukle.Click += btnResimYukle_Click;
            // 
            // pbCinsiyet
            // 
            pbCinsiyet.Image = (Image)resources.GetObject("pbCinsiyet.Image");
            pbCinsiyet.Location = new Point(127, 0);
            pbCinsiyet.Name = "pbCinsiyet";
            pbCinsiyet.Size = new Size(28, 36);
            pbCinsiyet.SizeMode = PictureBoxSizeMode.StretchImage;
            pbCinsiyet.TabIndex = 7;
            pbCinsiyet.TabStop = false;
            pbCinsiyet.Click += pbCinsiyet_Click;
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
            lblcinsiyet.TabIndex = 8;
            lblcinsiyet.Text = "label1";
            // 
            // btnsil
            // 
            btnsil.BackColor = Color.Brown;
            btnsil.Cursor = Cursors.Hand;
            btnsil.FlatAppearance.BorderSize = 0;
            btnsil.FlatStyle = FlatStyle.Flat;
            btnsil.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnsil.ForeColor = Color.White;
            btnsil.Location = new Point(663, 37);
            btnsil.Name = "btnsil";
            btnsil.Size = new Size(152, 47);
            btnsil.TabIndex = 9;
            btnsil.Text = "SİL";
            btnsil.UseVisualStyleBackColor = false;
            btnsil.Click += btnsil_Click;
            // 
            // YonetmenListesi
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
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
            Font = new Font("Segoe UI", 10F);
            Name = "YonetmenListesi";
            Size = new Size(815, 87);
            Load += YonetmenListesi_Load;
            ((System.ComponentModel.ISupportInitialize)pbResimDetay).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbCinsiyet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        public Label lblAdSoyad;
        public Label lblId;
        public PictureBox pbResimDetay;
        private Button btnResimYukle;
        private PictureBox pbCinsiyet;
        public Label lblcinsiyet;
        private Button btnsil;
    }
}
