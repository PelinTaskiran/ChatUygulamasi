
namespace ChatClient
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblIp = new Label();
            txtIp = new TextBox();
            txtPort = new TextBox();
            lblPort = new Label();
            lblKullaniciAdi = new Label();
            txtKullaniciAdi = new TextBox();
            btnBaglan = new Button();
            txtSohbetKutusu = new TextBox();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            SuspendLayout();
            // 
            // lblIp
            // 
            lblIp.AutoSize = true;
            lblIp.Location = new Point(37, 19);
            lblIp.Name = "lblIp";
            lblIp.Size = new Size(79, 20);
            lblIp.TabIndex = 0;
            lblIp.Text = "Sunucu IP :";
            // 
            // txtIp
            // 
            txtIp.Location = new Point(122, 16);
            txtIp.Name = "txtIp";
            txtIp.Size = new Size(71, 27);
            txtIp.TabIndex = 1;
            txtIp.Text = "127.0.0.1";
            // 
            // txtPort
            // 
            txtPort.Location = new Point(349, 16);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(49, 27);
            txtPort.TabIndex = 2;
            txtPort.Text = "8888";
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new Point(301, 19);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(42, 20);
            lblPort.TabIndex = 3;
            lblPort.Text = "Port :";
            lblPort.Click += label1_Click;
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Location = new Point(37, 60);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(99, 20);
            lblKullaniciAdi.TabIndex = 4;
            lblKullaniciAdi.Text = "Kullanıcı Adı :";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(142, 60);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(87, 27);
            txtKullaniciAdi.TabIndex = 5;
            txtKullaniciAdi.Text = "Kullanıcı1";
            // 
            // btnBaglan
            // 
            btnBaglan.Location = new Point(249, 60);
            btnBaglan.Name = "btnBaglan";
            btnBaglan.Size = new Size(94, 29);
            btnBaglan.TabIndex = 6;
            btnBaglan.Text = "Bağlan";
            btnBaglan.UseVisualStyleBackColor = true;
            btnBaglan.Click += btnBaglan_Click;
            // 
            // txtSohbetKutusu
            // 
            txtSohbetKutusu.Location = new Point(37, 111);
            txtSohbetKutusu.Multiline = true;
            txtSohbetKutusu.Name = "txtSohbetKutusu";
            txtSohbetKutusu.ReadOnly = true;
            txtSohbetKutusu.ScrollBars = ScrollBars.Vertical;
            txtSohbetKutusu.Size = new Size(352, 133);
            txtSohbetKutusu.TabIndex = 7;
            // 
            // txtMesaj
            // 
            txtMesaj.Enabled = false;
            txtMesaj.Location = new Point(37, 278);
            txtMesaj.Name = "txtMesaj";
            txtMesaj.Size = new Size(261, 27);
            txtMesaj.TabIndex = 8;
            // 
            // btnGonder
            // 
            btnGonder.Enabled = false;
            btnGonder.Location = new Point(304, 278);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(94, 29);
            btnGonder.TabIndex = 9;
            btnGonder.Text = "Gönder";
            btnGonder.UseVisualStyleBackColor = true;
            btnGonder.Click += btnGonder_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGonder);
            Controls.Add(txtMesaj);
            Controls.Add(txtSohbetKutusu);
            Controls.Add(btnBaglan);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(lblPort);
            Controls.Add(txtPort);
            Controls.Add(txtIp);
            Controls.Add(lblIp);
            Name = "Form1";
            Text = "127.0.0.1";
            ResumeLayout(false);
            PerformLayout();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Label lblIp;
        private TextBox txtIp;
        private TextBox txtPort;
        private Label lblPort;
        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Button btnBaglan;
        private TextBox txtSohbetKutusu;
        private TextBox txtMesaj;
        private Button btnGonder;
    }
}
