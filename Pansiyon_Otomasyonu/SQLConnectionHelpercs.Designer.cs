namespace Pansiyon_Otomasyonu
{
    partial class SQLConnectionHelpercs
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.chc_winAuth = new System.Windows.Forms.CheckBox();
            this.txt_Serveradi = new System.Windows.Forms.TextBox();
            this.txt_VeritabaniAdi = new System.Windows.Forms.TextBox();
            this.txt_kullaniciAdi = new System.Windows.Forms.TextBox();
            this.txt_sifre = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btn_testet = new System.Windows.Forms.Button();
            this.btn_kaydet = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(252, 72);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "SQL Server Adı : ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(252, 127);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Veritabanı Adı :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(252, 182);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Kullanıcı Adı :";
            // 
            // chc_winAuth
            // 
            this.chc_winAuth.AutoSize = true;
            this.chc_winAuth.Location = new System.Drawing.Point(255, 276);
            this.chc_winAuth.Name = "chc_winAuth";
            this.chc_winAuth.Size = new System.Drawing.Size(144, 17);
            this.chc_winAuth.TabIndex = 3;
            this.chc_winAuth.Text = "Windows Authentication ";
            this.chc_winAuth.UseVisualStyleBackColor = true;
            // 
            // txt_Serveradi
            // 
            this.txt_Serveradi.Location = new System.Drawing.Point(347, 69);
            this.txt_Serveradi.Name = "txt_Serveradi";
            this.txt_Serveradi.Size = new System.Drawing.Size(100, 20);
            this.txt_Serveradi.TabIndex = 4;
            // 
            // txt_VeritabaniAdi
            // 
            this.txt_VeritabaniAdi.Location = new System.Drawing.Point(347, 124);
            this.txt_VeritabaniAdi.Name = "txt_VeritabaniAdi";
            this.txt_VeritabaniAdi.Size = new System.Drawing.Size(100, 20);
            this.txt_VeritabaniAdi.TabIndex = 5;
            // 
            // txt_kullaniciAdi
            // 
            this.txt_kullaniciAdi.Location = new System.Drawing.Point(347, 179);
            this.txt_kullaniciAdi.Name = "txt_kullaniciAdi";
            this.txt_kullaniciAdi.Size = new System.Drawing.Size(100, 20);
            this.txt_kullaniciAdi.TabIndex = 6;
            // 
            // txt_sifre
            // 
            this.txt_sifre.Location = new System.Drawing.Point(347, 234);
            this.txt_sifre.Name = "txt_sifre";
            this.txt_sifre.Size = new System.Drawing.Size(100, 20);
            this.txt_sifre.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(252, 237);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(34, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Şifre :";
            // 
            // btn_testet
            // 
            this.btn_testet.Location = new System.Drawing.Point(210, 332);
            this.btn_testet.Name = "btn_testet";
            this.btn_testet.Size = new System.Drawing.Size(112, 35);
            this.btn_testet.TabIndex = 9;
            this.btn_testet.Text = "Bağlatıyı Test Et";
            this.btn_testet.UseVisualStyleBackColor = true;
            this.btn_testet.Click += new System.EventHandler(this.btn_testet_Click);
            // 
            // btn_kaydet
            // 
            this.btn_kaydet.Location = new System.Drawing.Point(395, 332);
            this.btn_kaydet.Name = "btn_kaydet";
            this.btn_kaydet.Size = new System.Drawing.Size(102, 34);
            this.btn_kaydet.TabIndex = 10;
            this.btn_kaydet.Text = "Bağlantıyı Kaydet";
            this.btn_kaydet.UseVisualStyleBackColor = true;
            this.btn_kaydet.Click += new System.EventHandler(this.btn_kaydet_Click);
            // 
            // SQLConnectionHelpercs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_kaydet);
            this.Controls.Add(this.btn_testet);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txt_sifre);
            this.Controls.Add(this.txt_kullaniciAdi);
            this.Controls.Add(this.txt_VeritabaniAdi);
            this.Controls.Add(this.txt_Serveradi);
            this.Controls.Add(this.chc_winAuth);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "SQLConnectionHelpercs";
            this.Text = "SQLConnectionHelpercs";
            this.Load += new System.EventHandler(this.SQLConnectionHelpercs_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox chc_winAuth;
        private System.Windows.Forms.TextBox txt_Serveradi;
        private System.Windows.Forms.TextBox txt_VeritabaniAdi;
        private System.Windows.Forms.TextBox txt_kullaniciAdi;
        private System.Windows.Forms.TextBox txt_sifre;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btn_testet;
        private System.Windows.Forms.Button btn_kaydet;
    }
}