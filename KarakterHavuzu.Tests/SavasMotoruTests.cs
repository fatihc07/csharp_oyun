using System;
using KarakterHavuzu.Oyun;
using Xunit;

namespace KarakterHavuzu.Tests;

public class SavasMotoruTests
{
    private static Harita DuzHarita() =>
        new("Düz", "Test haritası", new AraziTuru[Harita.SatirSayisi, Harita.SutunSayisi]);

    [Fact]
    public void Savasci_KalkanDarbesi_KayayaCarpmaEkHasariVerir()
    {
        var izgara = new AraziTuru[Harita.SatirSayisi, Harita.SutunSayisi];
        izgara[2, 3] = AraziTuru.Kaya;
        var harita = new Harita("KayaTest", "Test", izgara);

        var motor = new SavasMotoru(harita, new[]
        {
            ((Karakter)new Savasci("Mavi"), Takim.Mavi, new Konum(2, 1)),
            (new Savasci("Kirmizi"), Takim.Kirmizi, new Konum(2, 2))
        }, rastgele: new Random(1));

        var kirmizi = motor.Birimler[1];
        var sonuc = motor.AksiyonUygula(new Konum(2, 2), AksiyonTuru.OzelYetenek);

        Assert.True(sonuc.Basarili);
        Assert.Equal(new Konum(2, 2), kirmizi.Konum); // Kaya yüzünden geri gidemedi
        Assert.InRange(kirmizi.Karakter.MaksimumCan - kirmizi.Karakter.Can, 30, 36); // 18-24 + 12 çarpma
    }

    [Fact]
    public void Savasci_KalkanDarbesi_LavaItmeEkHasariVerir()
    {
        var izgara = new AraziTuru[Harita.SatirSayisi, Harita.SutunSayisi];
        izgara[2, 3] = AraziTuru.Lav;
        var harita = new Harita("LavTest", "Test", izgara);

        var motor = new SavasMotoru(harita, new[]
        {
            ((Karakter)new Savasci("Mavi"), Takim.Mavi, new Konum(2, 1)),
            (new Savasci("Kirmizi"), Takim.Kirmizi, new Konum(2, 2))
        }, rastgele: new Random(1));

        var kirmizi = motor.Birimler[1];
        var sonuc = motor.AksiyonUygula(new Konum(2, 2), AksiyonTuru.OzelYetenek);

        Assert.True(sonuc.Basarili);
        Assert.Equal(new Konum(2, 3), kirmizi.Konum); // Lava itildi
        Assert.InRange(kirmizi.Karakter.MaksimumCan - kirmizi.Karakter.Can, 30, 36); // 18-24 + 12 lav
    }

    [Fact]
    public void Buyucu_AtesPatlamasi_BirdenFazlaDusmaniVurur()
    {
        var motor = new SavasMotoru(DuzHarita(), new[]
        {
            ((Karakter)new Buyucu("MaviBüyücü"), Takim.Mavi, new Konum(2, 1)),
            (new Savasci("R1"), Takim.Kirmizi, new Konum(2, 3)),
            (new Okcu("R2"), Takim.Kirmizi, new Konum(1, 3))
        }, rastgele: new Random(2));

        var r1 = motor.Birimler[1];
        var r2 = motor.Birimler[2];

        var sonuc = motor.AksiyonUygula(new Konum(2, 3), AksiyonTuru.OzelYetenek);

        Assert.True(sonuc.Basarili);
        Assert.True(r1.Karakter.Can < r1.Karakter.MaksimumCan);
        Assert.True(r2.Karakter.Can < r2.Karakter.MaksimumCan);
    }

