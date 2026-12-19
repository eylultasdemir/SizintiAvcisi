namespace SizintiAvcisi.WinForms
{
    partial class TaramaForm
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
            txtKlasor = new TextBox();
            btnSec = new Button();
            btnTara = new Button();
            lstBulgular = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            cmbRapor = new ComboBox();
            btnRaporKaydet = new Button();
            lblDurum = new Label();
            btnYonetim = new Button();
            SuspendLayout();
            // 
            // txtKlasor
            // 
            txtKlasor.Location = new Point(20, 20);
            txtKlasor.Name = "txtKlasor";
            txtKlasor.ReadOnly = true;
            txtKlasor.Size = new Size(520, 25);
            txtKlasor.TabIndex = 0;
            // 
            // btnSec
            // 
            btnSec.Location = new Point(550, 19);
            btnSec.Name = "btnSec";
            btnSec.Size = new Size(80, 29);
            btnSec.TabIndex = 1;
            btnSec.Text = "Seç";
            btnSec.UseVisualStyleBackColor = true;
            // 
            // btnTara
            // 
            btnTara.Location = new Point(640, 19);
            btnTara.Name = "btnTara";
            btnTara.Size = new Size(80, 29);
            btnTara.TabIndex = 2;
            btnTara.Text = "Tara";
            btnTara.UseVisualStyleBackColor = true;
            // 
            // lstBulgular
            // 
            lstBulgular.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstBulgular.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5 });
            lstBulgular.FullRowSelect = true;
            lstBulgular.GridLines = true;
            lstBulgular.Location = new Point(20, 65);
            lstBulgular.Name = "lstBulgular";
            lstBulgular.Size = new Size(850, 380);
            lstBulgular.TabIndex = 3;
            lstBulgular.UseCompatibleStateImageBehavior = false;
            lstBulgular.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Dosya";
            columnHeader1.Width = 380;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Satır";
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Tür";
            columnHeader3.Width = 110;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Risk";
            columnHeader4.Width = 80;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Değer";
            columnHeader5.Width = 160;
            // 
            // cmbRapor
            // 
            cmbRapor.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cmbRapor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRapor.FormattingEnabled = true;
            cmbRapor.Location = new Point(20, 465);
            cmbRapor.Name = "cmbRapor";
            cmbRapor.Size = new Size(100, 25);
            cmbRapor.TabIndex = 4;
            // 
            // btnRaporKaydet
            // 
            btnRaporKaydet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRaporKaydet.Location = new Point(130, 464);
            btnRaporKaydet.Name = "btnRaporKaydet";
            btnRaporKaydet.Size = new Size(130, 29);
            btnRaporKaydet.TabIndex = 5;
            btnRaporKaydet.Text = "Raporu Kaydet";
            btnRaporKaydet.UseVisualStyleBackColor = true;
            // 
            // lblDurum
            // 
            lblDurum.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(280, 470);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(0, 17);
            lblDurum.TabIndex = 6;
            // 
            // btnYonetim
            // 
            btnYonetim.Location = new Point(770, 19);
            btnYonetim.Name = "btnYonetim";
            btnYonetim.Size = new Size(100, 29);
            btnYonetim.TabIndex = 7;
            btnYonetim.Text = "Yönetim";
            btnYonetim.UseVisualStyleBackColor = true;
            // 
            // TaramaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 519);
            Controls.Add(btnYonetim);
            Controls.Add(lblDurum);
            Controls.Add(btnRaporKaydet);
            Controls.Add(cmbRapor);
            Controls.Add(lstBulgular);
            Controls.Add(btnTara);
            Controls.Add(btnSec);
            Controls.Add(txtKlasor);
            Name = "TaramaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sızıntı Avcısı";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtKlasor;
        private Button btnSec;
        private Button btnTara;
        private ListView lstBulgular;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ComboBox cmbRapor;
        private Button btnRaporKaydet;
        private Label lblDurum;
        private Button btnYonetim;
    }
}