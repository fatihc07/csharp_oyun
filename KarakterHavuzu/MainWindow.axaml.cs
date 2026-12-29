using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using KarakterHavuzu.Oyun;
using KarakterHavuzu.Veri;
using KarakterHavuzu.YapayZeka;

namespace KarakterHavuzu;

public partial class MainWindow : Window
{
    // Lobideki önizleme karakterleri (Polimorfizm: Hepsi Karakter ana sınıfından)
    private readonly Savasci savasci = new("Demir Şövalye");
    private readonly Buyucu buyucu = new("Ateş Büyücüsü");
    private readonly Okcu okcu = new("Orman Okçusu");
    private readonly Golge golge = new("Gece Gölgesi");
    private readonly RunKoruyucu runKoruyucu = new("Rün Muhafızı");

    private readonly List<Karakter> maviKadro = new();
    private readonly List<Karakter> kirmiziKadro = new();
    private readonly SkorYoneticisi skorYoneticisi = new();
    private readonly Border[,] tahtaKareleri = new Border[Harita.SatirSayisi, Harita.SutunSayisi];
    private readonly Dictionary<Konum, GoruntulemeEfekti> aktifEfektler = new();
    private readonly DispatcherTimer efektTimer;

    private Karakter seciliKarakter;
    private SavasMotoru? motor;
    private IYapayZekaStratejisi? aiStrateji;
    private AksiyonTuru seciliAksiyon = AksiyonTuru.NormalSaldiri;
    private Konum? hoverKare;
    private OnizlemeBilgisi? aktifOnizleme;

    private bool koyuMod = true;
    private bool aiOynuyor;
    private bool skorKaydedildi;
    private int macOturumId;

    // Rövanş için son kurulumu sakla
    private MacBoyutu sonBoyut = MacBoyutu.BireBir;
    private RakipModu sonRakipModu = RakipModu.YapayZeka;
    private HaritaTuru sonHaritaTuru = HaritaTuru.AntikArena;
    private IYapayZekaStratejisi? sonAiStrateji;
    private List<Karakter> sonMaviTakim = new();
    private List<Karakter> sonKirmiziTakim = new();

    public MainWindow()
    {
        InitializeComponent();

        seciliKarakter = savasci;
        maviKadro.Add(savasci.Kopyala());

        CmbMacBoyutu.SelectedIndex = 0;
        CmbRakipModu.SelectedIndex = 0;
        CmbHarita.SelectedIndex = 0;

        efektTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(950) };
        efektTimer.Tick += (_, _) =>
        {
            efektTimer.Stop();
            aktifEfektler.Clear();
            TahtayiCiz();
        };

