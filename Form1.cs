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
        private Button btnOzelYetenek = null!;
        private Button btnSavun = null!;
        private Button btnIksir = null!;
        private PictureBox pbArena = null!;
        private ListBox lstSavasGunlugu = null!;
        private Label lblDurum = null!;
        private Label lblSkor = null!;
        private readonly ToolTip toolTip = new ToolTip();

        // --- SKOR VE SEVİYE TAKİBİ ---
        private int galibiyetSayisi = 0;
        private int maglubiyetSayisi = 0;
        private int oyuncuSeviye = 1;

        // --- ANİMASYON DEĞİŞKENLERİ ---
        private System.Windows.Forms.Timer animasyonTimer = null!;
        private int efektAdimi = 0;          // 0 = efekt yok, 1..10 = saldırı efekti oynuyor
        private bool oyuncuSaldiriyor = true; // Efektin yönünü belirler
        private string sonHasarYazisi = "";   // Ekranda uçan "-25 HP" yazısı
        private Color efektRengi = Color.OrangeRed;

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
            this.Size = new Size(920, 650);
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

            lblSkor = new Label
            {
                Text = "Seviye: 1  |  Galibiyet: 0  |  Mağlubiyet: 0",
                ForeColor = Color.LightSkyBlue,
                Location = new Point(20, 52),
                Size = new Size(860, 22),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            // 2. Orta Alan: GDI+ ile Çizilen Savaş Arenası
            pbArena = new PictureBox
            {
                Location = new Point(20, 80),
                Size = new Size(860, 320),
                BackColor = Color.FromArgb(32, 36, 50),
                BorderStyle = BorderStyle.FixedSingle
            };
            pbArena.Paint += PbArena_Paint; // Çizim olayını bağlıyoruz

            // 3. Alt Sol: Savaş Aksiyon Butonları (2x2 Düzen)
            btnSaldir = AksiyonButonuOlustur("⚔ SALDIR", new Point(20, 435), Color.FromArgb(231, 76, 60));
            btnSaldir.Click += BtnSaldir_Click;

            btnOzelYetenek = AksiyonButonuOlustur("✨ ÖZEL", new Point(145, 435), Color.FromArgb(142, 68, 173));
            btnOzelYetenek.Click += BtnOzelYetenek_Click;

            btnSavun = AksiyonButonuOlustur("🛡 SAVUN", new Point(20, 512), Color.FromArgb(41, 128, 185));
            btnSavun.Click += BtnSavun_Click;

            btnIksir = AksiyonButonuOlustur("🧪 İKSİR (2)", new Point(145, 512), Color.FromArgb(39, 174, 96));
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
                Size = new Size(600, 147),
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
                lblSec, cmbSinifSecimi, btnBaslat, lblDurum, lblSkor,
                pbArena, btnSaldir, btnOzelYetenek, btnSavun, btnIksir,
                lblGunluk, lstSavasGunlugu
            });
        }

        private Button AksiyonButonuOlustur(string metin, Point konum, Color arkaPlan)
        {
            Button btn = new Button
            {
                Text = metin,
                Location = konum,
                Size = new Size(115, 70),
                BackColor = arkaPlan,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        /// <summary>
        /// Seçilen sınıfa göre Oyuncu ve rastgele bir Rakip nesnesi üretir.
        /// </summary>
        private void OyunuBaslat(string secilenSinif)
        {
            // Oyuncu nesnesini seçime göre oluştur ve mevcut seviyesini uygula (Polimorfizm)
            oyuncu = secilenSinif switch
            {
                "Büyücü" => new Buyucu("Sen (Büyücü)"),
                "Okçu"   => new Okcu("Sen (Okçu)"),
                _        => new Savasci("Sen (Savaşçı)")
            };
            oyuncu.SeviyeUygula(oyuncuSeviye);

            // Rakip için rastgele bir sınıf seç ve oyuncunun seviyesine göre ölçekle
            string[] siniflar = { "Savaşçı", "Büyücü", "Okçu" };
            string rakipSinif = siniflar[new Random().Next(siniflar.Length)];
            rakip = rakipSinif switch
            {
                "Büyücü" => new Buyucu("Rakip Büyücü"),
                "Okçu"   => new Okcu("Rakip Okçu"),
                _        => new Savasci("Rakip Savaşçı")
            };
            rakip.SeviyeUygula(oyuncuSeviye);

            lstSavasGunlugu.Items.Clear();
            GunlugeEkle($"Yeni savaş başladı! {oyuncu.Ad} (Sv.{oyuncu.Seviye}) vs {rakip.Ad} (Sv.{rakip.Seviye})");
            lblDurum.Text = "Sıra sende! Bir aksiyon seç.";
            lblDurum.ForeColor = Color.Gold;
            efektAdimi = 0;

            toolTip.SetToolTip(btnOzelYetenek, $"{oyuncu.OzelYetenekAdi} (Bekleme: 3 tur)");
            SkoruGuncelle();
            ButonlariGuncelle();

            pbArena.Invalidate(); // Arenayı yeniden çiz
        }

        /// <summary>
        /// Normal saldırı butonu.
        /// </summary>
        private void BtnSaldir_Click(object? sender, EventArgs e)
        {
            if (oyuncu == null || rakip == null || !oyuncu.HayattaMi || !rakip.HayattaMi)
                return;

            int oyuncuHasari = oyuncu.Saldir(rakip);
            GunlugeEkle($"[SEN] {oyuncu.SinifAdi} saldırısı -> {rakip.Ad} -{oyuncuHasari} HP aldı! (Kalan: {rakip.Can})");

            EfektiBaslat(oyuncuSaldiriyorMi: true, yazi: $"-{oyuncuHasari} HP", renk: Color.OrangeRed);
            RakipSirasiVeArayuzGuncelle();
        }

        /// <summary>
        /// Sınıfa özel yetenek butonu.
        /// </summary>
        private void BtnOzelYetenek_Click(object? sender, EventArgs e)
        {
            if (oyuncu == null || rakip == null || !oyuncu.HayattaMi || !rakip.HayattaMi)
                return;

            int hasar = oyuncu.OzelYetenekKullan(rakip);
            if (hasar <= 0) return;

            GunlugeEkle($"[ÖZEL] {oyuncu.OzelYetenekAdi} -> {rakip.Ad} -{hasar} HP aldı! (Kalan: {rakip.Can})");
            EfektiBaslat(oyuncuSaldiriyorMi: true, yazi: $"★ -{hasar} HP", renk: Color.MediumOrchid);
            RakipSirasiVeArayuzGuncelle();
        }

        /// <summary>
        /// Savunma butonu: Gelen ilk saldırının hasarını %50 azaltır.
        /// </summary>
        private void BtnSavun_Click(object? sender, EventArgs e)
        {
            if (oyuncu == null || rakip == null || !oyuncu.HayattaMi || !rakip.HayattaMi)
                return;

            oyuncu.SavunmayaGec();
            GunlugeEkle($"[SAVUNMA] {oyuncu.Ad} kalkan/savunma pozisyonuna geçti! (Sonraki hasar %50 azalacak)");
            RakipSirasiVeArayuzGuncelle();
        }

        /// <summary>
        /// İksir butonu: Oyuncunun canını yeniler.
        /// </summary>
        private void BtnIksir_Click(object? sender, EventArgs e)
        {
            if (oyuncu == null || rakip == null || !oyuncu.HayattaMi || !rakip.HayattaMi)
                return;

            int iyilesme = oyuncu.IksirIc();
            if (iyilesme <= 0) return;

            GunlugeEkle($"[İKSİR] {oyuncu.Ad} +{iyilesme} HP yeniledi! (Can: {oyuncu.Can}/{oyuncu.MaksimumCan}, Kalan iksir: {oyuncu.IksirHakki})");
            EfektiBaslat(oyuncuSaldiriyorMi: false, yazi: $"+{iyilesme} HP", renk: Color.LimeGreen);
            RakipSirasiVeArayuzGuncelle();
        }

        private void EfektiBaslat(bool oyuncuSaldiriyorMi, string yazi, Color renk)
        {
            oyuncuSaldiriyor = oyuncuSaldiriyorMi;
            sonHasarYazisi = yazi;
            efektRengi = renk;
            efektAdimi = 1;
            animasyonTimer.Start();
        }

        private void RakipSirasiVeArayuzGuncelle()
        {
            if (oyuncu == null || rakip == null) return;

            if (!rakip.HayattaMi)
            {
                OyunuBitir(kazandiMi: true);
                return;
            }

            bool savunduMu = oyuncu.SavunmadaMi;
            int rakipHasari = rakip.Saldir(oyuncu);
            string savunmaNotu = savunduMu ? " (Savunma ile azaltıldı!)" : "";
            GunlugeEkle($"[RAKİP] {rakip.SinifAdi} saldırısı -> {oyuncu.Ad} -{rakipHasari} HP aldı!{savunmaNotu} (Kalan: {oyuncu.Can})");

            if (!oyuncu.HayattaMi)
            {
                OyunuBitir(kazandiMi: false);
                return;
            }

            oyuncu.TurGecir();
            rakip.TurGecir();
            ButonlariGuncelle();
            pbArena.Invalidate();
        }

        private void OyunuBitir(bool kazandiMi)
        {
            if (kazandiMi)
            {
                galibiyetSayisi++;
                oyuncuSeviye++;
                lblDurum.Text = $"TEBRİKLER! KAZANDIN! (Yeni Seviye: {oyuncuSeviye})";
                lblDurum.ForeColor = Color.LightGreen;
                GunlugeEkle($">>> ZAFER! Rakibi mağlup ettin! Seviye atladın -> Sv.{oyuncuSeviye}");
            }
            else
            {
                maglubiyetSayisi++;
                lblDurum.Text = "YENİLDİN! Tekrar dene.";
                lblDurum.ForeColor = Color.IndianRed;
                GunlugeEkle(">>> MAĞLUBİYET! Karakterin düştü.");
            }
            SkoruGuncelle();
            ButonlariGuncelle();
            pbArena.Invalidate();
        }

        private void SkoruGuncelle()
        {
            lblSkor.Text = $"Seviye: {oyuncuSeviye}  |  Galibiyet: {galibiyetSayisi}  |  Mağlubiyet: {maglubiyetSayisi}  |  Özel Yetenek: {oyuncu?.OzelYetenekAdi ?? "-"}";
        }

        private void ButonlariGuncelle()
        {
            bool savasAktif = oyuncu != null && rakip != null && oyuncu.HayattaMi && rakip.HayattaMi;

            btnSaldir.Enabled = savasAktif;
            btnSavun.Enabled = savasAktif;

            if (savasAktif && oyuncu != null)
            {
                btnOzelYetenek.Enabled = oyuncu.OzelYetenekBekleme == 0;
                btnOzelYetenek.Text = oyuncu.OzelYetenekBekleme == 0
                    ? "✨ ÖZEL"
                    : $"✨ ÖZEL ({oyuncu.OzelYetenekBekleme})";

                btnIksir.Enabled = oyuncu.IksirHakki > 0 && oyuncu.Can < oyuncu.MaksimumCan;
                btnIksir.Text = $"🧪 İKSİR ({oyuncu.IksirHakki})";
            }
            else
            {
                btnOzelYetenek.Enabled = false;
                btnIksir.Enabled = false;
            }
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

                using (SolidBrush efektFirca = new SolidBrush(efektRengi))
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

            // İsim, Seviye ve Can Yazısı
            using (Font f = new Font("Segoe UI", 9.5F, FontStyle.Bold))
            {
                g.DrawString($"{k.Ad} Sv.{k.Seviye} ({k.Can}/{k.MaksimumCan})", f, Brushes.White, barX, barY - 22);
            }

            // Savunma aktifse karakterin etrafına mavi kalkan halkası çiz
            if (k.SavunmadaMi && k.HayattaMi)
            {
                using (Pen kalkanKalemi = new Pen(Color.DeepSkyBlue, 3))
                {
                    g.DrawEllipse(kalkanKalemi, x - 12, y - 18, 74, 130);
                }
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
