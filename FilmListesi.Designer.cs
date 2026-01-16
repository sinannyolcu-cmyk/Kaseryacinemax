namespace Kaseryacinemax
{
    partial class FilmListesi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FilmListesi));
            groupBox10 = new GroupBox();
            lblIDno = new Label();
            lblfilmadi = new Label();
            PbResim = new PictureBox();
            btnFilm = new Button();
            groupBox10.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PbResim).BeginInit();
            SuspendLayout();
            // 
            // groupBox10
            // 
            groupBox10.Controls.Add(lblIDno);
            groupBox10.Controls.Add(lblfilmadi);
            groupBox10.Controls.Add(PbResim);
            groupBox10.Controls.Add(btnFilm);
            groupBox10.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox10.ForeColor = Color.FromArgb(84, 110, 122);
            groupBox10.Location = new Point(3, 3);
            groupBox10.Name = "groupBox10";
            groupBox10.Padding = new Padding(10, 3, 3, 3);
            groupBox10.Size = new Size(210, 234);
            groupBox10.TabIndex = 22;
            groupBox10.TabStop = false;
            // 
            // lblIDno
            // 
            lblIDno.AutoSize = true;
            lblIDno.Location = new Point(7, 155);
            lblIDno.Name = "lblIDno";
            lblIDno.Size = new Size(63, 28);
            lblIDno.TabIndex = 9;
            lblIDno.Text = "label1";
            lblIDno.Visible = false;
            // 
            // lblfilmadi
            // 
            lblfilmadi.AutoSize = true;
            lblfilmadi.Location = new Point(0, 0);
            lblfilmadi.Name = "lblfilmadi";
            lblfilmadi.Size = new Size(63, 28);
            lblfilmadi.TabIndex = 8;
            lblfilmadi.Text = "label1";
            // 
            // PbResim
            // 
            PbResim.Image = (Image)resources.GetObject("PbResim.Image");
            PbResim.Location = new Point(7, 31);
            PbResim.Name = "PbResim";
            PbResim.Size = new Size(186, 147);
            PbResim.SizeMode = PictureBoxSizeMode.StretchImage;
            PbResim.TabIndex = 6;
            PbResim.TabStop = false;
            // 
            // btnFilm
            // 
            btnFilm.BackColor = Color.FromArgb(249, 164, 26);
            btnFilm.Cursor = Cursors.Hand;
            btnFilm.FlatAppearance.BorderSize = 0;
            btnFilm.FlatStyle = FlatStyle.Flat;
            btnFilm.ForeColor = Color.White;
            btnFilm.Location = new Point(7, 186);
            btnFilm.Name = "btnFilm";
            btnFilm.Size = new Size(186, 38);
            btnFilm.TabIndex = 7;
            btnFilm.Text = "DETAY";
            btnFilm.UseVisualStyleBackColor = false;
            btnFilm.Click += btnFilm_Click;
            // 
            // FilmListesi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(groupBox10);
            Name = "FilmListesi";
            Size = new Size(227, 240);
            groupBox10.ResumeLayout(false);
            groupBox10.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PbResim).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox10;
        private Button btnFilm;
        public Label lblfilmadi;
        public PictureBox PbResim;
        public Label lblIDno;
    }
}
