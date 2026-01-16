namespace Kaseryacinemax
{
    partial class FrmFilmDetay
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmFilmDetay));
            panel1 = new Panel();
            btn6 = new Button();
            label1 = new Label();
            groupBox10 = new GroupBox();
            pBResim = new PictureBox();
            groupBox1 = new GroupBox();
            lblFilmadi = new Label();
            txtFilmAdi = new TextBox();
            groupBox2 = new GroupBox();
            lblbicim = new Label();
            textBox1 = new TextBox();
            lbltur = new Label();
            groupBox3 = new GroupBox();
            textBox2 = new TextBox();
            groupBox4 = new GroupBox();
            lbloyuncular = new Label();
            textBox3 = new TextBox();
            groupBox5 = new GroupBox();
            lblozellik = new Label();
            textBox4 = new TextBox();
            groupBox6 = new GroupBox();
            lblyonetmen = new Label();
            textBox5 = new TextBox();
            groupBox7 = new GroupBox();
            lblvizyontarihi = new Label();
            textBox6 = new TextBox();
            groupBox8 = new GroupBox();
            lbldurum = new Label();
            textBox7 = new TextBox();
            groupBox9 = new GroupBox();
            lblpuan = new Label();
            textBox8 = new TextBox();
            groupBox13 = new GroupBox();
            lbldetay = new Label();
            textBox11 = new TextBox();
            panel1.SuspendLayout();
            groupBox10.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pBResim).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            groupBox6.SuspendLayout();
            groupBox7.SuspendLayout();
            groupBox8.SuspendLayout();
            groupBox9.SuspendLayout();
            groupBox13.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(84, 110, 122);
            panel1.Controls.Add(btn6);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(963, 45);
            panel1.TabIndex = 8;
            // 
            // btn6
            // 
            btn6.BackColor = Color.Crimson;
            btn6.Cursor = Cursors.Hand;
            btn6.Dock = DockStyle.Right;
            btn6.FlatAppearance.BorderSize = 0;
            btn6.FlatStyle = FlatStyle.Flat;
            btn6.ForeColor = Color.White;
            btn6.Location = new Point(912, 0);
            btn6.Name = "btn6";
            btn6.Size = new Size(51, 45);
            btn6.TabIndex = 1;
            btn6.Text = "X";
            btn6.UseVisualStyleBackColor = false;
            btn6.Click += btn6_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(84, 110, 122);
            label1.ForeColor = Color.White;
            label1.Location = new Point(3, 6);
            label1.Name = "label1";
            label1.Size = new Size(239, 31);
            label1.TabIndex = 1;
            label1.Text = "[FİLM DETAY EKRANI]";
            // 
            // groupBox10
            // 
            groupBox10.Controls.Add(pBResim);
            groupBox10.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox10.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox10.Location = new Point(12, 71);
            groupBox10.Name = "groupBox10";
            groupBox10.Padding = new Padding(10, 3, 3, 3);
            groupBox10.Size = new Size(203, 264);
            groupBox10.TabIndex = 22;
            groupBox10.TabStop = false;
            groupBox10.Text = "FİLM AFİŞİ";
            // 
            // pBResim
            // 
            pBResim.Image = (Image)resources.GetObject("pBResim.Image");
            pBResim.Location = new Point(13, 33);
            pBResim.Name = "pBResim";
            pBResim.Size = new Size(178, 221);
            pBResim.SizeMode = PictureBoxSizeMode.StretchImage;
            pBResim.TabIndex = 6;
            pBResim.TabStop = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblFilmadi);
            groupBox1.Controls.Add(txtFilmAdi);
            groupBox1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox1.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox1.Location = new Point(221, 71);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(10, 3, 3, 3);
            groupBox1.Size = new Size(200, 70);
            groupBox1.TabIndex = 23;
            groupBox1.TabStop = false;
            groupBox1.Text = "FİLM ADI";
            // 
            // lblFilmadi
            // 
            lblFilmadi.BackColor = Color.White;
            lblFilmadi.ForeColor = Color.FromArgb(249, 164, 26);
            lblFilmadi.Location = new Point(10, 29);
            lblFilmadi.Name = "lblFilmadi";
            lblFilmadi.Size = new Size(170, 38);
            lblFilmadi.TabIndex = 1;
            lblFilmadi.Text = "label2";
            lblFilmadi.Click += lblFilmadi_Click;
            // 
            // txtFilmAdi
            // 
            txtFilmAdi.BorderStyle = BorderStyle.None;
            txtFilmAdi.Dock = DockStyle.Bottom;
            txtFilmAdi.ForeColor = Color.FromArgb(84, 110, 122);
            txtFilmAdi.Location = new Point(10, 42);
            txtFilmAdi.Multiline = true;
            txtFilmAdi.Name = "txtFilmAdi";
            txtFilmAdi.Size = new Size(187, 25);
            txtFilmAdi.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblbicim);
            groupBox2.Controls.Add(textBox1);
            groupBox2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox2.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox2.Location = new Point(692, 71);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(10, 3, 3, 3);
            groupBox2.Size = new Size(259, 70);
            groupBox2.TabIndex = 24;
            groupBox2.TabStop = false;
            groupBox2.Text = "FİLM BİÇİMİ";
            // 
            // lblbicim
            // 
            lblbicim.BackColor = Color.White;
            lblbicim.ForeColor = Color.FromArgb(249, 164, 26);
            lblbicim.Location = new Point(9, 26);
            lblbicim.Name = "lblbicim";
            lblbicim.Size = new Size(244, 38);
            lblbicim.TabIndex = 1;
            lblbicim.Text = "label4";
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Dock = DockStyle.Bottom;
            textBox1.ForeColor = Color.FromArgb(84, 110, 122);
            textBox1.Location = new Point(10, 29);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(246, 38);
            textBox1.TabIndex = 0;
            // 
            // lbltur
            // 
            lbltur.BackColor = Color.White;
            lbltur.ForeColor = Color.FromArgb(249, 164, 26);
            lbltur.Location = new Point(13, 26);
            lbltur.Name = "lbltur";
            lbltur.Size = new Size(170, 38);
            lbltur.TabIndex = 1;
            lbltur.Text = "label3";
            lbltur.Click += lbltur_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lbltur);
            groupBox3.Controls.Add(textBox2);
            groupBox3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox3.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox3.Location = new Point(463, 71);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(10, 3, 3, 3);
            groupBox3.Size = new Size(200, 70);
            groupBox3.TabIndex = 24;
            groupBox3.TabStop = false;
            groupBox3.Text = "FİLM TÜRÜ";
            // 
            // textBox2
            // 
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Dock = DockStyle.Bottom;
            textBox2.ForeColor = Color.FromArgb(84, 110, 122);
            textBox2.Location = new Point(10, 22);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(187, 45);
            textBox2.TabIndex = 0;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(lbloyuncular);
            groupBox4.Controls.Add(textBox3);
            groupBox4.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox4.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox4.Location = new Point(463, 177);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(10, 3, 3, 3);
            groupBox4.Size = new Size(200, 70);
            groupBox4.TabIndex = 27;
            groupBox4.TabStop = false;
            groupBox4.Text = "FİLM OYUNCULARI";
            // 
            // lbloyuncular
            // 
            lbloyuncular.BackColor = Color.White;
            lbloyuncular.ForeColor = Color.FromArgb(249, 164, 26);
            lbloyuncular.Location = new Point(10, 29);
            lbloyuncular.Name = "lbloyuncular";
            lbloyuncular.Size = new Size(170, 38);
            lbloyuncular.TabIndex = 1;
            lbloyuncular.Text = "label5";
            // 
            // textBox3
            // 
            textBox3.BorderStyle = BorderStyle.None;
            textBox3.Dock = DockStyle.Bottom;
            textBox3.ForeColor = Color.FromArgb(84, 110, 122);
            textBox3.Location = new Point(10, 22);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(187, 45);
            textBox3.TabIndex = 0;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(lblozellik);
            groupBox5.Controls.Add(textBox4);
            groupBox5.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox5.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox5.Location = new Point(692, 177);
            groupBox5.Name = "groupBox5";
            groupBox5.Padding = new Padding(10, 3, 3, 3);
            groupBox5.Size = new Size(259, 70);
            groupBox5.TabIndex = 26;
            groupBox5.TabStop = false;
            groupBox5.Text = "FİLM ÖZELLİKLERİ";
            // 
            // lblozellik
            // 
            lblozellik.BackColor = Color.White;
            lblozellik.ForeColor = Color.FromArgb(249, 164, 26);
            lblozellik.Location = new Point(10, 29);
            lblozellik.Name = "lblozellik";
            lblozellik.Size = new Size(243, 38);
            lblozellik.TabIndex = 1;
            lblozellik.Text = "label6";
            // 
            // textBox4
            // 
            textBox4.BorderStyle = BorderStyle.None;
            textBox4.Dock = DockStyle.Bottom;
            textBox4.ForeColor = Color.FromArgb(84, 110, 122);
            textBox4.Location = new Point(10, 29);
            textBox4.Multiline = true;
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(246, 38);
            textBox4.TabIndex = 0;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(lblyonetmen);
            groupBox6.Controls.Add(textBox5);
            groupBox6.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox6.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox6.Location = new Point(221, 177);
            groupBox6.Name = "groupBox6";
            groupBox6.Padding = new Padding(10, 3, 3, 3);
            groupBox6.Size = new Size(200, 70);
            groupBox6.TabIndex = 25;
            groupBox6.TabStop = false;
            groupBox6.Text = "FİLM YÖNETMENİ";
            // 
            // lblyonetmen
            // 
            lblyonetmen.BackColor = Color.White;
            lblyonetmen.ForeColor = Color.FromArgb(249, 164, 26);
            lblyonetmen.Location = new Point(10, 22);
            lblyonetmen.Name = "lblyonetmen";
            lblyonetmen.Size = new Size(170, 38);
            lblyonetmen.TabIndex = 1;
            lblyonetmen.Text = "label7";
            lblyonetmen.Click += lblyonetmen_Click;
            // 
            // textBox5
            // 
            textBox5.BorderStyle = BorderStyle.None;
            textBox5.Dock = DockStyle.Bottom;
            textBox5.ForeColor = Color.FromArgb(84, 110, 122);
            textBox5.Location = new Point(10, 42);
            textBox5.Multiline = true;
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(187, 25);
            textBox5.TabIndex = 0;
            // 
            // groupBox7
            // 
            groupBox7.Controls.Add(lblvizyontarihi);
            groupBox7.Controls.Add(textBox6);
            groupBox7.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox7.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox7.Location = new Point(463, 265);
            groupBox7.Name = "groupBox7";
            groupBox7.Padding = new Padding(10, 3, 3, 3);
            groupBox7.Size = new Size(200, 70);
            groupBox7.TabIndex = 30;
            groupBox7.TabStop = false;
            groupBox7.Text = "FİLM VİZYON TARİHİ";
            // 
            // lblvizyontarihi
            // 
            lblvizyontarihi.BackColor = Color.White;
            lblvizyontarihi.ForeColor = Color.FromArgb(249, 164, 26);
            lblvizyontarihi.Location = new Point(13, 25);
            lblvizyontarihi.Name = "lblvizyontarihi";
            lblvizyontarihi.Size = new Size(170, 38);
            lblvizyontarihi.TabIndex = 1;
            lblvizyontarihi.Text = "label8";
            lblvizyontarihi.Click += lblvizyontarihi_Click;
            // 
            // textBox6
            // 
            textBox6.BorderStyle = BorderStyle.None;
            textBox6.Dock = DockStyle.Bottom;
            textBox6.ForeColor = Color.FromArgb(84, 110, 122);
            textBox6.Location = new Point(10, 22);
            textBox6.Multiline = true;
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(187, 45);
            textBox6.TabIndex = 0;
            // 
            // groupBox8
            // 
            groupBox8.Controls.Add(lbldurum);
            groupBox8.Controls.Add(textBox7);
            groupBox8.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox8.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox8.Location = new Point(692, 265);
            groupBox8.Name = "groupBox8";
            groupBox8.Padding = new Padding(10, 3, 3, 3);
            groupBox8.Size = new Size(259, 70);
            groupBox8.TabIndex = 29;
            groupBox8.TabStop = false;
            groupBox8.Text = "FİLM DURUM";
            // 
            // lbldurum
            // 
            lbldurum.BackColor = Color.White;
            lbldurum.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lbldurum.ForeColor = Color.FromArgb(249, 164, 26);
            lbldurum.Location = new Point(10, 25);
            lbldurum.Name = "lbldurum";
            lbldurum.Size = new Size(243, 38);
            lbldurum.TabIndex = 1;
            lbldurum.Text = "label9";
            // 
            // textBox7
            // 
            textBox7.BorderStyle = BorderStyle.None;
            textBox7.Dock = DockStyle.Bottom;
            textBox7.ForeColor = Color.FromArgb(84, 110, 122);
            textBox7.Location = new Point(10, 29);
            textBox7.Multiline = true;
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(246, 38);
            textBox7.TabIndex = 0;
            // 
            // groupBox9
            // 
            groupBox9.Controls.Add(lblpuan);
            groupBox9.Controls.Add(textBox8);
            groupBox9.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox9.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox9.Location = new Point(221, 265);
            groupBox9.Name = "groupBox9";
            groupBox9.Padding = new Padding(10, 3, 3, 3);
            groupBox9.Size = new Size(200, 70);
            groupBox9.TabIndex = 28;
            groupBox9.TabStop = false;
            groupBox9.Text = "FİLM PUANI";
            // 
            // lblpuan
            // 
            lblpuan.BackColor = Color.White;
            lblpuan.ForeColor = Color.FromArgb(249, 164, 26);
            lblpuan.Location = new Point(10, 25);
            lblpuan.Name = "lblpuan";
            lblpuan.Size = new Size(177, 38);
            lblpuan.TabIndex = 1;
            lblpuan.Text = "label10";
            // 
            // textBox8
            // 
            textBox8.BorderStyle = BorderStyle.None;
            textBox8.Dock = DockStyle.Bottom;
            textBox8.ForeColor = Color.FromArgb(84, 110, 122);
            textBox8.Location = new Point(10, 42);
            textBox8.Multiline = true;
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(187, 25);
            textBox8.TabIndex = 0;
            // 
            // groupBox13
            // 
            groupBox13.Controls.Add(lbldetay);
            groupBox13.Controls.Add(textBox11);
            groupBox13.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox13.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox13.Location = new Point(221, 355);
            groupBox13.Name = "groupBox13";
            groupBox13.Padding = new Padding(10, 3, 3, 3);
            groupBox13.Size = new Size(727, 146);
            groupBox13.TabIndex = 31;
            groupBox13.TabStop = false;
            groupBox13.Text = "FİLM DETAYI";
            // 
            // lbldetay
            // 
            lbldetay.BackColor = Color.White;
            lbldetay.ForeColor = Color.FromArgb(249, 164, 26);
            lbldetay.Location = new Point(10, 26);
            lbldetay.Name = "lbldetay";
            lbldetay.Size = new Size(679, 117);
            lbldetay.TabIndex = 1;
            lbldetay.Text = "label13";
            // 
            // textBox11
            // 
            textBox11.BorderStyle = BorderStyle.None;
            textBox11.Dock = DockStyle.Bottom;
            textBox11.ForeColor = Color.FromArgb(84, 110, 122);
            textBox11.Location = new Point(10, 118);
            textBox11.Multiline = true;
            textBox11.Name = "textBox11";
            textBox11.Size = new Size(714, 25);
            textBox11.TabIndex = 0;
            // 
            // FrmFilmDetay
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(963, 777);
            Controls.Add(groupBox13);
            Controls.Add(groupBox7);
            Controls.Add(groupBox8);
            Controls.Add(groupBox9);
            Controls.Add(groupBox4);
            Controls.Add(groupBox5);
            Controls.Add(groupBox6);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(groupBox10);
            Controls.Add(panel1);
            Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            FormBorderStyle = FormBorderStyle.None;
            Location = new Point(500, 100);
            Margin = new Padding(5);
            Name = "FrmFilmDetay";
            StartPosition = FormStartPosition.Manual;
            Text = "FrmFilmDetay";
            Load += FrmFilmDetay_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox10.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pBResim).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            groupBox7.ResumeLayout(false);
            groupBox7.PerformLayout();
            groupBox8.ResumeLayout(false);
            groupBox8.PerformLayout();
            groupBox9.ResumeLayout(false);
            groupBox9.PerformLayout();
            groupBox13.ResumeLayout(false);
            groupBox13.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btn6;
        private Label label1;
        private GroupBox groupBox10;
        private PictureBox pBResim;
        private GroupBox groupBox1;
        private Label lblFilmadi;
        private TextBox txtFilmAdi;
        private GroupBox groupBox2;
        private Label lbltur;
        private TextBox textBox1;
        private GroupBox groupBox3;
        private Label lblbicim;
        private TextBox textBox2;
        private GroupBox groupBox4;
        private Label lbloyuncular;
        private TextBox textBox3;
        private GroupBox groupBox5;
        private Label lblozellik;
        private TextBox textBox4;
        private GroupBox groupBox6;
        private Label lblyonetmen;
        private TextBox textBox5;
        private GroupBox groupBox7;
        private Label lblvizyontarihi;
        private TextBox textBox6;
        private GroupBox groupBox8;
        private Label lbldurum;
        private TextBox textBox7;
        private GroupBox groupBox9;
        private Label lblpuan;
        private TextBox textBox8;
        private GroupBox groupBox13;
        private Label lbldetay;
        private TextBox textBox11;
    }
}