        TahtaHucreleriniOlustur();
        KarakterDetayGuncelle(seciliKarakter);
        KadroGuncelle();
        TemayiUygula();
    }

    // =========================================================================
    // 1. LOBİ VE KARAKTER SEÇİMİ
    // =========================================================================
    private void KarakterSec_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button btn || btn.Tag is not string tag)
            return;

        seciliKarakter = tag switch
        {
            "Buyucu"      => buyucu,
            "Okcu"        => okcu,
            "Golge"       => golge,
            "RunKoruyucu" => runKoruyucu,
            _             => savasci
        };

        KarakterDetayGuncelle(seciliKarakter);
        SesCal(seciliKarakter);
    }

    private void KarakterDetayGuncelle(Karakter k)
    {
        TxtSimge.Text = k.Simge;
        TxtSinifAdi.Text = k.SinifAdi;
        TxtAltBaslik.Text = k.Ad;
        TxtAciklama.Text = k.Aciklama;
        TxtOzelAd.Text = "";

        TxtCanDegeri.Text = $"{k.MaksimumCan} HP";
        PbCan.Value = k.MaksimumCan;

        TxtGucDegeri.Text = $"{k.TemelGuc} Güç";
        PbGuc.Value = k.TemelGuc;

        TxtHareketDegeri.Text = $"{k.HareketMenzili} Kare";
        PbHareket.Value = k.HareketMenzili;

        TxtMenzilDegeri.Text = $"{k.SaldiriMenzili} Kare";
        PbMenzil.Value = k.SaldiriMenzili;

        BrdSimge.Background = Brush.Parse(k.RenkKodu);
        TxtOzelYetenekBaslik.Text = $"✨ Özel Yetenek: {k.OzelYetenekAdi} (Bekleme: {k.OzelYetenekBeklemeSuresi} tur)";
        TxtOzelYetenekAciklama.Text = k.OzelYetenekAciklama;
        TxtSaldiriSonucu.Text = $"{k.SinifAdi} seçildi. Saldırı testi yapabilir veya takıma ekleyebilirsin.";

        // Seçili kart kenarlığını vurgula
        var renk = Brush.Parse(k.RenkKodu);
        BtnSavasci.BorderBrush = k is Savasci ? renk : Brushes.Transparent;
        BtnBuyucu.BorderBrush = k is Buyucu ? renk : Brushes.Transparent;
        BtnOkcu.BorderBrush = k is Okcu ? renk : Brushes.Transparent;
        BtnGolge.BorderBrush = k is Golge ? renk : Brushes.Transparent;
        BtnRunKoruyucu.BorderBrush = k is RunKoruyucu ? renk : Brushes.Transparent;
    }

    private void SaldiriTesti_Click(object? sender, RoutedEventArgs e)
    {
        var detay = seciliKarakter.NormalSaldir();
        string kritik = detay.KritikMi ? " 💥 KRİTİK!" : "";
        TxtSaldiriSonucu.Text = $"{seciliKarakter.SinifAdi} Saldir() çalıştı → {detay.Hasar} hasar ({detay.Aciklama}){kritik}";
        SesCal(seciliKarakter);
    }

    private void KurulumAyar_Changed(object? sender, SelectionChangedEventArgs e)
    {
        if (CmbMacBoyutu == null || CmbRakipModu == null || TxtMaviKadro == null)
            return;

        int limit = SeciliMacBoyutu() == MacBoyutu.BireBir ? 1 : 2;
        while (maviKadro.Count > limit) maviKadro.RemoveAt(maviKadro.Count - 1);
        while (kirmiziKadro.Count > limit) kirmiziKadro.RemoveAt(kirmiziKadro.Count - 1);

        KadroGuncelle();
    }

    private void MaviTakimaEkle_Click(object? sender, RoutedEventArgs e)
    {
        int limit = SeciliMacBoyutu() == MacBoyutu.BireBir ? 1 : 2;
        var kopya = seciliKarakter.Kopyala(TxtOzelAd.Text);

        if (limit == 1)
        {
            maviKadro.Clear();
            maviKadro.Add(kopya);
        }
        else if (maviKadro.Count < limit)
        {
            maviKadro.Add(kopya);
        }
        else
        {
            // Doluysa ilk slotu kaydırıp yeni seçimi ekle
            maviKadro.RemoveAt(0);
            maviKadro.Add(kopya);
        }

        KadroGuncelle();
    }

    private void KirmiziTakimaEkle_Click(object? sender, RoutedEventArgs e)
    {
        int limit = SeciliMacBoyutu() == MacBoyutu.BireBir ? 1 : 2;
        var kopya = seciliKarakter.Kopyala(TxtOzelAd.Text);

        if (limit == 1)
        {
            kirmiziKadro.Clear();
            kirmiziKadro.Add(kopya);
        }
        else if (kirmiziKadro.Count < limit)
        {
            kirmiziKadro.Add(kopya);
        }
        else
        {
            kirmiziKadro.RemoveAt(0);
            kirmiziKadro.Add(kopya);
        }

        KadroGuncelle();
    }

    private void KadroyuSifirla_Click(object? sender, RoutedEventArgs e)
    {
        maviKadro.Clear();
        kirmiziKadro.Clear();
        maviKadro.Add(seciliKarakter.Kopyala());
        KadroGuncelle();
    }

    private void KadroGuncelle()
    {
        int limit = SeciliMacBoyutu() == MacBoyutu.BireBir ? 1 : 2;
        bool pvp = SeciliRakipModu() == RakipModu.IkiKisilikPvP;

        BtnKirmiziEkle.IsVisible = pvp;
        TxtKirmiziBaslik.Text = pvp ? "KIRMIZI TAKIM (Oyuncu 2)" : "KIRMIZI TAKIM (AI Otomatik)";
        TxtKadroIpucu.Text = $"Gerekli üye: takım başı {limit}";

        TxtMaviKadro.Text = maviKadro.Count == 0
            ? "Henüz seçilmedi (boşsa aktif karakter kullanılır)"
            : string.Join("  ·  ", maviKadro.Select((k, i) => $"{i + 1}. {k.Simge} {k.Ad} ({k.SinifAdi})"));

        if (pvp)
        {
            TxtKirmiziKadro.Text = kirmiziKadro.Count == 0
                ? "Henüz seçilmedi (boşsa rastgele atanır)"
                : string.Join("  ·  ", kirmiziKadro.Select((k, i) => $"{i + 1}. {k.Simge} {k.Ad} ({k.SinifAdi})"));
        }
        else
        {
            TxtKirmiziKadro.Text = $"Yapay zeka {limit} dengeli rakip karakter seçecek.";
        }
    }

    private void SavasiBaslat_Click(object? sender, RoutedEventArgs e)
    {
        var boyut = SeciliMacBoyutu();
        int limit = boyut == MacBoyutu.BireBir ? 1 : 2;
        var rakipModu = SeciliRakipModu();
        var haritaTuru = SeciliHaritaTuru();

        var maviListe = maviKadro.Select(k => k.Kopyala()).ToList();
        while (maviListe.Count < limit)
        {
            maviListe.Add(seciliKarakter.Kopyala());
        }

        List<Karakter> kirmiziListe;
        if (rakipModu == RakipModu.IkiKisilikPvP && kirmiziKadro.Count > 0)
        {
            kirmiziListe = kirmiziKadro.Select(k => k.Kopyala()).ToList();
            while (kirmiziListe.Count < limit)
            {
                kirmiziListe.Add(RastgeleRakipUret(limit == 2 && kirmiziListe.Count == 1));
            }
        }
        else
        {
            kirmiziListe = RastgeleTakimUret(limit);
        }

        IYapayZekaStratejisi? strateji = rakipModu == RakipModu.YapayZeka
            ? (CmbRakipModu.SelectedIndex == 1 ? new AgresifStrateji() : new TaktikselStrateji())
            : null;

        sonBoyut = boyut;
        sonRakipModu = rakipModu;
        sonHaritaTuru = haritaTuru;
        sonAiStrateji = strateji;
        sonMaviTakim = maviListe.Select(k => k.Kopyala()).ToList();
        sonKirmiziTakim = kirmiziListe.Select(k => k.Kopyala()).ToList();

        YeniMacBaslat(haritaTuru, maviListe, kirmiziListe, boyut, rakipModu, strateji);
    }

    private void Rovans_Click(object? sender, RoutedEventArgs e)
    {
        if (sonMaviTakim.Count == 0 || sonKirmiziTakim.Count == 0)
            return;

        YeniMacBaslat(
            sonHaritaTuru,
            sonMaviTakim.Select(k => k.Kopyala()).ToList(),
            sonKirmiziTakim.Select(k => k.Kopyala()).ToList(),
            sonBoyut,
            sonRakipModu,
            sonAiStrateji);
    }

    private void YeniMacBaslat(
        HaritaTuru haritaTuru,
        List<Karakter> maviTakim,
        List<Karakter> kirmiziTakim,
        MacBoyutu boyut,
        RakipModu rakipModu,
        IYapayZekaStratejisi? strateji)
    {
        macOturumId++;
        efektTimer.Stop();
        aktifEfektler.Clear();
        hoverKare = null;
        aktifOnizleme = null;
        skorKaydedildi = false;
        aiOynuyor = false;
        seciliAksiyon = AksiyonTuru.NormalSaldiri;
        aiStrateji = strateji;

        var harita = HaritaFabrikasi.Olustur(haritaTuru);
        motor = new SavasMotoru(harita, maviTakim, kirmiziTakim, boyut, rakipModu);

        OverlayMacSonu.IsVisible = false;
        PanelLobi.IsVisible = false;
        PanelIstatistik.IsVisible = false;
        PanelArena.IsVisible = true;

        TxtArenaHarita.Text = $"{harita.Ad}";
        TxtOnizleme.Text = harita.Aciklama;
        ArenaGuncelle();
    }

    private void LobiyeDon_Click(object? sender, RoutedEventArgs e)
    {
        macOturumId++;
        aiOynuyor = false;
        efektTimer.Stop();
        aktifEfektler.Clear();

        OverlayMacSonu.IsVisible = false;
        PanelArena.IsVisible = false;
        PanelIstatistik.IsVisible = false;
        PanelLobi.IsVisible = true;
    }

    // =========================================================================
    // 2. 7x5 TAKTİKSEL IZGARA ARENASI
    // =========================================================================
    private void TahtaHucreleriniOlustur()
    {
        GridTahta.Children.Clear();
        for (int s = 0; s < Harita.SatirSayisi; s++)
        {
            for (int c = 0; c < Harita.SutunSayisi; c++)
            {
                var konum = new Konum(s, c);
                var hucre = new Border
                {
                    Margin = new Thickness(3),
                    CornerRadius = new CornerRadius(9),
                    BorderThickness = new Thickness(2),
                    Background = Brush.Parse("#23293A"),
                    Cursor = new Cursor(StandardCursorType.Hand),
                    Tag = konum
                };

                hucre.PointerPressed += (_, _) => HucreyeTiklandi(konum);
                hucre.PointerEntered += (_, _) => HucreHoverBasladi(konum);
                hucre.PointerExited += (_, _) => HucreHoverBitti(konum);

                tahtaKareleri[s, c] = hucre;
                GridTahta.Children.Add(hucre);
            }
        }
    }

    private void HucreHoverBasladi(Konum konum)
    {
        if (motor == null || motor.OyunBittiMi || aiOynuyor)
            return;

        hoverKare = konum;
        var aktif = motor.AktifBirim;
        var hedefler = motor.HedeflenebilirKareler(aktif, seciliAksiyon);

        if (hedefler.Contains(konum))
        {
            aktifOnizleme = motor.OnizlemeHesapla(aktif, konum, seciliAksiyon);
            if (aktifOnizleme != null)
            {
                TxtOnizleme.Text = $"{aktifOnizleme.Baslik}  —  {aktifOnizleme.Detay}";
            }
        }
        else
        {
            aktifOnizleme = null;
            var arazi = motor.Harita.Arazisi(konum);
            var birim = motor.BirimKonumda(konum);
            if (birim != null)
            {
                TxtOnizleme.Text = $"{birim.Karakter.Simge} {birim.Karakter.Ad} ({birim.Karakter.SinifAdi}) — {birim.Karakter.Can}/{birim.Karakter.MaksimumCan} HP" +
                                   (birim.Karakter.Kalkan > 0 ? $" · 🛡️{birim.Karakter.Kalkan}" : "") +
                                   $" | {AraziBilgisi.Ad(arazi)}: {AraziBilgisi.KisaAciklama(arazi)}";
            }
            else
            {
                TxtOnizleme.Text = $"{AraziBilgisi.Simge(arazi)} {AraziBilgisi.Ad(arazi)} — {AraziBilgisi.KisaAciklama(arazi)}";
            }
        }

        TahtayiCiz();
    }

    private void HucreHoverBitti(Konum konum)
    {
        if (hoverKare == konum)
        {
            hoverKare = null;
            aktifOnizleme = null;
            TahtayiCiz();
        }
    }

    private async void HucreyeTiklandi(Konum konum)
    {
        if (motor == null || motor.OyunBittiMi || aiOynuyor)
            return;

        if (SiraAiMi())
            return;

        var aktif = motor.AktifBirim;

        // 1. Seçili aksiyon için geçerli hedefse aksiyonu uygula
        if (!aktif.AksiyonYaptiMi)
        {
            var hedefler = motor.HedeflenebilirKareler(aktif, seciliAksiyon);
            if (hedefler.Contains(konum))
            {
                var sonuc = motor.AksiyonUygula(konum, seciliAksiyon);
                EfektleriGoster(sonuc.Efektler);
                SesCal(aktif.Karakter);
                seciliAksiyon = AksiyonTuru.NormalSaldiri;
                aktifOnizleme = null;
                ArenaGuncelle();
                await AiSirasiKontrolEt();
                return;
            }
        }

        // 2. Hareket edilebilir boş bir kareyse hareket et
        if (!aktif.HareketEttiMi)
        {
            var ulasilabilir = motor.UlasilabilirKareler(aktif);
            if (ulasilabilir.Contains(konum))
            {
                motor.HareketEt(konum);
                aktifOnizleme = null;
                ArenaGuncelle();
            }
        }
    }

    private void NormalSaldiriMod_Click(object? sender, RoutedEventArgs e)
    {
        if (motor == null || motor.OyunBittiMi || aiOynuyor) return;
        seciliAksiyon = AksiyonTuru.NormalSaldiri;
        aktifOnizleme = null;
        TxtOnizleme.Text = "Normal Saldırı modu: Kırmızı vurgulu bir düşmana tıkla.";
        ArenaGuncelle();
    }

    private void OzelYetenekMod_Click(object? sender, RoutedEventArgs e)
    {
        if (motor == null || motor.OyunBittiMi || aiOynuyor) return;
        if (!motor.AktifBirim.Karakter.OzelYetenekHazirMi) return;

        seciliAksiyon = AksiyonTuru.OzelYetenek;
        aktifOnizleme = null;
        TxtOnizleme.Text = $"✨ {motor.AktifBirim.Karakter.OzelYetenekAdi}: {motor.AktifBirim.Karakter.OzelYetenekAciklama}";
        ArenaGuncelle();
    }

    private void GeriAl_Click(object? sender, RoutedEventArgs e)
    {
        if (motor == null || aiOynuyor) return;
        if (motor.HareketiGeriAl())
        {
            aktifOnizleme = null;
            TxtOnizleme.Text = "↩ Hareket geri alındı. Yeni bir kare seçebilirsin.";
            ArenaGuncelle();
        }
    }

    private async void Savun_Click(object? sender, RoutedEventArgs e)
    {
        if (motor == null || motor.OyunBittiMi || aiOynuyor || SiraAiMi()) return;

        var sonuc = motor.TuruBitirVeSavun();
        EfektleriGoster(sonuc.Efektler);
        seciliAksiyon = AksiyonTuru.NormalSaldiri;
        aktifOnizleme = null;
        ArenaGuncelle();
        await AiSirasiKontrolEt();
    }

    private bool SiraAiMi()
    {
        return motor != null &&
               !motor.OyunBittiMi &&
               motor.RakipModu == RakipModu.YapayZeka &&
               motor.AktifBirim.Takim == Takim.Kirmizi;
    }

    private async Task AiSirasiKontrolEt()
    {
        if (motor == null || aiStrateji == null || !SiraAiMi() || aiOynuyor)
            return;

        int mevcutOturum = macOturumId;
        aiOynuyor = true;
        ArenaGuncelle();

        try
        {
            while (mevcutOturum == macOturumId && motor != null && !motor.OyunBittiMi && SiraAiMi())
            {
                var birim = motor.AktifBirim;
                TxtOnizleme.Text = $"🤖 {aiStrateji.Ad} ({birim.Karakter.Ad}) düşünüyor...";
                await Task.Delay(420);
                if (mevcutOturum != macOturumId || motor == null || motor.OyunBittiMi)
                    break;

                var karar = aiStrateji.KararVer(motor, birim);

                if (karar.HareketKaresi.HasValue)
                {
                    motor.HareketEt(karar.HareketKaresi.Value);
                    ArenaGuncelle();
                    await Task.Delay(420);
                    if (mevcutOturum != macOturumId || motor == null || motor.OyunBittiMi)
                        break;
                }

                if (karar.Aksiyon.HasValue && karar.HedefKare.HasValue)
                {
                    var sonuc = motor.AksiyonUygula(karar.HedefKare.Value, karar.Aksiyon.Value);
                    EfektleriGoster(sonuc.Efektler);
                    SesCal(birim.Karakter);
                }
                else
                {
                    var sonuc = motor.TuruBitirVeSavun();
                    EfektleriGoster(sonuc.Efektler);
                }

                ArenaGuncelle();
                await Task.Delay(260);
            }
        }
        finally
        {
            if (mevcutOturum == macOturumId)
            {
                aiOynuyor = false;
                ArenaGuncelle();
            }
        }
    }

    private void ArenaGuncelle()
    {
        if (motor == null)
            return;

        var aktif = motor.AktifBirim;
        bool maviSira = aktif.Takim == Takim.Mavi;

        TxtTurBilgisi.Text = $"Tur {motor.TurSayisi}";
        TxtSiraBilgisi.Text = motor.OyunBittiMi
            ? "Maç Bitti"
            : aiOynuyor
                ? $"🤖 {aktif.Karakter.Ad} Oynuyor"
                : maviSira
                    ? $"Mavi Sıra: {aktif.Karakter.Ad}"
                    : $"Kırmızı Sıra: {aktif.Karakter.Ad}";
        BadgeSira.Background = Brush.Parse(maviSira ? "#2563EB" : "#DC2626");

        // Aktif birim kartı
        BrdAktifSimge.Background = Brush.Parse(maviSira ? "#2563EB" : "#DC2626");
        TxtAktifSimge.Text = aktif.Karakter.Simge;
        TxtAktifAd.Text = aktif.Karakter.Ad;
        TxtAktifSinif.Text = $"{aktif.Karakter.SinifAdi} · {(maviSira ? "Mavi Takım" : "Kırmızı Takım")}";
        TxtAktifCan.Text = $"{aktif.Karakter.Can} / {aktif.Karakter.MaksimumCan} HP";
        TxtAktifKalkan.Text = $"🛡️ {aktif.Karakter.Kalkan}";
        PbAktifCan.Maximum = aktif.Karakter.MaksimumCan;
        PbAktifCan.Value = aktif.Karakter.Can;
        PbAktifCan.Foreground = CanBarRengi(aktif.Karakter);
        TxtAktifDurum.Text = $"Hareket: {(aktif.HareketEttiMi ? "Kullanıldı" : "Hazır")}  ·  Menzil: {aktif.Karakter.SaldiriMenzili}";

        // Buton durumları
        bool etkilesimAcik = !motor.OyunBittiMi && !aiOynuyor && !SiraAiMi();
        BtnNormalSaldiri.IsEnabled = etkilesimAcik && !aktif.AksiyonYaptiMi;
        BtnNormalSaldiri.BorderThickness = new Thickness(seciliAksiyon == AksiyonTuru.NormalSaldiri ? 2 : 0);
        BtnNormalSaldiri.BorderBrush = Brushes.Gold;

        bool ozelHazir = aktif.Karakter.OzelYetenekHazirMi;
        BtnOzelYetenek.IsEnabled = etkilesimAcik && !aktif.AksiyonYaptiMi && ozelHazir;
        BtnOzelYetenek.Content = ozelHazir
            ? $"✨ {aktif.Karakter.OzelYetenekAdi}"
            : $"⏳ {aktif.Karakter.OzelYetenekAdi} ({aktif.Karakter.KalanBeklemeSuresi} tur)";
        BtnOzelYetenek.BorderThickness = new Thickness(seciliAksiyon == AksiyonTuru.OzelYetenek && ozelHazir ? 2 : 0);
        BtnOzelYetenek.BorderBrush = Brushes.Gold;

        BtnGeriAl.IsEnabled = etkilesimAcik && motor.GeriAlinabilirMi;
        BtnSavun.IsEnabled = etkilesimAcik;

        // Savaş günlüğünü güncelle (en son kayıt altta)
        LstSavasGunlugu.ItemsSource = motor.Gunluk.ToList();
        if (motor.Gunluk.Count > 0)
        {
            LstSavasGunlugu.ScrollIntoView(motor.Gunluk[^1]);
        }

        TahtayiCiz();

        if (motor.OyunBittiMi)
        {
            MacSonunuGoster();
        }
    }

    private void TahtayiCiz()
    {
        if (motor == null)
            return;

        var aktif = motor.AktifBirim;
        var hareketKareleri = (!motor.OyunBittiMi && !aiOynuyor && !aktif.HareketEttiMi)
            ? motor.UlasilabilirKareler(aktif)
            : new HashSet<Konum>();
        var hedefKareleri = (!motor.OyunBittiMi && !aiOynuyor && !aktif.AksiyonYaptiMi)
            ? new HashSet<Konum>(motor.HedeflenebilirKareler(aktif, seciliAksiyon))
            : new HashSet<Konum>();

        var onizlemeKareleri = aktifOnizleme != null
            ? new HashSet<Konum>(aktifOnizleme.EtkilenenKareler)
            : new HashSet<Konum>();
        Konum? ikinciOnizleme = aktifOnizleme?.IkinciKonum;

        for (int s = 0; s < Harita.SatirSayisi; s++)
        {
            for (int c = 0; c < Harita.SutunSayisi; c++)
            {
                var konum = new Konum(s, c);
                var hucre = tahtaKareleri[s, c];
                var arazi = motor.Harita.Arazisi(konum);
                var birim = motor.BirimKonumda(konum);

                bool hareketMi = hareketKareleri.Contains(konum);
                bool hedefMi = hedefKareleri.Contains(konum);
                bool onizlemeMi = onizlemeKareleri.Contains(konum);
                bool ikinciMi = ikinciOnizleme == konum;

                hucre.Background = AraziArkaPlani(arazi, hareketMi, onizlemeMi, ikinciMi);

                if (ikinciMi)
                {
                    hucre.BorderBrush = Brush.Parse(aktif.Karakter.IsinlanmaOzelYetenegiMi ? "#1ABC9C" : "#F39C12");
                }
                else if (onizlemeMi)
                {
                    hucre.BorderBrush = Brush.Parse(aktifOnizleme?.RenkKodu ?? "#F1C40F");
                }
                else if (hedefMi)
                {
                    bool dostHedef = seciliAksiyon == AksiyonTuru.OzelYetenek && aktif.Karakter.OzelYetenekDostHedeflerMi;
                    bool isinlanma = seciliAksiyon == AksiyonTuru.OzelYetenek && aktif.Karakter.IsinlanmaOzelYetenegiMi;
                    hucre.BorderBrush = Brush.Parse(dostHedef ? "#2ECC71" : isinlanma ? "#1ABC9C" : "#EF4444");
                }
                else if (birim != null && birim.Id == aktif.Id && !motor.OyunBittiMi)
                {
                    hucre.BorderBrush = Brush.Parse("#F1C40F");
                }
                else if (hareketMi)
                {
                    hucre.BorderBrush = Brush.Parse("#60A5FA");
                }
                else
                {
                    hucre.BorderBrush = Brush.Parse(koyuMod ? "#2A3145" : "#CBD5E1");
                }

                hucre.Child = HucreIcerigiOlustur(konum, arazi, birim, ikinciMi);
            }
        }
    }

    private Control HucreIcerigiOlustur(Konum konum, AraziTuru arazi, Birim? birim, bool ikinciOnizlemeMi)
    {
        var kok = new Grid();
        string araziSimge = AraziBilgisi.Simge(arazi);

        if (!string.IsNullOrEmpty(araziSimge))
        {
            kok.Children.Add(new TextBlock
            {
                Text = araziSimge,
                FontSize = birim == null ? 24 : 13,
                Opacity = birim == null ? 0.9 : 0.7,
                HorizontalAlignment = birim == null ? HorizontalAlignment.Center : HorizontalAlignment.Left,
                VerticalAlignment = birim == null ? VerticalAlignment.Center : VerticalAlignment.Top,
                Margin = birim == null ? new Thickness(0) : new Thickness(4, 2, 0, 0)
            });
        }

        if (ikinciOnizlemeMi && birim == null)
        {
            kok.Children.Add(new TextBlock
            {
                Text = motor?.AktifBirim.Karakter.IsinlanmaOzelYetenegiMi == true ? "⬋ IŞINLAN" : "↩ İTİŞ",
                FontSize = 10,
                FontWeight = FontWeight.Bold,
                Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(0, 0, 0, 4)
            });
        }

        if (birim != null)
        {
            string takimRenk = birim.Takim == Takim.Mavi ? "#2563EB" : "#DC2626";
            var icerik = new StackPanel
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Spacing = 2,
                Margin = new Thickness(4)
            };

            var rozet = new Border
            {
                Width = 40,
                Height = 40,
                CornerRadius = new CornerRadius(20),
                Background = Brush.Parse(takimRenk),
                BorderBrush = Brush.Parse(birim.Karakter.RenkKodu),
                BorderThickness = new Thickness(2),
                HorizontalAlignment = HorizontalAlignment.Center,
                Child = new TextBlock
                {
                    Text = birim.Karakter.Simge,
                    FontSize = 20,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            };

            string kisaAd = birim.Karakter.Ad.Length > 10
                ? birim.Karakter.Ad[..10]
                : birim.Karakter.Ad;

            icerik.Children.Add(rozet);
            icerik.Children.Add(new TextBlock
            {
                Text = kisaAd,
                FontSize = 10.5,
                FontWeight = FontWeight.Bold,
                Foreground = koyuMod ? Brushes.White : Brush.Parse("#0F172A"),
                HorizontalAlignment = HorizontalAlignment.Center
            });

            icerik.Children.Add(new ProgressBar
            {
                Minimum = 0,
                Maximum = birim.Karakter.MaksimumCan,
                Value = birim.Karakter.Can,
                Width = 68,
                Height = 6,
                CornerRadius = new CornerRadius(3),
                Foreground = CanBarRengi(birim.Karakter),
                Background = Brush.Parse("#11141C")
            });

            string durumSatiri = $"{birim.Karakter.Can}/{birim.Karakter.MaksimumCan}" +
                                 (birim.Karakter.Kalkan > 0 ? $" 🛡️{birim.Karakter.Kalkan}" : "");
            icerik.Children.Add(new TextBlock
            {
                Text = durumSatiri,
                FontSize = 9.5,
                FontWeight = FontWeight.SemiBold,
                Foreground = koyuMod ? Brush.Parse("#E2E8F0") : Brush.Parse("#1E293B"),
                HorizontalAlignment = HorizontalAlignment.Center
            });

            kok.Children.Add(icerik);
        }

        if (aktifEfektler.TryGetValue(konum, out var efekt))
        {
            kok.Children.Add(new Border
            {
                Background = Brush.Parse("#CC0F172A"),
                BorderBrush = Brush.Parse(efekt.RenkKodu),
                BorderThickness = new Thickness(1.5),
                CornerRadius = new CornerRadius(7),
                Padding = new Thickness(6, 2),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, 4, 0, 0),
                Child = new TextBlock
                {
                    Text = efekt.Yazi,
                    FontSize = 11,
                    FontWeight = FontWeight.Bold,
                    Foreground = Brush.Parse(efekt.RenkKodu)
                }
            });
        }

        return kok;
    }

    private void EfektleriGoster(List<GoruntulemeEfekti> efektler)
    {
        if (efektler.Count == 0)
            return;

        aktifEfektler.Clear();
        foreach (var e in efektler)
        {
            aktifEfektler[e.Konum] = e;
        }

        efektTimer.Stop();
        efektTimer.Start();
    }

    private void MacSonunuGoster()
    {
        if (motor == null)
            return;

        var ozet = motor.MacOzetiOlustur();
        if (!skorKaydedildi)
        {
            skorYoneticisi.MacKaydet(ozet);
            skorKaydedildi = true;
        }

        bool maviKazandi = ozet.Kazanan == Takim.Mavi;
        TxtMacSonuBaslik.Text = maviKazandi ? "🏆 MAVİ TAKIM KAZANDI!" : "🏆 KIRMIZI TAKIM KAZANDI!";
        TxtMacSonuBaslik.Foreground = Brush.Parse(maviKazandi ? "#60A5FA" : "#F87171");
        TxtMacSonuAlt.Text = $"{ozet.HaritaAdi} haritasında {ozet.TurSayisi}. turda zafer elde edildi. Sonuç JSON skor geçmişine kaydedildi.";

        TxtOzetMaviHasar.Text = $"Mavi Hasar: {ozet.MaviToplamHasar}";
        TxtOzetKirmiziHasar.Text = $"Kırmızı Hasar: {ozet.KirmiziToplamHasar}";
        TxtOzetOzel.Text = $"Özel Yetenek: {ozet.ToplamOzelYetenek}";
        TxtOzetTur.Text = $"Toplam Tur: {ozet.TurSayisi}";

        OverlayMacSonu.IsVisible = true;
    }

    // =========================================================================
    // 3. İSTATİSTİKLER EKRANI (JSON)
    // =========================================================================
    private void IstatistikAc_Click(object? sender, RoutedEventArgs e)
    {
        IstatistikleriDoldur();
        PanelLobi.IsVisible = false;
        PanelArena.IsVisible = false;
        PanelIstatistik.IsVisible = true;
    }

    private void SkorSifirla_Click(object? sender, RoutedEventArgs e)
    {
        skorYoneticisi.Sifirla();
        IstatistikleriDoldur();
    }

    private void IstatistikleriDoldur()
    {
        var veri = skorYoneticisi.Yukle();
        TxtIstToplamMac.Text = veri.ToplamMac.ToString();
        TxtIstMaviGal.Text = veri.MaviGalibiyet.ToString();
        TxtIstKirmiziGal.Text = veri.KirmiziGalibiyet.ToString();
        TxtIstFavoriSinif.Text = skorYoneticisi.FavoriSinif(veri);

        PanelSonMaclar.Children.Clear();

        if (veri.SonMaclar.Count == 0)
        {
            PanelSonMaclar.Children.Add(new TextBlock
            {
                Text = "Henüz kayıtlı maç bulunmuyor. İlk taktiksel maçını oynayarak istatistik oluşturabilirsin!",
                Foreground = koyuMod ? Brush.Parse("#9AA4BF") : Brush.Parse("#475569"),
                FontSize = 14
            });
            return;
        }

        foreach (var mac in veri.SonMaclar)
        {
            bool mavi = mac.Kazanan.Contains("Mavi");
            PanelSonMaclar.Children.Add(new Border
            {
                Background = Brush.Parse(koyuMod ? "#141720" : "#F1F5F9"),
                BorderBrush = Brush.Parse(mavi ? "#2563EB" : "#DC2626"),
                BorderThickness = new Thickness(4, 0, 0, 0),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(14, 10),
                Child = new Grid
                {
                    ColumnDefinitions = new ColumnDefinitions("*, Auto"),
                    Children =
                    {
                        new StackPanel
                        {
                            Spacing = 2,
                            Children =
                            {
                                new TextBlock
                                {
                                    Text = $"{mac.Kazanan} kazandı · {mac.HaritaAdi} ({mac.Mod})",
                                    FontWeight = FontWeight.Bold,
                                    FontSize = 13.5,
                                    Foreground = koyuMod ? Brushes.White : Brush.Parse("#0F172A")
                                },
                                new TextBlock
                                {
                                    Text = $"Mavi: {mac.MaviTakim} ({mac.MaviHasar} hasar)  vs  Kırmızı: {mac.KirmiziTakim} ({mac.KirmiziHasar} hasar)",
                                    FontSize = 12,
                                    Foreground = koyuMod ? Brush.Parse("#A0A8C0") : Brush.Parse("#475569")
                                }
                            }
                        },
                        new StackPanel
                        {
                            HorizontalAlignment = HorizontalAlignment.Right,
                            VerticalAlignment = VerticalAlignment.Center,
                            [Grid.ColumnProperty] = 1,
                            Children =
                            {
                                new TextBlock
                                {
                                    Text = $"Tur: {mac.TurSayisi} · Özel: {mac.OzelYetenekSayisi}",
                                    FontSize = 11.5,
                                    FontWeight = FontWeight.Bold,
                                    Foreground = Brush.Parse("#F1C40F"),
                                    HorizontalAlignment = HorizontalAlignment.Right
                                },
                                new TextBlock
                                {
                                    Text = mac.Tarih.ToString("dd.MM.yyyy HH:mm"),
                                    FontSize = 11,
                                    Foreground = koyuMod ? Brush.Parse("#9AA4BF") : Brush.Parse("#64748B"),
                                    HorizontalAlignment = HorizontalAlignment.Right
                                }
                            }
                        }
                    }
                }
            });
        }
    }

    // =========================================================================
    // 4. TEMA VE YARDIMCILAR
    // =========================================================================
    private void TemaDegistir_Click(object? sender, RoutedEventArgs e)
    {
        koyuMod = !koyuMod;
        TemayiUygula();
        if (PanelArena.IsVisible) TahtayiCiz();
        if (PanelIstatistik.IsVisible) IstatistikleriDoldur();
    }

    private void TemayiUygula()
    {
        var pencereBg = Brush.Parse(koyuMod ? "#141720" : "#E8EEF5");
        var kartBg = Brush.Parse(koyuMod ? "#1D2230" : "#FFFFFF");
        var icKutuBg = Brush.Parse(koyuMod ? "#141720" : "#F1F5F9");
        var ikincilPanel = Brush.Parse(koyuMod ? "#1A1F2C" : "#F8FAFC");
        var baslikRenk = koyuMod ? Brushes.White : Brush.Parse("#1E293B");
        var metinRenk = Brush.Parse(koyuMod ? "#D0D6E8" : "#334155");
        var altRenk = Brush.Parse(koyuMod ? "#9AA4BF" : "#64748B");

        AnaPencere.Background = pencereBg;
        SolPanel.Background = kartBg;
        SagPanel.Background = kartBg;
        KurulumPanel.Background = kartBg;
        SonucKutusu.Background = icKutuBg;
        ArenaUstPanel.Background = kartBg;
        TahtaCerceve.Background = ikincilPanel;
        OnizlemeKutusu.Background = kartBg;
        LejantKutusu.Background = ikincilPanel;
        AktifBirimPanel.Background = kartBg;
        AksiyonPanel.Background = kartBg;
        GunlukPanel.Background = kartBg;
        KartMacSonu.Background = kartBg;
        IstUstPanel.Background = kartBg;
        IstListePanel.Background = kartBg;
        KartToplamMac.Background = kartBg;
        KartMaviGal.Background = kartBg;
        KartKirmiziGal.Background = kartBg;
        KartFavoriSinif.Background = kartBg;

        TxtSinifAdi.Foreground = baslikRenk;
        TxtAciklama.Foreground = metinRenk;
        TxtOzelYetenekAciklama.Foreground = metinRenk;
        TxtOnizleme.Foreground = baslikRenk;
        TxtAktifAd.Foreground = baslikRenk;
        TxtAktifDurum.Foreground = metinRenk;
        TxtMacSonuAlt.Foreground = metinRenk;
        TxtIstToplamMac.Foreground = baslikRenk;
        TxtMarkaAlt.Foreground = altRenk;

        TxtOzelAd.Background = icKutuBg;
        TxtOzelAd.Foreground = baslikRenk;
        LstSavasGunlugu.Background = icKutuBg;
        LstSavasGunlugu.Foreground = baslikRenk;

        KutuMaviKadro.Background = Brush.Parse(koyuMod ? "#16213A" : "#DBEAFE");
        KutuKirmiziKadro.Background = Brush.Parse(koyuMod ? "#331B22" : "#FEE2E2");
        TxtMaviKadro.Foreground = baslikRenk;
        TxtKirmiziKadro.Foreground = baslikRenk;

        string butonEtiket = koyuMod ? "☀️ Açık Mod" : "🌙 Koyu Mod";
        BtnTema.Content = butonEtiket;
        BtnArenaTema.Content = butonEtiket;
    }

    private IBrush AraziArkaPlani(AraziTuru arazi, bool hareketMi, bool onizlemeMi, bool ikinciOnizlemeMi)
    {
        if (ikinciOnizlemeMi) return Brush.Parse(koyuMod ? "#1E4E4A" : "#99F6E4");
        if (onizlemeMi) return Brush.Parse(koyuMod ? "#5A3324" : "#FED7AA");
        if (hareketMi) return Brush.Parse(koyuMod ? "#1E3A5F" : "#BFDBFE");

        return arazi switch
        {
            AraziTuru.Kaya       => Brush.Parse(koyuMod ? "#374151" : "#94A3B8"),
            AraziTuru.Orman      => Brush.Parse(koyuMod ? "#1E3A2F" : "#BBF7D0"),
            AraziTuru.SifaPinari => Brush.Parse(koyuMod ? "#163B50" : "#BAE6FD"),
            AraziTuru.Lav        => Brush.Parse(koyuMod ? "#4B2219" : "#FECACA"),
            _                    => Brush.Parse(koyuMod ? "#23293A" : "#E2E8F0")
        };
    }

    private static IBrush CanBarRengi(Karakter k)
    {
        double oran = (double)k.Can / k.MaksimumCan;
        return Brush.Parse(oran > 0.5 ? "#2ECC71" : oran > 0.25 ? "#F1C40F" : "#E74C3C");
    }

    private MacBoyutu SeciliMacBoyutu() => CmbMacBoyutu.SelectedIndex == 1 ? MacBoyutu.IkiyeIki : MacBoyutu.BireBir;
    private RakipModu SeciliRakipModu() => CmbRakipModu.SelectedIndex == 2 ? RakipModu.IkiKisilikPvP : RakipModu.YapayZeka;

    private HaritaTuru SeciliHaritaTuru() => CmbHarita.SelectedIndex switch
    {
        1 => HaritaTuru.KaranlikOrman,
        2 => HaritaTuru.VolkanikGecit,
        3 => HaritaTuru.Rastgele,
        _ => HaritaTuru.AntikArena
    };

    private List<Karakter> RastgeleTakimUret(int adet)
    {
        var havuz = new Karakter[]
        {
            new Savasci("Kızıl Şövalye"),
            new Buyucu("Alev Büyücüsü"),
            new Okcu("Gölge Avcısı"),
            new Golge("Karanlık Pençe"),
            new RunKoruyucu("Rün Bekçisi")
        };

        var r = new Random();
        return havuz.OrderBy(_ => r.Next()).Take(adet).Select(k => k.Kopyala()).ToList();
    }

    private Karakter RastgeleRakipUret(bool farkliOlabilir)
    {
        var liste = RastgeleTakimUret(farkliOlabilir ? 2 : 1);
        return liste[^1];
    }

    private void SesCal(Karakter k)
    {
        // Hocanın macOS sistem sesi desteği korunur
        if (!OperatingSystem.IsMacOS()) return;

        string sesYolu = k switch
        {
            Savasci     => "/System/Library/Sounds/Hero.aiff",
            Buyucu      => "/System/Library/Sounds/Glass.aiff",
            Okcu        => "/System/Library/Sounds/Pop.aiff",
            Golge       => "/System/Library/Sounds/Submarine.aiff",
            RunKoruyucu => "/System/Library/Sounds/Ping.aiff",
            _           => "/System/Library/Sounds/Tink.aiff"
        };

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "afplay",
                Arguments = sesYolu,
                UseShellExecute = false,
                CreateNoWindow = true
            });
        }
        catch
        {
            // Ses çalınamazsa uygulamayı durdurma
        }
    }
}
