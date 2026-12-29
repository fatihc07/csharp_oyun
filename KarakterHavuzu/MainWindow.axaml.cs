using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;

namespace KarakterHavuzu;

public partial class MainWindow : Window
{
    // --- KARAKTER HAVUZU (OOP Polimorfizm: Hepsi ortak 'Karakter' tipinde tutulur) ---
    private readonly Savasci savasci = new Savasci("Demir Şövalye");
    private readonly Buyucu buyucu = new Buyucu("Ateş Büyücüsü");
    private readonly Okcu okcu = new Okcu("Orman Okçusu");
    private readonly Suikastci suikastci = new Suikastci("Gölge Suikastçısı");
    private readonly Sifaci sifaci = new Sifaci("Işık Şifacısı");
    private readonly Tank tank = new Tank("Çelik Muhafız");
    private readonly Cadi cadi = new Cadi("Karanlık Cadı");

    private readonly List<Karakter> tumKarakterler;
    private readonly Random rastgele = new Random();

    // --- EKRAN VE TEMA DURUMU ---
    private Karakter seciliKarakter;
    private bool koyuMod = true;
    private bool arenaModunda = false;

    // --- 1v1 SAVAŞ ARENASI DURUMU ---
    private Karakter? arenaOyuncu;
    private Karakter? arenaRakip;
    private int turSayisi = 1;
    private int galibiyetSayisi = 0;
    private int maglubiyetSayisi = 0;
    private bool savasDevamEdiyor = false;
    private bool rakipHamleBekliyor = false;

    // Rakibin karşı saldırısını kısa bir gecikmeyle (0.45 sn) oynatmak için zamanlayıcı
    private readonly DispatcherTimer rakipTurTimer;

    public MainWindow()
    {
        InitializeComponent();

        tumKarakterler = new List<Karakter>
        {
            savasci, buyucu, okcu, suikastci, sifaci, tank, cadi
        };

        // Rakip hamle zamanlayıcısını ayarla
        rakipTurTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(450)
        };
        rakipTurTimer.Tick += RakipTurTimer_Tick;

