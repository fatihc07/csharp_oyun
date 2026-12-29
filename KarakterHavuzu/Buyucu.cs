using System;

namespace KarakterHavuzu
{
    /// <summary>
    /// Karakter ana sınıfından KALITIM (Inheritance) alan BÜYÜCÜ sınıfı.
    /// Özellikleri: Düşük can ve savunmaya karşılık çok yüksek büyü hasarı ve zırh delen özel yetenek.
    /// </summary>
    public class Buyucu : Karakter
    {
        public Buyucu(string ad)
            : base(
                ad: ad,
                sinifAdi: "Büyücü",
                rol: "Yüksek Büyü Hasarı",
                maksimumCan: 105,
                temelGuc: 27,
                savunma: 2,
                kritikSansi: 20,
                renkKodu: "#9B59B6",
                simge: "🔮",
                aciklama: "Düşük canına karşılık ateş büyüleriyle çok yüksek hasar üretir. Ateş topuyla 27-37 hasar vurur ve zırh delen büyüsüyle Tank sınıflarına karşı çok etkilidir.",
                ozelYetenekAdi: "Meteor Yağmuru",
                ozelYetenekAciklamasi: "Rakibin zırhını tamamen yok sayan 42-54 gerçek ateş hasarı indirir.")
        {
        }

        /// <summary>
        /// Büyücü'nün ateş topu saldırısı (27-37 hasar, %20 şansla 1.8x kritik).
        /// </summary>
        public override SaldiriSonucu Saldir()
        {
            int hasar = TemelGuc + Rastgele.Next(0, 11);
            bool kritik = KritikKontrol();

            if (kritik)
            {
                hasar = (int)Math.Round(hasar * 1.8);
            }

            return new SaldiriSonucu
            {
                Hasar = hasar,
                KritikMi = kritik,
                Mesaj = kritik
                    ? $"{Ad}, patlayıcı ateş küresiyle KRİTİK büyü vurdu!"
                    : $"{Ad}, alevli bir ateş topu fırlattı."
            };
        }

        /// <summary>
        /// Büyücü'nün Özel Yeteneği: Zırhı tamamen delen devasa meteor saldırısı.
        /// </summary>
        public override SaldiriSonucu OzelYetenek()
        {
            int hasar = 42 + Rastgele.Next(0, 13); // 42-54 gerçek hasar

            return new SaldiriSonucu
            {
                Hasar = hasar,
                KritikMi = false,
                ZirhDelici = true,
                Mesaj = $"{Ad}, gökten METEOR YAĞMURU indirdi! (Zırh Delici)"
            };
        }

        public override Karakter KopyaOlustur(string yeniAd) => new Buyucu(yeniAd);
    }
}
