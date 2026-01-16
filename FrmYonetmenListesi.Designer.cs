namespace Kaseryacinemax
{
    partial class FrmYonetmenListesi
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
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            btn4 = new Button();
            label1 = new Label();
            panel2 = new Panel();
            txtArama = new TextBox();
            label4 = new Label();
            label2 = new Label();
            panel3 = new Panel();
            ListePaneli = new FlowLayoutPanel();
            label3 = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(84, 110, 122);
            panel1.Controls.Add(btn4);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(835, 45);
            panel1.TabIndex = 3;
            // 
            // btn4
            // 
            btn4.BackColor = Color.Crimson;
            btn4.Cursor = Cursors.Hand;
            btn4.Dock = DockStyle.Right;
            btn4.FlatAppearance.BorderSize = 0;
            btn4.FlatStyle = FlatStyle.Flat;
            btn4.ForeColor = Color.White;
            btn4.Location = new Point(784, 0);
            btn4.Name = "btn4";
            btn4.Size = new Size(51, 45);
            btn4.TabIndex = 1;
            btn4.Text = "X";
            btn4.UseVisualStyleBackColor = false;
            btn4.Click += btn4_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(84, 110, 122);
            label1.ForeColor = Color.White;
            label1.Location = new Point(3, 6);
            label1.Name = "label1";
            label1.Size = new Size(301, 31);
            label1.TabIndex = 1;
            label1.Text = "[YÖNETMEN LİSTE EKRANI]";
            // 
            // panel2
            // 
            panel2.BackColor = Color.WhiteSmoke;
            panel2.Controls.Add(txtArama);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 45);
            panel2.Name = "panel2";
            panel2.Size = new Size(835, 45);
            panel2.TabIndex = 4;
            // 
            // txtArama
            // 
            txtArama.BorderStyle = BorderStyle.None;
            txtArama.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtArama.ForeColor = Color.FromArgb(84, 110, 122);
            txtArama.Location = new Point(605, 11);
            txtArama.Name = "txtArama";
            txtArama.Size = new Size(218, 25);
            txtArama.TabIndex = 2;
            txtArama.TextChanged += txtArama_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(84, 110, 122);
            label4.Location = new Point(429, 6);
            label4.Name = "label4";
            label4.Size = new Size(170, 31);
            label4.TabIndex = 0;
            label4.Text = "AD VE SOYAD :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(84, 110, 122);
            label2.ForeColor = Color.White;
            label2.Location = new Point(3, 6);
            label2.Name = "label2";
            label2.Size = new Size(0, 31);
            label2.TabIndex = 1;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(ListePaneli);
            panel3.Controls.Add(label3);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 90);
            panel3.Name = "panel3";
            panel3.Size = new Size(835, 469);
            panel3.TabIndex = 5;
            // 
            // ListePaneli
            // 
            ListePaneli.AutoScroll = true;
            ListePaneli.Location = new Point(0, 0);
            ListePaneli.Name = "ListePaneli";
            ListePaneli.Size = new Size(835, 469);
            ListePaneli.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(84, 110, 122);
            label3.ForeColor = Color.White;
            label3.Location = new Point(3, 6);
            label3.Name = "label3";
            label3.Size = new Size(0, 31);
            label3.TabIndex = 1;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // FrmYonetmenListesi
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(835, 559);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            FormBorderStyle = FormBorderStyle.None;
            Location = new Point(510, 110);
            Margin = new Padding(5);
            Name = "FrmYonetmenListesi";
            StartPosition = FormStartPosition.Manual;
            Text = "FrmYonetmenListesi";
            Load += FrmYonetmenListesi_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btn4;
        private Label label1;
        private Panel panel2;
        private Label label2;
        private Panel panel3;
        private FlowLayoutPanel ListePaneli;
        private Label label3;
        private TextBox txtArama;
        private Label label4;
        private ContextMenuStrip contextMenuStrip1;
    }
}