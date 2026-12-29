using System;

namespace KarakterHavuzu
{
    /// <summary>
    /// Karakter ana sınıfından KALITIM (Inheritance) alan SUİKASTÇI sınıfı.
    /// Özellikleri: En yüksek kritik vuruş şansına (%45) sahip, gölgelerden ani darbe vuran hızlı karakter.
    /// </summary>
    public class Suikastci : Karakter
    {
        public Suikastci(string ad)
            : base(
                ad: ad,
                sinifAdi: "Suikastçı",
                rol: "Hızlı / Yüksek Kritik",
                maksimumCan: 100,
                temelGuc: 21,
                savunma: 3,
                kritikSansi: 45,
                renkKodu: "#1ABC9C",
                simge: "🗡️",
                aciklama: "Düşük canına karşılık oyundaki en yüksek kritik şansına (%45) sahiptir. İkiz hançerleriyle 21-28 hasar vurur; kritik yakaladığında hasarı 2.1 katına çıkar!",
                ozelYetenekAdi: "Gölge Darbesi",
                ozelYetenekAciklamasi: "Gölgelerin içinden %100 garanti KRİTİK vuruş yapar (44-56 hasar).")
        {
        }

        /// <summary>
        /// Suikastçı'nın ikiz hançer saldırısı (21-28 hasar, %45 şansla 2.1x kritik).
        /// </summary>
        public override SaldiriSonucu Saldir()
        {
            int hasar = TemelGuc + Rastgele.Next(0, 8);
            bool kritik = KritikKontrol();

            if (kritik)
            {
                hasar = (int)Math.Round(hasar * 2.1);
            }

            return new SaldiriSonucu
            {
                Hasar = hasar,
                KritikMi = kritik,
                Mesaj = kritik
                    ? $"{Ad}, gölgeden zayıf noktaya KRİTİK hançer sapladı!"
                    : $"{Ad}, ikiz hançerleriyle hızlıca saldırdı."
            };
        }

        /// <summary>
        /// Suikastçı'nın Özel Yeteneği: Her zaman kritik vuruş sayılan ölümcül gölge saldırısı.
        /// </summary>
        public override SaldiriSonucu OzelYetenek()
        {
            int hasar = 44 + Rastgele.Next(0, 13); // 44-56 garanti kritik hasar

            return new SaldiriSonucu
            {
                Hasar = hasar,
                KritikMi = true,
                Mesaj = $"{Ad}, GÖLGE DARBESİ ile garanti KRİTİK pusu kurdu!"
            };
        }

        public override Karakter KopyaOlustur(string yeniAd) => new Suikastci(yeniAd);
    }
}
