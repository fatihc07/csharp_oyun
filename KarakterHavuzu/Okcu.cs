namespace KarakterHavuzu
{
    /// <summary>
    /// Karakter ana sınıfından KALITIM (Inheritance) alan OKÇU sınıfı.
    /// Özellikleri: Çevik menzilli saldırı, yüksek kritik şansı ve çoklu ok yağmuru.
    /// </summary>
    public class Okcu : Karakter
    {
        public Okcu(string ad)
            : base(
                ad: ad,
                sinifAdi: "Okçu",
                rol: "Menzilli / Kritik Uzmanı",
                maksimumCan: 115,
                temelGuc: 19,
                savunma: 4,
                kritikSansi: 35,
                renkKodu: "#2ECC71",
                simge: "🏹",
                aciklama: "Hızlı ve keskin nişancı menzilli karakter. 19-26 arası hasar verir ve %35 ihtimalle tam isabet kritik atış yaparak hasarı 2 katına çıkarır.",
                ozelYetenekAdi: "Üçlü Ok Yağmuru",
                ozelYetenekAciklamasi: "Ardışık 3 keskin ok fırlatır; her okun kendi kritik vuruş şansı vardır.")
        {
        }

        /// <summary>
        /// Okçu'nun keskin ok saldırısı (19-26 hasar, %35 şansla 2x kritik).
        /// </summary>
        public override SaldiriSonucu Saldir()
        {
            int hasar = TemelGuc + Rastgele.Next(0, 8);
            bool kritik = KritikKontrol();

            if (kritik)
            {
                hasar *= 2;
            }

            return new SaldiriSonucu
            {
                Hasar = hasar,
                KritikMi = kritik,
                Mesaj = kritik
                    ? $"{Ad}, tam isabetle KRİTİK ok fırlattı! (2x Hasar)"
                    : $"{Ad}, hızlı bir ok fırlattı."
            };
        }

        /// <summary>
        /// Okçu'nun Özel Yeteneği: 3 ardışık ok atar ve her biri için ayrı kritik kontrolü yapar.
        /// </summary>
        public override SaldiriSonucu OzelYetenek()
        {
            int toplamHasar = 0;
            int kritikSayisi = 0;

            for (int i = 0; i < 3; i++)
            {
                int okHasari = 12 + Rastgele.Next(0, 6); // Her ok 12-17 hasar
                if (KritikKontrol())
                {
                    okHasari = (int)(okHasari * 1.6);
                    kritikSayisi++;
                }
                toplamHasar += okHasari;
            }

            return new SaldiriSonucu
            {
                Hasar = toplamHasar,
                KritikMi = kritikSayisi > 0,
                Mesaj = kritikSayisi > 0
                    ? $"{Ad}, ÜÇLÜ OK YAĞMURU attı! ({kritikSayisi} ok KRİTİK isabet etti!)"
                    : $"{Ad}, hedefe ÜÇLÜ OK YAĞMURU yağdırdı!"
            };
        }

        public override Karakter KopyaOlustur(string yeniAd) => new Okcu(yeniAd);
    }
}
