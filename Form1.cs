using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SavasciOyunu
{
    public class Form1 : Form
    {
        // --- OYUN NESNELERİ (OOP Polimorfizm) ---
        // Her ikisi de 'Karakter' tipinde tutulur; ancak içlerine Savasci, Buyucu, Okcu veya OzelKarakter atanabilir.
        private Karakter? oyuncu;
        private Karakter? rakip;
        private readonly Dictionary<string, Func<string, Karakter>> ozelSiniflar = new();

        // --- ARAYÜZ BİLEŞENLERİ ---
        private ComboBox cmbSinifSecimi = null!;
        private Button btnBaslat = null!;
        private Button btnOzelKarakter = null!;
        private Button btnSaldir = null!;
        private PictureBox pbArena = null!;
        private ListBox lstSavasGunlugu = null!;
        private Label lblDurum = null!;

        // --- ANİMASYON DEĞİŞKENLERİ ---
        private System.Windows.Forms.Timer animasyonTimer = null!;
        private int efektAdimi = 0;          // 0 = efekt yok, 1..10 = saldırı efekti oynuyor
        private bool oyuncuSaldiriyor = true; // Efektin yönünü belirler
        private string sonHasarYazisi = "";   // Ekranda uçan "-25 HP" yazısı

        public Form1()
        {
            FormuHazirla();
            OyunuBaslat("Savaşçı"); // Açılışta varsayılan olarak Savaşçı ile başla
        }

        /// <summary>
        /// Formun pencere özelliklerini ve içindeki tüm kontrolleri (buton, arena, liste) kod ile oluşturur.
        /// </summary>
        private void FormuHazirla()
        {
            this.Text = "C# OOP Savaşçı Arenası";
            this.Size = new Size(920, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(24, 26, 36); // Koyu modern arka plan
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            // 1. Üst Panel: Karakter Seçimi ve Başlat Butonu
            Label lblSec = new Label
            {
                Text = "Sınıfını Seç:",
                ForeColor = Color.WhiteSmoke,
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            };

            cmbSinifSecimi = new ComboBox
            {
                Location = new Point(130, 17),
                Width = 160,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(40, 44, 60),
                ForeColor = Color.White
            };
            cmbSinifSecimi.Items.AddRange(new object[] { "Savaşçı", "Büyücü", "Okçu" });
            cmbSinifSecimi.SelectedIndex = 0;

            btnBaslat = new Button
            {
                Text = "Yeni Savaş Başlat",
                Location = new Point(305, 15),
                Size = new Size(160, 32),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnBaslat.FlatAppearance.BorderSize = 0;
            btnBaslat.Click += (s, e) => OyunuBaslat(cmbSinifSecimi.SelectedItem?.ToString() ?? "Savaşçı");

            btnOzelKarakter = new Button
            {
                Text = "+ Özel Sınıf",
                Location = new Point(475, 15),
                Size = new Size(130, 32),
                BackColor = Color.FromArgb(142, 68, 173),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnOzelKarakter.FlatAppearance.BorderSize = 0;
            btnOzelKarakter.Click += BtnOzelKarakter_Click;

            lblDurum = new Label
            {
                Text = "Savaş Başladı!",
                ForeColor = Color.Gold,
                Location = new Point(615, 20),
                Size = new Size(265, 25),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            };

            // 2. Orta Alan: GDI+ ile Çizilen Savaş Arenası
            pbArena = new PictureBox
            {
                Location = new Point(20, 65),
                Size = new Size(860, 330),
                BackColor = Color.FromArgb(32, 36, 50),
                BorderStyle = BorderStyle.FixedSingle
            };
            pbArena.Paint += PbArena_Paint; // Çizim olayını bağlıyoruz

            // 3. Alt Sol: Saldır Butonu
            btnSaldir = new Button
            {
                Text = "⚔ SALDIR!",
                Location = new Point(20, 415),
                Size = new Size(240, 65),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSaldir.FlatAppearance.BorderSize = 0;
            btnSaldir.Click += BtnSaldir_Click;

            // 4. Alt Sağ: Savaş Günlüğü (Log)
            Label lblGunluk = new Label
            {
                Text = "Savaş Günlüğü:",
                ForeColor = Color.LightGray,
                Location = new Point(280, 410),
                AutoSize = true
            };

            lstSavasGunlugu = new ListBox
            {
                Location = new Point(280, 435),
                Size = new Size(600, 145),
                BackColor = Color.FromArgb(18, 20, 28),
                ForeColor = Color.Gainsboro,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 9.5F)
            };

            // Animasyon zamanlayıcısı (Saniyede ~25 kare)
            animasyonTimer = new System.Windows.Forms.Timer { Interval = 40 };
            animasyonTimer.Tick += AnimasyonTimer_Tick;

            // Kontrolleri forma ekle
            this.Controls.AddRange(new Control[]
            {
                lblSec, cmbSinifSecimi, btnBaslat, btnOzelKarakter, lblDurum,
                pbArena, btnSaldir, lblGunluk, lstSavasGunlugu
            });
        }

        private void BtnOzelKarakter_Click(object? sender, EventArgs e)
        {
            using KarakterOlusturForm form = new KarakterOlusturForm();
            if (form.ShowDialog(this) != DialogResult.OK)
                return;

            string sinifAdi = form.SinifAdi;
            int can = form.MaksimumCan;
            int guc = form.TemelGuc;
            int ekHasar = form.EkHasarSiniri;
            Color renk = form.TemaRengi;

            ozelSiniflar[sinifAdi] = (oyuncuAdi) => new OzelKarakter(oyuncuAdi, sinifAdi, can, guc, ekHasar, renk);

            if (!cmbSinifSecimi.Items.Contains(sinifAdi))
            {
                cmbSinifSecimi.Items.Add(sinifAdi);
            }

            cmbSinifSecimi.SelectedItem = sinifAdi;
            OyunuBaslat(sinifAdi);
        }

        /// <summary>
        /// Seçilen sınıfa göre Oyuncu ve rastgele bir Rakip nesnesi üretir.
        /// </summary>
        private void OyunuBaslat(string secilenSinif)
        {
            // Oyuncu nesnesini seçime göre oluştur (Polimorfizm)
            if (ozelSiniflar.TryGetValue(secilenSinif, out var ozelUretici))
            {
                oyuncu = ozelUretici($"Sen ({secilenSinif})");
            }
            else
            {
                oyuncu = secilenSinif switch
                {
                    "Büyücü" => new Buyucu("Sen (Büyücü)"),
                    "Okçu"   => new Okcu("Sen (Okçu)"),
                    _        => new Savasci("Sen (Savaşçı)")
                };
            }

            // Rakip için rastgele bir sınıf seç
            string[] siniflar = { "Savaşçı", "Büyücü", "Okçu" };
            string rakipSinif = siniflar[new Random().Next(siniflar.Length)];
            rakip = rakipSinif switch
            {
                "Büyücü" => new Buyucu("Rakip Büyücü"),
                "Okçu"   => new Okcu("Rakip Okçu"),
                _        => new Savasci("Rakip Savaşçı")
            };

            lstSavasGunlugu.Items.Clear();
            GunlugeEkle($"Yeni savaş başladı! {oyuncu.Ad} vs {rakip.Ad}");
            lblDurum.Text = "Sıra sende! Saldır butonuna bas.";
            lblDurum.ForeColor = Color.Gold;
            btnSaldir.Enabled = true;
            efektAdimi = 0;

            pbArena.Invalidate(); // Arenayı yeniden çiz
        }

        /// <summary>
        /// Saldır butonuna basıldığında önce Oyuncu, rakip hayattaysa ardından Rakip saldırır.
        /// </summary>
        private void BtnSaldir_Click(object? sender, EventArgs e)
        {
            if (oyuncu == null || rakip == null || !oyuncu.HayattaMi || !rakip.HayattaMi)
                return;

            // 1. Oyuncu saldırıyor (Karakter.Saldir metodu alt sınıfa göre çalışır!)
            int oyuncuHasari = oyuncu.Saldir(rakip);
            GunlugeEkle($"[SEN] {oyuncu.SinifAdi} saldırısı -> {rakip.Ad} -{oyuncuHasari} HP aldı! (Kalan: {rakip.Can})");

            // Saldırı efektini başlat
            oyuncuSaldiriyor = true;
            sonHasarYazisi = $"-{oyuncuHasari} HP";
            efektAdimi = 1;
            animasyonTimer.Start();

            // Rakip öldü mü kontrol et
            if (!rakip.HayattaMi)
            {
                OyunuBitir(kazandiMi: true);
                return;
            }

            // 2. Rakip hayattaysa karşı saldırı yapar
            int rakipHasari = rakip.Saldir(oyuncu);
            GunlugeEkle($"[RAKİP] {rakip.SinifAdi} saldırısı -> {oyuncu.Ad} -{rakipHasari} HP aldı! (Kalan: {oyuncu.Can})");

            if (!oyuncu.HayattaMi)
            {
                OyunuBitir(kazandiMi: false);
            }

            pbArena.Invalidate();
        }

        private void OyunuBitir(bool kazandiMi)
        {
            btnSaldir.Enabled = false;
            if (kazandiMi)
            {
                lblDurum.Text = "TEBRİKLER! SAVAŞI KAZANDIN!";
                lblDurum.ForeColor = Color.LightGreen;
                GunlugeEkle(">>> ZAFER! Rakibi mağlup ettin!");
            }
            else
            {
                lblDurum.Text = "YENİLDİN! Tekrar dene.";
                lblDurum.ForeColor = Color.IndianRed;
                GunlugeEkle(">>> MAĞLUBİYET! Karakterin düştü.");
            }
            pbArena.Invalidate();
        }

        private void GunlugeEkle(string mesaj)
        {
            lstSavasGunlugu.Items.Add(mesaj);
            // Otomatik olarak en son eklenen satıra kaydır
            lstSavasGunlugu.TopIndex = lstSavasGunlugu.Items.Count - 1;
        }

        private void AnimasyonTimer_Tick(object? sender, EventArgs e)
        {
            efektAdimi++;
            if (efektAdimi > 10)
            {
                efektAdimi = 0;
                animasyonTimer.Stop();
            }
            pbArena.Invalidate(); // Her karede arenayı yeniden çiz
        }

        // =====================================================================
        // GRAFİK ÇİZİM BÖLÜMÜ (GDI+)
        // =====================================================================
        private void PbArena_Paint(object? sender, PaintEventArgs e)
        {
            if (oyuncu == null || rakip == null) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias; // Çizgilerin pürüzsüz görünmesi için

            // Zemin çizgisi
            using (Pen zeminKalemi = new Pen(Color.FromArgb(70, 75, 100), 3))
            {
                g.DrawLine(zeminKalemi, 30, 270, pbArena.Width - 30, 270);
            }

            // Sol tarafa Oyuncuyu, sağ tarafa Rakibi çiz
            KarakterCiz(g, oyuncu, x: 160, y: 150, solaBaksin: false);
            KarakterCiz(g, rakip, x: 640, y: 150, solaBaksin: true);

            // Eğer saldırı animasyonu aktifse araya efekt çiz
            if (efektAdimi > 0)
            {
                int baslangicX = oyuncuSaldiriyor ? 230 : 620;
                int bitisX = oyuncuSaldiriyor ? 620 : 230;
                int mevcutX = baslangicX + (bitisX - baslangicX) * efektAdimi / 10;

                using (SolidBrush efektFirca = new SolidBrush(Color.OrangeRed))
                {
                    g.FillEllipse(efektFirca, mevcutX - 12, 185, 24, 24);
                }

                // Hedefin üstünde hasar yazısı
                using (Font hasarFont = new Font("Segoe UI", 14F, FontStyle.Bold))
                using (SolidBrush yaziFirca = new SolidBrush(Color.Yellow))
                {
                    g.DrawString(sonHasarYazisi, hasarFont, yaziFirca, bitisX - 30, 100 - efektAdimi * 3);
                }
            }
        }

        /// <summary>
        /// Verilen karakteri sınıfına göre (Savaşçı, Büyücü, Okçu) özel şekillerle ve can barıyla çizer.
        /// </summary>
        private void KarakterCiz(Graphics g, Karakter k, int x, int y, bool solaBaksin)
        {
            // Karakter öldüyse soluk (yarı saydam) çiz
            Color anaRenk = k.HayattaMi ? k.TemaRengi : Color.Gray;

            // 1. Can Barı (HP Bar)
            int barGenislik = 140;
            int barYukseklik = 16;
            int barX = x - barGenislik / 2 + 25;
            int barY = y - 55;

            // Arka plan (boş bar)
            g.FillRectangle(Brushes.DimGray, barX, barY, barGenislik, barYukseklik);

            // Dolu kısım (Can oranına göre renk: Yeşil -> Sarı -> Kırmızı)
            double oran = (double)k.Can / k.MaksimumCan;
            Color canRengi = oran > 0.5 ? Color.LimeGreen : (oran > 0.25 ? Color.Gold : Color.Crimson);
            using (SolidBrush canFirca = new SolidBrush(canRengi))
            {
                g.FillRectangle(canFirca, barX, barY, (int)(barGenislik * oran), barYukseklik);
            }
            g.DrawRectangle(Pens.White, barX, barY, barGenislik, barYukseklik);

            // İsim ve Can Yazısı
            using (Font f = new Font("Segoe UI", 9.5F, FontStyle.Bold))
            {
                g.DrawString($"{k.Ad} ({k.Can}/{k.MaksimumCan})", f, Brushes.White, barX, barY - 22);
            }

            // 2. Karakter Gövdesi ve Kafası
            using (SolidBrush govdeFirca = new SolidBrush(anaRenk))
            {
                // Gövde
                g.FillRectangle(govdeFirca, x, y + 30, 50, 75);
                // Kafa
                g.FillEllipse(Brushes.PeachPuff, x + 7, y - 10, 36, 36);
            }

            // 3. Sınıfa Özel Aksesuarlar (Kılıç / Asa / Yay)
            int yon = solaBaksin ? -1 : 1;
            int silahX = solaBaksin ? x - 15 : x + 55;

            if (k is Savasci)
            {
                // Savaşçı Kılıcı
                using (Pen kilicKalemi = new Pen(Color.Silver, 5))
                {
                    g.DrawLine(kilicKalemi, silahX, y + 65, silahX + (25 * yon), y + 10);
                }
            }
            else if (k is Buyucu)
            {
                // Büyücü Şapkası
                Point[] sapka = {
                    new Point(x + 2, y - 5),
                    new Point(x + 48, y - 5),
                    new Point(x + 25, y - 40)
                };
                g.FillPolygon(Brushes.DarkViolet, sapka);

                // Büyücü Asası ve Parlayan Küre
                using (Pen asaKalemi = new Pen(Color.SaddleBrown, 4))
                {
                    g.DrawLine(asaKalemi, silahX, y + 100, silahX, y + 15);
                }
                g.FillEllipse(Brushes.Cyan, silahX - 7, y + 5, 14, 14);
            }
            else if (k is Okcu)
            {
                // Okçu Yayı
                using (Pen yayKalemi = new Pen(Color.BurlyWood, 4))
                {
                    g.DrawArc(yayKalemi, silahX - 10, y + 20, 25, 60, solaBaksin ? 90 : -90, 180);
                }
            }
        }
    }
}
