namespace Kaseryacinemax
{
    partial class FrmAcilis
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            txtKullaniciAdi = new TextBox();
            txtkullaniciSifre = new TextBox();
            label3 = new Label();
            btnGiris = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(84, 110, 122);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(568, 40);
            panel1.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.Crimson;
            button1.Cursor = Cursors.Hand;
            button1.Dock = DockStyle.Right;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.White;
            button1.Location = new Point(519, 0);
            button1.Name = "button1";
            button1.Size = new Size(49, 40);
            button1.TabIndex = 1;
            button1.Text = " X";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(84, 110, 122);
            label1.ForeColor = Color.White;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(233, 31);
            label1.TabIndex = 1;
            label1.Text = "Kaseryacinemax.com";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.ForeColor = Color.FromArgb(84, 110, 122);
            label2.Location = new Point(26, 77);
            label2.Name = "label2";
            label2.Size = new Size(138, 31);
            label2.TabIndex = 1;
            label2.Text = "YETKİLİ KİŞİ";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtKullaniciAdi.Location = new Point(170, 77);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(261, 30);
            txtKullaniciAdi.TabIndex = 2;
            txtKullaniciAdi.Tag = "";
            txtKullaniciAdi.Text = "muharrem";
            // 
            // txtkullaniciSifre
            // 
            txtkullaniciSifre.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtkullaniciSifre.Location = new Point(170, 113);
            txtkullaniciSifre.Name = "txtkullaniciSifre";
            txtkullaniciSifre.Size = new Size(261, 30);
            txtkullaniciSifre.TabIndex = 4;
            txtkullaniciSifre.Text = "123";
            txtkullaniciSifre.UseSystemPasswordChar = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.ForeColor = Color.FromArgb(84, 110, 122);
            label3.Location = new Point(92, 109);
            label3.Name = "label3";
            label3.Size = new Size(72, 31);
            label3.TabIndex = 3;
            label3.Text = "ŞİFRE";
            // 
            // btnGiris
            // 
            btnGiris.BackColor = Color.FromArgb(84, 110, 122);
            btnGiris.Cursor = Cursors.Hand;
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.FlatStyle = FlatStyle.Flat;
            btnGiris.ForeColor = Color.White;
            btnGiris.Location = new Point(170, 158);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(261, 57);
            btnGiris.TabIndex = 5;
            btnGiris.Text = "GİRİŞ YAP";
            btnGiris.UseVisualStyleBackColor = false;
            btnGiris.Click += btnGiris_Click_1;
            // 
            // FrmAcilis
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(568, 324);
            Controls.Add(btnGiris);
            Controls.Add(txtkullaniciSifre);
            Controls.Add(label3);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(label2);
            Controls.Add(panel1);
            Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(5);
            Name = "FrmAcilis";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Button button1;
        private Label label2;
        private TextBox txtKullaniciAdi;
        private TextBox txtkullaniciSifre;
        private Label label3;
        private Button btnGiris;
    }
}
