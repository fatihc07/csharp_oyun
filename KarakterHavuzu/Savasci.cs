using System;

namespace KarakterHavuzu
{
    /// <summary>
    /// Karakter ana sınıfından türeyen SAVAŞÇI sınıfı.
    /// Yakın dövüşte yüksek canı ve rakibi geri iten Kalkan Darbesi ile alan kontrolü sağlar.
    /// </summary>
    public class Savasci : Karakter
    {
        public override int MinimumHasar => TemelGuc;
        public override int MaksimumHasar => TemelGuc + 8;
        public override bool GeriItmeOzelYetenegiMi => true;

        public Savasci(string ad)
            : base(
                ad,
                "Savaşçı",
                maksimumCan: 140,
                temelGuc: 22,
                hareketMenzili: 2,
                saldiriMenzili: 1,
                renkKodu: "#E74C3C",
                simge: "⚔️",
                aciklama: "Yüksek cana sahip yakın dövüş ustası. Kılıcıyla 22-30 arası istikrarlı hasar verir ve rakipleri geri iterek haritadan faydalanır.",
                ozelYetenekAdi: "Kalkan Darbesi",
                ozelYetenekAciklama: "18-24 hasar vurur ve hedefi 1 kare geri iter. Kaya/kenar çarpması +12, lav karesine itiş +12 ek hasar verir.",
                ozelYetenekBeklemeSuresi: 2)
        {
        }

        public override int Saldir()
        {
            return TemelGuc + Rastgele.Next(0, 9);
        }

        public override SaldiriDetay NormalSaldir(Random? rastgele = null)
        {
            var r = rastgele ?? Rastgele;
            int hasar = TemelGuc + r.Next(0, 9);
            return new SaldiriDetay(hasar, false, false, "Kılıç Darbesi");
        }

        public override SaldiriDetay OzelSaldiriHesapla(Random? rastgele = null)
        {
            var r = rastgele ?? Rastgele;
            int hasar = r.Next(18, 25);
            return new SaldiriDetay(hasar, false, false, "Kalkan Darbesi");
        }

        public override Karakter Kopyala(string? ozelAd = null)
        {
            return new Savasci(string.IsNullOrWhiteSpace(ozelAd) ? Ad : ozelAd.Trim());
        }
    }
}
