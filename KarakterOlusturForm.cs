using System;
using System.Drawing;
using System.Windows.Forms;

namespace SavasciOyunu
{
    /// <summary>
    /// Kullanıcının kendi karakter sınıfını (isim, can, güç, ek hasar, renk) tanımlayabildiği diyalog penceresi.
    /// </summary>
    public class KarakterOlusturForm : Form
    {
        private TextBox txtSinifAdi = null!;
        private NumericUpDown nudCan = null!;
        private NumericUpDown nudGuc = null!;
        private NumericUpDown nudEkHasar = null!;
        private Panel pnlRenkOnizleme = null!;
        private Color secilenRenk = Color.MediumPurple;

        public string SinifAdi => txtSinifAdi.Text.Trim();
        public int MaksimumCan => (int)nudCan.Value;
        public int TemelGuc => (int)nudGuc.Value;
        public int EkHasarSiniri => (int)nudEkHasar.Value;
        public Color TemaRengi => secilenRenk;

        public KarakterOlusturForm()
        {
            FormuHazirla();
        }

        private void FormuHazirla()
        {
            this.Text = "Yeni Karakter Sınıfı Oluştur";
            this.Size = new Size(380, 330);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(24, 26, 36);
            this.ForeColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            Label lblAd = new Label { Text = "Sınıf Adı:", Location = new Point(20, 24), AutoSize = true };
            txtSinifAdi = new TextBox
            {
                Location = new Point(165, 20),
                Width = 175,
                BackColor = Color.FromArgb(40, 44, 60),
                ForeColor = Color.White,
                Text = "Şövalye"
            };

            Label lblCan = new Label { Text = "Maksimum Can:", Location = new Point(20, 64), AutoSize = true };
            nudCan = new NumericUpDown
            {
                Location = new Point(165, 60),
                Width = 175,
                Minimum = 60,
                Maximum = 250,
                Value = 120,
                BackColor = Color.FromArgb(40, 44, 60),
                ForeColor = Color.White
            };

            Label lblGuc = new Label { Text = "Temel Güç:", Location = new Point(20, 104), AutoSize = true };
            nudGuc = new NumericUpDown
            {
                Location = new Point(165, 100),
                Width = 175,
                Minimum = 10,
                Maximum = 50,
                Value = 20,
                BackColor = Color.FromArgb(40, 44, 60),
                ForeColor = Color.White
            };

            Label lblEkHasar = new Label { Text = "Ek Hasar (+0..N):", Location = new Point(20, 144), AutoSize = true };
            nudEkHasar = new NumericUpDown
            {
                Location = new Point(165, 140),
                Width = 175,
                Minimum = 0,
                Maximum = 20,
                Value = 8,
                BackColor = Color.FromArgb(40, 44, 60),
                ForeColor = Color.White
            };

            Label lblRenk = new Label { Text = "Tema Rengi:", Location = new Point(20, 186), AutoSize = true };
            pnlRenkOnizleme = new Panel
            {
                Location = new Point(165, 182),
                Size = new Size(34, 28),
                BackColor = secilenRenk,
                BorderStyle = BorderStyle.FixedSingle
            };

            Button btnRenkSec = new Button
            {
                Text = "Renk Seç",
                Location = new Point(210, 182),
                Size = new Size(130, 28),
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRenkSec.FlatAppearance.BorderSize = 0;
            btnRenkSec.Click += (s, e) =>
            {
                using ColorDialog cd = new ColorDialog { Color = secilenRenk };
                if (cd.ShowDialog(this) == DialogResult.OK)
                {
                    secilenRenk = cd.Color;
                    pnlRenkOnizleme.BackColor = secilenRenk;
                }
            };

            Button btnOlustur = new Button
            {
                Text = "Oluştur ve Seç",
                Location = new Point(165, 238),
                Size = new Size(175, 36),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnOlustur.FlatAppearance.BorderSize = 0;
            btnOlustur.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtSinifAdi.Text))
                {
                    MessageBox.Show("Lütfen bir sınıf adı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            Button btnIptal = new Button
            {
                Text = "İptal",
                Location = new Point(20, 238),
                Size = new Size(130, 36),
                BackColor = Color.FromArgb(64, 68, 84),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnIptal.FlatAppearance.BorderSize = 0;
            btnIptal.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            this.Controls.AddRange(new Control[]
            {
                lblAd, txtSinifAdi,
                lblCan, nudCan,
                lblGuc, nudGuc,
                lblEkHasar, nudEkHasar,
                lblRenk, pnlRenkOnizleme, btnRenkSec,
                btnIptal, btnOlustur
            });
        }
    }
}
