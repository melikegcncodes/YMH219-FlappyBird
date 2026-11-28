namespace FlappyBird
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.pnlOyun = new System.Windows.Forms.Panel();
            this.pnlEngel2Ust = new System.Windows.Forms.Panel();
            this.pnlEngel1Alt = new System.Windows.Forms.Panel();
            this.pnlEngel2Alt = new System.Windows.Forms.Panel();
            this.pnlEngel1Ust = new System.Windows.Forms.Panel();
            this.pnlZemin = new System.Windows.Forms.Panel();
            this.picKus = new System.Windows.Forms.PictureBox();
            this.lblSkor = new System.Windows.Forms.Label();
            this.btnYeniOyun = new System.Windows.Forms.Button();
            this.tmrOyun = new System.Windows.Forms.Timer(this.components);
            this.pnlOyun.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picKus)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlOyun
            // 
            this.pnlOyun.BackColor = System.Drawing.Color.LightSkyBlue;
            this.pnlOyun.Controls.Add(this.pnlEngel2Ust);
            this.pnlOyun.Controls.Add(this.pnlEngel1Alt);
            this.pnlOyun.Controls.Add(this.pnlEngel2Alt);
            this.pnlOyun.Controls.Add(this.pnlEngel1Ust);
            this.pnlOyun.Controls.Add(this.pnlZemin);
            this.pnlOyun.Controls.Add(this.picKus);
            this.pnlOyun.Location = new System.Drawing.Point(16, 56);
            this.pnlOyun.Name = "pnlOyun";
            this.pnlOyun.Size = new System.Drawing.Size(540, 480);
            this.pnlOyun.TabIndex = 0;
            this.pnlOyun.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlOyun_Paint);
            // 
            // pnlEngel2Ust
            // 
            this.pnlEngel2Ust.BackColor = System.Drawing.Color.SlateBlue;
            this.pnlEngel2Ust.Location = new System.Drawing.Point(460, 0);
            this.pnlEngel2Ust.Name = "pnlEngel2Ust";
            this.pnlEngel2Ust.Size = new System.Drawing.Size(60, 190);
            this.pnlEngel2Ust.TabIndex = 5;
            // 
            // pnlEngel1Alt
            // 
            this.pnlEngel1Alt.BackColor = System.Drawing.Color.SlateBlue;
            this.pnlEngel1Alt.Location = new System.Drawing.Point(300, 310);
            this.pnlEngel1Alt.Name = "pnlEngel1Alt";
            this.pnlEngel1Alt.Size = new System.Drawing.Size(60, 140);
            this.pnlEngel1Alt.TabIndex = 4;
            // 
            // pnlEngel2Alt
            // 
            this.pnlEngel2Alt.BackColor = System.Drawing.Color.SlateBlue;
            this.pnlEngel2Alt.Location = new System.Drawing.Point(460, 350);
            this.pnlEngel2Alt.Name = "pnlEngel2Alt";
            this.pnlEngel2Alt.Size = new System.Drawing.Size(60, 100);
            this.pnlEngel2Alt.TabIndex = 3;
            // 
            // pnlEngel1Ust
            // 
            this.pnlEngel1Ust.BackColor = System.Drawing.Color.SlateBlue;
            this.pnlEngel1Ust.Location = new System.Drawing.Point(300, 0);
            this.pnlEngel1Ust.Name = "pnlEngel1Ust";
            this.pnlEngel1Ust.Size = new System.Drawing.Size(60, 150);
            this.pnlEngel1Ust.TabIndex = 2;
            // 
            // pnlZemin
            // 
            this.pnlZemin.BackColor = System.Drawing.Color.ForestGreen;
            this.pnlZemin.Location = new System.Drawing.Point(0, 450);
            this.pnlZemin.Name = "pnlZemin";
            this.pnlZemin.Size = new System.Drawing.Size(540, 30);
            this.pnlZemin.TabIndex = 1;
            // 
            // picKus
            // 
            this.picKus.BackColor = System.Drawing.Color.Gold;
            this.picKus.Location = new System.Drawing.Point(100, 200);
            this.picKus.Name = "picKus";
            this.picKus.Size = new System.Drawing.Size(32, 24);
            this.picKus.TabIndex = 0;
            this.picKus.TabStop = false;
            // 
            // lblSkor
            // 
            this.lblSkor.AutoSize = true;
            this.lblSkor.Location = new System.Drawing.Point(22, 9);
            this.lblSkor.Name = "lblSkor";
            this.lblSkor.Size = new System.Drawing.Size(80, 25);
            this.lblSkor.TabIndex = 1;
            this.lblSkor.Text = "Skor: 0";
            // 
            // btnYeniOyun
            // 
            this.btnYeniOyun.Location = new System.Drawing.Point(396, 8);
            this.btnYeniOyun.Name = "btnYeniOyun";
            this.btnYeniOyun.Size = new System.Drawing.Size(160, 38);
            this.btnYeniOyun.TabIndex = 2;
            this.btnYeniOyun.Text = "Yeni Oyun";
            this.btnYeniOyun.UseVisualStyleBackColor = true;
            this.btnYeniOyun.Click += new System.EventHandler(this.btnYeniOyun_Click);
            // 
            // tmrOyun
            // 
            this.tmrOyun.Interval = 20;
            this.tmrOyun.Tick += new System.EventHandler(this.tmrOyun_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1367, 939);
            this.Controls.Add(this.btnYeniOyun);
            this.Controls.Add(this.lblSkor);
            this.Controls.Add(this.pnlOyun);
            this.KeyPreview = true;
            this.Name = "Form1";
            this.Text = "Kuş Uçuşu";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.pnlOyun.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picKus)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlOyun;
        private System.Windows.Forms.PictureBox picKus;
        private System.Windows.Forms.Panel pnlZemin;
        private System.Windows.Forms.Label lblSkor;
        private System.Windows.Forms.Button btnYeniOyun;
        private System.Windows.Forms.Timer tmrOyun;
        private System.Windows.Forms.Panel pnlEngel2Ust;
        private System.Windows.Forms.Panel pnlEngel1Alt;
        private System.Windows.Forms.Panel pnlEngel2Alt;
        private System.Windows.Forms.Panel pnlEngel1Ust;
    }
}

