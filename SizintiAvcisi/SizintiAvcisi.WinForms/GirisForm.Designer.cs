namespace SizintiAvcisi.WinForms
{
    partial class GirisForm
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
            label1 = new Label();
            txtKullaniciAdi = new TextBox();
            txtParola = new TextBox();
            label2 = new Label();
            btnGiris = new Button();
            lblBilgi = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(72, 41);
            label1.Name = "label1";
            label1.Size = new Size(77, 17);
            label1.TabIndex = 0;
            label1.Text = "Kullanıcı adı";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(234, 41);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(148, 25);
            txtKullaniciAdi.TabIndex = 1;
            // 
            // txtParola
            // 
            txtParola.Location = new Point(234, 101);
            txtParola.Name = "txtParola";
            txtParola.Size = new Size(148, 25);
            txtParola.TabIndex = 2;
            txtParola.UseSystemPasswordChar = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(72, 109);
            label2.Name = "label2";
            label2.Size = new Size(45, 17);
            label2.TabIndex = 3;
            label2.Text = "Parola";
            // 
            // btnGiris
            // 
            btnGiris.Location = new Point(66, 180);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(83, 25);
            btnGiris.TabIndex = 4;
            btnGiris.Text = "Giriş";
            btnGiris.UseVisualStyleBackColor = true;
            btnGiris.Click += this.btnGiris_Click;
            // 
            // lblBilgi
            // 
            lblBilgi.AutoSize = true;
            lblBilgi.Location = new Point(85, 248);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(0, 17);
            lblBilgi.TabIndex = 5;
            
            // 
            // GirisForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblBilgi);
            Controls.Add(btnGiris);
            Controls.Add(label2);
            Controls.Add(txtParola);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "GirisForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sızıntı Avcısı - Giriş";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtKullaniciAdi;
        private TextBox txtParola;
        private Label label2;
        private Button btnGiris;
        private Label lblBilgi;
    }
}