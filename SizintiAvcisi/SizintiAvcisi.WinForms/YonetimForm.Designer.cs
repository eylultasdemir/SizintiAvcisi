namespace SizintiAvcisi.WinForms
{
    partial class YonetimForm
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
            lstKullanicilar = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            lblYeniAd = new Label();
            txtYeniAd = new TextBox();
            lblYeniParola = new Label();
            txtYeniParola = new TextBox();
            chkYonetici = new CheckBox();
            lblDurum = new Label();
            btnEkle = new Button();
            btnSil = new Button();
            lstKayitlar = new ListView();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            SuspendLayout();
            // 
            // lstKullanicilar
            // 
            lstKullanicilar.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2 });
            lstKullanicilar.FullRowSelect = true;
            lstKullanicilar.GridLines = true;
            lstKullanicilar.Location = new Point(24, 12);
            lstKullanicilar.Name = "lstKullanicilar";
            lstKullanicilar.Size = new Size(702, 235);
            lstKullanicilar.TabIndex = 0;
            lstKullanicilar.UseCompatibleStateImageBehavior = false;
            lstKullanicilar.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Kullanıcı adı";
            columnHeader1.Width = 120;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Rol";
            columnHeader2.Width = 120;
            // 
            // lblYeniAd
            // 
            lblYeniAd.AutoSize = true;
            lblYeniAd.Location = new Point(52, 284);
            lblYeniAd.Name = "lblYeniAd";
            lblYeniAd.Size = new Size(77, 17);
            lblYeniAd.TabIndex = 1;
            lblYeniAd.Text = "Kullanıcı adı\t";
            // 
            // txtYeniAd
            // 
            txtYeniAd.Location = new Point(201, 284);
            txtYeniAd.Name = "txtYeniAd";
            txtYeniAd.Size = new Size(110, 25);
            txtYeniAd.TabIndex = 2;
            // 
            // lblYeniParola
            // 
            lblYeniParola.AutoSize = true;
            lblYeniParola.Location = new Point(52, 348);
            lblYeniParola.Name = "lblYeniParola";
            lblYeniParola.Size = new Size(45, 17);
            lblYeniParola.TabIndex = 3;
            lblYeniParola.Text = "Parola";
            // 
            // txtYeniParola
            // 
            txtYeniParola.Location = new Point(201, 348);
            txtYeniParola.Name = "txtYeniParola";
            txtYeniParola.Size = new Size(110, 25);
            txtYeniParola.TabIndex = 4;
            txtYeniParola.UseSystemPasswordChar = true;
            // 
            // chkYonetici
            // 
            chkYonetici.AutoSize = true;
            chkYonetici.Location = new Point(419, 286);
            chkYonetici.Name = "chkYonetici";
            chkYonetici.Size = new Size(106, 21);
            chkYonetici.TabIndex = 5;
            chkYonetici.Text = "Yönetici olsun\t";
            chkYonetici.UseVisualStyleBackColor = true;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(446, 284);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(0, 17);
            lblDurum.TabIndex = 6;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(594, 340);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(83, 25);
            btnEkle.TabIndex = 7;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(594, 280);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(83, 25);
            btnSil.TabIndex = 8;
            btnSil.Text = "Seçileni Sil";
            btnSil.UseVisualStyleBackColor = true;
            // 
            // lstKayitlar
            // 
            lstKayitlar.Columns.AddRange(new ColumnHeader[] { columnHeader3, columnHeader4, columnHeader5, columnHeader6 });
            lstKayitlar.FullRowSelect = true;
            lstKayitlar.GridLines = true;
            lstKayitlar.Location = new Point(52, 400);
            lstKayitlar.Name = "lstKayitlar";
            lstKayitlar.Size = new Size(625, 107);
            lstKayitlar.TabIndex = 9;
            lstKayitlar.UseCompatibleStateImageBehavior = false;
            lstKayitlar.View = View.Details;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Kullanıcı ";
            columnHeader3.Width = 120;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Tarih";
            columnHeader4.Width = 140;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Klasör";
            columnHeader5.Width = 300;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "Bulgu";
            // 
            // YonetimForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 519);
            Controls.Add(lstKayitlar);
            Controls.Add(btnSil);
            Controls.Add(btnEkle);
            Controls.Add(lblDurum);
            Controls.Add(chkYonetici);
            Controls.Add(txtYeniParola);
            Controls.Add(lblYeniParola);
            Controls.Add(txtYeniAd);
            Controls.Add(lblYeniAd);
            Controls.Add(lstKullanicilar);
            Name = "YonetimForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yönetim";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView lstKullanicilar;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private Label lblYeniAd;
        private TextBox txtYeniAd;
        private Label lblYeniParola;
        private TextBox txtYeniParola;
        private CheckBox chkYonetici;
        private Label lblDurum;
        private Button btnEkle;
        private Button btnSil;
        private ListView lstKayitlar;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
    }
}