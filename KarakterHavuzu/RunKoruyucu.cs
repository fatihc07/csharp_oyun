using System;

namespace KarakterHavuzu
{
    /// <summary>
    /// Takımını iyileştirip kalkanlayabilen yeni destek/taktik sınıfı: RÜN KORUYUCU.
    /// </summary>
    public class RunKoruyucu : Karakter
    {
        public const int IyilesmeMiktari = 25;
        public const int KalkanMiktari = 18;

        public override int MinimumHasar => TemelGuc;
        public override int MaksimumHasar => TemelGuc + 6;
        public override int OzelYetenekMenzili => 2;
        public override bool OzelYetenekDostHedeflerMi => true;

        public RunKoruyucu(string ad)
            : base(
                ad,
                "Rün Koruyucu",
                maksimumCan: 125,
                temelGuc: 16,
                hareketMenzili: 2,
                saldiriMenzili: 2,
                renkKodu: "#3498DB",
                simge: "✨",
                aciklama: "Dayanıklı takım destekçisi. Rün atışıyla 16-22 hasar vurur; özel yeteneğiyle kendini veya takım arkadaşını korur.",
                ozelYetenekAdi: "Koruma Rünü",
                ozelYetenekAciklama: "2 kare içindeki dost birime veya kendine +25 HP iyileştirme ve +18 Kalkan verir.",
                ozelYetenekBeklemeSuresi: 2)
        {
        }

        public override int Saldir()
        {
            return TemelGuc + Rastgele.Next(0, 7);
        }

        public override SaldiriDetay NormalSaldir(Random? rastgele = null)
        {
            var r = rastgele ?? Rastgele;
            int hasar = TemelGuc + r.Next(0, 7);
            return new SaldiriDetay(hasar, false, false, "Rün Atışı");
        }

        public override SaldiriDetay OzelSaldiriHesapla(Random? rastgele = null)
        {
            return new SaldiriDetay(0, false, false, "Koruma Rünü");
        }

        public override Karakter Kopyala(string? ozelAd = null)
        {
            return new RunKoruyucu(string.IsNullOrWhiteSpace(ozelAd) ? Ad : ozelAd.Trim());
        }
    }
}