        seciliKarakter = savasci;
        TemaUygula();
        HavuzArayuzunuGuncelle(seciliKarakter);
    }

    // =========================================================================
    // 1. KARAKTER HAVUZU OLAYLARI
    // =========================================================================

    /// <summary>
    /// Sol listedeki 7 karakter kartından birine tıklandığında ilgili karakteri seçer.
    /// </summary>
    private void KarakterSec_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string tag)
        {
            seciliKarakter = tag switch
            {
                "Buyucu"    => buyucu,
                "Okcu"      => okcu,
                "Suikastci" => suikastci,
                "Sifaci"    => sifaci,
                "Tank"      => tank,
                "Cadi"      => cadi,
                _           => savasci
            };

            HavuzArayuzunuGuncelle(seciliKarakter);
            SesYoneticisi.KarakterSecimSesiCal(seciliKarakter);
        }
    }

    /// <summary>
    /// Seçili karakterin tüm özelliklerini, istatistik barlarını ve vektör portresini günceller.
    /// </summary>
    private void HavuzArayuzunuGuncelle(Karakter k)
    {
        IBrush sinifRengi = Brush.Parse(k.RenkKodu);

        // Vektör karakter çizimini güncelle
        KarakterGrafikCizici.Ciz(CanvasHavuzKarakter, k, solaBaksin: false, hayattaMi: true);
        BrdPortre.BorderBrush = sinifRengi;
        BrdRolRozet.Background = sinifRengi;

        // Metin bilgilerini güncelle
        TxtSimge.Text = k.Simge;
        TxtSinifAdi.Text = k.SinifAdi;
        TxtRolRozet.Text = k.Rol;
        TxtAltBaslik.Text = k.Ad;
        TxtAciklama.Text = k.Aciklama;

        // Özel yetenek kartını güncelle
        TxtOzelYetenekBaslik.Text = $"✨ ÖZEL YETENEK: {k.OzelYetenekAdi}";
        TxtOzelYetenekAciklama.Text = k.OzelYetenekAciklamasi;

        // 4 İstatistik çubuğunu güncelle
        TxtCanDegeri.Text = $"{k.MaksimumCan} HP";
        PbCan.Value = k.MaksimumCan;

        TxtGucDegeri.Text = $"{k.TemelGuc} Güç";
        PbGuc.Value = k.TemelGuc;

        TxtSavunmaDegeri.Text = $"{k.Savunma} Zırh";
        PbSavunma.Value = k.Savunma;

        TxtKritikDegeri.Text = $"%{k.KritikSansi}";
        PbKritik.Value = k.KritikSansi;

        // Sonuç kutusunu sıfırla ve aktif kart kenarlığını vurgula
        BrdHavuzKritikRozet.IsVisible = false;
        TxtSaldiriSonucu.Text = $"{k.Ad} ({k.SinifAdi}) seçildi. Saldırı veya özel yetenek testi yapabilir ya da arenaya girebilirsin.";

        AktifKartKenarliginiGuncelle();
    }

    /// <summary>
    /// Sol listede sadece seçili karakterin kartında sınıf renginde çerçeve gösterir.
    /// </summary>
    private void AktifKartKenarliginiGuncelle()
    {
        var kartHaritasi = new (Button buton, Karakter karakter)[]
        {
            (BtnSavasci, savasci),
            (BtnBuyucu, buyucu),
            (BtnOkcu, okcu),
            (BtnSuikastci, suikastci),
            (BtnSifaci, sifaci),
            (BtnTank, tank),
            (BtnCadi, cadi)
        };

        IBrush pasifKenar = koyuMod ? Brush.Parse("#2A324A") : Brush.Parse("#D3DCEB");

        foreach (var (buton, karakter) in kartHaritasi)
        {
            buton.BorderBrush = ReferenceEquals(karakter, seciliKarakter)
                ? Brush.Parse(karakter.RenkKodu)
                : pasifKenar;
        }
    }

    /// <summary>
    /// Polimorfik 'Saldir()' metodunu havuz ekranında test eder ve kritik vuruş varsa rozet gösterir.
    /// </summary>
    private void SaldiriTesti_Click(object? sender, RoutedEventArgs e)
    {
        SaldiriSonucu sonuc = seciliKarakter.Saldir();
        BrdHavuzKritikRozet.IsVisible = sonuc.KritikMi;

        string ekstra = sonuc.Iyilestirme > 0 ? $" | 💚 +{sonuc.Iyilestirme} HP" : "";
        TxtSaldiriSonucu.Text = $"{sonuc.Mesaj} -> {sonuc.Hasar} hasar üretti!{ekstra}";

        SesYoneticisi.SaldiriSesiCal(sonuc.KritikMi, ozelYetenekMi: false);
    }

    /// <summary>
    /// Polimorfik 'OzelYetenek()' metodunu havuz ekranında test eder.
    /// </summary>
    private void OzelYetenekTesti_Click(object? sender, RoutedEventArgs e)
    {
        SaldiriSonucu sonuc = seciliKarakter.OzelYetenek();
        seciliKarakter.DurumuSifirla(); // Test kalkanı havuzdaki orijinal karakterde kalmasın

        BrdHavuzKritikRozet.IsVisible = sonuc.KritikMi;

        string ekstra = "";
        if (sonuc.Iyilestirme > 0) ekstra += $" | 💚 +{sonuc.Iyilestirme} HP";
        if (sonuc.ZirhDelici) ekstra += " | 🔥 Zırh Delici";
        if (sonuc.KalkanKazandiMi) ekstra += " | 🛡️ Kalkan";

        TxtSaldiriSonucu.Text = $"✨ [{seciliKarakter.OzelYetenekAdi}] {sonuc.Mesaj} -> {sonuc.Hasar} hasar!{ekstra}";

        SesYoneticisi.SaldiriSesiCal(sonuc.KritikMi, ozelYetenekMi: true);
    }

    /// <summary>
    /// Seçilen karakterle doğrudan 1v1 Savaş Arenası moduna geçer ve yeni düello başlatır.
    /// </summary>
    private void ArenayaGir_Click(object? sender, RoutedEventArgs e)
    {
        ModGecisiYap(arenaAcilsinMi: true);
        YeniSavasBaslat();
    }

    // =========================================================================
    // 2. MOD GEÇİŞİ, SES VE TEMA KONTROLLERİ
    // =========================================================================

    private void ModHavuz_Click(object? sender, RoutedEventArgs e)
    {
        ModGecisiYap(arenaAcilsinMi: false);
    }

    private void ModArena_Click(object? sender, RoutedEventArgs e)
    {
        ModGecisiYap(arenaAcilsinMi: true);
        if (arenaOyuncu == null || arenaRakip == null)
        {
            YeniSavasBaslat();
        }
    }

    private void ModGecisiYap(bool arenaAcilsinMi)
    {
        arenaModunda = arenaAcilsinMi;
        PanelHavuz.IsVisible = !arenaAcilsinMi;
        PanelArena.IsVisible = arenaAcilsinMi;

        if (!arenaAcilsinMi)
        {
            rakipTurTimer.Stop();
            rakipHamleBekliyor = false;
        }

        ModButonRenkleriniGuncelle();
    }

    private void SesDegistir_Click(object? sender, RoutedEventArgs e)
    {
        SesYoneticisi.SesAcik = !SesYoneticisi.SesAcik;
        BtnSes.Content = SesYoneticisi.SesAcik ? "🔊 Ses: Açık" : "🔇 Ses: Kapalı";

        if (SesYoneticisi.SesAcik)
        {
            SesYoneticisi.KarakterSecimSesiCal(seciliKarakter);
        }
    }

    private void TemaDegistir_Click(object? sender, RoutedEventArgs e)
    {
        koyuMod = !koyuMod;
        TemaUygula();
    }

    /// <summary>
    /// Tüm pencere, paneller, kartlar ve yazılar için Koyu / Açık temayı eksiksiz uygular.
    /// </summary>
    private void TemaUygula()
    {
        if (Application.Current != null)
        {
            Application.Current.RequestedThemeVariant = koyuMod ? ThemeVariant.Dark : ThemeVariant.Light;
        }

        // Renk paleti tanımları
        IBrush arkaPlan     = Brush.Parse(koyuMod ? "#0F121C" : "#EEF2F8");
        IBrush panelArka    = Brush.Parse(koyuMod ? "#181D2C" : "#FFFFFF");
        IBrush kartArka     = Brush.Parse(koyuMod ? "#21273A" : "#F5F7FC");
        IBrush icKutuArka   = Brush.Parse(koyuMod ? "#141825" : "#E9EFF8");
        IBrush kenarRengi   = Brush.Parse(koyuMod ? "#2A324A" : "#D3DCEB");
        IBrush anaYazi      = Brush.Parse(koyuMod ? "#F4F6FB" : "#1A2030");
        IBrush ikincilYazi  = Brush.Parse(koyuMod ? "#9BA6C4" : "#52607A");
        IBrush govdeYazi    = Brush.Parse(koyuMod ? "#CBD5E1" : "#334155");
        IBrush vurguYazi    = Brush.Parse(koyuMod ? "#F5B942" : "#B86E00");
        IBrush ustButonArka = Brush.Parse(koyuMod ? "#252C42" : "#E2E8F4");

        // Ana pencere ve paneller
        AnaPencere.Background = arkaPlan;
        UstBar.Background = panelArka;
        UstBar.BorderBrush = kenarRengi;
        SolPanel.Background = panelArka;
        SolPanel.BorderBrush = kenarRengi;
        SagPanel.Background = panelArka;
        SagPanel.BorderBrush = kenarRengi;

        // Üst başlıklar ve butonlar
        TxtUygulamaBaslik.Foreground = anaYazi;
        TxtUygulamaAltBaslik.Foreground = ikincilYazi;
        BtnSes.Background = ustButonArka;
        BtnSes.Foreground = anaYazi;
        BtnTema.Background = ustButonArka;
        BtnTema.Foreground = anaYazi;
        BtnTema.Content = koyuMod ? "☀️ Açık Mod" : "🌙 Koyu Mod";
        ModButonRenkleriniGuncelle();

        // Havuz sol panel kartları
        TxtHavuzBaslik.Foreground = vurguYazi;
        TxtHavuzAlt.Foreground = ikincilYazi;

        Button[] karakterButonlari = { BtnSavasci, BtnBuyucu, BtnOkcu, BtnSuikastci, BtnSifaci, BtnTank, BtnCadi };
        foreach (Button b in karakterButonlari)
        {
            b.Background = kartArka;
        }

        TextBlock[] kartAdlari =
        {
            TxtKartSavasciAd, TxtKartBuyucuAd, TxtKartOkcuAd,
            TxtKartSuikastciAd, TxtKartSifaciAd, TxtKartTankAd, TxtKartCadiAd
        };
        foreach (TextBlock t in kartAdlari) t.Foreground = anaYazi;

        TextBlock[] kartRolleri =
        {
            TxtKartSavasciRol, TxtKartBuyucuRol, TxtKartOkcuRol,
            TxtKartSuikastciRol, TxtKartSifaciRol, TxtKartTankRol, TxtKartCadiRol
        };
        foreach (TextBlock t in kartRolleri) t.Foreground = ikincilYazi;

        // Havuz sağ panel kartları
        HeroKart.Background = kartArka;
        HeroKart.BorderBrush = kenarRengi;
        BrdPortre.Background = icKutuArka;
        BrdOzelYetenekBilgi.Background = icKutuArka;
        SonucKutusu.Background = icKutuArka;
        SonucKutusu.BorderBrush = kenarRengi;

        Border[] statKartlari = { StatKartCan, StatKartGuc, StatKartSavunma, StatKartKritik };
        foreach (Border b in statKartlari) b.Background = kartArka;

        TextBlock[] statEtiketleri = { LblStatCan, LblStatGuc, LblStatSavunma, LblStatKritik, TxtSonucBaslik };
        foreach (TextBlock t in statEtiketleri) t.Foreground = ikincilYazi;

        TxtSinifAdi.Foreground = anaYazi;
        TxtAltBaslik.Foreground = vurguYazi;
        TxtAciklama.Foreground = govdeYazi;
        TxtOzelYetenekBaslik.Foreground = vurguYazi;
        TxtOzelYetenekAciklama.Foreground = govdeYazi;
        TxtSaldiriSonucu.Foreground = vurguYazi;

        // Arena panelleri
        ArenaUstBar.Background = panelArka;
        ArenaUstBar.BorderBrush = kenarRengi;
        ArenaSahnesi.Background = koyuMod ? Brush.Parse("#161B2A") : Brush.Parse("#E3EAF5");
        ArenaSahnesi.BorderBrush = kenarRengi;
        KartOyuncu.Background = kartArka;
        KartRakip.Background = kartArka;
        ArenaEfektKutusu.Background = kartArka;
        ArenaEfektKutusu.BorderBrush = kenarRengi;
        ArenaHamlePaneli.Background = panelArka;
        ArenaHamlePaneli.BorderBrush = kenarRengi;
        ArenaGunlukPaneli.Background = panelArka;
        ArenaGunlukPaneli.BorderBrush = kenarRengi;
        BrdTurRozet.Background = ustButonArka;
        BrdSkorRozet.Background = ustButonArka;
        BtnHavuzaDon.Background = ustButonArka;
        BtnHavuzaDon.Foreground = anaYazi;

        LstSavasGunlugu.Background = icKutuArka;
        LstSavasGunlugu.Foreground = anaYazi;

        LblRakipSec.Foreground = govdeYazi;
        TxtArenaSkor.Foreground = anaYazi;
        TxtArenaTur.Foreground = vurguYazi;
        TxtOyuncuAd.Foreground = anaYazi;
        TxtRakipAd.Foreground = anaYazi;
        TxtOyuncuSinif.Foreground = ikincilYazi;
        TxtRakipSinif.Foreground = ikincilYazi;
        LblOyuncuCan.Foreground = govdeYazi;
        LblOyuncuEnerji.Foreground = govdeYazi;
        LblRakipCan.Foreground = govdeYazi;
        LblRakipEnerji.Foreground = govdeYazi;
        TxtArenaEfektAciklama.Foreground = govdeYazi;
        LblHamleBaslik.Foreground = vurguYazi;
        LblGunlukBaslik.Foreground = vurguYazi;

        AktifKartKenarliginiGuncelle();
        if (arenaOyuncu != null)
        {
            ArenaArayuzunuGuncelle();
        }
    }

    private void ModButonRenkleriniGuncelle()
    {
        IBrush aktifArka = Brush.Parse("#F5B942");
        IBrush aktifYazi = Brush.Parse("#141724");
        IBrush pasifArka = Brush.Parse(koyuMod ? "#252C42" : "#E2E8F4");
        IBrush pasifYazi = Brush.Parse(koyuMod ? "#E2E8F0" : "#1A2030");

        BtnModHavuz.Background = arenaModunda ? pasifArka : aktifArka;
        BtnModHavuz.Foreground = arenaModunda ? pasifYazi : aktifYazi;
        BtnModArena.Background = arenaModunda ? aktifArka : pasifArka;
        BtnModArena.Foreground = arenaModunda ? aktifYazi : pasifYazi;
    }

    // =========================================================================
    // 3. 1v1 SAVAŞ ARENASI / DÜELLO MEKANİKLERİ
    // =========================================================================

    private void YeniSavas_Click(object? sender, RoutedEventArgs e)
    {
        YeniSavasBaslat();
    }

    private void RakipSecimi_Changed(object? sender, SelectionChangedEventArgs e)
    {
        // Pencere henüz ilk açılırken tetiklenirse yoksay
        if (arenaModunda && arenaOyuncu != null)
        {
            YeniSavasBaslat();
        }
    }

    /// <summary>
    /// Oyuncunun seçili karakterinden ve seçilen/rastgele rakipten taze kopyalar üretip
    /// yeni bir 1v1 düello başlatır.
    /// </summary>
    private void YeniSavasBaslat()
    {
        rakipTurTimer.Stop();
        rakipHamleBekliyor = false;

        // Polimorfizm: KopyaOlustur() sayesinde orijinal havuz karakteri etkilenmez
        arenaOyuncu = seciliKarakter.KopyaOlustur(seciliKarakter.Ad);

        Karakter rakipSablon = RakipSablonunuSec();
        arenaRakip = rakipSablon.KopyaOlustur($"Rakip {rakipSablon.SinifAdi}");

        turSayisi = 1;
        savasDevamEdiyor = true;

        LstSavasGunlugu.Items.Clear();
        GunlugeEkle($"⚔️ Yeni 1v1 Düello Başladı: {arenaOyuncu.Ad} ({arenaOyuncu.SinifAdi}) vs {arenaRakip.Ad}!");

        BrdArenaKritikRozet.IsVisible = false;
        TxtArenaEfektDeger.Text = "⚔️ BAŞLA!";
        TxtArenaEfektDeger.Foreground = Brush.Parse("#F5B942");
        TxtArenaEfektAciklama.Text = $"{arenaOyuncu.SinifAdi} vs {arenaRakip.SinifAdi} — İlk hamle sende!";
        TxtArenaDurum.Text = "Sıra sende! Saldır veya Savun.";
        TxtArenaDurum.Foreground = Brush.Parse("#2ECC71");

        ArenaArayuzunuGuncelle();
    }

    private Karakter RakipSablonunuSec()
    {
        int secim = CmbRakipSecimi.SelectedIndex;
        return secim switch
        {
            1 => savasci,
            2 => buyucu,
            3 => okcu,
            4 => suikastci,
            5 => sifaci,
            6 => tank,
            7 => cadi,
            _ => tumKarakterler[rastgele.Next(tumKarakterler.Count)]
        };
    }

    /// <summary>
    /// Oyuncunun normal saldırı hamlesi (+35 Enerji kazandırır).
    /// </summary>
    private void ArenaSaldir_Click(object? sender, RoutedEventArgs e)
    {
        if (!OyuncuHamleYapabilirMi()) return;

        SaldiriSonucu sonuc = arenaOyuncu!.Saldir();
        arenaOyuncu.EnerjiEkle(35);

        OyuncuSaldirisiniUygula(sonuc, ozelMi: false);
    }

    /// <summary>
    /// Oyuncunun savunma hamlesi: Kalkan açar (sonraki hasar %50 azalır), +8 HP toparlar ve +45 Enerji verir.
    /// </summary>
    private void ArenaSavun_Click(object? sender, RoutedEventArgs e)
    {
        if (!OyuncuHamleYapabilirMi()) return;

        arenaOyuncu!.KalkanAc();
        int iyilesen = arenaOyuncu.Iyiles(8);
        arenaOyuncu.EnerjiEkle(45);

        SesYoneticisi.SavunmaSesiCal();

        BrdArenaKritikRozet.IsVisible = false;
        TxtArenaEfektDeger.Text = "🛡️ SAVUNMA";
        TxtArenaEfektDeger.Foreground = Brush.Parse("#3498DB");
        TxtArenaEfektAciklama.Text = $"Kalkan aktif! (+{iyilesen} HP, +45 Enerji)";
        GunlugeEkle($"[Tur {turSayisi}] [SEN] Savunmaya geçtin! 🛡️ Kalkan açıldı, +{iyilesen} HP, +45 Enerji.");

        RakipSirasinaGec();
    }

    /// <summary>
    /// Enerji 100 olduğunda oyuncunun sınıfına özel Ultimate yeteneğini çalıştırır.
    /// </summary>
    private void ArenaOzelYetenek_Click(object? sender, RoutedEventArgs e)
    {
        if (!OyuncuHamleYapabilirMi() || !arenaOyuncu!.OzelYetenekHazirMi) return;

        arenaOyuncu.EnerjiSifirla();
        SaldiriSonucu sonuc = arenaOyuncu.OzelYetenek();

        OyuncuSaldirisiniUygula(sonuc, ozelMi: true);
    }

    private void OyuncuSaldirisiniUygula(SaldiriSonucu sonuc, bool ozelMi)
    {
        int netHasar = arenaRakip!.HasarAl(sonuc.Hasar, sonuc.ZirhDelici);
        int iyilesen = sonuc.Iyilestirme > 0 ? arenaOyuncu!.Iyiles(sonuc.Iyilestirme) : 0;

        SesYoneticisi.SaldiriSesiCal(sonuc.KritikMi, ozelMi);

        // Kritik veya Özel Yetenek rozetini göster
        if (sonuc.KritikMi)
        {
            BrdArenaKritikRozet.IsVisible = true;
            BrdArenaKritikRozet.Background = Brush.Parse("#E74C3C");
            TxtArenaRozet.Text = "💥 KRİTİK VURUŞ!";
        }
        else if (ozelMi)
        {
            BrdArenaKritikRozet.IsVisible = true;
            BrdArenaKritikRozet.Background = Brush.Parse("#8E44AD");
            TxtArenaRozet.Text = $"✨ {arenaOyuncu!.OzelYetenekAdi.ToUpperInvariant()}";
        }
        else
        {
            BrdArenaKritikRozet.IsVisible = false;
        }

        string sifaMetni = iyilesen > 0 ? $" • 💚 +{iyilesen} HP" : "";
        TxtArenaEfektDeger.Text = $"-{netHasar} HP";
        TxtArenaEfektDeger.Foreground = sonuc.KritikMi ? Brush.Parse("#FF5252") : Brush.Parse("#F5B942");
        TxtArenaEfektAciklama.Text = $"{sonuc.Mesaj}{sifaMetni}";

        string kritikEtiket = sonuc.KritikMi ? " [KRİTİK!]" : "";
        string ozelEtiket = ozelMi ? $" [ÖZEL: {arenaOyuncu!.OzelYetenekAdi}]" : "";
        GunlugeEkle($"[Tur {turSayisi}] [SEN]{ozelEtiket}{kritikEtiket} Rakibe -{netHasar} HP vurdun!{sifaMetni} (Rakip: {arenaRakip.Can} HP)");

        // Rakip yenildi mi?
        if (!arenaRakip.HayattaMi)
        {
            SavasiBitir(oyuncuKazandiMi: true);
            return;
        }

        RakipSirasinaGec();
    }

    private void RakipSirasinaGec()
    {
        rakipHamleBekliyor = true;
        TxtArenaDurum.Text = $"{arenaRakip!.Ad} hamlesini hazırlıyor...";
        TxtArenaDurum.Foreground = Brush.Parse("#F5B942");
        ArenaArayuzunuGuncelle();
        rakipTurTimer.Start();
    }

    /// <summary>
    /// Kısa gecikme sonrası rakip yapay zeka hamlesini yapar:
    /// - Enerjisi 100 ise Özel Yetenek kullanır.
    /// - Canı %35'in altındaysa %30 şansla savunmaya geçer.
    /// - Aksi halde normal saldırı yapar.
    /// </summary>
    private void RakipTurTimer_Tick(object? sender, EventArgs e)
    {
        rakipTurTimer.Stop();
        rakipHamleBekliyor = false;

        if (!savasDevamEdiyor || arenaOyuncu == null || arenaRakip == null) return;

        bool dusukCan = arenaRakip.Can < arenaRakip.MaksimumCan * 0.35;

        if (arenaRakip.OzelYetenekHazirMi)
        {
            arenaRakip.EnerjiSifirla();
            SaldiriSonucu sonuc = arenaRakip.OzelYetenek();
            RakipSaldirisiniUygula(sonuc, ozelMi: true);
        }
        else if (dusukCan && !arenaRakip.KalkanAktif && rastgele.Next(0, 100) < 30)
        {
            arenaRakip.KalkanAc();
            int iyilesen = arenaRakip.Iyiles(8);
            arenaRakip.EnerjiEkle(45);

            SesYoneticisi.SavunmaSesiCal();
            BrdArenaKritikRozet.IsVisible = false;
            TxtArenaEfektDeger.Text = "🛡️ RAKİP SAVUNDU";
            TxtArenaEfektDeger.Foreground = Brush.Parse("#3498DB");
            TxtArenaEfektAciklama.Text = $"{arenaRakip.Ad} kalkan açtı (+{iyilesen} HP).";
            GunlugeEkle($"[Tur {turSayisi}] [RAKİP] {arenaRakip.Ad} savunmaya geçti! 🛡️ Kalkan aktif, +{iyilesen} HP.");
        }
        else
        {
            SaldiriSonucu sonuc = arenaRakip.Saldir();
            arenaRakip.EnerjiEkle(35);
            RakipSaldirisiniUygula(sonuc, ozelMi: false);
        }

        if (savasDevamEdiyor)
        {
            turSayisi++;
            TxtArenaDurum.Text = "Sıra sende! Bir hamle seç.";
            TxtArenaDurum.Foreground = Brush.Parse("#2ECC71");
            ArenaArayuzunuGuncelle();
        }
    }

    private void RakipSaldirisiniUygula(SaldiriSonucu sonuc, bool ozelMi)
    {
        int netHasar = arenaOyuncu!.HasarAl(sonuc.Hasar, sonuc.ZirhDelici);
        int iyilesen = sonuc.Iyilestirme > 0 ? arenaRakip!.Iyiles(sonuc.Iyilestirme) : 0;

        SesYoneticisi.SaldiriSesiCal(sonuc.KritikMi, ozelMi);

        if (sonuc.KritikMi)
        {
            BrdArenaKritikRozet.IsVisible = true;
            BrdArenaKritikRozet.Background = Brush.Parse("#C0392B");
            TxtArenaRozet.Text = "💥 RAKİP KRİTİK VURDU!";
        }
        else if (ozelMi)
        {
            BrdArenaKritikRozet.IsVisible = true;
            BrdArenaKritikRozet.Background = Brush.Parse("#8E44AD");
            TxtArenaRozet.Text = $"✨ RAKİP: {arenaRakip!.OzelYetenekAdi.ToUpperInvariant()}";
        }
        else
        {
            BrdArenaKritikRozet.IsVisible = false;
        }

        string sifaMetni = iyilesen > 0 ? $" • 💚 +{iyilesen} HP" : "";
        TxtArenaEfektDeger.Text = $"SANA -{netHasar} HP";
        TxtArenaEfektDeger.Foreground = Brush.Parse("#FF6B6B");
        TxtArenaEfektAciklama.Text = $"{sonuc.Mesaj}{sifaMetni}";

        string kritikEtiket = sonuc.KritikMi ? " [KRİTİK!]" : "";
        string ozelEtiket = ozelMi ? $" [ÖZEL: {arenaRakip!.OzelYetenekAdi}]" : "";
        GunlugeEkle($"[Tur {turSayisi}] [RAKİP]{ozelEtiket}{kritikEtiket} Sana -{netHasar} HP vurdu!{sifaMetni} (Sen: {arenaOyuncu.Can} HP)");

        if (!arenaOyuncu.HayattaMi)
        {
            SavasiBitir(oyuncuKazandiMi: false);
        }
    }

    private void SavasiBitir(bool oyuncuKazandiMi)
    {
        savasDevamEdiyor = false;
        rakipHamleBekliyor = false;
        rakipTurTimer.Stop();

        if (oyuncuKazandiMi)
        {
            galibiyetSayisi++;
            TxtArenaDurum.Text = "🏆 TEBRİKLER! DÜELLOYU KAZANDIN!";
            TxtArenaDurum.Foreground = Brush.Parse("#2ECC71");
            TxtArenaEfektDeger.Text = "🏆 ZAFER!";
            TxtArenaEfektDeger.Foreground = Brush.Parse("#2ECC71");
            GunlugeEkle($">>> 🏆 ZAFER! {arenaOyuncu!.Ad}, {arenaRakip!.Ad} karşısında galip geldi!");
        }
        else
        {
            maglubiyetSayisi++;
            TxtArenaDurum.Text = "💀 YENİLDİN! Yeni Savaş ile tekrar dene.";
            TxtArenaDurum.Foreground = Brush.Parse("#E74C3C");
            TxtArenaEfektDeger.Text = "💀 MAĞLUBİYET";
            TxtArenaEfektDeger.Foreground = Brush.Parse("#E74C3C");
            GunlugeEkle($">>> 💀 MAĞLUBİYET! {arenaRakip!.Ad} savaşı kazandı.");
        }

        SesYoneticisi.OyunSonuSesiCal(oyuncuKazandiMi);
        ArenaArayuzunuGuncelle();
    }

    /// <summary>
    /// Arena ekranındaki can barlarını, enerji barlarını, kalkan rozetlerini, vektör çizimleri
    /// ve aksiyon butonlarının aktiflik durumunu günceller.
    /// </summary>
    private void ArenaArayuzunuGuncelle()
    {
        if (arenaOyuncu == null || arenaRakip == null) return;

        TxtArenaTur.Text = $"Tur {turSayisi}";
        TxtArenaSkor.Text = $"🏆 Galibiyet: {galibiyetSayisi}   •   💀 Mağlubiyet: {maglubiyetSayisi}";

        // Oyuncu kartı
        TxtOyuncuAd.Text = arenaOyuncu.Ad;
        TxtOyuncuSinif.Text = $"{arenaOyuncu.SinifAdi} • Zırh: {arenaOyuncu.Savunma} • Kritik: %{arenaOyuncu.KritikSansi}";
        KartOyuncu.BorderBrush = Brush.Parse(arenaOyuncu.RenkKodu);
        BrdOyuncuKalkan.IsVisible = arenaOyuncu.KalkanAktif;

        PbOyuncuCan.Maximum = arenaOyuncu.MaksimumCan;
        PbOyuncuCan.Value = arenaOyuncu.Can;
        PbOyuncuCan.Foreground = CanBarRengi(arenaOyuncu);
        TxtOyuncuCan.Text = $"{arenaOyuncu.Can} / {arenaOyuncu.MaksimumCan} HP";
        TxtOyuncuCan.Foreground = CanBarRengi(arenaOyuncu);

        PbOyuncuEnerji.Value = arenaOyuncu.Enerji;
        TxtOyuncuEnerji.Text = $"{arenaOyuncu.Enerji} / {Karakter.MaksimumEnerji}";

        KarakterGrafikCizici.Ciz(CanvasOyuncu, arenaOyuncu, solaBaksin: false, hayattaMi: arenaOyuncu.HayattaMi);

        // Rakip kartı (sola bakar)
        TxtRakipAd.Text = arenaRakip.Ad;
        TxtRakipSinif.Text = $"{arenaRakip.SinifAdi} • Zırh: {arenaRakip.Savunma} • Kritik: %{arenaRakip.KritikSansi}";
        KartRakip.BorderBrush = Brush.Parse(arenaRakip.RenkKodu);
        BrdRakipKalkan.IsVisible = arenaRakip.KalkanAktif;

        PbRakipCan.Maximum = arenaRakip.MaksimumCan;
        PbRakipCan.Value = arenaRakip.Can;
        PbRakipCan.Foreground = CanBarRengi(arenaRakip);
        TxtRakipCan.Text = $"{arenaRakip.Can} / {arenaRakip.MaksimumCan} HP";
        TxtRakipCan.Foreground = CanBarRengi(arenaRakip);

        PbRakipEnerji.Value = arenaRakip.Enerji;
        TxtRakipEnerji.Text = $"{arenaRakip.Enerji} / {Karakter.MaksimumEnerji}";

        KarakterGrafikCizici.Ciz(CanvasRakip, arenaRakip, solaBaksin: true, hayattaMi: arenaRakip.HayattaMi);

        // Hamle butonlarını güncelle
        bool butonlarAktif = OyuncuHamleYapabilirMi();
        BtnArenaSaldir.IsEnabled = butonlarAktif;
        BtnArenaSavun.IsEnabled = butonlarAktif;

        bool ozelHazir = butonlarAktif && arenaOyuncu.OzelYetenekHazirMi;
        BtnArenaOzel.IsEnabled = ozelHazir;
        BtnArenaOzel.Background = ozelHazir ? Brush.Parse("#9B59B6") : Brush.Parse(koyuMod ? "#2A2F45" : "#CBD5E1");
        BtnArenaOzel.Foreground = ozelHazir ? Brushes.White : Brush.Parse(koyuMod ? "#9BA6C4" : "#475569");
        TxtBtnOzelYazi.Text = ozelHazir
            ? $"✨ HAZIR! {arenaOyuncu.OzelYetenekAdi.ToUpperInvariant()} KULLAN"
            : $"✨ {arenaOyuncu.OzelYetenekAdi} (Enerji: {arenaOyuncu.Enerji}/100)";
    }

    private bool OyuncuHamleYapabilirMi()
    {
        return savasDevamEdiyor && !rakipHamleBekliyor && arenaOyuncu != null && arenaRakip != null;
    }

    private static IBrush CanBarRengi(Karakter k)
    {
        double oran = (double)k.Can / k.MaksimumCan;
        if (oran > 0.50) return Brush.Parse("#2ECC71"); // Yeşil
        if (oran > 0.25) return Brush.Parse("#F1C40F"); // Sarı
        return Brush.Parse("#E74C3C");                  // Kırmızı
    }

    private void GunlugeEkle(string mesaj)
    {
        LstSavasGunlugu.Items.Add(mesaj);
        LstSavasGunlugu.ScrollIntoView(mesaj);
    }
}