    [Fact]
    public void Golge_Isinlanma_KayaUzerindenHedefArkasinaGecer()
    {
        var izgara = new AraziTuru[Harita.SatirSayisi, Harita.SutunSayisi];
        izgara[2, 2] = AraziTuru.Kaya;
        var harita = new Harita("GolgeTest", "Test", izgara);

        var motor = new SavasMotoru(harita, new[]
        {
            ((Karakter)new Golge("MaviGölge"), Takim.Mavi, new Konum(2, 1)),
            (new Okcu("KirmiziOkçu"), Takim.Kirmizi, new Konum(2, 3))
        }, rastgele: new Random(3));

        var golge = motor.Birimler[0];
        var hedef = motor.Birimler[1];

        var sonuc = motor.AksiyonUygula(new Konum(2, 3), AksiyonTuru.OzelYetenek);

        Assert.True(sonuc.Basarili);
        Assert.Equal(new Konum(2, 4), golge.Konum); // Hedefin tam arkasına ışınlandı
        Assert.InRange(hedef.Karakter.MaksimumCan - hedef.Karakter.Can, 32, 40);
    }

    [Fact]
    public void Okcu_KeskinAtis_OrmanVeKalkanYoksayar()
    {
        var izgara = new AraziTuru[Harita.SatirSayisi, Harita.SutunSayisi];
        izgara[2, 4] = AraziTuru.Orman;
        var harita = new Harita("OkcuTest", "Test", izgara);

        var motor = new SavasMotoru(harita, new[]
        {
            ((Karakter)new Okcu("MaviOkçu"), Takim.Mavi, new Konum(2, 0)),
            (new Savasci("KirmiziTank"), Takim.Kirmizi, new Konum(2, 4))
        }, rastgele: new Random(4));

        var hedef = motor.Birimler[1];
        hedef.Karakter.KalkanEkle(20);

        motor.AksiyonUygula(new Konum(2, 4), AksiyonTuru.OzelYetenek);

        Assert.Equal(20, hedef.Karakter.Kalkan); // Kalkan ellenmedi
        Assert.InRange(hedef.Karakter.MaksimumCan - hedef.Karakter.Can, 26, 48);
    }

    [Fact]
    public void RunKoruyucu_KorumaRunu_IyilestirirVeKalkanEkler()
    {
        var motor = new SavasMotoru(DuzHarita(), new[]
        {
            ((Karakter)new RunKoruyucu("Destek"), Takim.Mavi, new Konum(2, 1)),
            (new Savasci("Tank"), Takim.Mavi, new Konum(2, 2)),
            (new Savasci("Rakip"), Takim.Kirmizi, new Konum(2, 6))
        });

        var dost = motor.Birimler[1];
        dost.Karakter.HasarAl(40);

        var sonuc = motor.AksiyonUygula(new Konum(2, 2), AksiyonTuru.OzelYetenek);

        Assert.True(sonuc.Basarili);
        Assert.Equal(dost.Karakter.MaksimumCan - 15, dost.Karakter.Can); // -40 +25 = -15
        Assert.Equal(RunKoruyucu.KalkanMiktari, dost.Karakter.Kalkan);
    }

    [Fact]
    public void HareketiGeriAl_Ve_TurSonuSifaPinariCalisir()
    {
        var izgara = new AraziTuru[Harita.SatirSayisi, Harita.SutunSayisi];
        izgara[2, 2] = AraziTuru.SifaPinari;
        var harita = new Harita("UndoPinar", "Test", izgara);

        var motor = new SavasMotoru(harita, new[]
        {
            ((Karakter)new Savasci("Mavi"), Takim.Mavi, new Konum(2, 1)),
            (new Savasci("Kirmizi"), Takim.Kirmizi, new Konum(2, 6))
        });

        var mavi = motor.Birimler[0];
        mavi.Karakter.HasarAl(30);

        Assert.True(motor.HareketEt(new Konum(2, 2)).Basarili);
        Assert.True(motor.GeriAlinabilirMi);
        Assert.True(motor.HareketiGeriAl());
        Assert.Equal(new Konum(2, 1), mavi.Konum);
        Assert.False(mavi.HareketEttiMi);

        // Tekrar pınara gidip savunarak turu bitir -> +12 HP iyileşme ve +6 kalkan
        motor.HareketEt(new Konum(2, 2));
        motor.TuruBitirVeSavun();

        Assert.Equal(mavi.Karakter.MaksimumCan - 18, mavi.Karakter.Can);
        Assert.Equal(6, mavi.Karakter.Kalkan);
    }
}
