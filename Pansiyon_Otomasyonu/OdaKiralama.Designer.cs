namespace Pansiyon_Otomasyonu
{
    partial class OdaKiralama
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OdaKiralama));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmb_tip = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_tcara = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_tc = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txt_adsoyad = new System.Windows.Forms.TextBox();
            this.btn_geri = new System.Windows.Forms.Button();
            this.cmb_odatipi = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txt_odano = new System.Windows.Forms.TextBox();
            this.txt_gunlukfiyat = new System.Windows.Forms.TextBox();
            this.txt_acıklama = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.btn_kirala = new System.Windows.Forms.Button();
            this.date_giristarihi = new System.Windows.Forms.DateTimePicker();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.date_cikistarihi = new System.Windows.Forms.DateTimePicker();
            this.grid_oda = new System.Windows.Forms.DataGridView();
            this.grid_musteri = new System.Windows.Forms.DataGridView();
            this.btn_iptal = new System.Windows.Forms.Button();
            this.checkbx_iskonto = new System.Windows.Forms.CheckBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txt_iskonto_tutar = new System.Windows.Forms.TextBox();
            this.txt_ucret = new System.Windows.Forms.TextBox();
            this.lbl = new System.Windows.Forms.Label();
            this.txt_iskonto_miktar = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.grpbox_iskonto = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_oda)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_musteri)).BeginInit();
            this.grpbox_iskonto.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cmb_tip);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(652, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(379, 41);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Filtrele";
            // 
            // cmb_tip
            // 
            this.cmb_tip.FormattingEnabled = true;
            this.cmb_tip.Location = new System.Drawing.Point(64, 15);
            this.cmb_tip.Name = "cmb_tip";
            this.cmb_tip.Size = new System.Drawing.Size(126, 21);
            this.cmb_tip.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(5, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Oda Tipi :";
            // 
            // txt_tcara
            // 
            this.txt_tcara.Location = new System.Drawing.Point(59, 12);
            this.txt_tcara.Name = "txt_tcara";
            this.txt_tcara.Size = new System.Drawing.Size(160, 20);
            this.txt_tcara.TabIndex = 5;
            this.txt_tcara.TextChanged += new System.EventHandler(this.txt_tcara_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(11, 15);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Tc Ara :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(346, 44);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(26, 13);
            this.label5.TabIndex = 18;
            this.label5.Text = "Tc :";
            // 
            // txt_tc
            // 
            this.txt_tc.Location = new System.Drawing.Point(434, 38);
            this.txt_tc.Name = "txt_tc";
            this.txt_tc.Size = new System.Drawing.Size(200, 20);
            this.txt_tc.TabIndex = 17;
            this.txt_tc.TextChanged += new System.EventHandler(this.txt_tc_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(346, 72);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(59, 13);
            this.label6.TabIndex = 20;
            this.label6.Text = "Ad Soyad :";
            // 
            // txt_adsoyad
            // 
            this.txt_adsoyad.Location = new System.Drawing.Point(434, 62);
            this.txt_adsoyad.Name = "txt_adsoyad";
            this.txt_adsoyad.Size = new System.Drawing.Size(200, 20);
            this.txt_adsoyad.TabIndex = 19;
            // 
            // btn_geri
            // 
            this.btn_geri.Location = new System.Drawing.Point(14, 425);
            this.btn_geri.Name = "btn_geri";
            this.btn_geri.Size = new System.Drawing.Size(123, 34);
            this.btn_geri.TabIndex = 21;
            this.btn_geri.Text = "Geri";
            this.btn_geri.UseVisualStyleBackColor = true;
            this.btn_geri.Click += new System.EventHandler(this.btn_geri_Click);
            // 
            // cmb_odatipi
            // 
            this.cmb_odatipi.FormattingEnabled = true;
            this.cmb_odatipi.Location = new System.Drawing.Point(438, 123);
            this.cmb_odatipi.Name = "cmb_odatipi";
            this.cmb_odatipi.Size = new System.Drawing.Size(196, 21);
            this.cmb_odatipi.TabIndex = 37;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(346, 126);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(53, 13);
            this.label7.TabIndex = 35;
            this.label7.Text = "Oda Tipi :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(346, 94);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(50, 13);
            this.label8.TabIndex = 36;
            this.label8.Text = "Oda No :";
            // 
            // txt_odano
            // 
            this.txt_odano.Location = new System.Drawing.Point(434, 88);
            this.txt_odano.Name = "txt_odano";
            this.txt_odano.Size = new System.Drawing.Size(200, 20);
            this.txt_odano.TabIndex = 34;
            this.txt_odano.TextChanged += new System.EventHandler(this.txt_odano_TextChanged);
            // 
            // txt_gunlukfiyat
            // 
            this.txt_gunlukfiyat.Location = new System.Drawing.Point(435, 182);
            this.txt_gunlukfiyat.Name = "txt_gunlukfiyat";
            this.txt_gunlukfiyat.Size = new System.Drawing.Size(199, 20);
            this.txt_gunlukfiyat.TabIndex = 44;
            // 
            // txt_acıklama
            // 
            this.txt_acıklama.Location = new System.Drawing.Point(435, 150);
            this.txt_acıklama.Name = "txt_acıklama";
            this.txt_acıklama.Size = new System.Drawing.Size(199, 20);
            this.txt_acıklama.TabIndex = 43;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(346, 153);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(56, 13);
            this.label9.TabIndex = 40;
            this.label9.Text = "Açıklama :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(346, 185);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(72, 13);
            this.label10.TabIndex = 41;
            this.label10.Text = "Günlük Fiyat :";
            // 
            // btn_kirala
            // 
            this.btn_kirala.Location = new System.Drawing.Point(349, 425);
            this.btn_kirala.Name = "btn_kirala";
            this.btn_kirala.Size = new System.Drawing.Size(129, 34);
            this.btn_kirala.TabIndex = 39;
            this.btn_kirala.Text = "Kirala";
            this.btn_kirala.UseVisualStyleBackColor = true;
            this.btn_kirala.Click += new System.EventHandler(this.btn_kirala_Click);
            // 
            // date_giristarihi
            // 
            this.date_giristarihi.Location = new System.Drawing.Point(438, 213);
            this.date_giristarihi.Name = "date_giristarihi";
            this.date_giristarihi.Size = new System.Drawing.Size(196, 20);
            this.date_giristarihi.TabIndex = 45;
            this.date_giristarihi.ValueChanged += new System.EventHandler(this.date_giristarihi_ValueChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(346, 214);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(62, 13);
            this.label11.TabIndex = 41;
            this.label11.Text = "Giriş Tarihi :";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(346, 240);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(64, 13);
            this.label12.TabIndex = 41;
            this.label12.Text = "Çıkış Tarihi :";
            // 
            // date_cikistarihi
            // 
            this.date_cikistarihi.Location = new System.Drawing.Point(438, 239);
            this.date_cikistarihi.Name = "date_cikistarihi";
            this.date_cikistarihi.Size = new System.Drawing.Size(196, 20);
            this.date_cikistarihi.TabIndex = 45;
            this.date_cikistarihi.ValueChanged += new System.EventHandler(this.date_cikistarihi_ValueChanged);
            // 
            // grid_oda
            // 
            this.grid_oda.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grid_oda.Location = new System.Drawing.Point(652, 38);
            this.grid_oda.Name = "grid_oda";
            this.grid_oda.Size = new System.Drawing.Size(367, 362);
            this.grid_oda.TabIndex = 46;
            this.grid_oda.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_oda_CellContentClick);
            // 
            // grid_musteri
            // 
            this.grid_musteri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grid_musteri.Location = new System.Drawing.Point(12, 38);
            this.grid_musteri.Name = "grid_musteri";
            this.grid_musteri.Size = new System.Drawing.Size(330, 362);
            this.grid_musteri.TabIndex = 47;
            this.grid_musteri.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_musteri_CellContentClick);
            // 
            // btn_iptal
            // 
            this.btn_iptal.Location = new System.Drawing.Point(518, 425);
            this.btn_iptal.Name = "btn_iptal";
            this.btn_iptal.Size = new System.Drawing.Size(129, 34);
            this.btn_iptal.TabIndex = 50;
            this.btn_iptal.Text = "İptal";
            this.btn_iptal.UseVisualStyleBackColor = true;
            this.btn_iptal.Click += new System.EventHandler(this.btn_iptal_Click);
            // 
            // checkbx_iskonto
            // 
            this.checkbx_iskonto.AutoSize = true;
            this.checkbx_iskonto.Location = new System.Drawing.Point(438, 292);
            this.checkbx_iskonto.Name = "checkbx_iskonto";
            this.checkbx_iskonto.Size = new System.Drawing.Size(59, 17);
            this.checkbx_iskonto.TabIndex = 60;
            this.checkbx_iskonto.Text = "Uygula";
            this.checkbx_iskonto.UseVisualStyleBackColor = true;
            this.checkbx_iskonto.CheckedChanged += new System.EventHandler(this.checkbx_iskonto_CheckedChanged);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(4, 51);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(84, 13);
            this.label14.TabIndex = 59;
            this.label14.Text = "İskontolu Tutar :";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(346, 292);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(84, 13);
            this.label13.TabIndex = 58;
            this.label13.Text = "İskonto Uygula :";
            // 
            // txt_iskonto_tutar
            // 
            this.txt_iskonto_tutar.Location = new System.Drawing.Point(96, 48);
            this.txt_iskonto_tutar.Name = "txt_iskonto_tutar";
            this.txt_iskonto_tutar.Size = new System.Drawing.Size(189, 20);
            this.txt_iskonto_tutar.TabIndex = 57;
            // 
            // txt_ucret
            // 
            this.txt_ucret.Location = new System.Drawing.Point(438, 265);
            this.txt_ucret.Name = "txt_ucret";
            this.txt_ucret.Size = new System.Drawing.Size(196, 20);
            this.txt_ucret.TabIndex = 56;
            this.txt_ucret.TextChanged += new System.EventHandler(this.txt_ucret_TextChanged);
            // 
            // lbl
            // 
            this.lbl.AutoSize = true;
            this.lbl.Location = new System.Drawing.Point(346, 265);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(76, 13);
            this.lbl.TabIndex = 55;
            this.lbl.Text = "Toplam Tutar :";
            // 
            // txt_iskonto_miktar
            // 
            this.txt_iskonto_miktar.Location = new System.Drawing.Point(92, 19);
            this.txt_iskonto_miktar.Name = "txt_iskonto_miktar";
            this.txt_iskonto_miktar.Size = new System.Drawing.Size(193, 20);
            this.txt_iskonto_miktar.TabIndex = 61;
            this.txt_iskonto_miktar.TextChanged += new System.EventHandler(this.txt_iskonto_miktar_TextChanged);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(4, 22);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(93, 13);
            this.label15.TabIndex = 62;
            this.label15.Text = "İskonto Oranı (%) :";
            // 
            // grpbox_iskonto
            // 
            this.grpbox_iskonto.Controls.Add(this.txt_iskonto_miktar);
            this.grpbox_iskonto.Controls.Add(this.label15);
            this.grpbox_iskonto.Controls.Add(this.txt_iskonto_tutar);
            this.grpbox_iskonto.Controls.Add(this.label14);
            this.grpbox_iskonto.Location = new System.Drawing.Point(349, 315);
            this.grpbox_iskonto.Name = "grpbox_iskonto";
            this.grpbox_iskonto.Size = new System.Drawing.Size(298, 85);
            this.grpbox_iskonto.TabIndex = 63;
            this.grpbox_iskonto.TabStop = false;
            this.grpbox_iskonto.Text = "%";
            // 
            // OdaKiralama
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1031, 470);
            this.Controls.Add(this.grpbox_iskonto);
            this.Controls.Add(this.checkbx_iskonto);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.txt_ucret);
            this.Controls.Add(this.lbl);
            this.Controls.Add(this.btn_iptal);
            this.Controls.Add(this.grid_musteri);
            this.Controls.Add(this.grid_oda);
            this.Controls.Add(this.date_cikistarihi);
            this.Controls.Add(this.date_giristarihi);
            this.Controls.Add(this.txt_gunlukfiyat);
            this.Controls.Add(this.txt_acıklama);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.btn_kirala);
            this.Controls.Add(this.cmb_odatipi);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txt_odano);
            this.Controls.Add(this.btn_geri);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txt_adsoyad);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txt_tc);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txt_tcara);
            this.Controls.Add(this.groupBox1);
            this.DoubleBuffered = true;
            this.Name = "OdaKiralama";
            this.Text = "OdaKiralama";
            this.Load += new System.EventHandler(this.OdaKiralama_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_oda)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_musteri)).EndInit();
            this.grpbox_iskonto.ResumeLayout(false);
            this.grpbox_iskonto.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_tcara;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_tc;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txt_adsoyad;
        private System.Windows.Forms.Button btn_geri;
        private System.Windows.Forms.ComboBox cmb_odatipi;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txt_odano;
        private System.Windows.Forms.TextBox txt_gunlukfiyat;
        private System.Windows.Forms.TextBox txt_acıklama;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btn_kirala;
        private System.Windows.Forms.DateTimePicker date_giristarihi;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DateTimePicker date_cikistarihi;
        private System.Windows.Forms.DataGridView grid_oda;
        private System.Windows.Forms.DataGridView grid_musteri;
        private System.Windows.Forms.Button btn_iptal;
        private System.Windows.Forms.ComboBox cmb_tip;
        private System.Windows.Forms.CheckBox checkbx_iskonto;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txt_iskonto_tutar;
        private System.Windows.Forms.TextBox txt_ucret;
        private System.Windows.Forms.Label lbl;
        private System.Windows.Forms.TextBox txt_iskonto_miktar;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.GroupBox grpbox_iskonto;
    }
}