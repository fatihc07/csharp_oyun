using System;

namespace KarakterHavuzu
{
    /// <summary>
    /// Karakter ana sınıfından KALITIM (Inheritance) alan ŞİFACI sınıfı.
    /// Özellikleri: Hem hasar verip hem kendini iyileştirebilen dayanıklı destek karakteri.
    /// </summary>
    public class Sifaci : Karakter
    {
        public Sifaci(string ad)
            : base(
                ad: ad,
                sinifAdi: "Şifacı",
                rol: "Destek / Yenilenme",
                maksimumCan: 125,
                temelGuc: 16,
                savunma: 5,
                kritikSansi: 15,
                renkKodu: "#F39C12",
                simge: "✨",
                aciklama: "Kutsal ışık büyüsüyle savaşırken hayatta kalma ustasıdır. Her normal saldırıda 16-22 ışık hasarı verir ve aynı anda kendine +7 HP şifa sağlar.",
                ozelYetenekAdi: "Kutsal Yenilenme",
                ozelYetenekAciklamasi: "Kendi canını +38 HP yenilerken rakibe 18-24 kutsal ışık hasarı vurur.")
        {
        }

        /// <summary>
        /// Şifacı'nın ışık saldırısı (16-22 hasar + kendine +7 HP şifa).
        /// </summary>
        public override SaldiriSonucu Saldir()
        {
            int hasar = TemelGuc + Rastgele.Next(0, 7);
            bool kritik = KritikKontrol();

            if (kritik)
            {
                hasar = (int)Math.Round(hasar * 1.7);
            }

            int iyilestirme = 7;

            return new SaldiriSonucu
            {
                Hasar = hasar,
                KritikMi = kritik,
                Iyilestirme = iyilestirme,
                Mesaj = kritik
                    ? $"{Ad}, parlayan ışık hüzmesiyle KRİTİK vurdu ve +{iyilestirme} HP şifa aldı!"
                    : $"{Ad}, kutsal ışık gönderdi ve +{iyilestirme} HP yenilendi."
            };
        }

        /// <summary>
        /// Şifacı'nın Özel Yeteneği: Yüksek miktarda can yeniler ve rakibe ışık hasarı verir.
        /// </summary>
        public override SaldiriSonucu OzelYetenek()
        {
            int hasar = 18 + Rastgele.Next(0, 7); // 18-24 hasar
            int iyilestirme = 38;

            return new SaldiriSonucu
            {
                Hasar = hasar,
                KritikMi = false,
                Iyilestirme = iyilestirme,
                Mesaj = $"{Ad}, KUTSAL YENİLENME açtı! (+{iyilestirme} HP şifa + ışık hasarı)"
            };
        }

        public override Karakter KopyaOlustur(string yeniAd) => new Sifaci(yeniAd);
    }
}
