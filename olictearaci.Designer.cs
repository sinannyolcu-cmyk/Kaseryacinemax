namespace Kaseryacinemax
{
    partial class OlicteAraci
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OlicteAraci));
            lblAdiOyuncu = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblAdiOyuncu
            // 
            lblAdiOyuncu.AutoSize = true;
            lblAdiOyuncu.Cursor = Cursors.Hand;
            lblAdiOyuncu.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAdiOyuncu.ForeColor = Color.Black;
            lblAdiOyuncu.Location = new Point(43, 3);
            lblAdiOyuncu.Name = "lblAdiOyuncu";
            lblAdiOyuncu.Size = new Size(63, 28);
            lblAdiOyuncu.TabIndex = 0;
            lblAdiOyuncu.Text = "label1";
            lblAdiOyuncu.Click += lblAdiOyuncu_Click_1;
            lblAdiOyuncu.MouseLeave += lblAdiOyuncu_MouseLeave_1;
            lblAdiOyuncu.MouseMove += lblAdiOyuncu_MouseMove;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, -2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(37, 33);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // OlicteAraci
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(pictureBox1);
            Controls.Add(lblAdiOyuncu);
            Name = "OlicteAraci";
            Size = new Size(289, 32);
            Load += OlicteAraci_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public Label lblAdiOyuncu;
        private PictureBox pictureBox1;
    }
}
