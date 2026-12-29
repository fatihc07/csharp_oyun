using System;

namespace KarakterHavuzu
{
    /// <summary>
    /// Karakter ana sınıfından türeyen BÜYÜCÜ sınıfı.
    /// Orta menzilden yüksek büyü hasarı ve artı (+) şeklinde alan etkili (AoE) Ateş Patlaması kullanır.
    /// </summary>
    public class Buyucu : Karakter
    {
        public override int MinimumHasar => TemelGuc;
        public override int MaksimumHasar => TemelGuc + 10;
        public override bool AlanEtkiliOzelYetenekMi => true;

        public Buyucu(string ad)
            : base(
                ad,
                "Büyücü",
                maksimumCan: 95,
                temelGuc: 28,
                hareketMenzili: 2,
                saldiriMenzili: 3,
                renkKodu: "#9B59B6",
                simge: "🔮",
                aciklama: "Düşük cana karşılık yüksek büyü gücüne sahiptir. Ateş topuyla 28-38 arası hasar verir; özel yeteneğiyle birden fazla rakibi yakar.",
                ozelYetenekAdi: "Ateş Patlaması",
                ozelYetenekAciklama: "Artı (+) şeklinde alan hasarı verir: merkezde 26-34, 4 ortogonal komşu karede 16-22 hasar.",
                ozelYetenekBeklemeSuresi: 3)
        {
        }

        public override int Saldir()
        {
            return TemelGuc + Rastgele.Next(0, 11);
        }

        public override SaldiriDetay NormalSaldir(Random? rastgele = null)
        {
            var r = rastgele ?? Rastgele;
            int hasar = TemelGuc + r.Next(0, 11);
            return new SaldiriDetay(hasar, false, false, "Ateş Topu");
        }

        public override SaldiriDetay OzelSaldiriHesapla(Random? rastgele = null)
        {
            var r = rastgele ?? Rastgele;
            int hasar = r.Next(26, 35);
            return new SaldiriDetay(hasar, false, false, "Ateş Patlaması");
        }

        /// <summary>Ateş Patlaması'nın merkez dışındaki 4 komşu kare hasarını hesaplar.</summary>
        public int AlanCevreHasariHesapla(Random? rastgele = null)
        {
            var r = rastgele ?? Rastgele;
            return r.Next(16, 23);
        }

        public override Karakter Kopyala(string? ozelAd = null)
        {
            return new Buyucu(string.IsNullOrWhiteSpace(ozelAd) ? Ad : ozelAd.Trim());
        }
    }
}
