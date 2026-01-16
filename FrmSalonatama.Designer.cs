namespace Kaseryacinemax
{
    partial class FrmSalonatama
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
            panel1 = new Panel();
            btn3 = new Button();
            label1 = new Label();
            btnTemizle = new Button();
            btnbiletolustur = new Button();
            cbsalonadı = new GroupBox();
            cbbiletsalonadi = new ComboBox();
            lblsecilen5 = new Label();
            cbbiletsaati = new GroupBox();
            panelseans = new FlowLayoutPanel();
            groupBox4 = new GroupBox();
            cbbiletfilmadi = new ComboBox();
            groupBox5 = new GroupBox();
            nYil = new NumericUpDown();
            nAy = new NumericUpDown();
            nGun = new NumericUpDown();
            lblbilettarih = new Label();
            groupBox1 = new GroupBox();
            cbDolusaatler = new ComboBox();
            panel1.SuspendLayout();
            cbsalonadı.SuspendLayout();
            cbbiletsaati.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nYil).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nAy).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nGun).BeginInit();
            groupBox1.SuspendLayout();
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
            panel1.Size = new Size(986, 45);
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
            btn3.Location = new Point(935, 0);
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
            label1.Size = new Size(188, 23);
            label1.TabIndex = 1;
            label1.Text = "SALON ATAMA EKRANI";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnTemizle
            // 
            btnTemizle.BackColor = Color.FromArgb(84, 110, 122);
            btnTemizle.Cursor = Cursors.Hand;
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnTemizle.ForeColor = Color.White;
            btnTemizle.Location = new Point(12, 320);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(278, 33);
            btnTemizle.TabIndex = 38;
            btnTemizle.Text = "TEMİZLE";
            btnTemizle.UseVisualStyleBackColor = false;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // btnbiletolustur
            // 
            btnbiletolustur.BackColor = Color.FromArgb(249, 164, 26);
            btnbiletolustur.Cursor = Cursors.Hand;
            btnbiletolustur.FlatAppearance.BorderSize = 0;
            btnbiletolustur.FlatStyle = FlatStyle.Flat;
            btnbiletolustur.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnbiletolustur.ForeColor = Color.White;
            btnbiletolustur.Location = new Point(12, 281);
            btnbiletolustur.Name = "btnbiletolustur";
            btnbiletolustur.Size = new Size(278, 33);
            btnbiletolustur.TabIndex = 37;
            btnbiletolustur.Text = "TAMAMLA";
            btnbiletolustur.UseVisualStyleBackColor = false;
            btnbiletolustur.Click += btnbiletolustur_Click;
            // 
            // cbsalonadı
            // 
            cbsalonadı.Controls.Add(cbbiletsalonadi);
            cbsalonadı.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            cbsalonadı.ForeColor = Color.FromArgb(84, 110, 122);
            cbsalonadı.Location = new Point(12, 127);
            cbsalonadı.Name = "cbsalonadı";
            cbsalonadı.Padding = new Padding(10, 3, 3, 3);
            cbsalonadı.Size = new Size(278, 63);
            cbsalonadı.TabIndex = 36;
            cbsalonadı.TabStop = false;
            cbsalonadı.Text = "SALONADI";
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
            // 
            // lblsecilen5
            // 
            lblsecilen5.AutoSize = true;
            lblsecilen5.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblsecilen5.ForeColor = Color.DarkOrange;
            lblsecilen5.Location = new Point(390, 390);
            lblsecilen5.Name = "lblsecilen5";
            lblsecilen5.Size = new Size(116, 23);
            lblsecilen5.TabIndex = 22;
            lblsecilen5.Text = "lblkoltuksayisi";
            lblsecilen5.Visible = false;
            // 
            // cbbiletsaati
            // 
            cbbiletsaati.Controls.Add(panelseans);
            cbbiletsaati.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            cbbiletsaati.ForeColor = Color.FromArgb(84, 110, 122);
            cbbiletsaati.Location = new Point(334, 51);
            cbbiletsaati.Name = "cbbiletsaati";
            cbbiletsaati.Padding = new Padding(10, 3, 3, 3);
            cbbiletsaati.Size = new Size(488, 302);
            cbbiletsaati.TabIndex = 33;
            cbbiletsaati.TabStop = false;
            cbbiletsaati.Text = "SAAT";
            // 
            // panelseans
            // 
            panelseans.AutoScroll = true;
            panelseans.Dock = DockStyle.Fill;
            panelseans.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            panelseans.Location = new Point(10, 30);
            panelseans.Name = "panelseans";
            panelseans.Size = new Size(475, 269);
            panelseans.TabIndex = 21;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(cbbiletfilmadi);
            groupBox4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox4.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox4.Location = new Point(12, 51);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(10, 3, 3, 3);
            groupBox4.Size = new Size(278, 70);
            groupBox4.TabIndex = 34;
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
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(nYil);
            groupBox5.Controls.Add(nAy);
            groupBox5.Controls.Add(nGun);
            groupBox5.Controls.Add(lblbilettarih);
            groupBox5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox5.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox5.Location = new Point(12, 196);
            groupBox5.Name = "groupBox5";
            groupBox5.Padding = new Padding(10, 3, 3, 3);
            groupBox5.Size = new Size(278, 68);
            groupBox5.TabIndex = 35;
            groupBox5.TabStop = false;
            groupBox5.Text = "TARİH";
            // 
            // nYil
            // 
            nYil.BorderStyle = BorderStyle.None;
            nYil.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            nYil.ForeColor = Color.FromArgb(84, 110, 122);
            nYil.Location = new Point(163, 32);
            nYil.Maximum = new decimal(new int[] { 2200, 0, 0, 0 });
            nYil.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            nYil.Name = "nYil";
            nYil.Size = new Size(76, 26);
            nYil.TabIndex = 20;
            nYil.TextAlign = HorizontalAlignment.Center;
            nYil.Value = new decimal(new int[] { 1900, 0, 0, 0 });
            // 
            // nAy
            // 
            nAy.BorderStyle = BorderStyle.None;
            nAy.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            nAy.ForeColor = Color.FromArgb(84, 110, 122);
            nAy.Location = new Point(85, 32);
            nAy.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            nAy.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nAy.Name = "nAy";
            nAy.Size = new Size(72, 26);
            nAy.TabIndex = 19;
            nAy.TextAlign = HorizontalAlignment.Center;
            nAy.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // nGun
            // 
            nGun.BorderStyle = BorderStyle.None;
            nGun.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            nGun.ForeColor = Color.FromArgb(84, 110, 122);
            nGun.Location = new Point(12, 32);
            nGun.Maximum = new decimal(new int[] { 31, 0, 0, 0 });
            nGun.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nGun.Name = "nGun";
            nGun.Size = new Size(67, 26);
            nGun.TabIndex = 18;
            nGun.TextAlign = HorizontalAlignment.Center;
            nGun.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblbilettarih
            // 
            lblbilettarih.AutoSize = true;
            lblbilettarih.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblbilettarih.ForeColor = Color.DarkOrange;
            lblbilettarih.Location = new Point(187, 0);
            lblbilettarih.Name = "lblbilettarih";
            lblbilettarih.Size = new Size(98, 23);
            lblbilettarih.TabIndex = 17;
            lblbilettarih.Text = "gg/aa/yyyy";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cbDolusaatler);
            groupBox1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox1.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox1.Location = new Point(12, 370);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(10, 3, 3, 3);
            groupBox1.Size = new Size(278, 63);
            groupBox1.TabIndex = 39;
            groupBox1.TabStop = false;
            groupBox1.Text = "DOLU SAATLER";
            groupBox1.Visible = false;
            // 
            // cbDolusaatler
            // 
            cbDolusaatler.BackColor = Color.White;
            cbDolusaatler.Dock = DockStyle.Bottom;
            cbDolusaatler.DropDownStyle = ComboBoxStyle.DropDownList;
            cbDolusaatler.FlatStyle = FlatStyle.Flat;
            cbDolusaatler.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            cbDolusaatler.ForeColor = Color.FromArgb(84, 110, 122);
            cbDolusaatler.FormattingEnabled = true;
            cbDolusaatler.Location = new Point(10, 29);
            cbDolusaatler.Name = "cbDolusaatler";
            cbDolusaatler.Size = new Size(265, 31);
            cbDolusaatler.TabIndex = 0;
            // 
            // FrmSalonatama
            // 
            AutoScaleDimensions = new SizeF(10F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(986, 380);
            Controls.Add(lblsecilen5);
            Controls.Add(groupBox1);
            Controls.Add(btnTemizle);
            Controls.Add(btnbiletolustur);
            Controls.Add(cbsalonadı);
            Controls.Add(cbbiletsaati);
            Controls.Add(groupBox4);
            Controls.Add(groupBox5);
            Controls.Add(panel1);
            Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            FormBorderStyle = FormBorderStyle.None;
            Location = new Point(440, 200);
            Margin = new Padding(4, 3, 4, 3);
            Name = "FrmSalonatama";
            StartPosition = FormStartPosition.Manual;
            Text = "FrmSalonatama";
            Load += FrmSalonatama_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            cbsalonadı.ResumeLayout(false);
            cbbiletsaati.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nYil).EndInit();
            ((System.ComponentModel.ISupportInitialize)nAy).EndInit();
            ((System.ComponentModel.ISupportInitialize)nGun).EndInit();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button btn3;
        private Label label1;
        private Button btnTemizle;
        private Button btnbiletolustur;
        private GroupBox cbsalonadı;
        private Label lblsecilen5;
        private ComboBox cbbiletsalonadi;
        private GroupBox cbbiletsaati;
        private FlowLayoutPanel panelseans;
        private GroupBox groupBox4;
        private ComboBox cbbiletfilmadi;
        private GroupBox groupBox5;
        private Label lblbilettarih;
        private NumericUpDown nYil;
        private NumericUpDown nAy;
        private NumericUpDown nGun;
        private GroupBox groupBox1;
        private ComboBox cbDolusaatler;
    }
}