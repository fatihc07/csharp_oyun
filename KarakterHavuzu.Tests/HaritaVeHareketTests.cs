using System;
using System.Collections.Generic;
using KarakterHavuzu.Oyun;
using Xunit;

namespace KarakterHavuzu.Tests;

public class HaritaVeHareketTests
{
    [Theory]
    [InlineData(HaritaTuru.AntikArena)]
    [InlineData(HaritaTuru.KaranlikOrman)]
    [InlineData(HaritaTuru.VolkanikGecit)]
    [InlineData(HaritaTuru.Rastgele)]
    public void HaritaFabrikasi_BaslangicKareleriDuzVeBaglantili(HaritaTuru tur)
    {
        var harita = HaritaFabrikasi.Olustur(tur, new Random(42));

        foreach (var k in HaritaFabrikasi.MaviBaslangicKareleri)
            Assert.Equal(AraziTuru.Duz, harita.Arazisi(k));

        foreach (var k in HaritaFabrikasi.KirmiziBaslangicKareleri)
            Assert.Equal(AraziTuru.Duz, harita.Arazisi(k));

        // BFS ile mavi (2,0) noktasından kırmızı (2,6) noktasına yol olmalı
        var ziyaret = new HashSet<Konum>();
        var kuyruk = new Queue<Konum>();
        var baslangic = new Konum(2, 0);
        ziyaret.Add(baslangic);
        kuyruk.Enqueue(baslangic);

        while (kuyruk.Count > 0)
        {
            var mevcut = kuyruk.Dequeue();
            foreach (var (ds, dc) in Konum.Yonler)
            {
                var komsu = mevcut.Ekle(ds, dc);
                if (harita.GecilebilirMi(komsu) && ziyaret.Add(komsu))
                    kuyruk.Enqueue(komsu);
            }
        }

        Assert.Contains(new Konum(2, 6), ziyaret);
    }

    [Fact]
    public void UlasilabilirKareler_KayaVeDoluKaredenGecmez()
    {
        var izgara = new AraziTuru[Harita.SatirSayisi, Harita.SutunSayisi];
        izgara[2, 2] = AraziTuru.Kaya;
        var harita = new Harita("Test", "Test", izgara);

        var motor = new SavasMotoru(harita, new[]
        {
            ((Karakter)new Savasci("Mavi"), Takim.Mavi, new Konum(2, 1)),
            (new Savasci("Rakip"), Takim.Kirmizi, new Konum(1, 1))
        });

        var ulasilabilir = motor.UlasilabilirKareler(motor.AktifBirim);

        Assert.DoesNotContain(new Konum(2, 2), ulasilabilir); // Kaya
        Assert.DoesNotContain(new Konum(1, 1), ulasilabilir); // Rakip birim
        Assert.Contains(new Konum(2, 0), ulasilabilir);
        Assert.Contains(new Konum(3, 1), ulasilabilir);
    }
}
