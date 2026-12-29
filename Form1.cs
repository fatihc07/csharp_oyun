using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Media;
using System.Windows.Forms;

namespace SavasciOyunu
{
    public class Form1 : Form
    {
        // --- OYUN NESNELERİ ---
        private Karakter? oyuncu;
        private Karakter? rakip;
        private readonly Random rastgele = new Random();

        // --- İLERLEME, EKONOMİ, KOMBO VE BAŞARIMLAR ---
        private int altin = 40;
        private int galibiyetSayisi = 0;
        private int maglubiyetSayisi = 0;
        private int galibiyetSerisi = 0;
        private int kritikSayisi = 0;
        private int bossGalibiyeti = 0;
        private int kombo = 0;
        private int turSayisi = 1;
        private int dalgaNo = 1;
        private bool islemDevamEdiyor = false;
        private bool koyuTema = true;
        private bool sesAcik = true;

        private readonly List<string> alinanYadigarlar = new List<string>();
        private readonly HashSet<string> acilanBasarimlar = new HashSet<string>();

        // --- ARAYÜZ BİLEŞENLERİ ---
        private ComboBox cmbSinifSecimi = null!;
        private ComboBox cmbMod = null!;
        private ComboBox cmbZorluk = null!;
        private Button btnBaslat = null!;
        private Button btnBasarimlar = null!;
        private Button btnTema = null!;
        private Button btnSes = null!;

        private Button btnSaldir = null!;
        private Button btnOzelYetenek = null!;
        private Button btnUlti = null!;
        private Button btnSavun = null!;
        private Button btnCanIksiri = null!;
        private Button btnManaIksiri = null!;
        private Button btnSonrakiDalga = null!;

        private GroupBox grpMarket = null!;
        private Button btnAlCanIksiri = null!;
        private Button btnAlManaIksiri = null!;
        private Button btnAlSilah = null!;
        private Button btnAlZirh = null!;

        private DoubleBufferedPanel pnlArena = null!;
        private ListBox lstSavasGunlugu = null!;
        private Label lblDurum = null!;
        private Label lblSkor = null!;
        private Label lblAltin = null!;
        private Label lblYadigarlar = null!;
        private Label lblSec = null!;
        private Label lblMod = null!;
        private Label lblZorluk = null!;
        private Label lblGunluk = null!;

        // --- ANİMASYON ---
        private System.Windows.Forms.Timer animasyonTimer = null!;
        private System.Windows.Forms.Timer rakipGecikmeTimer = null!;
        private int efektAdimi = 0;
        private bool oyuncuSaldiriyor = true;
        private bool ozelEfektAktif = false;
        private bool ultiEfektAktif = false;
        private string sonHasarYazisi = "";
        private Color sonHasarRengi = Color.Yellow;
        private Color efektRengi = Color.OrangeRed;

        public Form1()
        {
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
            FormuHazirla();
            TemayiUygula();
            YeniOyunBaslat();
        }

