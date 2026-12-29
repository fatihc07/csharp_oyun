using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SavasciOyunu
{
    public class Form1 : Form
    {
        // --- OYUN NESNELERİ (OOP Polimorfizm) ---
        // Her ikisi de 'Karakter' tipinde tutulur; ancak içlerine Savasci, Buyucu veya Okcu atanabilir.
        private Karakter? oyuncu;
        private Karakter? rakip;

        // --- ARAYÜZ BİLEŞENLERİ ---
        private ComboBox cmbSinifSecimi = null!;
        private Button btnBaslat = null!;
        private Button btnSaldir = null!;
        private Button btnSavun = null!;
        private Button btnIksir = null!;
        private PictureBox pbArena = null!;
        private ListBox lstSavasGunlugu = null!;
        private Label lblDurum = null!;

        // --- ANİMASYON DEĞİŞKENLERİ ---
        private System.Windows.Forms.Timer animasyonTimer = null!;
        private int efektAdimi = 0;          // 0 = efekt yok, 1..10 = saldırı/efekt animasyonu
        private bool oyuncuSaldiriyor = true; // Efektin yönünü belirler
        private string sonHasarYazisi = "";   // Ekranda uçan "-25 HP" veya "+35 HP" yazısı
        private Color sonHasarRengi = Color.Yellow;
        private bool iyilesmeEfekti = false;
        private bool kalkanEfekti = false;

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

            lblDurum = new Label
            {
                Text = "Savaş Başladı!",
                ForeColor = Color.Gold,
                Location = new Point(490, 20),
                Size = new Size(390, 25),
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

            // 3. Alt Sol: Savaş Aksiyon Butonları (Saldır, Savun, İksir)
            btnSaldir = new Button
            {
                Text = "⚔ SALDIR!",
                Location = new Point(20, 415),
                Size = new Size(240, 62),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSaldir.FlatAppearance.BorderSize = 0;
            btnSaldir.Click += BtnSaldir_Click;

            btnSavun = new Button
            {
                Text = "🛡 SAVUN",
                Location = new Point(20, 487),
                Size = new Size(115, 48),
                BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSavun.FlatAppearance.BorderSize = 0;
            btnSavun.Click += BtnSavun_Click;

            btnIksir = new Button
            {
                Text = "🧪 İKSİR (2)",
                Location = new Point(145, 487),
                Size = new Size(115, 48),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnIksir.FlatAppearance.BorderSize = 0;
            btnIksir.Click += BtnIksir_Click;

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
                lblSec, cmbSinifSecimi, btnBaslat, lblDurum,
                pbArena, btnSaldir, btnSavun, btnIksir, lblGunluk, lstSavasGunlugu
            });
        }

        /// <summary>
        /// Seçilen sınıfa göre Oyuncu ve rastgele bir Rakip nesnesi üretir.
        /// </summary>
        private void OyunuBaslat(string secilenSinif)
        {
            // Oyuncu nesnesini seçime göre oluştur (Polimorfizm)
            oyuncu = secilenSinif switch
            {
                "Büyücü" => new Buyucu("Sen (Büyücü)"),
                "Okçu"   => new Okcu("Sen (Okçu)"),
                _        => new Savasci("Sen (Savaşçı)")
            };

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
            lblDurum.Text = "Sıra sende! Bir hamle seç.";
            lblDurum.ForeColor = Color.Gold;
            btnSaldir.Enabled = true;
            btnSavun.Enabled = true;
            IksirButonunuGuncelle();
            efektAdimi = 0;

            pbArena.Invalidate(); // Arenayı yeniden çiz
        }

        private void IksirButonunuGuncelle()
        {
            if (oyuncu == null) return;
            btnIksir.Text = $"🧪 İKSİR ({oyuncu.IksirHakki})";
            btnIksir.Enabled = oyuncu.HayattaMi && rakip != null && rakip.HayattaMi && oyuncu.IksirHakki > 0;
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
            string kritikNotu = oyuncu.SonVurusKritikMi ? " (KRİTİK!)" : "";
            GunlugeEkle($"[SEN] {oyuncu.SinifAdi} saldırısı{kritikNotu} -> {rakip.Ad} -{oyuncuHasari} HP aldı! (Kalan: {rakip.Can})");

            // Saldırı efektini başlat
            oyuncuSaldiriyor = true;
            iyilesmeEfekti = false;
            kalkanEfekti = false;
            sonHasarYazisi = oyuncu.SonVurusKritikMi ? $"KRİTİK! -{oyuncuHasari} HP" : $"-{oyuncuHasari} HP";
            sonHasarRengi = oyuncu.SonVurusKritikMi ? Color.Orange : Color.Yellow;
            efektAdimi = 1;
            animasyonTimer.Start();

            // Rakip öldü mü kontrol et
            if (!rakip.HayattaMi)
            {
                OyunuBitir(kazandiMi: true);
                return;
            }

            // 2. Rakip hayattaysa karşı saldırı yapar
            RakipTuruOyna();
            pbArena.Invalidate();
        }

        /// <summary>
        /// Savun butonuna basıldığında oyuncu kalkan kaldırır ve rakibin bir sonraki saldırısından %50 az hasar alır.
        /// </summary>
        private void BtnSavun_Click(object? sender, EventArgs e)
        {
            if (oyuncu == null || rakip == null || !oyuncu.HayattaMi || !rakip.HayattaMi)
                return;

            oyuncu.SavunmayaGec();
            GunlugeEkle($"[SEN] {oyuncu.Ad} savunmaya geçti! (Sonraki saldırıdan %50 az hasar alacak)");

            oyuncuSaldiriyor = false;
            iyilesmeEfekti = false;
            kalkanEfekti = true;
            sonHasarYazisi = "KALKAN!";
            sonHasarRengi = Color.DeepSkyBlue;
            efektAdimi = 1;
            animasyonTimer.Start();

            RakipTuruOyna();
            pbArena.Invalidate();
        }

        /// <summary>
        /// İksir butonuna basıldığında oyuncu iyileşir, ardından rakip saldırır.
        /// </summary>
        private void BtnIksir_Click(object? sender, EventArgs e)
        {
            if (oyuncu == null || rakip == null || !oyuncu.HayattaMi || !rakip.HayattaMi)
                return;

            int iyilesen = oyuncu.IksirIc();
            if (iyilesen == 0)
            {
                lblDurum.Text = oyuncu.IksirHakki <= 0
                    ? "İksirin kalmadı!"
                    : "Canın zaten tamamen dolu!";
                lblDurum.ForeColor = Color.Orange;
                return;
            }

            GunlugeEkle($"[SEN] {oyuncu.Ad} iksir içti! (+{iyilesen} HP, Yeni Can: {oyuncu.Can}, Kalan İksir: {oyuncu.IksirHakki})");
            oyuncuSaldiriyor = false;
            iyilesmeEfekti = true;
            kalkanEfekti = false;
            sonHasarYazisi = $"+{iyilesen} HP";
            sonHasarRengi = Color.LimeGreen;
            efektAdimi = 1;
            animasyonTimer.Start();

            IksirButonunuGuncelle();
            RakipTuruOyna();
            pbArena.Invalidate();
        }

        private void RakipTuruOyna()
        {
            if (oyuncu == null || rakip == null || !oyuncu.HayattaMi || !rakip.HayattaMi)
                return;

            bool oyuncuKalkanliydi = oyuncu.SavunmadaMi;
            int rakipHasari = rakip.Saldir(oyuncu);
            string kritikNotu = rakip.SonVurusKritikMi ? " (KRİTİK!)" : "";
            string kalkanNotu = oyuncuKalkanliydi ? " [KALKAN %50]" : "";
            GunlugeEkle($"[RAKİP] {rakip.SinifAdi} saldırısı{kritikNotu}{kalkanNotu} -> {oyuncu.Ad} -{rakipHasari} HP aldı! (Kalan: {oyuncu.Can})");

            if (!oyuncu.HayattaMi)
            {
                OyunuBitir(kazandiMi: false);
            }
            else
            {
                lblDurum.Text = oyuncuKalkanliydi
                    ? $"Kalkan {rakipHasari} hasara indirdi! Sıra sende."
                    : "Sıra sende! Bir hamle seç.";
                lblDurum.ForeColor = oyuncuKalkanliydi ? Color.DeepSkyBlue : Color.Gold;
                IksirButonunuGuncelle();
            }
        }

        private void OyunuBitir(bool kazandiMi)
        {
            btnSaldir.Enabled = false;
            btnSavun.Enabled = false;
            btnIksir.Enabled = false;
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

            // Eğer saldırı/iksir/kalkan animasyonu aktifse efekt çiz
            if (efektAdimi > 0)
            {
                int baslangicX = oyuncuSaldiriyor ? 230 : 620;
                int bitisX = oyuncuSaldiriyor ? 620 : 230;
                int mevcutX = baslangicX + (bitisX - baslangicX) * efektAdimi / 10;

                if (iyilesmeEfekti)
                {
                    using (Pen iyilesmeKalemi = new Pen(Color.LimeGreen, 3))
                    {
                        g.DrawEllipse(iyilesmeKalemi, 145 - efektAdimi, 130 - efektAdimi, 80 + efektAdimi * 2, 135 + efektAdimi * 2);
                    }
                }
                else if (kalkanEfekti)
                {
                    using (Pen kalkanKalemi = new Pen(Color.DeepSkyBlue, 4))
                    {
                        g.DrawEllipse(kalkanKalemi, 140, 130, 90, 135);
                    }
                    using (SolidBrush efektFirca = new SolidBrush(Color.OrangeRed))
                    {
                        g.FillEllipse(efektFirca, mevcutX - 10, 187, 20, 20);
                    }
                }
                else
                {
                    using (SolidBrush efektFirca = new SolidBrush(Color.OrangeRed))
                    {
                        g.FillEllipse(efektFirca, mevcutX - 12, 185, 24, 24);
                    }
                }

                // Hedefin üstünde hasar veya iyileşme yazısı
                using (Font hasarFont = new Font("Segoe UI", 13F, FontStyle.Bold))
                using (SolidBrush yaziFirca = new SolidBrush(sonHasarRengi))
                {
                    g.DrawString(sonHasarYazisi, hasarFont, yaziFirca, bitisX - 45, 100 - efektAdimi * 3);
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

            // 3. Savunma kalkanı aktifse karakterin etrafında mavi halka çiz
            if (k.SavunmadaMi && k.HayattaMi)
            {
                using (Pen kalkanKalemi = new Pen(Color.DeepSkyBlue, 4))
                {
                    g.DrawEllipse(kalkanKalemi, x - 20, y - 20, 90, 135);
                }
            }

            // 4. Sınıfa Özel Aksesuarlar (Kılıç / Asa / Yay)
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
