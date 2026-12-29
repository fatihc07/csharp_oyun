using System;

namespace KarakterHavuzu
{
    /// <summary>
    /// Harita üzerinde engelleri aşarak düşmanın arkasına ışınlanabilen yeni sınıf: GÖLGE.
    /// </summary>
    public class Golge : Karakter
    {
        public override int MinimumHasar => TemelGuc;
        public override int MaksimumHasar => (int)Math.Round((TemelGuc + 6) * 1.5, MidpointRounding.AwayFromZero);
        public override int OzelYetenekMenzili => 3;
        public override bool IsinlanmaOzelYetenegiMi => true;

        public Golge(string ad)
            : base(
                ad,
                "Gölge",
                maksimumCan: 100,
                temelGuc: 24,
                hareketMenzili: 3,
                saldiriMenzili: 1,
                renkKodu: "#1ABC9C",
                simge: "🌑",
                aciklama: "Çevik suikastçı. 24-30 hasar (%20 şansla 1.5x kritik). Kayaların üzerinden düşmanın arkasına süzülüp pusu kurar.",
                ozelYetenekAdi: "Gölge Sıçraması",
                ozelYetenekAciklama: "3 kare içindeki düşmanın arkasına/yanına ışınlanır (engelleri aşar) ve 32-40 pusu hasarı vurur.",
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
            int hasar = TemelGuc + r.Next(0, 7);
            bool kritik = r.Next(0, 100) < 20;
            if (kritik)
            {
                hasar = (int)Math.Round(hasar * 1.5, MidpointRounding.AwayFromZero);
            }
            return new SaldiriDetay(hasar, kritik, false, kritik ? "Gölge Kritiği" : "Hançer Darbesi");
        }

        public override SaldiriDetay OzelSaldiriHesapla(Random? rastgele = null)
        {
            var r = rastgele ?? Rastgele;
            int hasar = r.Next(32, 41);
            return new SaldiriDetay(hasar, false, false, "Gölge Sıçraması");
        }

        public override Karakter Kopyala(string? ozelAd = null)
        {
            return new Golge(string.IsNullOrWhiteSpace(ozelAd) ? Ad : ozelAd.Trim());
        }
    }
}
