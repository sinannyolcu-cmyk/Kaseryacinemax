namespace Kaseryacinemax
{
    partial class FrmSalonKayit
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
            groupBox1 = new GroupBox();
            btnsalonkaydet = new Button();
            cbKoltukSayisi1 = new ComboBox();
            label3 = new Label();
            txtSalonAdi = new TextBox();
            label2 = new Label();
            groupBox2 = new GroupBox();
            panelsalon = new FlowLayoutPanel();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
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
            panel1.TabIndex = 8;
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
            label1.Size = new Size(255, 31);
            label1.TabIndex = 1;
            label1.Text = "[SALON KAYIT EKRANI]";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnsalonkaydet);
            groupBox1.Controls.Add(cbKoltukSayisi1);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtSalonAdi);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox1.Location = new Point(12, 66);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(698, 184);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            // 
            // btnsalonkaydet
            // 
            btnsalonkaydet.BackColor = Color.RosyBrown;
            btnsalonkaydet.Cursor = Cursors.Hand;
            btnsalonkaydet.FlatAppearance.BorderSize = 0;
            btnsalonkaydet.FlatStyle = FlatStyle.Flat;
            btnsalonkaydet.ForeColor = Color.White;
            btnsalonkaydet.Location = new Point(28, 114);
            btnsalonkaydet.Name = "btnsalonkaydet";
            btnsalonkaydet.Size = new Size(649, 45);
            btnsalonkaydet.TabIndex = 6;
            btnsalonkaydet.Text = "EKLE";
            btnsalonkaydet.UseVisualStyleBackColor = false;
            btnsalonkaydet.Click += btnsalonkaydet_Click;
            // 
            // cbKoltukSayisi1
            // 
            cbKoltukSayisi1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cbKoltukSayisi1.ForeColor = Color.FromArgb(84, 110, 122);
            cbKoltukSayisi1.FormattingEnabled = true;
            cbKoltukSayisi1.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8", "9" });
            cbKoltukSayisi1.Location = new Point(360, 60);
            cbKoltukSayisi1.Name = "cbKoltukSayisi1";
            cbKoltukSayisi1.Size = new Size(317, 31);
            cbKoltukSayisi1.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(360, 29);
            label3.Name = "label3";
            label3.Size = new Size(147, 28);
            label3.TabIndex = 2;
            label3.Text = "KOLTUK SAYISI";
            // 
            // txtSalonAdi
            // 
            txtSalonAdi.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSalonAdi.ForeColor = Color.FromArgb(84, 110, 122);
            txtSalonAdi.Location = new Point(28, 61);
            txtSalonAdi.Name = "txtSalonAdi";
            txtSalonAdi.Size = new Size(303, 30);
            txtSalonAdi.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 29);
            label2.Name = "label2";
            label2.Size = new Size(114, 28);
            label2.TabIndex = 0;
            label2.Text = "SALON ADI";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(panelsalon);
            groupBox2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox2.Location = new Point(12, 256);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(698, 462);
            groupBox2.TabIndex = 10;
            groupBox2.TabStop = false;
            // 
            // panelsalon
            // 
            panelsalon.Dock = DockStyle.Fill;
            panelsalon.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panelsalon.Location = new Point(3, 30);
            panelsalon.Name = "panelsalon";
            panelsalon.Size = new Size(692, 429);
            panelsalon.TabIndex = 0;
            // 
            // FrmSalonKayit
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(722, 730);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.None;
            Location = new Point(500, 110);
            Margin = new Padding(5);
            Name = "FrmSalonKayit";
            StartPosition = FormStartPosition.Manual;
            Text = "FrmSalonKayit";
            Load += FrmSalonKayit_Load_1;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btn3;
        private Label label1;
        private GroupBox groupBox1;
        private ComboBox cbKoltukSayisi1;
        private Label label3;
        private TextBox txtSalonAdi;
        private Label label2;
        private Button btnsalonkaydet;
        private GroupBox groupBox2;
        private FlowLayoutPanel panelsalon;
    }
}