using System;
using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace KarakterHavuzu;

public partial class MainWindow : Window
{
    // Havuzda oluşturulan karakterler (Polimorfizm: Hepsi Karakter tipinde)
    private readonly Savasci savasci = new Savasci("Demir Şövalye");
    private readonly Buyucu buyucu = new Buyucu("Ateş Büyücüsü");
    private readonly Okcu okcu = new Okcu("Orman Okçusu");
    private readonly Suikastci suikastci = new Suikastci("Gölge Suikastçısı");

    private Karakter seciliKarakter;
    private bool koyuMod = true;

    public MainWindow()
    {
        InitializeComponent();
        seciliKarakter = savasci;
        ArayuzuGuncelle(seciliKarakter);
    }

    private void KarakterSec_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string tag)
        {
            seciliKarakter = tag switch
            {
                "Buyucu"    => buyucu,
                "Okcu"      => okcu,
                "Suikastci" => suikastci,
                _           => savasci
            };
            ArayuzuGuncelle(seciliKarakter);
            SesCal(seciliKarakter);
        }
    }

    private void SesCal(Karakter k)
    {
        if (!OperatingSystem.IsMacOS()) return;

        string sesYolu = k switch
        {
            Savasci   => "/System/Library/Sounds/Hero.aiff",
            Buyucu    => "/System/Library/Sounds/Glass.aiff",
            Okcu      => "/System/Library/Sounds/Pop.aiff",
            Suikastci => "/System/Library/Sounds/Submarine.aiff",
            _         => "/System/Library/Sounds/Tink.aiff"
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

    private void ArayuzuGuncelle(Karakter k)
    {
        TxtSimge.Text = k.Simge;
        TxtSinifAdi.Text = k.SinifAdi;
        TxtAltBaslik.Text = k.Ad;
        TxtAciklama.Text = k.Aciklama;

        TxtCanDegeri.Text = $"{k.MaksimumCan} HP";
        PbCan.Value = k.MaksimumCan;

        TxtGucDegeri.Text = $"{k.TemelGuc} Güç";
        PbGuc.Value = k.TemelGuc;

        BrdSimge.Background = Brush.Parse(k.RenkKodu);
        TxtSaldiriSonucu.Text = $"{k.SinifAdi} seçildi. Saldırı testi için butona basabilirsin.";
    }

    private void SaldiriTesti_Click(object? sender, RoutedEventArgs e)
    {
        int hasar = seciliKarakter.Saldir();
        TxtSaldiriSonucu.Text = $"{seciliKarakter.SinifAdi} Saldir() çalıştı -> {hasar} hasar üretti!";
    }

    private void SecimiOnayla_Click(object? sender, RoutedEventArgs e)
    {
        TxtSaldiriSonucu.Text = $"✔ Seçim Onaylandı: {seciliKarakter.Ad} ({seciliKarakter.SinifAdi}) havuzdan seçildi!";
    }

    private void TemaDegistir_Click(object? sender, RoutedEventArgs e)
    {
        koyuMod = !koyuMod;

        if (koyuMod)
        {
            AnaPencere.Background = Brush.Parse("#181A24");
            SolPanel.Background = Brush.Parse("#202432");
            SagPanel.Background = Brush.Parse("#202432");
            SonucKutusu.Background = Brush.Parse("#181A24");
            TxtSinifAdi.Foreground = Brushes.White;
            TxtAciklama.Foreground = Brush.Parse("#D0D6E8");
            BtnTema.Content = "☀️ Açık Mod";
        }
        else
        {
            AnaPencere.Background = Brush.Parse("#EAEFF5");
            SolPanel.Background = Brush.Parse("#FFFFFF");
            SagPanel.Background = Brush.Parse("#FFFFFF");
            SonucKutusu.Background = Brush.Parse("#F0F4F8");
            TxtSinifAdi.Foreground = Brush.Parse("#1E2430");
            TxtAciklama.Foreground = Brush.Parse("#3A4252");
            BtnTema.Content = "🌙 Koyu Mod";
        }
    }
}
