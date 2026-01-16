namespace Kaseryacinemax
{
    partial class FrmBiletOlustur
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmBiletOlustur));
            panel1 = new Panel();
            btn6 = new Button();
            label1 = new Label();
            grbbiletadsoyad = new GroupBox();
            txtbiletbarkod = new TextBox();
            groupBox1 = new GroupBox();
            txtbiletadsoyad = new TextBox();
            groupBox2 = new GroupBox();
            txtbilettelno = new TextBox();
            groupBox4 = new GroupBox();
            cbbiletfilmadi = new ComboBox();
            groupBox5 = new GroupBox();
            cBbilettarih = new ComboBox();
            lblbilettarih = new Label();
            cbbiletsaati = new GroupBox();
            lblsaat = new Label();
            panelbiletsaat = new FlowLayoutPanel();
            cbsalonadı = new GroupBox();
            lblkoltuksayisi = new Label();
            cbbiletsalonadi = new ComboBox();
            groupBox7 = new GroupBox();
            cbbilettürü = new ComboBox();
            groupBox9 = new GroupBox();
            txtbiletsecilenkoltuklar = new TextBox();
            btnbiletolustur = new Button();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            KoltukPaneli = new FlowLayoutPanel();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            lblboşkoltuk = new Label();
            lbldolukoltuk = new Label();
            lblboskoltuk = new Label();
            pictureBox4 = new PictureBox();
            lblGelenKoltuk = new Label();
            listeGelenKoltuk = new ListBox();
            LİSTEbelirlenen = new ListBox();
            btnTemizle = new Button();
            panel1.SuspendLayout();
            grbbiletadsoyad.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            cbbiletsaati.SuspendLayout();
            cbsalonadı.SuspendLayout();
            groupBox7.SuspendLayout();
            groupBox9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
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
            panel1.Size = new Size(807, 55);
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
            btn6.Location = new Point(756, 0);
            btn6.Name = "btn6";
            btn6.Size = new Size(51, 55);
            btn6.TabIndex = 1;
            btn6.Text = "X";
            btn6.UseVisualStyleBackColor = false;
            btn6.Click += btn6_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(84, 110, 122);
            label1.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.White;
            label1.Location = new Point(3, 16);
            label1.Name = "label1";
            label1.Size = new Size(260, 25);
            label1.TabIndex = 1;
            label1.Text = "[BİLET OLUŞTURMA EKRANI]";
            // 
            // grbbiletadsoyad
            // 
            grbbiletadsoyad.Controls.Add(txtbiletbarkod);
            grbbiletadsoyad.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            grbbiletadsoyad.ForeColor = Color.FromArgb(84, 110, 122);
            grbbiletadsoyad.Location = new Point(12, 79);
            grbbiletadsoyad.Name = "grbbiletadsoyad";
            grbbiletadsoyad.Padding = new Padding(10, 3, 3, 3);
            grbbiletadsoyad.Size = new Size(278, 63);
            grbbiletadsoyad.TabIndex = 13;
            grbbiletadsoyad.TabStop = false;
            grbbiletadsoyad.Text = "BİLET NO";
            // 
            // txtbiletbarkod
            // 
            txtbiletbarkod.BorderStyle = BorderStyle.None;
            txtbiletbarkod.Dock = DockStyle.Bottom;
            txtbiletbarkod.ForeColor = Color.FromArgb(84, 110, 122);
            txtbiletbarkod.Location = new Point(10, 33);
            txtbiletbarkod.Multiline = true;
            txtbiletbarkod.Name = "txtbiletbarkod";
            txtbiletbarkod.Size = new Size(265, 27);
            txtbiletbarkod.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtbiletadsoyad);
            groupBox1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox1.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox1.Location = new Point(12, 148);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(10, 3, 3, 3);
            groupBox1.Size = new Size(278, 63);
            groupBox1.TabIndex = 14;
            groupBox1.TabStop = false;
            groupBox1.Text = "ADI SOYADI";
            // 
            // txtbiletadsoyad
            // 
            txtbiletadsoyad.BorderStyle = BorderStyle.None;
            txtbiletadsoyad.Dock = DockStyle.Bottom;
            txtbiletadsoyad.ForeColor = Color.FromArgb(84, 110, 122);
            txtbiletadsoyad.Location = new Point(10, 33);
            txtbiletadsoyad.Multiline = true;
            txtbiletadsoyad.Name = "txtbiletadsoyad";
            txtbiletadsoyad.Size = new Size(265, 27);
            txtbiletadsoyad.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtbilettelno);
            groupBox2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox2.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox2.Location = new Point(12, 217);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(10, 3, 3, 3);
            groupBox2.Size = new Size(278, 63);
            groupBox2.TabIndex = 15;
            groupBox2.TabStop = false;
            groupBox2.Text = "TELEFON NUMARASI";
            // 
            // txtbilettelno
            // 
            txtbilettelno.BorderStyle = BorderStyle.None;
            txtbilettelno.Dock = DockStyle.Bottom;
            txtbilettelno.ForeColor = Color.FromArgb(84, 110, 122);
            txtbilettelno.Location = new Point(10, 33);
            txtbilettelno.Multiline = true;
            txtbilettelno.Name = "txtbilettelno";
            txtbilettelno.Size = new Size(265, 27);
            txtbilettelno.TabIndex = 0;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(cbbiletfilmadi);
            groupBox4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox4.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox4.Location = new Point(12, 299);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(10, 3, 3, 3);
            groupBox4.Size = new Size(278, 70);
            groupBox4.TabIndex = 16;
            groupBox4.TabStop = false;
            groupBox4.Text = "FİLM ADI";
            // 
            // cbbiletfilmadi
            // 
            cbbiletfilmadi.BackColor = Color.White;
            cbbiletfilmadi.Dock = DockStyle.Bottom;
            cbbiletfilmadi.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbiletfilmadi.FlatStyle = FlatStyle.Flat;
            cbbiletfilmadi.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            cbbiletfilmadi.ForeColor = Color.FromArgb(84, 110, 122);
            cbbiletfilmadi.FormattingEnabled = true;
            cbbiletfilmadi.Location = new Point(10, 36);
            cbbiletfilmadi.MaxLength = 100;
            cbbiletfilmadi.Name = "cbbiletfilmadi";
            cbbiletfilmadi.Size = new Size(265, 31);
            cbbiletfilmadi.TabIndex = 0;
            cbbiletfilmadi.SelectedIndexChanged += cbbiletfilmadi_SelectedIndexChanged;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(cBbilettarih);
            groupBox5.Controls.Add(lblbilettarih);
            groupBox5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox5.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox5.Location = new Point(12, 388);
            groupBox5.Name = "groupBox5";
            groupBox5.Padding = new Padding(10, 3, 3, 3);
            groupBox5.Size = new Size(278, 68);
            groupBox5.TabIndex = 16;
            groupBox5.TabStop = false;
            groupBox5.Text = "TARİH";
            // 
            // cBbilettarih
            // 
            cBbilettarih.BackColor = Color.White;
            cBbilettarih.Dock = DockStyle.Bottom;
            cBbilettarih.DropDownStyle = ComboBoxStyle.DropDownList;
            cBbilettarih.FlatStyle = FlatStyle.Flat;
            cBbilettarih.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            cBbilettarih.ForeColor = Color.FromArgb(84, 110, 122);
            cBbilettarih.FormattingEnabled = true;
            cBbilettarih.Location = new Point(10, 34);
            cBbilettarih.Name = "cBbilettarih";
            cBbilettarih.Size = new Size(265, 31);
            cBbilettarih.TabIndex = 18;
            cBbilettarih.SelectedIndexChanged += cBbilettarih_SelectedIndexChanged;
            // 
            // lblbilettarih
            // 
            lblbilettarih.AutoSize = true;
            lblbilettarih.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblbilettarih.ForeColor = Color.DarkOrange;
            lblbilettarih.Location = new Point(180, 0);
            lblbilettarih.Name = "lblbilettarih";
            lblbilettarih.Size = new Size(98, 23);
            lblbilettarih.TabIndex = 17;
            lblbilettarih.Text = "gg/aa/yyyy";
            // 
            // cbbiletsaati
            // 
            cbbiletsaati.Controls.Add(lblsaat);
            cbbiletsaati.Controls.Add(panelbiletsaat);
            cbbiletsaati.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            cbbiletsaati.ForeColor = Color.FromArgb(84, 110, 122);
            cbbiletsaati.Location = new Point(12, 473);
            cbbiletsaati.Name = "cbbiletsaati";
            cbbiletsaati.Padding = new Padding(10, 3, 3, 3);
            cbbiletsaati.Size = new Size(278, 95);
            cbbiletsaati.TabIndex = 16;
            cbbiletsaati.TabStop = false;
            cbbiletsaati.Text = "SAAT";
            cbbiletsaati.Enter += cbbiletsaati_Enter;
            // 
            // lblsaat
            // 
            lblsaat.AutoSize = true;
            lblsaat.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblsaat.ForeColor = Color.DarkOrange;
            lblsaat.Location = new Point(180, 0);
            lblsaat.Name = "lblsaat";
            lblsaat.Size = new Size(59, 23);
            lblsaat.TabIndex = 21;
            lblsaat.Text = "lblsaat";
            lblsaat.Visible = false;
            // 
            // panelbiletsaat
            // 
            panelbiletsaat.AutoScroll = true;
            panelbiletsaat.Dock = DockStyle.Fill;
            panelbiletsaat.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            panelbiletsaat.Location = new Point(10, 30);
            panelbiletsaat.Name = "panelbiletsaat";
            panelbiletsaat.Size = new Size(265, 62);
            panelbiletsaat.TabIndex = 21;
            panelbiletsaat.Paint += panelbiletsaat_Paint;
            // 
            // cbsalonadı
            // 
            cbsalonadı.Controls.Add(lblkoltuksayisi);
            cbsalonadı.Controls.Add(cbbiletsalonadi);
            cbsalonadı.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            cbsalonadı.ForeColor = Color.FromArgb(84, 110, 122);
            cbsalonadı.Location = new Point(12, 574);
            cbsalonadı.Name = "cbsalonadı";
            cbsalonadı.Padding = new Padding(10, 3, 3, 3);
            cbsalonadı.Size = new Size(278, 63);
            cbsalonadı.TabIndex = 17;
            cbsalonadı.TabStop = false;
            cbsalonadı.Text = "SALONADI";
            // 
            // lblkoltuksayisi
            // 
            lblkoltuksayisi.AutoSize = true;
            lblkoltuksayisi.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblkoltuksayisi.ForeColor = Color.DarkOrange;
            lblkoltuksayisi.Location = new Point(156, 0);
            lblkoltuksayisi.Name = "lblkoltuksayisi";
            lblkoltuksayisi.Size = new Size(116, 23);
            lblkoltuksayisi.TabIndex = 22;
            lblkoltuksayisi.Text = "lblkoltuksayisi";
            lblkoltuksayisi.Visible = false;
            // 
            // cbbiletsalonadi
            // 
            cbbiletsalonadi.BackColor = Color.White;
            cbbiletsalonadi.Dock = DockStyle.Bottom;
            cbbiletsalonadi.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbiletsalonadi.FlatStyle = FlatStyle.Flat;
            cbbiletsalonadi.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            cbbiletsalonadi.ForeColor = Color.FromArgb(84, 110, 122);
            cbbiletsalonadi.FormattingEnabled = true;
            cbbiletsalonadi.Location = new Point(10, 29);
            cbbiletsalonadi.Name = "cbbiletsalonadi";
            cbbiletsalonadi.Size = new Size(265, 31);
            cbbiletsalonadi.TabIndex = 0;
            cbbiletsalonadi.SelectedIndexChanged += cbbiletsalonadi_SelectedIndexChanged;
            // 
            // groupBox7
            // 
            groupBox7.Controls.Add(cbbilettürü);
            groupBox7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox7.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox7.Location = new Point(12, 643);
            groupBox7.Name = "groupBox7";
            groupBox7.Padding = new Padding(10, 3, 3, 3);
            groupBox7.Size = new Size(278, 63);
            groupBox7.TabIndex = 18;
            groupBox7.TabStop = false;
            groupBox7.Text = "BİLET TÜRÜ";
            // 
            // cbbilettürü
            // 
            cbbilettürü.BackColor = Color.White;
            cbbilettürü.Dock = DockStyle.Bottom;
            cbbilettürü.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbilettürü.FlatStyle = FlatStyle.Flat;
            cbbilettürü.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            cbbilettürü.ForeColor = Color.FromArgb(84, 110, 122);
            cbbilettürü.FormattingEnabled = true;
            cbbilettürü.Items.AddRange(new object[] { "İNDİRİMLİ" });
            cbbilettürü.Location = new Point(10, 29);
            cbbilettürü.Name = "cbbilettürü";
            cbbilettürü.Size = new Size(265, 31);
            cbbilettürü.TabIndex = 0;
            // 
            // groupBox9
            // 
            groupBox9.Controls.Add(txtbiletsecilenkoltuklar);
            groupBox9.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox9.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox9.Location = new Point(12, 712);
            groupBox9.Name = "groupBox9";
            groupBox9.Padding = new Padding(10, 3, 3, 3);
            groupBox9.Size = new Size(278, 63);
            groupBox9.TabIndex = 19;
            groupBox9.TabStop = false;
            groupBox9.Text = "SEÇİLEN KOLTUKLAR";
            // 
            // txtbiletsecilenkoltuklar
            // 
            txtbiletsecilenkoltuklar.BorderStyle = BorderStyle.None;
            txtbiletsecilenkoltuklar.Dock = DockStyle.Bottom;
            txtbiletsecilenkoltuklar.ForeColor = Color.FromArgb(84, 110, 122);
            txtbiletsecilenkoltuklar.Location = new Point(10, 33);
            txtbiletsecilenkoltuklar.Multiline = true;
            txtbiletsecilenkoltuklar.Name = "txtbiletsecilenkoltuklar";
            txtbiletsecilenkoltuklar.Size = new Size(265, 27);
            txtbiletsecilenkoltuklar.TabIndex = 0;
            // 
            // btnbiletolustur
            // 
            btnbiletolustur.BackColor = Color.FromArgb(249, 164, 26);
            btnbiletolustur.Cursor = Cursors.Hand;
            btnbiletolustur.FlatAppearance.BorderSize = 0;
            btnbiletolustur.FlatStyle = FlatStyle.Flat;
            btnbiletolustur.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnbiletolustur.ForeColor = Color.White;
            btnbiletolustur.Location = new Point(12, 781);
            btnbiletolustur.Name = "btnbiletolustur";
            btnbiletolustur.Size = new Size(135, 33);
            btnbiletolustur.TabIndex = 20;
            btnbiletolustur.Text = "BİLET OLUŞTUR";
            btnbiletolustur.UseVisualStyleBackColor = false;
            btnbiletolustur.Click += btnbiletolustur_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(317, 90);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(478, 52);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 21;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Black;
            label2.ForeColor = Color.White;
            label2.Location = new Point(328, 99);
            label2.Name = "label2";
            label2.Size = new Size(61, 23);
            label2.TabIndex = 22;
            label2.Text = "PERDE";
            // 
            // KoltukPaneli
            // 
            KoltukPaneli.AutoScroll = true;
            KoltukPaneli.Location = new Point(317, 155);
            KoltukPaneli.Name = "KoltukPaneli";
            KoltukPaneli.Size = new Size(463, 617);
            KoltukPaneli.TabIndex = 23;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources._91;
            pictureBox2.Location = new Point(587, 792);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(36, 34);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources._89;
            pictureBox3.Location = new Point(499, 792);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(36, 34);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 24;
            pictureBox3.TabStop = false;
            // 
            // lblboşkoltuk
            // 
            lblboşkoltuk.AutoSize = true;
            lblboşkoltuk.Font = new Font("Segoe UI Semibold", 7F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblboşkoltuk.ForeColor = Color.DarkOrange;
            lblboşkoltuk.Location = new Point(577, 829);
            lblboşkoltuk.Name = "lblboşkoltuk";
            lblboşkoltuk.Size = new Size(76, 15);
            lblboşkoltuk.TabIndex = 25;
            lblboşkoltuk.Text = "BOŞ KOLTUK";
            // 
            // lbldolukoltuk
            // 
            lbldolukoltuk.AutoSize = true;
            lbldolukoltuk.Font = new Font("Segoe UI Semibold", 7F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lbldolukoltuk.ForeColor = Color.Red;
            lbldolukoltuk.Location = new Point(486, 829);
            lbldolukoltuk.Name = "lbldolukoltuk";
            lbldolukoltuk.Size = new Size(85, 15);
            lbldolukoltuk.TabIndex = 26;
            lbldolukoltuk.Text = "DOLU KOLTUK";
            // 
            // lblboskoltuk
            // 
            lblboskoltuk.AutoSize = true;
            lblboskoltuk.Font = new Font("Segoe UI Semibold", 7F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblboskoltuk.ForeColor = Color.Cyan;
            lblboskoltuk.Location = new Point(393, 829);
            lblboskoltuk.Name = "lblboskoltuk";
            lblboskoltuk.Size = new Size(76, 15);
            lblboskoltuk.TabIndex = 28;
            lblboskoltuk.Text = "BOŞ KOLTUK";
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources._90;
            pictureBox4.Location = new Point(411, 792);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(36, 34);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 27;
            pictureBox4.TabStop = false;
            // 
            // lblGelenKoltuk
            // 
            lblGelenKoltuk.AutoEllipsis = true;
            lblGelenKoltuk.AutoSize = true;
            lblGelenKoltuk.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblGelenKoltuk.ForeColor = Color.DarkOrange;
            lblGelenKoltuk.Location = new Point(571, 155);
            lblGelenKoltuk.Name = "lblGelenKoltuk";
            lblGelenKoltuk.Size = new Size(66, 28);
            lblGelenKoltuk.TabIndex = 29;
            lblGelenKoltuk.Text = "label3";
            lblGelenKoltuk.Visible = false;
            // 
            // listeGelenKoltuk
            // 
            listeGelenKoltuk.FormattingEnabled = true;
            listeGelenKoltuk.ItemHeight = 23;
            listeGelenKoltuk.Location = new Point(571, 202);
            listeGelenKoltuk.Name = "listeGelenKoltuk";
            listeGelenKoltuk.Size = new Size(150, 119);
            listeGelenKoltuk.TabIndex = 30;
            // 
            // LİSTEbelirlenen
            // 
            LİSTEbelirlenen.FormattingEnabled = true;
            LİSTEbelirlenen.ItemHeight = 23;
            LİSTEbelirlenen.Location = new Point(571, 327);
            LİSTEbelirlenen.Name = "LİSTEbelirlenen";
            LİSTEbelirlenen.Size = new Size(150, 119);
            LİSTEbelirlenen.TabIndex = 31;
            // 
            // btnTemizle
            // 
            btnTemizle.BackColor = Color.FromArgb(84, 110, 122);
            btnTemizle.Cursor = Cursors.Hand;
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnTemizle.ForeColor = Color.White;
            btnTemizle.Location = new Point(12, 820);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(135, 33);
            btnTemizle.TabIndex = 32;
            btnTemizle.Text = "TEMİZLE";
            btnTemizle.UseVisualStyleBackColor = false;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // FrmBiletOlustur
            // 
            AutoScaleDimensions = new SizeF(10F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(807, 851);
            Controls.Add(btnTemizle);
            Controls.Add(lblboskoltuk);
            Controls.Add(pictureBox4);
            Controls.Add(lbldolukoltuk);
            Controls.Add(lblboşkoltuk);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(KoltukPaneli);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Controls.Add(btnbiletolustur);
            Controls.Add(groupBox9);
            Controls.Add(groupBox7);
            Controls.Add(cbsalonadı);
            Controls.Add(cbbiletsaati);
            Controls.Add(groupBox4);
            Controls.Add(groupBox5);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(grbbiletadsoyad);
            Controls.Add(panel1);
            Controls.Add(LİSTEbelirlenen);
            Controls.Add(listeGelenKoltuk);
            Controls.Add(lblGelenKoltuk);
            Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            FormBorderStyle = FormBorderStyle.None;
            Location = new Point(500, 100);
            Margin = new Padding(4, 3, 4, 3);
            Name = "FrmBiletOlustur";
            StartPosition = FormStartPosition.Manual;
            Text = "FrmBiletOlustur";
            Load += FrmBiletOlustur_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            grbbiletadsoyad.ResumeLayout(false);
            grbbiletadsoyad.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            cbbiletsaati.ResumeLayout(false);
            cbbiletsaati.PerformLayout();
            cbsalonadı.ResumeLayout(false);
            cbsalonadı.PerformLayout();
            groupBox7.ResumeLayout(false);
            groupBox9.ResumeLayout(false);
            groupBox9.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button btn6;
        private Label label1;
        private GroupBox grbbiletadsoyad;
        private TextBox txtbiletbarkod;
        private GroupBox groupBox1;
        private TextBox txtbiletadsoyad;
        private GroupBox groupBox2;
        private TextBox txtbilettelno;
        private GroupBox groupBox4;
        private ComboBox cbbiletfilmadi;
        private GroupBox groupBox5;
        private GroupBox cbbiletsaati;
        private Label lblbilettarih;
        private GroupBox cbsalonadı;
        private ComboBox cbbiletsalonadi;
        private GroupBox groupBox7;
        private ComboBox cbbilettürü;
        private GroupBox groupBox9;
        private TextBox txtbiletsecilenkoltuklar;
        private Button btnbiletolustur;
        private ComboBox cBbilettarih;
        private FlowLayoutPanel panelbiletsaat;
        private Label lblsaat;
        private Label lblkoltuksayisi;
        private PictureBox pictureBox1;
        private Label label2;
        private FlowLayoutPanel KoltukPaneli;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private Label lblboşkoltuk;
        private Label lbldolukoltuk;
        private Label lblboskoltuk;
        private PictureBox pictureBox4;
        private Label lblGelenKoltuk;
        private ListBox listeGelenKoltuk;
        private ListBox LİSTEbelirlenen;
        private Button btnTemizle;
    }
}