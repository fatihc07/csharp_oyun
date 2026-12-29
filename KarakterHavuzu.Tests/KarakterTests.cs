using Xunit;

namespace KarakterHavuzu.Tests;

public class KarakterTests
{
    [Fact]
    public void TumSiniflar_PolimorfikSaldirVeKopyalaCalisir()
    {
        Karakter[] kadro =
        {
            new Savasci("Savaşçı"),
            new Buyucu("Büyücü"),
            new Okcu("Okçu"),
            new Golge("Gölge"),
            new RunKoruyucu("Rün")
        };

        foreach (var k in kadro)
        {
            int hasar = k.Saldir();
            Assert.InRange(hasar, k.MinimumHasar, k.MaksimumHasar);

            var kopya = k.Kopyala("Özel İsim");
            Assert.Equal("Özel İsim", kopya.Ad);
            Assert.Equal(k.GetType(), kopya.GetType());
            Assert.Equal(k.MaksimumCan, kopya.Can);
        }
    }

    [Fact]
    public void HasarAl_OrmanSiperiVeKalkanEmmeDogruCalisir()
    {
        var savasci = new Savasci("Tank");
        savasci.KalkanEkle(10);

        // Orman siperi: 40 * 0.75 = 30; kalkan 10 emer -> 20 HP düşer
        int dusen = savasci.HasarAl(40, ormanSiperiVar: true, zirhDelerMi: false);

        Assert.Equal(20, dusen);
        Assert.Equal(0, savasci.Kalkan);
        Assert.Equal(120, savasci.Can);
    }

    [Fact]
    public void HasarAl_ZirhDelenSaldiri_KalkanVeOrmaniYoksayar()
    {
        var savasci = new Savasci("Tank");
        savasci.KalkanEkle(25);

        int dusen = savasci.HasarAl(30, ormanSiperiVar: true, zirhDelerMi: true);

        Assert.Equal(30, dusen);
        Assert.Equal(25, savasci.Kalkan);
        Assert.Equal(110, savasci.Can);
    }

    [Fact]
    public void IyilesVeBeklemeSuresi_SinirlaraUyar()
    {
        var run = new RunKoruyucu("Destek");
        run.HasarAl(10);

        int iyilesen = run.Iyiles(50);
        Assert.Equal(10, iyilesen);
        Assert.Equal(run.MaksimumCan, run.Can);

        run.BeklemeSuresiBaslat();
        Assert.False(run.OzelYetenekHazirMi);
        run.TurBasiGuncelle();
        Assert.Equal(1, run.KalanBeklemeSuresi);
        run.TurBasiGuncelle();
        Assert.True(run.OzelYetenekHazirMi);
    }
}
