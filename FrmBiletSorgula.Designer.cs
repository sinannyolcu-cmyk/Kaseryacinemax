namespace Kaseryacinemax
{
    partial class FrmBiletSorgula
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmBiletSorgula));
            panel1 = new Panel();
            btn3 = new Button();
            label1 = new Label();
            label2 = new Label();
            txtbiletNo = new TextBox();
            pictureBox1 = new PictureBox();
            button1 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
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
            panel1.Size = new Size(535, 45);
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
            btn3.Location = new Point(484, 0);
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
            label1.Size = new Size(220, 23);
            label1.TabIndex = 1;
            label1.Text = "BİLET SORGULAMA EKRANI";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.ForeColor = Color.FromArgb(84, 110, 122);
            label2.Location = new Point(12, 86);
            label2.Name = "label2";
            label2.Size = new Size(144, 23);
            label2.TabIndex = 3;
            label2.Text = "BİLET NUMARASI";
            // 
            // txtbiletNo
            // 
            txtbiletNo.BackColor = Color.WhiteSmoke;
            txtbiletNo.BorderStyle = BorderStyle.FixedSingle;
            txtbiletNo.Font = new Font("Stencil", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtbiletNo.ForeColor = Color.Black;
            txtbiletNo.Location = new Point(162, 84);
            txtbiletNo.MaxLength = 10;
            txtbiletNo.Name = "txtbiletNo";
            txtbiletNo.Size = new Size(302, 28);
            txtbiletNo.TabIndex = 4;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(162, 98);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(302, 35);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // button1
            // 
            button1.BackColor = Color.SlateGray;
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(162, 139);
            button1.Name = "button1";
            button1.Size = new Size(302, 39);
            button1.TabIndex = 6;
            button1.Text = "SORGULA";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // FrmBiletSorgula
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(535, 222);
            Controls.Add(button1);
            Controls.Add(txtbiletNo);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            FormBorderStyle = FormBorderStyle.None;
            Location = new Point(500, 200);
            Name = "FrmBiletSorgula";
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.Manual;
            Text = "FrmBiletSorgula";
            Load += FrmBiletSorgula_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button btn3;
        private Label label1;
        private Label label2;
        private TextBox txtbiletNo;
        private PictureBox pictureBox1;
        private Button button1;
    }
}