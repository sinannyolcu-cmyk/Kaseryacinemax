namespace Kaseryacinemax
{
    partial class FrmYonetmenKayit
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmYonetmenKayit));
            panel1 = new Panel();
            btn3 = new Button();
            label1 = new Label();
            groupBox1 = new GroupBox();
            pictureBox2 = new PictureBox();
            rbKadin = new RadioButton();
            pictureBox1 = new PictureBox();
            rbErkek = new RadioButton();
            label5 = new Label();
            nYil = new NumericUpDown();
            nAy = new NumericUpDown();
            nGun = new NumericUpDown();
            label4 = new Label();
            txtSoyad = new TextBox();
            label3 = new Label();
            txtAd = new TextBox();
            label2 = new Label();
            groupBox2 = new GroupBox();
            btnResimYukle = new Button();
            pBResim = new PictureBox();
            label6 = new Label();
            groupBox3 = new GroupBox();
            lblKarakter = new Label();
            label7 = new Label();
            txtBiyografi = new TextBox();
            label10 = new Label();
            btnKaydet = new Button();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nYil).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nAy).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nGun).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pBResim).BeginInit();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(84, 110, 122);
            panel1.Controls.Add(btn3);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(722, 45);
            panel1.TabIndex = 2;
            // 
            // btn3
            // 
            btn3.BackColor = Color.Crimson;
            btn3.Cursor = Cursors.Hand;
            btn3.Dock = DockStyle.Right;
            btn3.FlatAppearance.BorderSize = 0;
            btn3.FlatStyle = FlatStyle.Flat;
            btn3.ForeColor = Color.White;
            btn3.Location = new Point(671, 0);
            btn3.Name = "btn3";
            btn3.Size = new Size(51, 45);
            btn3.TabIndex = 1;
            btn3.Text = "X";
            btn3.UseVisualStyleBackColor = false;
            btn3.Click += btn3_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(84, 110, 122);
            label1.ForeColor = Color.White;
            label1.Location = new Point(3, 6);
            label1.Name = "label1";
            label1.Size = new Size(305, 31);
            label1.TabIndex = 1;
            label1.Text = "[YÖNETMEN KAYIT EKRANI]";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox2);
            groupBox1.Controls.Add(rbKadin);
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(rbErkek);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(nYil);
            groupBox1.Controls.Add(nAy);
            groupBox1.Controls.Add(nGun);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtSoyad);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtAd);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox1.Location = new Point(12, 67);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(384, 363);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(321, 190);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(23, 28);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 14;
            pictureBox2.TabStop = false;
            // 
            // rbKadin
            // 
            rbKadin.AutoSize = true;
            rbKadin.FlatStyle = FlatStyle.Flat;
            rbKadin.Location = new Point(244, 190);
            rbKadin.Name = "rbKadin";
            rbKadin.Size = new Size(83, 32);
            rbKadin.TabIndex = 13;
            rbKadin.Text = "Kadın";
            rbKadin.UseVisualStyleBackColor = true;
            rbKadin.CheckedChanged += rbKadin_CheckedChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(197, 190);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(23, 28);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // rbErkek
            // 
            rbErkek.AutoSize = true;
            rbErkek.Checked = true;
            rbErkek.Location = new Point(120, 190);
            rbErkek.Name = "rbErkek";
            rbErkek.Size = new Size(83, 32);
            rbErkek.TabIndex = 11;
            rbErkek.TabStop = true;
            rbErkek.Text = "Erkek";
            rbErkek.UseVisualStyleBackColor = true;
            rbErkek.CheckedChanged += rbErkek_CheckedChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(19, 190);
            label5.Name = "label5";
            label5.Size = new Size(95, 28);
            label5.TabIndex = 9;
            label5.Text = "CİNSİYET";
            // 
            // nYil
            // 
            nYil.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            nYil.ForeColor = Color.FromArgb(84, 110, 122);
            nYil.Location = new Point(300, 136);
            nYil.Maximum = new decimal(new int[] { 2200, 0, 0, 0 });
            nYil.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            nYil.Name = "nYil";
            nYil.Size = new Size(76, 32);
            nYil.TabIndex = 8;
            nYil.Value = new decimal(new int[] { 1900, 0, 0, 0 });
            // 
            // nAy
            // 
            nAy.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            nAy.ForeColor = Color.FromArgb(84, 110, 122);
            nAy.Location = new Point(244, 136);
            nAy.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            nAy.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nAy.Name = "nAy";
            nAy.Size = new Size(50, 32);
            nAy.TabIndex = 7;
            nAy.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // nGun
            // 
            nGun.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            nGun.ForeColor = Color.FromArgb(84, 110, 122);
            nGun.Location = new Point(171, 136);
            nGun.Maximum = new decimal(new int[] { 31, 0, 0, 0 });
            nGun.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nGun.Name = "nGun";
            nGun.Size = new Size(67, 32);
            nGun.TabIndex = 6;
            nGun.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(19, 136);
            label4.Name = "label4";
            label4.Size = new Size(155, 28);
            label4.TabIndex = 4;
            label4.Text = "DOGUM TARİHİ";
            // 
            // txtSoyad
            // 
            txtSoyad.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSoyad.ForeColor = Color.FromArgb(84, 110, 122);
            txtSoyad.Location = new Point(91, 85);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(285, 30);
            txtSoyad.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(19, 85);
            label3.Name = "label3";
            label3.Size = new Size(75, 28);
            label3.TabIndex = 2;
            label3.Text = "SOYAD";
            // 
            // txtAd
            // 
            txtAd.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtAd.ForeColor = Color.FromArgb(84, 110, 122);
            txtAd.Location = new Point(64, 30);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(314, 30);
            txtAd.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(19, 30);
            label2.Name = "label2";
            label2.Size = new Size(39, 28);
            label2.TabIndex = 0;
            label2.Text = "AD";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnResimYukle);
            groupBox2.Controls.Add(pBResim);
            groupBox2.Controls.Add(label6);
            groupBox2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox2.Location = new Point(421, 67);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(284, 363);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            // 
            // btnResimYukle
            // 
            btnResimYukle.BackColor = Color.Gray;
            btnResimYukle.Cursor = Cursors.Hand;
            btnResimYukle.FlatAppearance.BorderSize = 0;
            btnResimYukle.FlatStyle = FlatStyle.Flat;
            btnResimYukle.ForeColor = Color.White;
            btnResimYukle.Location = new Point(0, 312);
            btnResimYukle.Name = "btnResimYukle";
            btnResimYukle.Size = new Size(259, 45);
            btnResimYukle.TabIndex = 5;
            btnResimYukle.Text = "YÜKLE";
            btnResimYukle.UseVisualStyleBackColor = false;
            btnResimYukle.Click += btnResimYukle_Click;
            // 
            // pBResim
            // 
            pBResim.Image = (Image)resources.GetObject("pBResim.Image");
            pBResim.Location = new Point(6, 85);
            pBResim.Name = "pBResim";
            pBResim.Size = new Size(253, 215);
            pBResim.SizeMode = PictureBoxSizeMode.Zoom;
            pBResim.TabIndex = 3;
            pBResim.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 32);
            label6.Name = "label6";
            label6.Size = new Size(69, 28);
            label6.TabIndex = 2;
            label6.Text = "RESİM";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lblKarakter);
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(txtBiyografi);
            groupBox3.Controls.Add(label10);
            groupBox3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox3.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox3.Location = new Point(12, 449);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(693, 208);
            groupBox3.TabIndex = 5;
            groupBox3.TabStop = false;
            groupBox3.Enter += groupBox3_Enter;
            // 
            // lblKarakter
            // 
            lblKarakter.AutoSize = true;
            lblKarakter.Location = new Point(642, 168);
            lblKarakter.Name = "lblKarakter";
            lblKarakter.Size = new Size(45, 28);
            lblKarakter.TabIndex = 6;
            lblKarakter.Text = "300";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Gray;
            label7.Location = new Point(542, 4);
            label7.Name = "label7";
            label7.Size = new Size(145, 23);
            label7.TabIndex = 2;
            label7.Text = "Max 300 Karakter";
            // 
            // txtBiyografi
            // 
            txtBiyografi.Dock = DockStyle.Fill;
            txtBiyografi.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtBiyografi.ForeColor = Color.FromArgb(84, 110, 122);
            txtBiyografi.Location = new Point(3, 30);
            txtBiyografi.MaxLength = 300;
            txtBiyografi.Multiline = true;
            txtBiyografi.Name = "txtBiyografi";
            txtBiyografi.Size = new Size(687, 175);
            txtBiyografi.TabIndex = 1;
            txtBiyografi.TextChanged += txtBiyografi_TextChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(6, 0);
            label10.Name = "label10";
            label10.Size = new Size(112, 28);
            label10.TabIndex = 0;
            label10.Text = "BİYOGRAFİ";
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.Gray;
            btnKaydet.Cursor = Cursors.Hand;
            btnKaydet.Dock = DockStyle.Bottom;
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(0, 663);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(722, 67);
            btnKaydet.TabIndex = 6;
            btnKaydet.Text = "KAYIT TAMAMLA";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // FrmYonetmenKayit
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(722, 730);
            Controls.Add(btnKaydet);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            ForeColor = SystemColors.ButtonHighlight;
            FormBorderStyle = FormBorderStyle.None;
            Location = new Point(600, 150);
            Margin = new Padding(5);
            Name = "FrmYonetmenKayit";
            StartPosition = FormStartPosition.Manual;
            Text = "FrmYonetmenKayit";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)nYil).EndInit();
            ((System.ComponentModel.ISupportInitialize)nAy).EndInit();
            ((System.ComponentModel.ISupportInitialize)nGun).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pBResim).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btn3;
        private Label label1;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label label4;
        private TextBox txtSoyad;
        private Label label3;
        private TextBox txtAd;
        private Label label2;
        private NumericUpDown nYil;
        private NumericUpDown nAy;
        private NumericUpDown nGun;
        private PictureBox pictureBox1;
        private RadioButton rbErkek;
        private Label label5;
        private PictureBox pictureBox2;
        private RadioButton rbKadin;
        private PictureBox pBResim;
        private Label label6;
        private Button btnResimYukle;
        private GroupBox groupBox3;
        private TextBox txtBiyografi;
        private Label label10;
        private Label lblKarakter;
        private Label label7;
        private Button btnKaydet;
    }
}