        private void FormuHazirla()
        {
            this.Text = "C# OOP Savaşçı Arenası";
            this.Size = new Size(1080, 760);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            // 1. Üst Çubuk
            lblSec = new Label { Text = "Sınıf:", Location = new Point(20, 17), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            cmbSinifSecimi = new ComboBox { Location = new Point(62, 14), Width = 115, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSinifSecimi.Items.AddRange(new object[] { "Savaşçı", "Büyücü", "Okçu", "Suikastçı", "Paladin", "Nekromanser" });
            cmbSinifSecimi.SelectedIndex = 0;

            lblMod = new Label { Text = "Mod:", Location = new Point(185, 17), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            cmbMod = new ComboBox { Location = new Point(225, 14), Width = 128, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbMod.Items.AddRange(new object[] { "Turnuva (Dalga)", "Tekli Düello" });
            cmbMod.SelectedIndex = 0;

            lblZorluk = new Label { Text = "Zorluk:", Location = new Point(360, 17), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            cmbZorluk = new ComboBox { Location = new Point(412, 14), Width = 84, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbZorluk.Items.AddRange(new object[] { "Kolay", "Normal", "Zor" });
            cmbZorluk.SelectedIndex = 1;

            btnBaslat = OlusturButon("Yeni Oyun", new Point(504, 12), new Size(96, 30), Color.FromArgb(52, 152, 219));
            btnBaslat.Click += (s, e) => YeniOyunBaslat();

            btnBasarimlar = OlusturButon("🏆 Başarımlar", new Point(606, 12), new Size(106, 30), Color.FromArgb(183, 149, 11));
            btnBasarimlar.Click += (s, e) => BasarimlariGoster();

            btnTema = new Button { Text = "☀ Açık", Location = new Point(718, 12), Size = new Size(76, 30), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnTema.FlatAppearance.BorderSize = 1;
            btnTema.Click += (s, e) => { koyuTema = !koyuTema; TemayiUygula(); };

            btnSes = new Button { Text = "🔊 Ses", Location = new Point(800, 12), Size = new Size(72, 30), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnSes.FlatAppearance.BorderSize = 1;
            btnSes.Click += (s, e) => { sesAcik = !sesAcik; btnSes.Text = sesAcik ? "🔊 Ses" : "🔇 Sessiz"; };

            lblAltin = new Label
            {
                Text = "💰 40 Altın",
                Location = new Point(880, 16),
                Size = new Size(165, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold)
            };

            // 2. Durum ve Skor Satırı
            lblDurum = new Label
            {
                Text = "Savaş Başladı!",
                Location = new Point(20, 50),
                Size = new Size(650, 24),
                ForeColor = Color.Gold,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            lblSkor = new Label
            {
                Text = "Galibiyet: 0 | Mağlubiyet: 0 | Seri: 0",
                Location = new Point(680, 50),
                Size = new Size(365, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            // 3. Orta Alan: GDI+ Arena
            pnlArena = new DoubleBufferedPanel
            {
                Location = new Point(20, 80),
                Size = new Size(1025, 345),
                BorderStyle = BorderStyle.FixedSingle
            };
            pnlArena.Paint += PnlArena_Paint;

            // 4. Alt Sol: 6 Aksiyon Butonu (3x2) + Sonraki Dalga
            btnSaldir = OlusturButon("⚔ [1] SALDIR", new Point(20, 438), new Size(160, 52), Color.FromArgb(220, 53, 69));
            btnSaldir.Click += (s, e) => OyuncuHamlesiYap("saldir");

            btnOzelYetenek = OlusturButon("✨ [2] ÖZEL", new Point(186, 438), new Size(168, 52), Color.FromArgb(142, 68, 173));
            btnOzelYetenek.Click += (s, e) => OyuncuHamlesiYap("ozel");

            btnSavun = OlusturButon("🛡 [3] SAVUN (+22 MP)", new Point(20, 496), new Size(160, 48), Color.FromArgb(41, 128, 185));
            btnSavun.Click += (s, e) => OyuncuHamlesiYap("savun");

            btnCanIksiri = OlusturButon("🧪 [4] CAN (2)", new Point(186, 496), new Size(168, 48), Color.FromArgb(39, 174, 96));
            btnCanIksiri.Click += (s, e) => OyuncuHamlesiYap("caniksir");

            btnManaIksiri = OlusturButon("🔮 [5] MANA (1)", new Point(20, 550), new Size(160, 46), Color.FromArgb(22, 160, 133));
            btnManaIksiri.Click += (s, e) => OyuncuHamlesiYap("manaiksir");

            btnUlti = OlusturButon("⚡ [6] ULTİ (%0)", new Point(186, 550), new Size(168, 46), Color.FromArgb(230, 126, 34));
            btnUlti.Click += (s, e) => OyuncuHamlesiYap("ulti");

            btnSonrakiDalga = OlusturButon("▶ SONRAKİ DALGAYA GEÇ", new Point(20, 604), new Size(334, 42), Color.FromArgb(211, 84, 0));
            btnSonrakiDalga.Visible = false;
            btnSonrakiDalga.Click += (s, e) => SonrakiDalgayaGec();

            // 5. Alt Orta: Arena Marketi
            grpMarket = new GroupBox
            {
                Text = "Arena Marketi (Altın ile Geliştir)",
                Location = new Point(368, 434),
                Size = new Size(235, 180),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            btnAlCanIksiri = OlusturButon("+1 Can İksiri (30 Altın)", new Point(12, 24), new Size(210, 32), Color.FromArgb(46, 125, 50));
            btnAlCanIksiri.Click += (s, e) => MarketSatinAl("can", 30);

            btnAlManaIksiri = OlusturButon("+1 Mana İksiri (25 Altın)", new Point(12, 62), new Size(210, 32), Color.FromArgb(0, 131, 143));
            btnAlManaIksiri.Click += (s, e) => MarketSatinAl("mana", 25);

            btnAlSilah = OlusturButon("Silah Bileme +4 Güç (50 Altın)", new Point(12, 100), new Size(210, 32), Color.FromArgb(192, 57, 43));
            btnAlSilah.Click += (s, e) => MarketSatinAl("silah", 50);

            btnAlZirh = OlusturButon("Zırh +20 HP/+1 Zırh (50 Altın)", new Point(12, 138), new Size(210, 32), Color.FromArgb(52, 73, 94));
            btnAlZirh.Click += (s, e) => MarketSatinAl("zirh", 50);

            grpMarket.Controls.AddRange(new Control[] { btnAlCanIksiri, btnAlManaIksiri, btnAlSilah, btnAlZirh });

            lblYadigarlar = new Label
            {
                Text = "Aktif Yadigarlar: Henüz yok (Turnuvada dalga geçtikçe seçilir)",
                Location = new Point(368, 620),
                Size = new Size(235, 80),
                ForeColor = Color.MediumAquamarine,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular)
            };

            // 6. Alt Sağ: Savaş Günlüğü
            lblGunluk = new Label { Text = "Savaş Günlüğü:", Location = new Point(618, 434), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            lstSavasGunlugu = new ListBox
            {
                Location = new Point(618, 456),
                Size = new Size(427, 240),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 8.8F)
            };

            Label lblKisayol = new Label
            {
                Text = "Kısayollar: [1] Saldır  [2] Özel  [3] Savun  [4] Can  [5] Mana  [6] Ulti  •  Her 3. dalgada BOSS gelir!",
                Location = new Point(20, 655),
                Size = new Size(340, 45),
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8.2F, FontStyle.Italic)
            };

            animasyonTimer = new System.Windows.Forms.Timer { Interval = 35 };
            animasyonTimer.Tick += AnimasyonTimer_Tick;

            rakipGecikmeTimer = new System.Windows.Forms.Timer { Interval = 520 };
            rakipGecikmeTimer.Tick += RakipGecikmeTimer_Tick;

            this.Controls.AddRange(new Control[]
            {
                lblSec, cmbSinifSecimi, lblMod, cmbMod, lblZorluk, cmbZorluk, btnBaslat, btnBasarimlar, btnTema, btnSes, lblAltin,
                lblDurum, lblSkor, pnlArena,
                btnSaldir, btnOzelYetenek, btnSavun, btnCanIksiri, btnManaIksiri, btnUlti, btnSonrakiDalga,
                grpMarket, lblYadigarlar, lblGunluk, lstSavasGunlugu, lblKisayol
            });
        }

        private Button OlusturButon(string metin, Point konum, Size boyut, Color renk)
        {
            Button btn = new Button
            {
                Text = metin,
                Location = konum,
                Size = boyut,
                BackColor = renk,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void TemayiUygula()
        {
            Color arkaPlan = koyuTema ? Color.FromArgb(20, 22, 32) : Color.FromArgb(240, 243, 248);
            Color yaziRengi = koyuTema ? Color.WhiteSmoke : Color.FromArgb(30, 34, 48);
            Color kutuArka = koyuTema ? Color.FromArgb(38, 42, 58) : Color.White;

            this.BackColor = arkaPlan;
            lblSec.ForeColor = yaziRengi;
            lblMod.ForeColor = yaziRengi;
            lblZorluk.ForeColor = yaziRengi;
            lblGunluk.ForeColor = yaziRengi;
            grpMarket.ForeColor = yaziRengi;
            lblAltin.ForeColor = koyuTema ? Color.Gold : Color.DarkGoldenrod;
            lblSkor.ForeColor = koyuTema ? Color.LightSkyBlue : Color.RoyalBlue;
            lblYadigarlar.ForeColor = koyuTema ? Color.MediumAquamarine : Color.DarkCyan;

            foreach (ComboBox cmb in new[] { cmbSinifSecimi, cmbMod, cmbZorluk })
            {
                cmb.BackColor = kutuArka;
                cmb.ForeColor = yaziRengi;
            }

            btnTema.BackColor = kutuArka;
            btnTema.ForeColor = yaziRengi;
            btnTema.Text = koyuTema ? "☀ Açık" : "🌙 Koyu";
            btnSes.BackColor = kutuArka;
            btnSes.ForeColor = yaziRengi;

            lstSavasGunlugu.BackColor = koyuTema ? Color.FromArgb(14, 16, 24) : Color.White;
            lstSavasGunlugu.ForeColor = koyuTema ? Color.Gainsboro : Color.FromArgb(30, 34, 48);

            pnlArena.Invalidate();
        }

        private void SesCal(string tip)
        {
            if (!sesAcik) return;
            try
            {
                if (tip == "saldir") SystemSounds.Asterisk.Play();
                else if (tip == "ozel") SystemSounds.Exclamation.Play();
                else if (tip == "zafer") SystemSounds.Hand.Play();
            }
            catch { }
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (islemDevamEdiyor || oyuncu == null || rakip == null || !oyuncu.HayattaMi || !rakip.HayattaMi)
                return;

            if (e.KeyCode == Keys.D1 || e.KeyCode == Keys.NumPad1) OyuncuHamlesiYap("saldir");
            else if (e.KeyCode == Keys.D2 || e.KeyCode == Keys.NumPad2) OyuncuHamlesiYap("ozel");
            else if (e.KeyCode == Keys.D3 || e.KeyCode == Keys.NumPad3) OyuncuHamlesiYap("savun");
            else if (e.KeyCode == Keys.D4 || e.KeyCode == Keys.NumPad4) OyuncuHamlesiYap("caniksir");
            else if (e.KeyCode == Keys.D5 || e.KeyCode == Keys.NumPad5) OyuncuHamlesiYap("manaiksir");
            else if (e.KeyCode == Keys.D6 || e.KeyCode == Keys.NumPad6) OyuncuHamlesiYap("ulti");
        }

        private Karakter KarakterUret(string sinif, string ad)
        {
            return sinif switch
            {
                "Büyücü"      => new Buyucu(ad),
                "Okçu"        => new Okcu(ad),
                "Suikastçı"   => new Suikastci(ad),
                "Paladin"     => new Paladin(ad),
                "Nekromanser" => new Nekromanser(ad),
                _             => new Savasci(ad)
            };
        }

        private void YeniOyunBaslat()
        {
            animasyonTimer.Stop();
            rakipGecikmeTimer.Stop();
            islemDevamEdiyor = false;
            efektAdimi = 0;
            dalgaNo = 1;
            turSayisi = 1;
            kombo = 0;
            altin = 40;
            alinanYadigarlar.Clear();
            btnSonrakiDalga.Visible = false;

            string secilenSinif = cmbSinifSecimi.SelectedItem?.ToString() ?? "Savaşçı";
            oyuncu = KarakterUret(secilenSinif, $"Sen ({secilenSinif})");

            lstSavasGunlugu.Items.Clear();
            RakipOlustur();
            GunlugeEkle($"=== YENİ OYUN ({cmbMod.SelectedItem}) === {oyuncu.Ad} arenaya çıktı!");
            ArayuzuGuncelle();
            pnlArena.Invalidate();
        }

        private void SonrakiDalgayaGec()
        {
            if (oyuncu == null || !oyuncu.HayattaMi) return;
            dalgaNo++;
            turSayisi = 1;
            kombo = 0;
            islemDevamEdiyor = false;
            btnSonrakiDalga.Visible = false;
            oyuncu.SavasIcinHazirla();
            RakipOlustur();
            GunlugeEkle($"=== DALGA {dalgaNo} BAŞLADI! === Yeni rakip: {rakip?.Ad}");
            ArayuzuGuncelle();
            pnlArena.Invalidate();
        }

        private void RakipOlustur()
        {
            string[] siniflar = { "Savaşçı", "Büyücü", "Okçu", "Suikastçı", "Paladin", "Nekromanser" };
            string rakipSinif = siniflar[rastgele.Next(siniflar.Length)];
            bool turnuvaModu = cmbMod.SelectedIndex == 0;
            bool bossMu = turnuvaModu && (dalgaNo % 3 == 0);

            string rakipAdi = bossMu ? $"👑 BOSS {rakipSinif}" : $"Rakip ({rakipSinif})";
            rakip = KarakterUret(rakipSinif, rakipAdi);

            string zorluk = cmbZorluk.SelectedItem?.ToString() ?? "Normal";
            double canCarpan = zorluk == "Kolay" ? 0.85 : (zorluk == "Zor" ? 1.25 : 1.0);
            double gucCarpan = zorluk == "Kolay" ? 0.85 : (zorluk == "Zor" ? 1.2 : 1.0);

            if (turnuvaModu)
            {
                canCarpan += (dalgaNo - 1) * 0.14;
                gucCarpan += (dalgaNo - 1) * 0.10;
            }
            if (bossMu)
            {
                canCarpan *= 1.35;
                gucCarpan *= 1.15;
            }

            rakip.ZorlukVeDalgaUygula(canCarpan, gucCarpan, bossMu);

            string avantajNotu = "";
            if (oyuncu != null && Karakter.SinifAvantajCarpani(oyuncu.SinifAdi, rakip.SinifAdi) > 1.0)
                avantajNotu = " • [SINIF AVANTAJI +%15 HASAR!]";
            else if (oyuncu != null && Karakter.SinifAvantajCarpani(rakip.SinifAdi, oyuncu.SinifAdi) > 1.0)
                avantajNotu = " • [RAKİP AVANTAJLI!]";

            lblDurum.Text = bossMu
                ? $"⚠ Dalga {dalgaNo} BOSS SAVAŞI!{avantajNotu}"
                : $"Dalga {dalgaNo} • Tur {turSayisi} — Sıra sende!{avantajNotu}";
            lblDurum.ForeColor = bossMu ? Color.OrangeRed : Color.Gold;
        }

        private void MarketSatinAl(string urun, int fiyat)
        {
            if (oyuncu == null || !oyuncu.HayattaMi) return;
            if (altin < fiyat)
            {
                lblDurum.Text = $"Yetersiz Altın! Bu ürün için {fiyat} Altın gerekli.";
                lblDurum.ForeColor = Color.Orange;
                return;
            }

            altin -= fiyat;
            if (urun == "can") { oyuncu.CanIksiriSayisi++; GunlugeEkle($"[MARKET] +1 Can İksiri alındı (-{fiyat} Altın)."); }
            else if (urun == "mana") { oyuncu.ManaIksiriSayisi++; GunlugeEkle($"[MARKET] +1 Mana İksiri alındı (-{fiyat} Altın)."); }
            else if (urun == "silah") { oyuncu.SilahGelistir(4); GunlugeEkle($"[MARKET] Silah bilendi! Güç: {oyuncu.TemelGuc} (-{fiyat} Altın)."); }
            else if (urun == "zirh") { oyuncu.ZirhGelistir(20, 1); GunlugeEkle($"[MARKET] Zırh güçlendi! Maks HP: {oyuncu.MaksimumCan}, Zırh: {oyuncu.Zirh} (-{fiyat} Altın)."); }

            SesCal("saldir");
            ArayuzuGuncelle();
            pnlArena.Invalidate();
        }

        private void OyuncuHamlesiYap(string aksiyon)
        {
            if (islemDevamEdiyor || oyuncu == null || rakip == null || !oyuncu.HayattaMi || !rakip.HayattaMi)
                return;

            var (durumHasari, durumOzet) = oyuncu.DurumEtkileriniIsle();
            if (durumHasari > 0)
            {
                GunlugeEkle($"[DURUM] {oyuncu.Ad} etki hasarı aldı: {durumOzet}");
                if (!oyuncu.HayattaMi) { OyunuBitir(false); return; }
            }

            if (oyuncu.SersemletmeTuket())
            {
                kombo = 0;
                GunlugeEkle($"[Tur {turSayisi}] ⚡ Sersemlediğin için bu tur hamle yapamadın!");
                islemDevamEdiyor = true;
                ArayuzuGuncelle();
                rakipGecikmeTimer.Start();
                return;
            }

            if (aksiyon == "ozel" && !oyuncu.OzelYetenekKullanabilirMi)
            {
                lblDurum.Text = $"Yetersiz Mana! {oyuncu.OzelYetenekAdi} için {oyuncu.OzelYetenekManaBedeli} MP gerekli.";
                lblDurum.ForeColor = Color.Orange;
                return;
            }
            if (aksiyon == "ulti" && !oyuncu.UltiHazirMi)
            {
                lblDurum.Text = $"Ulti hazır değil! Öfke barı %100 olmalı (Şu an %{oyuncu.Ofke}).";
                lblDurum.ForeColor = Color.Orange;
                return;
            }
            if (aksiyon == "caniksir" && oyuncu.CanIksiriSayisi <= 0)
            {
                lblDurum.Text = "Can iksirin kalmadı! Marketten satın alabilirsin.";
                lblDurum.ForeColor = Color.Orange;
                return;
            }
            if (aksiyon == "manaiksir" && oyuncu.ManaIksiriSayisi <= 0)
            {
                lblDurum.Text = "Mana iksirin kalmadı! Marketten satın alabilirsin.";
                lblDurum.ForeColor = Color.Orange;
                return;
            }

            islemDevamEdiyor = true;
            ArayuzuGuncelle();

            double komboCarpani = 1.0 + Math.Min(kombo, 6) * 0.05;

            if (aksiyon == "saldir")
            {
                kombo++;
                int hasar = oyuncu.Saldir(rakip, komboCarpani);
                if (oyuncu.SonSaldiriKritikMi) kritikSayisi++;
                SesCal("saldir");
                string kritik = oyuncu.SonSaldiriKritikMi ? " (KRİTİK!)" : "";
                string komboNot = kombo >= 2 ? $" [x{kombo} KOMBO]" : "";
                GunlugeEkle(hasar == 0
                    ? $"[Tur {turSayisi}] [SEN] Rakip saldırıdan sıyrıldı! (KAÇINDI)"
                    : $"[Tur {turSayisi}] [SEN] Saldırı{kritik}{komboNot} -> -{hasar} HP (Rakip: {rakip.Can}/{rakip.MaksimumCan})");

                EfektiBaslat(true, false, false,
                    hasar == 0 ? "KAÇINDI!" : (oyuncu.SonSaldiriKritikMi ? $"KRİTİK! -{hasar}" : $"-{hasar} HP"),
                    hasar == 0 ? Color.Cyan : (oyuncu.SonSaldiriKritikMi ? Color.Gold : Color.Yellow),
                    oyuncu.TemaRengi);
            }
            else if (aksiyon == "ozel")
            {
                kombo++;
                int hasar = oyuncu.OzelYetenek(rakip, komboCarpani);
                kritikSayisi++;
                SesCal("ozel");
                GunlugeEkle(hasar == 0
                    ? $"[Tur {turSayisi}] [SEN] {oyuncu.OzelYetenekAdi} boşa gitti! (KAÇINDI)"
                    : $"[Tur {turSayisi}] [SEN] ✨ {oyuncu.OzelYetenekAdi} -> -{hasar} HP! (Rakip: {rakip.Can}/{rakip.MaksimumCan})");

                EfektiBaslat(true, true, false, hasar == 0 ? "KAÇINDI!" : $"★ -{hasar} HP!", Color.Gold, Color.Magenta);
            }
            else if (aksiyon == "ulti")
            {
                kombo += 2;
                int hasar = oyuncu.UltiKullan(rakip);
                kritikSayisi++;
                SesCal("zafer");
                GunlugeEkle($"[Tur {turSayisi}] [SEN] ⚡ ULTİ: {oyuncu.UltiAdi} -> -{hasar} HP! (Rakip: {rakip.Can}/{rakip.MaksimumCan})");
                EfektiBaslat(true, true, true, $"⚡ {oyuncu.UltiAdi}! -{hasar}", Color.OrangeRed, Color.Gold);
            }
            else if (aksiyon == "savun")
            {
                kombo = 0;
                oyuncu.SavunmayaGec();
                GunlugeEkle($"[Tur {turSayisi}] [SEN] 🛡 Savunmaya geçtin (+22 MP, +15 Öfke, sonraki hasar %50 azalır).");
                pnlArena.Invalidate();
            }
            else if (aksiyon == "caniksir")
            {
                kombo = 0;
                int iyilesme = oyuncu.CanIksiriIc();
                GunlugeEkle($"[Tur {turSayisi}] [SEN] 🧪 Can iksiri içtin (+{iyilesme} HP).");
                pnlArena.Invalidate();
            }
            else if (aksiyon == "manaiksir")
            {
                kombo = 0;
                int yenilenen = oyuncu.ManaIksiriIc();
                GunlugeEkle($"[Tur {turSayisi}] [SEN] 🔮 Mana iksiri içtin (+{yenilenen} MP).");
                pnlArena.Invalidate();
            }

            BasarimKontrolEt();

            if (!rakip.HayattaMi)
            {
                OyunuBitir(true);
                return;
            }

            lblDurum.Text = "Rakip hamlesini yapıyor...";
            lblDurum.ForeColor = Color.LightCoral;
            rakipGecikmeTimer.Start();
        }

        private void RakipGecikmeTimer_Tick(object? sender, EventArgs e)
        {
            rakipGecikmeTimer.Stop();
            if (oyuncu == null || rakip == null || !oyuncu.HayattaMi || !rakip.HayattaMi) return;

            var (durumHasari, durumOzet) = rakip.DurumEtkileriniIsle();
            if (durumHasari > 0)
            {
                GunlugeEkle($"[DURUM] {rakip.Ad} etki hasarı aldı: {durumOzet}");
                if (!rakip.HayattaMi) { OyunuBitir(true); return; }
            }

            int alinanHasar = 0;
            if (rakip.SersemletmeTuket())
            {
                GunlugeEkle($"[Tur {turSayisi}] [RAKİP] ⚡ Sersemlediği için turu kaybetti!");
            }
            else if (rakip.Can < rakip.MaksimumCan * 0.35 && rakip.CanIksiriSayisi > 0 && rastgele.Next(0, 100) < 55)
            {
                int iyilesme = rakip.CanIksiriIc();
                GunlugeEkle($"[Tur {turSayisi}] [RAKİP] 🧪 Can iksiri içti (+{iyilesme} HP).");
            }
            else if (rakip.UltiHazirMi)
            {
                alinanHasar = rakip.UltiKullan(oyuncu);
                SesCal("ozel");
                GunlugeEkle($"[Tur {turSayisi}] [RAKİP] ⚡ ULTİ: {rakip.UltiAdi} -> -{alinanHasar} HP!");
                EfektiBaslat(false, true, true, $"⚡ -{alinanHasar} HP!", Color.OrangeRed, Color.DarkOrange);
            }
            else if (rakip.OzelYetenekKullanabilirMi && rastgele.Next(0, 100) < 45)
            {
                alinanHasar = rakip.OzelYetenek(oyuncu);
                SesCal("ozel");
                GunlugeEkle(alinanHasar == 0
                    ? $"[Tur {turSayisi}] [RAKİP] {rakip.OzelYetenekAdi} saldırısından sıyrıldın!"
                    : $"[Tur {turSayisi}] [RAKİP] ✨ {rakip.OzelYetenekAdi} -> -{alinanHasar} HP!");
                EfektiBaslat(false, true, false, alinanHasar == 0 ? "KAÇINDI!" : $"★ -{alinanHasar} HP!", Color.Orange, Color.MediumVioletRed);
            }
            else if (rakip.Mana < 25 && rastgele.Next(0, 100) < 20)
            {
                rakip.SavunmayaGec();
                GunlugeEkle($"[Tur {turSayisi}] [RAKİP] 🛡 Savunma duruşuna geçti.");
            }
            else
            {
                alinanHasar = rakip.Saldir(oyuncu);
                SesCal("saldir");
                string kritik = rakip.SonSaldiriKritikMi ? " (KRİTİK!)" : "";
                GunlugeEkle(alinanHasar == 0
                    ? $"[Tur {turSayisi}] [RAKİP] Saldırısından sıyrıldın! (KAÇINDI)"
                    : $"[Tur {turSayisi}] [RAKİP] Saldırı{kritik} -> -{alinanHasar} HP (Sen: {oyuncu.Can}/{oyuncu.MaksimumCan})");
                EfektiBaslat(false, false, false, alinanHasar == 0 ? "KAÇINDI!" : $"-{alinanHasar} HP", Color.Salmon, rakip.TemaRengi);
            }

            // Dikenli Zırh Yadigarı yansıtma hasarı
            if (alinanHasar > 0 && oyuncu.DikenliZirhHasari > 0 && rakip.HayattaMi)
            {
                rakip.HasarAl(oyuncu.DikenliZirhHasari, zirhDelici: true);
                GunlugeEkle($"[YADİGAR] Dikenli Zırh rakibe -{oyuncu.DikenliZirhHasari} HP yansıttı!");
                if (!rakip.HayattaMi) { OyunuBitir(true); return; }
            }

            if (!oyuncu.HayattaMi)
            {
                OyunuBitir(false);
                return;
            }

            turSayisi++;
            islemDevamEdiyor = false;
            lblDurum.Text = $"Dalga {dalgaNo} • Tur {turSayisi} — Sıra sende!";
            lblDurum.ForeColor = Color.Gold;
            ArayuzuGuncelle();
            pnlArena.Invalidate();
        }

        private void EfektiBaslat(bool oyuncuMu, bool ozelMi, bool ultiMi, string yazi, Color yaziRengi, Color topRengi)
        {
            oyuncuSaldiriyor = oyuncuMu;
            ozelEfektAktif = ozelMi;
            ultiEfektAktif = ultiMi;
            sonHasarYazisi = yazi;
            sonHasarRengi = yaziRengi;
            efektRengi = topRengi;
            efektAdimi = 1;
            animasyonTimer.Start();
        }

        private void OyunuBitir(bool kazandiMi)
        {
            islemDevamEdiyor = true;
            if (kazandiMi && oyuncu != null && rakip != null)
            {
                SesCal("zafer");
                galibiyetSayisi++;
                galibiyetSerisi++;
                if (rakip.BossMu) bossGalibiyeti++;

                int temelAltin = rakip.BossMu ? 95 : (35 + dalgaNo * 8);
                int kazanilanAltin = (int)Math.Round(temelAltin * oyuncu.AltinCarpani);
                int kazanilanXP = rakip.BossMu ? 130 : (55 + dalgaNo * 15);
                altin += kazanilanAltin;
                bool seviyeAtladi = oyuncu.DeneyimKazan(kazanilanXP);

                GunlugeEkle($">>> ZAFER! +{kazanilanAltin} Altın, +{kazanilanXP} XP kazandın!");
                if (seviyeAtladi)
                    GunlugeEkle($">>> 🎉 SEVİYE ATLADIN! Yeni Seviye: {oyuncu.Seviye} (Can, Mana, Güç ve Zırh arttı!)");

                BasarimKontrolEt();

                if (cmbMod.SelectedIndex == 0)
                {
                    YadigarSecimiGoster(); // Hades / Slay the Spire tarzı pasif kart seçimi
                    btnSonrakiDalga.Visible = true;
                    lblDurum.Text = "ZAFER! Marketten geliştirme yapıp 'SONRAKİ DALGAYA GEÇ' butonuna bas.";
                }
                else
                {
                    lblDurum.Text = "TEBRİKLER! Düelloyu kazandın! Yeni savaş için 'Yeni Oyun'a bas.";
                }
                lblDurum.ForeColor = Color.LightGreen;
            }
            else
            {
                maglubiyetSayisi++;
                galibiyetSerisi = 0;
                kombo = 0;
                btnSonrakiDalga.Visible = false;
                lblDurum.Text = $"YENİLDİN (Dalga {dalgaNo})! Tekrar denemek için 'Yeni Oyun' butonuna bas.";
                lblDurum.ForeColor = Color.IndianRed;
                GunlugeEkle(">>> MAĞLUBİYET! Karakterin düştü.");
            }

            ArayuzuGuncelle();
            pnlArena.Invalidate();
        }

        /// <summary>
        /// Roguelike Yadigar (Pasif Güçlendirme) Seçim Penceresi (Hades / Slay the Spire tarzı).
        /// </summary>
        private void YadigarSecimiGoster()
        {
            if (oyuncu == null) return;

            var tumYadigarlar = new List<(string Ad, string Aciklama, Action Uygula)>
            {
                ("🩸 Vampir Dişi", "Her saldırıda +6 HP can çalma kazandırır.", () => oyuncu.CanCalmaBonusu += 6),
                ("🎯 Kritik Gözlük", "Tüm saldırılarda Kritik şansını +%15 artırır.", () => oyuncu.KritikSansBonusu += 15),
                ("💧 Mana Pınarı", "Her tur başında otomatik +8 MP yeniler.", () => oyuncu.TurBasiManaBonusu += 8),
                ("🌵 Dikenli Zırh", "Hasar aldığında rakibe 7 HP geri yansıtır.", () => oyuncu.DikenliZirhHasari += 7),
                ("💰 Altın Kese", "Savaşlardan +%30 daha fazla altın kazanırsın.", () => oyuncu.AltinCarpani += 0.30),
                ("❤ Savaşçı Ruhu", "+25 Maksimum Can ve +2 Zırh kazandırır.", () => oyuncu.ZirhGelistir(25, 2))
            };

            // Rastgele 3 farklı yadigar seç
            var secenekler = new List<(string Ad, string Aciklama, Action Uygula)>();
            while (secenekler.Count < 3)
            {
                var aday = tumYadigarlar[rastgele.Next(tumYadigarlar.Count)];
                if (!secenekler.Contains(aday)) secenekler.Add(aday);
            }

            using Form dialog = new Form
            {
                Text = $"Dalga {dalgaNo} Ödülü — Bir Yadigar Seç!",
                Size = new Size(560, 260),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(26, 29, 42),
                ForeColor = Color.White
            };

            Label baslik = new Label
            {
                Text = "Zafer Ödülü! Karakterine kalıcı bir pasif güçlendirme (Yadigar) seç:",
                Location = new Point(20, 16),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.Gold
            };
            dialog.Controls.Add(baslik);

            for (int i = 0; i < secenekler.Count; i++)
            {
                var secenek = secenekler[i];
                Button kart = new Button
                {
                    Text = $"{secenek.Ad}\n\n{secenek.Aciklama}",
                    Location = new Point(20 + i * 172, 55),
                    Size = new Size(162, 145),
                    BackColor = Color.FromArgb(44, 50, 72),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                kart.FlatAppearance.BorderColor = Color.Gold;
                kart.FlatAppearance.BorderSize = 1;
                kart.Click += (s, e) =>
                {
                    secenek.Uygula();
                    alinanYadigarlar.Add(secenek.Ad);
                    GunlugeEkle($"[YADİGAR] {secenek.Ad} seçildi!");
                    dialog.DialogResult = DialogResult.OK;
                    dialog.Close();
                };
                dialog.Controls.Add(kart);
            }

            dialog.ShowDialog(this);
        }

        private void BasarimKontrolEt()
        {
            void Ac(string ad, string aciklama)
            {
                if (acilanBasarimlar.Add($"{ad}: {aciklama}"))
                {
                    GunlugeEkle($"🏆 [BAŞARIM AÇILDI] {ad} — {aciklama}");
                }
            }

            if (galibiyetSayisi >= 1) Ac("İlk Kan", "İlk savaşını kazandın!");
            if (galibiyetSerisi >= 3) Ac("Durdurulamaz", "Üst üste 3 savaş kazandın!");
            if (bossGalibiyeti >= 1) Ac("Boss Avcısı", "Bir Arena Boss'unu alt ettin!");
            if (kritikSayisi >= 5) Ac("Kritik Ustası", "5 kez kritik vuruş yaptın!");
            if (altin >= 150) Ac("Zengin Gladyatör", "150 Altın biriktirdin!");
        }

        private void BasarimlariGoster()
        {
            string liste = acilanBasarimlar.Count == 0
                ? "Henüz açılan bir başarım yok. Savaş kazanarak başarımları açabilirsin!"
                : string.Join("\n• ", acilanBasarimlar);

            if (acilanBasarimlar.Count > 0) liste = "• " + liste;

            MessageBox.Show(
                $"Toplam Galibiyet: {galibiyetSayisi}\nToplam Mağlubiyet: {maglubiyetSayisi}\nEn İyi Seri: {galibiyetSerisi}\nToplam Kritik Vuruş: {kritikSayisi}\nAlt Edilen Boss: {bossGalibiyeti}\n\nAçılan Başarımlar ({acilanBasarimlar.Count}/5):\n{liste}",
                "🏆 Başarımlar ve İstatistikler",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ArayuzuGuncelle()
        {
            lblAltin.Text = $"💰 {altin} Altın";
            lblSkor.Text = $"Galibiyet: {galibiyetSayisi} | Mağlubiyet: {maglubiyetSayisi} | Seri: {galibiyetSerisi}";
            lblYadigarlar.Text = alinanYadigarlar.Count == 0
                ? "Aktif Yadigarlar: Henüz yok (Dalga geçtikçe seçilir)"
                : "Aktif Yadigarlar:\n" + string.Join(", ", alinanYadigarlar);

            bool savasAktif = !islemDevamEdiyor && oyuncu != null && rakip != null && oyuncu.HayattaMi && rakip.HayattaMi;
            btnSaldir.Enabled = savasAktif;
            btnSavun.Enabled = savasAktif;

            if (oyuncu != null)
            {
                btnOzelYetenek.Text = $"✨ [2] {oyuncu.OzelYetenekAdi}\n({oyuncu.OzelYetenekManaBedeli} MP)";
                btnOzelYetenek.Enabled = savasAktif && oyuncu.OzelYetenekKullanabilirMi;

                btnCanIksiri.Text = $"🧪 [4] CAN ({oyuncu.CanIksiriSayisi})";
                btnCanIksiri.Enabled = savasAktif && oyuncu.CanIksiriSayisi > 0;

                btnManaIksiri.Text = $"🔮 [5] MANA ({oyuncu.ManaIksiriSayisi})";
                btnManaIksiri.Enabled = savasAktif && oyuncu.ManaIksiriSayisi > 0;

                btnUlti.Text = oyuncu.UltiHazirMi ? $"⚡ [6] {oyuncu.UltiAdi}!" : $"⚡ [6] ULTİ (%{oyuncu.Ofke})";
                btnUlti.BackColor = oyuncu.UltiHazirMi ? Color.FromArgb(243, 156, 18) : Color.FromArgb(120, 90, 50);
                btnUlti.Enabled = savasAktif && oyuncu.UltiHazirMi;

                bool marketAktif = oyuncu.HayattaMi;
                btnAlCanIksiri.Enabled = marketAktif && altin >= 30;
                btnAlManaIksiri.Enabled = marketAktif && altin >= 25;
                btnAlSilah.Enabled = marketAktif && altin >= 50;
                btnAlZirh.Enabled = marketAktif && altin >= 50;
            }
        }

        private void GunlugeEkle(string mesaj)
        {
            lstSavasGunlugu.Items.Add(mesaj);
            lstSavasGunlugu.TopIndex = lstSavasGunlugu.Items.Count - 1;
        }

        private void AnimasyonTimer_Tick(object? sender, EventArgs e)
        {
            efektAdimi++;
            if (efektAdimi > 12)
            {
                efektAdimi = 0;
                ultiEfektAktif = false;
                animasyonTimer.Stop();
            }
            pnlArena.Invalidate();
        }

        // =====================================================================
        // GRAFİK ÇİZİM BÖLÜMÜ (GDI+)
        // =====================================================================
        private void PnlArena_Paint(object? sender, PaintEventArgs e)
        {
            if (oyuncu == null || rakip == null) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color ustRenk = koyuTema ? Color.FromArgb(24, 28, 44) : Color.FromArgb(135, 185, 235);
            Color altRenk = koyuTema ? Color.FromArgb(46, 52, 78) : Color.FromArgb(200, 225, 248);

            using (LinearGradientBrush bgBrush = new LinearGradientBrush(pnlArena.ClientRectangle, ustRenk, altRenk, LinearGradientMode.Vertical))
            {
                g.FillRectangle(bgBrush, pnlArena.ClientRectangle);
            }

            // Ulti ekran parlaması efekti
            if (ultiEfektAktif && efektAdimi > 0 && efektAdimi <= 4)
            {
                using (SolidBrush flash = new SolidBrush(Color.FromArgb(65, 255, 215, 0)))
                {
                    g.FillRectangle(flash, pnlArena.ClientRectangle);
                }
            }

            using (SolidBrush zeminFirca = new SolidBrush(koyuTema ? Color.FromArgb(30, 34, 46) : Color.FromArgb(110, 145, 95)))
            {
                g.FillRectangle(zeminFirca, 0, 280, pnlArena.Width, pnlArena.Height - 280);
            }
            using (Pen zeminKalemi = new Pen(koyuTema ? Color.FromArgb(90, 98, 130) : Color.FromArgb(80, 110, 70), 2))
            {
                g.DrawLine(zeminKalemi, 20, 280, pnlArena.Width - 20, 280);
            }

            // Üst Orta Bilgi (Dalga + Tur + Kombo)
            using (Font ustFont = new Font("Segoe UI", 10.5F, FontStyle.Bold))
            using (SolidBrush ustBrush = new SolidBrush(koyuTema ? Color.FromArgb(215, 255, 255, 255) : Color.FromArgb(220, 25, 30, 45)))
            {
                string metin = cmbMod.SelectedIndex == 0 ? $"DALGA {dalgaNo}  •  TUR {turSayisi}" : $"DÜELLO  •  TUR {turSayisi}";
                SizeF boyut = g.MeasureString(metin, ustFont);
                g.DrawString(metin, ustFont, ustBrush, (pnlArena.Width - boyut.Width) / 2, 10);
            }

            if (kombo >= 2)
            {
                using (Font kf = new Font("Segoe UI", 11F, FontStyle.Bold))
                {
                    string komboYazi = $"🔥 {kombo}x KOMBO (+%{Math.Min(kombo, 6) * 5} Hasar)";
                    SizeF kb = g.MeasureString(komboYazi, kf);
                    g.DrawString(komboYazi, kf, Brushes.Orange, (pnlArena.Width - kb.Width) / 2, 34);
                }
            }

            int oyuncuTitreme = (efektAdimi >= 8 && !oyuncuSaldiriyor) ? (efektAdimi % 2 == 0 ? -7 : 7) : 0;
            int rakipTitreme = (efektAdimi >= 8 && oyuncuSaldiriyor) ? (efektAdimi % 2 == 0 ? -7 : 7) : 0;

            KarakterCiz(g, oyuncu, x: 195 + oyuncuTitreme, y: 160, solaBaksin: false, oyuncuMu: true);
            KarakterCiz(g, rakip, x: 760 + rakipTitreme, y: 160, solaBaksin: true, oyuncuMu: false);

            if (efektAdimi > 0)
            {
                int baslangicX = oyuncuSaldiriyor ? 265 : 740;
                int bitisX = oyuncuSaldiriyor ? 740 : 265;
                int mevcutX = baslangicX + (bitisX - baslangicX) * Math.Min(efektAdimi, 10) / 10;
                int boyut = ultiEfektAktif ? 52 : (ozelEfektAktif ? 36 : 22);

                using (SolidBrush efektFirca = new SolidBrush(efektRengi))
                {
                    g.FillEllipse(efektFirca, mevcutX - boyut / 2, 198 - boyut / 2, boyut, boyut);
                }
                if (ozelEfektAktif || ultiEfektAktif)
                {
                    using (Pen haleKalemi = new Pen(ultiEfektAktif ? Color.OrangeRed : Color.Gold, 3))
                    {
                        g.DrawEllipse(haleKalemi, mevcutX - boyut / 2 - 5, 198 - boyut / 2 - 5, boyut + 10, boyut + 10);
                    }
                }

                using (Font hasarFont = new Font("Segoe UI", ultiEfektAktif ? 17F : (ozelEfektAktif ? 15F : 13F), FontStyle.Bold))
                using (SolidBrush yaziFirca = new SolidBrush(sonHasarRengi))
                {
                    g.DrawString(sonHasarYazisi, hasarFont, yaziFirca, bitisX - 55, 82 - efektAdimi * 3);
                }
            }
        }

        private void KarakterCiz(Graphics g, Karakter k, int x, int y, bool solaBaksin, bool oyuncuMu)
        {
            Color anaRenk = k.HayattaMi ? k.TemaRengi : Color.Gray;
            Color yaziRenk = koyuTema ? Color.White : Color.FromArgb(25, 30, 45);
            int olcek = k.BossMu ? 12 : 0;

            using (SolidBrush golge = new SolidBrush(Color.FromArgb(90, 0, 0, 0)))
            {
                g.FillEllipse(golge, x - 14 - olcek / 2, y + 106, 78 + olcek, 16);
            }

            int barGenislik = 180;
            int barX = x - barGenislik / 2 + 25;
            int barY = y - 92;

            using (Font f = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (SolidBrush fb = new SolidBrush(yaziRenk))
            {
                string baslik = oyuncuMu ? $"{k.Ad} [Sv.{k.Seviye}]" : k.Ad;
                g.DrawString(baslik, f, fb, barX, barY - 21);
            }

            // HP Bar
            g.FillRectangle(Brushes.DimGray, barX, barY, barGenislik, 15);
            double hpOran = (double)k.Can / k.MaksimumCan;
            Color canRengi = hpOran > 0.5 ? Color.LimeGreen : (hpOran > 0.25 ? Color.Gold : Color.Crimson);
            using (SolidBrush canFirca = new SolidBrush(canRengi))
            {
                g.FillRectangle(canFirca, barX, barY, (int)(barGenislik * hpOran), 15);
            }
            g.DrawRectangle(Pens.White, barX, barY, barGenislik, 15);
            using (Font barFont = new Font("Segoe UI", 7.5F, FontStyle.Bold))
            {
                g.DrawString($"HP {k.Can}/{k.MaksimumCan} | Zırh:{k.Zirh}", barFont, Brushes.White, barX + 4, barY + 1);
            }

            // MP Bar
            int mpY = barY + 18;
            g.FillRectangle(Brushes.DimGray, barX, mpY, barGenislik, 9);
            double mpOran = (double)k.Mana / k.MaksimumMana;
            using (SolidBrush mpFirca = new SolidBrush(Color.DeepSkyBlue))
            {
                g.FillRectangle(mpFirca, barX, mpY, (int)(barGenislik * mpOran), 9);
            }
            g.DrawRectangle(Pens.LightSkyBlue, barX, mpY, barGenislik, 9);

            // Öfke (Ulti) Barı
            int ofkeY = mpY + 12;
            g.FillRectangle(Brushes.DimGray, barX, ofkeY, barGenislik, 8);
            double ofkeOran = k.Ofke / 100.0;
            using (SolidBrush ofkeFirca = new SolidBrush(k.UltiHazirMi ? Color.Gold : Color.DarkOrange))
            {
                g.FillRectangle(ofkeFirca, barX, ofkeY, (int)(barGenislik * ofkeOran), 8);
            }

            // XP Bar (Sadece Oyuncu)
            if (oyuncuMu)
            {
                int xpY = ofkeY + 11;
                g.FillRectangle(Brushes.DimGray, barX, xpY, barGenislik, 5);
                double xpOran = Math.Min(1.0, (double)k.Deneyim / k.SonrakiSeviyeXP);
                g.FillRectangle(Brushes.LightGreen, barX, xpY, (int)(barGenislik * xpOran), 5);
            }

            // Aktif Durum Etkileri Rozetleri
            string durumlar = "";
            if (k.SavunmaModundaMi) durumlar += "🛡 ";
            if (k.YanmaTuru > 0) durumlar += $"🔥{k.YanmaTuru} ";
            if (k.ZehirTuru > 0) durumlar += $"☠{k.ZehirTuru} ";
            if (k.SersemletmeTuru > 0) durumlar += $"⚡{k.SersemletmeTuru} ";
            if (k.LanetTuru > 0) durumlar += $"💀{k.LanetTuru} ";
            if (!string.IsNullOrEmpty(durumlar))
            {
                using (Font df = new Font("Segoe UI", 9F, FontStyle.Bold))
                {
                    g.DrawString(durumlar.Trim(), df, Brushes.Orange, barX, barY + 48);
                }
            }

            // Savunma Kalkanı Halesi
            if (k.SavunmaModundaMi && k.HayattaMi)
            {
                using (Pen kalkanKalem = new Pen(Color.FromArgb(180, 0, 191, 255), 4))
                {
                    g.DrawEllipse(kalkanKalem, x - 22, y - 22, 94 + olcek, 140);
                }
            }

            // Gövde ve Kafa
            using (SolidBrush govdeFirca = new SolidBrush(anaRenk))
            {
                g.FillRectangle(govdeFirca, x - olcek / 2, y + 30 - olcek / 2, 50 + olcek, 76 + olcek / 2);
                g.FillEllipse(Brushes.PeachPuff, x + 7, y - 10 - olcek / 2, 36, 36);
            }

            if (k.BossMu)
            {
                Point[] tac = {
                    new Point(x + 8, y - 12 - olcek / 2),
                    new Point(x + 14, y - 28 - olcek / 2),
                    new Point(x + 25, y - 18 - olcek / 2),
                    new Point(x + 36, y - 28 - olcek / 2),
                    new Point(x + 42, y - 12 - olcek / 2)
                };
                g.FillPolygon(Brushes.Gold, tac);
            }

            // Sınıfa Özel Aksesuarlar
            int yon = solaBaksin ? -1 : 1;
            int silahX = solaBaksin ? x - 16 : x + 56;

            if (k is Savasci)
            {
                using (Pen kilicKalemi = new Pen(Color.Silver, 5))
                {
                    g.DrawLine(kilicKalemi, silahX, y + 65, silahX + (26 * yon), y + 10);
                }
            }
            else if (k is Buyucu)
            {
                Point[] sapka = { new Point(x + 2, y - 5), new Point(x + 48, y - 5), new Point(x + 25, y - 40) };
                g.FillPolygon(Brushes.DarkViolet, sapka);
                using (Pen asaKalemi = new Pen(Color.SaddleBrown, 4)) g.DrawLine(asaKalemi, silahX, y + 102, silahX, y + 15);
                g.FillEllipse(Brushes.Cyan, silahX - 7, y + 5, 14, 14);
            }
            else if (k is Okcu)
            {
                using (Pen yayKalemi = new Pen(Color.BurlyWood, 4))
                {
                    g.DrawArc(yayKalemi, silahX - 10, y + 20, 25, 60, solaBaksin ? 90 : -90, 180);
                }
            }
            else if (k is Suikastci)
            {
                Point[] kapuson = { new Point(x + 4, y + 2), new Point(x + 46, y + 2), new Point(x + 25, y - 24) };
                g.FillPolygon(Brushes.DarkSlateGray, kapuson);
                using (Pen hancerKalemi = new Pen(Color.LightCyan, 3))
                {
                    g.DrawLine(hancerKalemi, silahX, y + 68, silahX + (18 * yon), y + 48);
                    g.DrawLine(hancerKalemi, silahX, y + 80, silahX + (18 * yon), y + 60);
                }
            }
            else if (k is Paladin)
            {
                using (Pen sapKalemi = new Pen(Color.SaddleBrown, 4)) g.DrawLine(sapKalemi, silahX, y + 95, silahX, y + 25);
                g.FillRectangle(Brushes.Gold, silahX - 10, y + 16, 20, 14);
            }
            else if (k is Nekromanser)
            {
                // Nekromanser Karanlık Asası ve Mor Küre
                using (Pen asaKalemi = new Pen(Color.FromArgb(45, 45, 55), 4)) g.DrawLine(asaKalemi, silahX, y + 102, silahX, y + 14);
                g.FillEllipse(Brushes.MediumOrchid, silahX - 8, y + 4, 16, 16);
                g.DrawEllipse(Pens.LimeGreen, silahX - 8, y + 4, 16, 16);
            }
        }
    }

    public class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
        }
    }
}
