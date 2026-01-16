namespace Kaseryacinemax
{
    partial class Frmfilmlistesi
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
            btn4 = new Button();
            lblfilmliste = new Label();
            panel2 = new Panel();
            txtAramayap = new TextBox();
            label4 = new Label();
            label2 = new Label();
            ListePaneli1 = new FlowLayoutPanel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(84, 110, 122);
            panel1.Controls.Add(btn4);
            panel1.Controls.Add(lblfilmliste);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(835, 45);
            panel1.TabIndex = 4;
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
            // lblfilmliste
            // 
            lblfilmliste.AutoSize = true;
            lblfilmliste.BackColor = Color.FromArgb(84, 110, 122);
            lblfilmliste.ForeColor = Color.White;
            lblfilmliste.Location = new Point(3, 6);
            lblfilmliste.Name = "lblfilmliste";
            lblfilmliste.Size = new Size(229, 31);
            lblfilmliste.TabIndex = 1;
            lblfilmliste.Text = "[FİLM LİSTE EKRANI]";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(84, 110, 122);
            panel2.Controls.Add(txtAramayap);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Top;
            panel2.ForeColor = Color.White;
            panel2.Location = new Point(0, 45);
            panel2.Name = "panel2";
            panel2.Size = new Size(835, 45);
            panel2.TabIndex = 5;
            // 
            // txtAramayap
            // 
            txtAramayap.BorderStyle = BorderStyle.None;
            txtAramayap.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtAramayap.ForeColor = Color.FromArgb(84, 110, 122);
            txtAramayap.Location = new Point(605, 11);
            txtAramayap.Name = "txtAramayap";
            txtAramayap.Size = new Size(218, 25);
            txtAramayap.TabIndex = 2;
            txtAramayap.TextChanged += txtAramayap_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(468, 6);
            label4.Name = "label4";
            label4.Size = new Size(131, 31);
            label4.TabIndex = 0;
            label4.Text = "FİLM İSMİ :";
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
            // ListePaneli1
            // 
            ListePaneli1.AutoScroll = true;
            ListePaneli1.Dock = DockStyle.Fill;
            ListePaneli1.Location = new Point(0, 90);
            ListePaneli1.Name = "ListePaneli1";
            ListePaneli1.Size = new Size(835, 379);
            ListePaneli1.TabIndex = 6;
            // 
            // Frmfilmlistesi
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(835, 469);
            Controls.Add(ListePaneli1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            ForeColor = Color.Crimson;
            FormBorderStyle = FormBorderStyle.None;
            Location = new Point(500, 110);
            Margin = new Padding(5);
            Name = "Frmfilmlistesi";
            StartPosition = FormStartPosition.Manual;
            Text = "Frmfilmlistesi";
            Load += Frmfilmlistesi_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btn4;
        private Label lblfilmliste;
        private Panel panel2;
        private TextBox txtAramayap;
        private Label label4;
        private Label label2;
        private FlowLayoutPanel ListePaneli1;
    }
}