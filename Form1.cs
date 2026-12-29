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
        private Button btnOzellikler = null!;
        private Button btnSaldir = null!;
        private Button btnKalkan = null!;
        private Button btnIksir = null!;
        private PictureBox pbArena = null!;
        private ListBox lstSavasGunlugu = null!;
        private Label lblDurum = null!;

        // --- BUFF HAKLARI (Savaş başına) ---
        private int kalkanHakki = 2;
        private int iksirHakki = 2;

        // --- ANİMASYON DEĞİŞKENLERİ ---
        private System.Windows.Forms.Timer animasyonTimer = null!;
        private int efektAdimi = 0;          // 0 = efekt yok, 1..12 = saldırı/buff efekti oynuyor
        private bool oyuncuSaldiriyor = true; // Efektin yönünü belirler
        private string sonHasarYazisi = "";   // Ekranda uçan "-25 HP" / "+30 HP" / "+20 SHLD" yazısı
        private Color sonEfektRengi = Color.Red;
        private bool buffEfektiMi = false;

        // --- MAĞLUBİYET (TOZ OLMA) ANİMASYONU ---
        private bool olumAnimasyonuAktif = false;
        private int olumAdimi = 0;            // 0 = yok, 1..20 = dağılıyor, 21 = tamamen kayboldu

        public Form1()
        {
            FormuHazirla();
            OyunuBaslat("Savaşçı"); // Açılışta varsayılan olarak Savaşçı ile başla
        }

        /// <summary>
        /// Formun pencere özelliklerini ve içindeki tüm kontrolleri Undertale tarzı retro arayüzle oluşturur.
        /// </summary>
        private void FormuHazirla()
        {
            this.Text = "C# OOP Savaşçı Arenası — UNDERTALE Tarzı";
            this.Size = new Size(920, 660);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.Black;
            this.ForeColor = Color.White;
            this.Font = new Font("Consolas", 10.5F, FontStyle.Bold);

            // 1. Üst Panel: Karakter Seçimi ve Başlat Butonu
            Label lblSec = new Label
            {
                Text = "♥ SINIF:",
                ForeColor = Color.Red,
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Consolas", 12F, FontStyle.Bold)
            };

            cmbSinifSecimi = new ComboBox
            {
                Location = new Point(110, 17),
                Width = 170,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.Black,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Consolas", 11F, FontStyle.Bold)
            };
            cmbSinifSecimi.Items.AddRange(new object[] { "Savaşçı", "Büyücü", "Okçu", "Suikastçi" });
            cmbSinifSecimi.SelectedIndex = 0;

            btnBaslat = new Button
            {
                Text = "* YENİ SAVAŞ",
                Location = new Point(295, 14),
                Size = new Size(145, 34),
                BackColor = Color.Black,
                ForeColor = Color.Yellow,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Consolas", 10.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnBaslat.FlatAppearance.BorderColor = Color.Yellow;
            btnBaslat.FlatAppearance.BorderSize = 2;
            btnBaslat.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 40, 0);
            btnBaslat.Click += (s, e) => OyunuBaslat(cmbSinifSecimi.SelectedItem?.ToString() ?? "Savaşçı");

            btnOzellikler = new Button
            {
                Text = "* ÖZELLİKLER",
                Location = new Point(450, 14),
                Size = new Size(145, 34),
                BackColor = Color.Black,
                ForeColor = Color.Cyan,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Consolas", 10.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnOzellikler.FlatAppearance.BorderColor = Color.Cyan;
            btnOzellikler.FlatAppearance.BorderSize = 2;
            btnOzellikler.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 35, 45);
            btnOzellikler.Click += (s, e) => OzelliklerPenceresiAc();

            lblDurum = new Label
            {
                Text = "* Savaş Başladı!",
                ForeColor = Color.White,
                Location = new Point(602, 20),
                Size = new Size(278, 26),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Consolas", 10F, FontStyle.Bold)
            };

            // 2. Orta Alan: Undertale Tarzı Siyah/Beyaz Çerçeveli Savaş Arenası
            pbArena = new PictureBox
            {
                Location = new Point(20, 65),
                Size = new Size(860, 330),
                BackColor = Color.Black,
                BorderStyle = BorderStyle.None
            };
            pbArena.Paint += PbArena_Paint;

            // 3. Alt Sol: Undertale Tarzı Aksiyon Butonları (Saldır / Kalkan / İksir)
            btnSaldir = new Button
            {
                Text = "♥ SALDIR!",
                Location = new Point(20, 430),
                Size = new Size(240, 62),
                BackColor = Color.Black,
                ForeColor = Color.FromArgb(255, 127, 39),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Consolas", 16F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSaldir.FlatAppearance.BorderColor = Color.FromArgb(255, 127, 39);
            btnSaldir.FlatAppearance.BorderSize = 3;
            btnSaldir.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 20, 0);
            btnSaldir.Click += BtnSaldir_Click;

            btnKalkan = new Button
            {
                Text = "🛡 KALKAN (2)",
                Location = new Point(20, 502),
                Size = new Size(116, 46),
                BackColor = Color.Black,
                ForeColor = Color.Cyan,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Consolas", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKalkan.FlatAppearance.BorderColor = Color.Cyan;
            btnKalkan.FlatAppearance.BorderSize = 2;
            btnKalkan.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 35, 45);
            btnKalkan.Click += BtnKalkan_Click;

            btnIksir = new Button
            {
                Text = "🧪 İKSİR (2)",
                Location = new Point(144, 502),
                Size = new Size(116, 46),
                BackColor = Color.Black,
                ForeColor = Color.LimeGreen,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Consolas", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnIksir.FlatAppearance.BorderColor = Color.LimeGreen;
            btnIksir.FlatAppearance.BorderSize = 2;
            btnIksir.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 40, 15);
            btnIksir.Click += BtnIksir_Click;

            // 4. Alt Sağ: Undertale Diyalog Kutusu Tarzında Savaş Günlüğü
            Label lblGunluk = new Label
            {
                Text = "* SAVAŞ GÜNLÜĞÜ",
                ForeColor = Color.White,
                Location = new Point(280, 408),
                AutoSize = true,
                Font = new Font("Consolas", 10.5F, FontStyle.Bold)
            };

            Panel pnlGunlukCerceve = new Panel
            {
                Location = new Point(280, 430),
                Size = new Size(600, 165),
                BackColor = Color.White,
                Padding = new Padding(3)
            };

            lstSavasGunlugu = new ListBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Black,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = new Font("Consolas", 10F, FontStyle.Bold)
            };
            pnlGunlukCerceve.Controls.Add(lstSavasGunlugu);

            // Animasyon zamanlayıcısı (Saniyede ~25 kare)
            animasyonTimer = new System.Windows.Forms.Timer { Interval = 40 };
            animasyonTimer.Tick += AnimasyonTimer_Tick;

            // Kontrolleri forma ekle
            this.Controls.AddRange(new Control[]
            {
                lblSec, cmbSinifSecimi, btnBaslat, btnOzellikler, lblDurum,
                pbArena, btnSaldir, btnKalkan, btnIksir, lblGunluk, pnlGunlukCerceve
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
                "Büyücü"    => new Buyucu("Sen (Büyücü)"),
                "Okçu"      => new Okcu("Sen (Okçu)"),
                "Suikastçi" => new Suikastci("Sen (Suikastçi)"),
                _           => new Savasci("Sen (Savaşçı)")
            };

            // Rakip için rastgele bir sınıf seç
            string[] siniflar = { "Savaşçı", "Büyücü", "Okçu", "Suikastçi" };
            string rakipSinif = siniflar[new Random().Next(siniflar.Length)];
            rakip = rakipSinif switch
            {
                "Büyücü"    => new Buyucu("Rakip Büyücü"),
                "Okçu"      => new Okcu("Rakip Okçu"),
                "Suikastçi" => new Suikastci("Rakip Suikastçi"),
                _           => new Savasci("Rakip Savaşçı")
            };

            kalkanHakki = 2;
            iksirHakki = 2;
            BuffButonlariniGuncelle();

            lstSavasGunlugu.Items.Clear();
            GunlugeEkle($"* Yeni savaş başladı! {oyuncu.Ad} vs {rakip.Ad}");
            lblDurum.Text = "* Sıra sende! Bir hamle seç.";
            lblDurum.ForeColor = Color.Yellow;
            btnSaldir.Enabled = true;
            efektAdimi = 0;
            olumAnimasyonuAktif = false;
            olumAdimi = 0;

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
            buffEfektiMi = false;
            sonHasarYazisi = $"-{oyuncuHasari} HP";
            sonEfektRengi = Color.Red;
            efektAdimi = 1;
            animasyonTimer.Start();

            // Rakip öldü mü kontrol et
            if (!rakip.HayattaMi)
            {
                OyunuBitir(kazandiMi: true);
                return;
            }

            RakipSaldirsin();
        }

        private void BtnKalkan_Click(object? sender, EventArgs e)
        {
            if (oyuncu == null || rakip == null || !oyuncu.HayattaMi || !rakip.HayattaMi || kalkanHakki <= 0)
                return;

            kalkanHakki--;
            oyuncu.KalkanEkle(20);
            BuffButonlariniGuncelle();
            GunlugeEkle($"* [KALKAN] {oyuncu.Ad} +20 Kalkan kazandı! (Kalkan: {oyuncu.Kalkan}). Sıra hâlâ sende!");

            oyuncuSaldiriyor = true;
            buffEfektiMi = true;
            sonHasarYazisi = "+20 KALKAN";
            sonEfektRengi = Color.Cyan;
            efektAdimi = 1;
            animasyonTimer.Start();

            pbArena.Invalidate();
        }

        private void BtnIksir_Click(object? sender, EventArgs e)
        {
            if (oyuncu == null || rakip == null || !oyuncu.HayattaMi || !rakip.HayattaMi || iksirHakki <= 0)
                return;

            if (oyuncu.Can >= oyuncu.MaksimumCan)
            {
                GunlugeEkle("* Canın zaten tam! İksir harcanmadı.");
                return;
            }

            iksirHakki--;
            int yenilenen = oyuncu.IksirIc(30);
            BuffButonlariniGuncelle();
            GunlugeEkle($"* [İKSİR] {oyuncu.Ad} iksir içti -> +{yenilenen} HP (Can: {oyuncu.Can}). Sıra hâlâ sende!");

            oyuncuSaldiriyor = true;
            buffEfektiMi = true;
            sonHasarYazisi = $"+{yenilenen} HP";
            sonEfektRengi = Color.LimeGreen;
            efektAdimi = 1;
            animasyonTimer.Start();

            pbArena.Invalidate();
        }

        private void RakipSaldirsin()
        {
            if (oyuncu == null || rakip == null || !rakip.HayattaMi) return;

            int rakipHasari = rakip.Saldir(oyuncu);
            GunlugeEkle($"* [RAKİP] {rakip.SinifAdi} saldırısı -> {oyuncu.Ad} -{rakipHasari} (Can: {oyuncu.Can}, Kalkan: {oyuncu.Kalkan})");

            if (!oyuncu.HayattaMi)
            {
                OyunuBitir(kazandiMi: false);
            }

            pbArena.Invalidate();
        }

        private void BuffButonlariniGuncelle()
        {
            btnKalkan.Text = $"🛡 KALKAN ({kalkanHakki})";
            btnKalkan.Enabled = kalkanHakki > 0 && (oyuncu?.HayattaMi ?? false) && (rakip?.HayattaMi ?? false);

            btnIksir.Text = $"🧪 İKSİR ({iksirHakki})";
            btnIksir.Enabled = iksirHakki > 0 && (oyuncu?.HayattaMi ?? false) && (rakip?.HayattaMi ?? false);
        }

        private void OyunuBitir(bool kazandiMi)
        {
            btnSaldir.Enabled = false;
            btnKalkan.Enabled = false;
            btnIksir.Enabled = false;

            olumAnimasyonuAktif = true;
            olumAdimi = 1;
            animasyonTimer.Start();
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

        /// <summary>
        /// Tüm karakter sınıflarının can, güç ve özel yeteneklerini gösteren Undertale tarzı pencere açar.
        /// </summary>
        private void OzelliklerPenceresiAc()
        {
            using Form pencere = new Form
            {
                Text = "Karakter Özellikleri",
                Size = new Size(640, 470),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.Black,
                ForeColor = Color.White,
                Font = new Font("Consolas", 10F, FontStyle.Bold)
            };

            Label baslik = new Label
            {
                Text = "♥ KARAKTER ÖZELLİKLERİ",
                ForeColor = Color.Yellow,
                Font = new Font("Consolas", 14F, FontStyle.Bold),
                Location = new Point(20, 16),
                AutoSize = true
            };
            pencere.Controls.Add(baslik);

            (string Ad, Color Renk, string Stats, string Aciklama)[] sinifBilgileri =
            {
                ("SAVAŞÇI",   Color.Crimson,      "HP: 140 | Güç: 22 | Hasar: 22-30", "En dayanıklı sınıf. Dengeli ve istikrarlı yakın dövüş hasarı."),
                ("BÜYÜCÜ",    Color.MediumPurple, "HP:  95 | Güç: 28 | Hasar: 28-38", "Düşük can ama en yüksek ve istikrarlı büyü hasarı."),
                ("OKÇU",      Color.LimeGreen,    "HP: 110 | Güç: 18 | Hasar: 18-25", "%30 şansla 2x kritik ok vuruşu (36-50 hasar)."),
                ("SUİKASTÇI", Color.Cyan,         "HP: 100 | Güç: 24 | Hasar: 24-30", "%25 şansla 1.75x kritik hançer darbesi (42-52 hasar).")
            };

            int y = 58;
            foreach (var s in sinifBilgileri)
            {
                Panel cerceve = new Panel
                {
                    Location = new Point(20, y),
                    Size = new Size(584, 72),
                    BackColor = s.Renk,
                    Padding = new Padding(2)
                };

                Panel ic = new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = Color.Black
                };

                ic.Controls.Add(new Label
                {
                    Text = $"* {s.Ad}   —   {s.Stats}",
                    ForeColor = s.Renk,
                    Location = new Point(10, 10),
                    AutoSize = true,
                    Font = new Font("Consolas", 10.5F, FontStyle.Bold)
                });
                ic.Controls.Add(new Label
                {
                    Text = s.Aciklama,
                    ForeColor = Color.White,
                    Location = new Point(12, 36),
                    AutoSize = true,
                    Font = new Font("Consolas", 9.5F, FontStyle.Regular)
                });

                cerceve.Controls.Add(ic);
                pencere.Controls.Add(cerceve);
                y += 82;
            }

            Button btnKapat = new Button
            {
                Text = "* KAPAT",
                Location = new Point(240, 390),
                Size = new Size(140, 34),
                BackColor = Color.Black,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnKapat.FlatAppearance.BorderColor = Color.White;
            btnKapat.FlatAppearance.BorderSize = 2;
            btnKapat.Click += (s, e) => pencere.Close();
            pencere.Controls.Add(btnKapat);

            pencere.ShowDialog(this);
        }

        private void AnimasyonTimer_Tick(object? sender, EventArgs e)
        {
            if (efektAdimi > 0)
            {
                efektAdimi++;
                if (efektAdimi > 12)
                {
                    efektAdimi = 0;
                }
            }

            if (olumAnimasyonuAktif)
            {
                olumAdimi++;
                if (olumAdimi > 20)
                {
                    olumAdimi = 21; // Karakter tamamen kaybolsun
                    olumAnimasyonuAktif = false;
                }
            }

            if (efektAdimi == 0 && !olumAnimasyonuAktif)
            {
                animasyonTimer.Stop();
            }

            pbArena.Invalidate(); // Her karede arenayı yeniden çiz
        }

        // =====================================================================
        // GRAFİK ÇİZİM BÖLÜMÜ (Gelişmiş Undertale Tarzı GDI+)
        // =====================================================================
        private void PbArena_Paint(object? sender, PaintEventArgs e)
        {
            if (oyuncu == null || rakip == null) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None; // Keskin retro piksel görünümü

            // Darbe anında hafif ekran sarsıntısı (screen shake)
            int sarsintiX = 0;
            int sarsintiY = 0;
            if (efektAdimi > 0 && !buffEfektiMi && efektAdimi <= 6)
            {
                sarsintiX = (efektAdimi % 2 == 0) ? 5 : -5;
                sarsintiY = (efektAdimi % 3 == 0) ? 3 : -2;
            }
            g.TranslateTransform(sarsintiX, sarsintiY);

            // Undertale Savaş Kutusu (Kalın beyaz çerçeve)
            using (Pen kutuKalemi = new Pen(Color.White, 4))
            {
                g.DrawRectangle(kutuKalemi, 4, 4, pbArena.Width - 8, pbArena.Height - 8);
            }

            // İnce zemin çizgisi ve dekoratif köşe çizgileri
            using (Pen zeminKalemi = new Pen(Color.White, 2))
            {
                g.DrawLine(zeminKalemi, 30, 272, pbArena.Width - 30, 272);
            }
            using (Pen izKalemi = new Pen(Color.FromArgb(40, 40, 40), 1))
            {
                for (int gx = 60; gx < pbArena.Width - 40; gx += 60)
                {
                    g.DrawLine(izKalemi, gx, 272, gx - 20, 315);
                }
            }

            // Saldırı anında ileri atılma (lunge) ve geri savrulma (knockback)
            int oyuncuOffsetX = 0;
            int rakipOffsetX = 0;
            if (efektAdimi > 0 && !buffEfektiMi)
            {
                int lunge = efektAdimi <= 6 ? efektAdimi * 7 : (12 - efektAdimi) * 7;
                if (oyuncuSaldiriyor)
                {
                    oyuncuOffsetX = lunge;
                    if (efektAdimi >= 5 && efektAdimi <= 9) rakipOffsetX = 12;
                }
                else
                {
                    rakipOffsetX = -lunge;
                    if (efektAdimi >= 5 && efektAdimi <= 9) oyuncuOffsetX = -12;
                }
            }

            // Sol tarafa Oyuncuyu, sağ tarafa Rakibi çiz
            KarakterCiz(g, oyuncu, x: 160 + oyuncuOffsetX, y: 150, solaBaksin: false);
            KarakterCiz(g, rakip, x: 640 + rakipOffsetX, y: 150, solaBaksin: true);

            // Saldırı veya Buff efekti animasyonu
            if (efektAdimi > 0)
            {
                if (buffEfektiMi)
                {
                    // Kalkan / İksir yükselen parçacık ve yazı efekti
                    using (Pen auraKalemi = new Pen(sonEfektRengi, 3))
                    {
                        int genis = 70 + efektAdimi * 3;
                        g.DrawRectangle(auraKalemi, 150 - efektAdimi, 130 - efektAdimi, genis, 145);
                    }
                    using (Font buffFont = new Font("Consolas", 15F, FontStyle.Bold))
                    using (SolidBrush yaziFirca = new SolidBrush(sonEfektRengi))
                    {
                        g.DrawString(sonHasarYazisi, buffFont, yaziFirca, 120, 85 - efektAdimi * 3);
                    }
                }
                else
                {
                    int baslangicX = oyuncuSaldiriyor ? 230 : 620;
                    int bitisX = oyuncuSaldiriyor ? 620 : 230;
                    int mevcutX = baslangicX + (bitisX - baslangicX) * efektAdimi / 12;
                    Karakter saldiran = oyuncuSaldiriyor ? oyuncu : rakip;

                    if (saldiran is Buyucu)
                    {
                        // Büyücü: parlayan mor/cyan ateş topu
                        using (SolidBrush dis = new SolidBrush(Color.MediumPurple))
                        using (SolidBrush ic = new SolidBrush(Color.Cyan))
                        {
                            g.FillRectangle(dis, mevcutX - 16, 178, 32, 32);
                            g.FillRectangle(ic, mevcutX - 8, 186, 16, 16);
                        }
                    }
                    else if (saldiran is Okcu)
                    {
                        // Okçu: hızlı ok izi
                        using (Pen okKalemi = new Pen(Color.LimeGreen, 4))
                        {
                            g.DrawLine(okKalemi, mevcutX - 24, 192, mevcutX + 20, 192);
                        }
                        g.FillRectangle(Brushes.White, mevcutX + 18, 188, 8, 8);
                    }
                    else if (saldiran is Suikastci)
                    {
                        // Suikastçi: çapraz X hançer kesişi
                        using (Pen xKalemi = new Pen(Color.Cyan, 4))
                        {
                            g.DrawLine(xKalemi, bitisX - 24, 165, bitisX + 24, 215);
                            g.DrawLine(xKalemi, bitisX + 24, 165, bitisX - 24, 215);
                        }
                    }
                    else
                    {
                        // Savaşçı: güçlü beyaz/sarı kılıç kesişi
                        using (Pen kesikKalemi = new Pen(Color.Yellow, 6))
                        {
                            g.DrawLine(kesikKalemi, bitisX - 30, 150, bitisX + 30, 225);
                        }
                    }

                    // Hedefin üstünde retro kırmızı hasar yazısı
                    using (Font hasarFont = new Font("Consolas", 18F, FontStyle.Bold))
                    using (SolidBrush yaziFirca = new SolidBrush(sonEfektRengi))
                    {
                        g.DrawString(sonHasarYazisi, hasarFont, yaziFirca, bitisX - 45, 95 - efektAdimi * 3);
                    }
                }
            }
        }

        /// <summary>
        /// Verilen karakteri Undertale tarzı sarı/kırmızı can barı, aktif kalkan aurası ve detaylı sınıf çizimiyle gösterir.
        /// </summary>
        private void KarakterCiz(Graphics g, Karakter k, int x, int y, bool solaBaksin)
        {
            // Karakter yenildiyse: önce toz olarak dağılma animasyonu oynat, sonra tamamen gizle
            if (!k.HayattaMi)
            {
                if (olumAdimi >= 21) return; // Tamamen kayboldu

                if (olumAdimi > 0)
                {
                    int alpha = Math.Max(0, 255 - (olumAdimi * 12));
                    using (SolidBrush tozFirca = new SolidBrush(Color.FromArgb(alpha, Color.White)))
                    using (SolidBrush renkToz = new SolidBrush(Color.FromArgb(alpha, k.TemaRengi)))
                    {
                        for (int i = 0; i < 18; i++)
                        {
                            int px = x + ((i * 19) % 52) + ((i % 2 == 0 ? 1 : -1) * olumAdimi);
                            int py = y + ((i * 23) % 110) - (olumAdimi * 3);
                            int boyut = Math.Max(2, 8 - (olumAdimi / 3));
                            g.FillRectangle(i % 2 == 0 ? tozFirca : renkToz, px, py, boyut, boyut);
                        }
                    }

                    using (Font f = new Font("Consolas", 10F, FontStyle.Bold))
                    using (SolidBrush yaziFirca = new SolidBrush(Color.FromArgb(alpha, Color.White)))
                    {
                        g.DrawString("* TOZ OLDU...", f, yaziFirca, x - 18, y - 35 - olumAdimi);
                    }
                    return;
                }
            }

            Color anaRenk = k.HayattaMi ? k.TemaRengi : Color.DimGray;

            // 1. Undertale Tarzı Can Barı ve Kalkan Göstergesi
            int barGenislik = 150;
            int barYukseklik = 18;
            int barX = x - barGenislik / 2 + 25;
            int barY = y - 62;

            g.FillRectangle(Brushes.Red, barX, barY, barGenislik, barYukseklik);
            double oran = (double)k.Can / k.MaksimumCan;
            using (SolidBrush canFirca = new SolidBrush(Color.Yellow))
            {
                g.FillRectangle(canFirca, barX, barY, (int)(barGenislik * oran), barYukseklik);
            }
            using (Pen barCerceve = new Pen(Color.White, 2))
            {
                g.DrawRectangle(barCerceve, barX, barY, barGenislik, barYukseklik);
            }

            using (Font f = new Font("Consolas", 9.5F, FontStyle.Bold))
            {
                g.DrawString($"{k.Ad}", f, Brushes.White, barX, barY - 38);
                string hpMetni = k.Kalkan > 0
                    ? $"HP {k.Can}/{k.MaksimumCan}  🛡{k.Kalkan}"
                    : $"HP {k.Can}/{k.MaksimumCan}";
                g.DrawString(hpMetni, f, k.Kalkan > 0 ? Brushes.Cyan : Brushes.Yellow, barX, barY - 20);
            }

            // Aktif Kalkan Aurası
            if (k.Kalkan > 0 && k.HayattaMi)
            {
                using (Pen kalkanAurası = new Pen(Color.Cyan, 3))
                {
                    g.DrawRectangle(kalkanAurası, x - 14, y - 22, 80, 148);
                }
            }

            // 2. Zemin gölgesi
            g.FillRectangle(new SolidBrush(Color.FromArgb(35, 35, 35)), x - 6, y + 116, 62, 6);

            // 3. Karakter Gövdesi, Bacaklar ve Kafa (detaylı retro sprite)
            int yon = solaBaksin ? -1 : 1;
            int silahX = solaBaksin ? x - 14 : x + 56;

            using (SolidBrush govdeFirca = new SolidBrush(anaRenk))
            using (Pen konturKalemi = new Pen(Color.White, 2))
            {
                // Bacaklar / Çizmeler
                g.FillRectangle(Brushes.DarkSlateGray, x + 6, y + 100, 14, 20);
                g.DrawRectangle(konturKalemi, x + 6, y + 100, 14, 20);
                g.FillRectangle(Brushes.DarkSlateGray, x + 30, y + 100, 14, 20);
                g.DrawRectangle(konturKalemi, x + 30, y + 100, 14, 20);

                // Gövde
                g.FillRectangle(govdeFirca, x, y + 28, 50, 72);
                g.DrawRectangle(konturKalemi, x, y + 28, 50, 72);

                // Kemer detayı
                g.FillRectangle(Brushes.Black, x + 2, y + 72, 46, 8);
                g.FillRectangle(Brushes.Gold, x + 20, y + 72, 10, 8);

                // Kafa
                g.FillRectangle(Brushes.White, x + 7, y - 12, 36, 36);
                g.DrawRectangle(konturKalemi, x + 7, y - 12, 36, 36);

                // Gözler
                int gozOffset = solaBaksin ? 12 : 22;
                g.FillRectangle(Color.Black == anaRenk ? Brushes.White : Brushes.Black, x + gozOffset, y + 2, 6, 8);
                g.FillRectangle(Color.Black == anaRenk ? Brushes.White : Brushes.Black, x + gozOffset + 10, y + 2, 6, 8);
            }

            // 4. Sınıfa Özel Detaylı Aksesuarlar ve Silahlar
            if (k is Savasci)
            {
                // Miğfer ve sorguç
                g.FillRectangle(Brushes.Silver, x + 5, y - 18, 40, 10);
                g.FillRectangle(Brushes.Crimson, x + 20, y - 28, 10, 10);
                // Geniş Kılıç
                using (Pen kilicKalemi = new Pen(Color.White, 6))
                {
                    g.DrawLine(kilicKalemi, silahX, y + 66, silahX + (28 * yon), y + 4);
                }
                g.FillRectangle(Brushes.Gold, silahX - 6, y + 62, 14, 6);
            }
            else if (k is Buyucu)
            {
                // Büyücü Şapkası
                Point[] sapka = {
                    new Point(x, y - 12),
                    new Point(x + 50, y - 12),
                    new Point(x + 25, y - 48)
                };
                g.FillPolygon(Brushes.DarkViolet, sapka);
                g.DrawPolygon(Pens.White, sapka);

                // Büyücü Asası ve Parlayan Küre
                using (Pen asaKalemi = new Pen(Color.White, 4))
                {
                    g.DrawLine(asaKalemi, silahX, y + 106, silahX, y + 12);
                }
                g.FillRectangle(Brushes.MediumPurple, silahX - 9, y + 2, 18, 18);
                g.FillRectangle(Brushes.Cyan, silahX - 5, y + 6, 10, 10);
            }
            else if (k is Okcu)
            {
                // Kapüşon / Pelerin
                g.FillRectangle(Brushes.DarkGreen, x + 4, y - 18, 42, 12);
                // Sırtında Ok Kılıfı
                int sadakX = solaBaksin ? x + 48 : x - 8;
                g.FillRectangle(Brushes.SaddleBrown, sadakX, y + 26, 8, 36);
                // Okçu Yayı ve Gerilmiş İp
                using (Pen yayKalemi = new Pen(Color.White, 4))
                {
                    g.DrawArc(yayKalemi, silahX - 10, y + 18, 25, 64, solaBaksin ? 90 : -90, 180);
                }
                g.DrawLine(Pens.LightGray, silahX + 2, y + 18, silahX + 2, y + 82);
            }
            else if (k is Suikastci)
            {
                // Koyu Kapüşon ve Atkı
                g.FillRectangle(Brushes.DarkSlateGray, x + 4, y - 18, 42, 14);
                g.FillRectangle(Brushes.Cyan, x + 6, y + 24, 38, 8);
                // Çift Parlayan Hançer
                using (Pen hancerKalemi = new Pen(Color.Cyan, 4))
                {
                    g.DrawLine(hancerKalemi, silahX, y + 54, silahX + (22 * yon), y + 30);
                    g.DrawLine(hancerKalemi, silahX, y + 72, silahX + (20 * yon), y + 90);
                }
            }
        }
    }
}
