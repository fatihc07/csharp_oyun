using System;

namespace KarakterHavuzu
{
    /// <summary>
    /// Karakter ana sınıfından KALITIM (Inheritance) alan SAVAŞÇI sınıfı.
    /// Özellikleri: Yüksek can, dengeli zırh ve güvenilir kılıç saldırıları.
    /// </summary>
    public class Savasci : Karakter
    {
        public Savasci(string ad)
            : base(
                ad: ad,
                sinifAdi: "Savaşçı",
                rol: "Yakın Dövüş / Dengeli",
                maksimumCan: 145,
                temelGuc: 22,
                savunma: 6,
                kritikSansi: 15,
                renkKodu: "#E74C3C",
                simge: "⚔️",
                aciklama: "Yüksek cana ve sağlam zırha sahip yakın dövüş ustası. Kılıcıyla 22-30 arası istikrarlı hasar verir ve kritik vuruşlarda ağır darbe indirir.",
                ozelYetenekAdi: "Kılıç Fırtınası",
                ozelYetenekAciklamasi: "Çift kılıç darbesiyle 34-44 hasar vurur ve sonraki saldırı için Kalkan açar.")
        {
        }

        /// <summary>
        /// Savaşçı'nın normal kılıç saldırısı (22-30 hasar, %15 şansla 1.75x kritik).
        /// </summary>
        public override SaldiriSonucu Saldir()
        {
            int hasar = TemelGuc + Rastgele.Next(0, 9);
            bool kritik = KritikKontrol();

            if (kritik)
            {
                hasar = (int)Math.Round(hasar * 1.75);
            }

            return new SaldiriSonucu
            {
                Hasar = hasar,
                KritikMi = kritik,
                Mesaj = kritik
                    ? $"{Ad}, ağır kılıç darbesiyle KRİTİK vurdu!"
                    : $"{Ad}, çelik kılıcıyla saldırdı."
            };
        }

        /// <summary>
        /// Savaşçı'nın Özel Yeteneği: Yüksek hasar verir ve savunma kalkanı kazandırır.
        /// </summary>
        public override SaldiriSonucu OzelYetenek()
        {
            int hasar = 34 + Rastgele.Next(0, 11); // 34-44 hasar
            KalkanAc();

            return new SaldiriSonucu
            {
                Hasar = hasar,
                KritikMi = false,
                KalkanKazandiMi = true,
                Mesaj = $"{Ad}, KILIÇ FIRTINASI başlattı ve kalkanını yükseltti!"
            };
        }

        public override Karakter KopyaOlustur(string yeniAd) => new Savasci(yeniAd);
    }
}
