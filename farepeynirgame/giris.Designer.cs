namespace farepeynirgame
{
    partial class giris
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(giris));
            this.pc_button = new System.Windows.Forms.Button();
            this.kullanıcı_buton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pc_button
            // 
            this.pc_button.BackColor = System.Drawing.SystemColors.MenuBar;
            this.pc_button.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.pc_button.Location = new System.Drawing.Point(552, 306);
            this.pc_button.Name = "pc_button";
            this.pc_button.Size = new System.Drawing.Size(231, 78);
            this.pc_button.TabIndex = 0;
            this.pc_button.Text = "Bilgisayar";
            this.pc_button.UseVisualStyleBackColor = false;
            this.pc_button.Click += new System.EventHandler(this.pc_button_Click);
            // 
            // kullanıcı_buton
            // 
            this.kullanıcı_buton.BackColor = System.Drawing.SystemColors.MenuBar;
            this.kullanıcı_buton.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.kullanıcı_buton.Location = new System.Drawing.Point(48, 306);
            this.kullanıcı_buton.Name = "kullanıcı_buton";
            this.kullanıcı_buton.Size = new System.Drawing.Size(222, 78);
            this.kullanıcı_buton.TabIndex = 2;
            this.kullanıcı_buton.Text = "Kullanıcı";
            this.kullanıcı_buton.UseVisualStyleBackColor = false;
            this.kullanıcı_buton.Click += new System.EventHandler(this.kullanıcı_buton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Corbel", 28.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(205, 214);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(462, 58);
            this.label1.TabIndex = 3;
            this.label1.Text = "Peyniri Kim Yakalasın ?";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(286, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(280, 183);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // giris
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(839, 430);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.kullanıcı_buton);
            this.Controls.Add(this.pc_button);
            this.Font = new System.Drawing.Font("Corbel", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Name = "giris";
            this.Text = "Giriş Ekranı";
            this.Load += new System.EventHandler(this.giris_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button pc_button;
        private System.Windows.Forms.Button kullanıcı_buton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

