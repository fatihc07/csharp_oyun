using System;
using System.Collections.Generic;
using System.IO;
using KarakterHavuzu.Oyun;
using KarakterHavuzu.Veri;
using KarakterHavuzu.YapayZeka;
using Xunit;

namespace KarakterHavuzu.Tests;

public class YapayZekaVeSkorTests
{
    [Fact]
    public void TaktikselStrateji_DusukCandaSifaPinariniSecerVeLavdanKacinir()
    {
        var izgara = new AraziTuru[Harita.SatirSayisi, Harita.SutunSayisi];
        izgara[2, 5] = AraziTuru.SifaPinari;
        izgara[1, 6] = AraziTuru.Lav;
        var harita = new Harita("AITest", "Test", izgara);

        var motor = new SavasMotoru(harita, new[]
        {
            ((Karakter)new Savasci("KırmızıAI"), Takim.Kirmizi, new Konum(2, 6)),
            (new Savasci("MaviOyuncu"), Takim.Mavi, new Konum(2, 0))
        });

        var aiBirim = motor.AktifBirim;
        aiBirim.Karakter.HasarAl(80); // Canı düşük -> şifa pınarına gitmeli

        IYapayZekaStratejisi taktik = new TaktikselStrateji();
        var karar = taktik.KararVer(motor, aiBirim);

        Assert.Equal(new Konum(2, 5), karar.HareketKaresi);
        Assert.NotEqual(new Konum(1, 6), karar.HareketKaresi);
    }

    [Fact]
    public void AgresifStrateji_MenzildekiDusmanaGecerliSaldiriUretir()
    {
        var harita = new Harita("Agresif", "Test", new AraziTuru[Harita.SatirSayisi, Harita.SutunSayisi]);
        var motor = new SavasMotoru(harita, new[]
        {
            ((Karakter)new Savasci("AI"), Takim.Kirmizi, new Konum(2, 3)),
            (new Okcu("Oyuncu"), Takim.Mavi, new Konum(2, 2))
        });

        IYapayZekaStratejisi agresif = new AgresifStrateji();
        var karar = agresif.KararVer(motor, motor.AktifBirim);

        Assert.NotNull(karar.Aksiyon);
        Assert.Equal(new Konum(2, 2), karar.HedefKare);
    }

    [Fact]
    public void SkorYoneticisi_JsonKaydetYukleVeFavoriSinifDogruCalisir()
    {
        string geciciDosya = Path.Combine(Path.GetTempPath(), $"kh_test_{Guid.NewGuid():N}.json");
        try
        {
            var yonetici = new SkorYoneticisi(geciciDosya);
            var ozet = new MacOzeti(
                Takim.Mavi,
                5,
                "Antik Arena",
                MacBoyutu.IkiyeIki,
                RakipModu.YapayZeka,
                new List<string> { "Gölge", "Rün Koruyucu" },
                new List<string> { "Savaşçı", "Büyücü" },
                145,
                110,
                4);

            yonetici.MacKaydet(ozet);
            var yuklenen = yonetici.Yukle();

            Assert.Equal(1, yuklenen.ToplamMac);
            Assert.Equal(1, yuklenen.MaviGalibiyet);
            Assert.Equal(0, yuklenen.KirmiziGalibiyet);
            Assert.Single(yuklenen.SonMaclar);
            Assert.Contains("Gölge", yonetici.FavoriSinif(yuklenen));
        }
        finally
        {
            if (File.Exists(geciciDosya))
                File.Delete(geciciDosya);
        }
    }
}
