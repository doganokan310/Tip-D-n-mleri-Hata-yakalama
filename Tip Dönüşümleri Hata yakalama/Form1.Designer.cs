namespace Tip_Dönüşümleri_Hata_yakalama
{
    partial class Form1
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
            this.btnGiriş = new System.Windows.Forms.Button();
            this.txtGiris = new System.Windows.Forms.TextBox();
            this.txtGırıs2 = new System.Windows.Forms.TextBox();
            this.btnTopla = new System.Windows.Forms.Button();
            this.btnÇarp = new System.Windows.Forms.Button();
            this.btnCıkar = new System.Windows.Forms.Button();
            this.btnBöl = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnGiriş
            // 
            this.btnGiriş.Location = new System.Drawing.Point(51, 326);
            this.btnGiriş.Name = "btnGiriş";
            this.btnGiriş.Size = new System.Drawing.Size(83, 35);
            this.btnGiriş.TabIndex = 0;
            this.btnGiriş.Text = "Giriş";
            this.btnGiriş.UseVisualStyleBackColor = true;
            this.btnGiriş.Click += new System.EventHandler(this.btnGiriş_Click);
            // 
            // txtGiris
            // 
            this.txtGiris.Location = new System.Drawing.Point(51, 74);
            this.txtGiris.Name = "txtGiris";
            this.txtGiris.Size = new System.Drawing.Size(100, 22);
            this.txtGiris.TabIndex = 1;
            // 
            // txtGırıs2
            // 
            this.txtGırıs2.Location = new System.Drawing.Point(207, 74);
            this.txtGırıs2.Name = "txtGırıs2";
            this.txtGırıs2.Size = new System.Drawing.Size(100, 22);
            this.txtGırıs2.TabIndex = 2;
            // 
            // btnTopla
            // 
            this.btnTopla.Location = new System.Drawing.Point(42, 129);
            this.btnTopla.Name = "btnTopla";
            this.btnTopla.Size = new System.Drawing.Size(75, 23);
            this.btnTopla.TabIndex = 3;
            this.btnTopla.Text = "+";
            this.btnTopla.UseVisualStyleBackColor = true;
            this.btnTopla.Click += new System.EventHandler(this.btnTopla_Click);
            // 
            // btnÇarp
            // 
            this.btnÇarp.Location = new System.Drawing.Point(42, 186);
            this.btnÇarp.Name = "btnÇarp";
            this.btnÇarp.Size = new System.Drawing.Size(75, 23);
            this.btnÇarp.TabIndex = 4;
            this.btnÇarp.Text = "*";
            this.btnÇarp.UseVisualStyleBackColor = true;
            // 
            // btnCıkar
            // 
            this.btnCıkar.Location = new System.Drawing.Point(207, 129);
            this.btnCıkar.Name = "btnCıkar";
            this.btnCıkar.Size = new System.Drawing.Size(75, 23);
            this.btnCıkar.TabIndex = 5;
            this.btnCıkar.Text = "-";
            this.btnCıkar.UseVisualStyleBackColor = true;
            // 
            // btnBöl
            // 
            this.btnBöl.Location = new System.Drawing.Point(207, 186);
            this.btnBöl.Name = "btnBöl";
            this.btnBöl.Size = new System.Drawing.Size(75, 23);
            this.btnBöl.TabIndex = 6;
            this.btnBöl.Text = "/";
            this.btnBöl.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(48, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(111, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "Lütfen Sayı Giriniz";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnBöl);
            this.Controls.Add(this.btnCıkar);
            this.Controls.Add(this.btnÇarp);
            this.Controls.Add(this.btnTopla);
            this.Controls.Add(this.txtGırıs2);
            this.Controls.Add(this.txtGiris);
            this.Controls.Add(this.btnGiriş);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGiriş;
        private System.Windows.Forms.TextBox txtGiris;
        private System.Windows.Forms.TextBox txtGırıs2;
        private System.Windows.Forms.Button btnTopla;
        private System.Windows.Forms.Button btnÇarp;
        private System.Windows.Forms.Button btnCıkar;
        private System.Windows.Forms.Button btnBöl;
        private System.Windows.Forms.Label label1;
    }
}

