using System;

namespace KarakterHavuzu
{
    /// <summary>
    /// Karakter ana sınıfından türeyen OKÇU sınıfı.
    /// 4 karelik uzun menzili, kritik vuruşları ve siper/kalkan delen Keskin Atış yeteneğiyle öne çıkar.
    /// </summary>
    public class Okcu : Karakter
    {
        public override int MinimumHasar => TemelGuc;
        public override int MaksimumHasar => (TemelGuc + 7) * 2;

        public Okcu(string ad)
            : base(
                ad,
                "Okçu",
                maksimumCan: 110,
                temelGuc: 18,
                hareketMenzili: 3,
                saldiriMenzili: 4,
                renkKodu: "#2ECC71",
                simge: "🏹",
                aciklama: "Hızlı ve uzun menzilli keskin nişancı. 18-25 arası hasar verir, %30 şansla 2 kat kritik vurur.",
                ozelYetenekAdi: "Keskin Atış",
                ozelYetenekAciklama: "26-32 hasar (%50 şansla 1.5x kritik). Zırh ve orman siperini tamamen yoksayar.",
                ozelYetenekBeklemeSuresi: 2)
        {
        }

        public override int Saldir()
        {
            return NormalSaldir().Hasar;
        }

        public override SaldiriDetay NormalSaldir(Random? rastgele = null)
        {
            var r = rastgele ?? Rastgele;
            int hasar = TemelGuc + r.Next(0, 8);
            bool kritik = r.Next(0, 100) < 30;
            if (kritik)
            {
                hasar *= 2;
            }
            return new SaldiriDetay(hasar, kritik, false, kritik ? "Kritik Ok" : "Ok Atışı");
        }

        public override SaldiriDetay OzelSaldiriHesapla(Random? rastgele = null)
        {
            var r = rastgele ?? Rastgele;
            int hasar = r.Next(26, 33);
            bool kritik = r.Next(0, 100) < 50;
            if (kritik)
            {
                hasar = (int)Math.Round(hasar * 1.5, MidpointRounding.AwayFromZero);
            }
            return new SaldiriDetay(hasar, kritik, true, "Keskin Atış");
        }

        public override Karakter Kopyala(string? ozelAd = null)
        {
            return new Okcu(string.IsNullOrWhiteSpace(ozelAd) ? Ad : ozelAd.Trim());
        }
    }
}
