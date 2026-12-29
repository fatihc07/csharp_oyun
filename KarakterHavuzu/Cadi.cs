using System;

namespace KarakterHavuzu
{
    /// <summary>
    /// Karakter ana sınıfından KALITIM (Inheritance) alan CADI sınıfı.
    /// Özellikleri: Karanlık iksir/lanet büyüsüyle saldırırken verdiği hasarın bir kısmını
    /// kendi canına ekler (Can Çalma / Lifesteal mekaniği).
    /// </summary>
    public class Cadi : Karakter
    {
        public Cadi(string ad)
            : base(
                ad: ad,
                sinifAdi: "Cadı",
                rol: "Lanet / Can Çalma",
                maksimumCan: 110,
                temelGuc: 21,
                savunma: 3,
                kritikSansi: 20,
                renkKodu: "#E84393",
                simge: "🧙",
                aciklama: "Karanlık büyü ve zehirli iksirlerin ustasıdır. 21-29 arası lanet hasarı verir ve her saldırıda verdiği hasarın %30'unu kendi canı olarak emer.",
                ozelYetenekAdi: "Kan Laneti",
                ozelYetenekAciklamasi: "32-42 karanlık büyü hasarı vurur ve bu hasarın yarısını (%50) kendi canına ekler.")
        {
        }

        /// <summary>
        /// Cadı'nın lanet saldırısı (21-29 hasar + hasarın %30'u kadar can çalma).
        /// </summary>
        public override SaldiriSonucu Saldir()
        {
            int hasar = TemelGuc + Rastgele.Next(0, 9);
            bool kritik = KritikKontrol();

            if (kritik)
            {
                hasar = (int)Math.Round(hasar * 1.8);
            }

            // Can Çalma (Lifesteal): Verdiği hasarın %30'unu can olarak geri kazanır
            int canCalma = Math.Max(4, (int)Math.Round(hasar * 0.30));

            return new SaldiriSonucu
            {
                Hasar = hasar,
                KritikMi = kritik,
                Iyilestirme = canCalma,
                Mesaj = kritik
                    ? $"{Ad}, karanlık lanetiyle KRİTİK vurup +{canCalma} HP emdi!"
                    : $"{Ad}, zehirli iksir fırlattı ve +{canCalma} HP can çaldı."
            };
        }

        /// <summary>
        /// Cadı'nın Özel Yeteneği: Yüksek hasar ve %50 can çalma.
        /// </summary>
        public override SaldiriSonucu OzelYetenek()
        {
            int hasar = 32 + Rastgele.Next(0, 11); // 32-42 hasar
            int canCalma = (int)Math.Round(hasar * 0.50);

            return new SaldiriSonucu
            {
                Hasar = hasar,
                KritikMi = false,
                Iyilestirme = canCalma,
                Mesaj = $"{Ad}, KAN LANETİ gönderdi! (Rakibe yüksek hasar + kendine +{canCalma} HP)"
            };
        }

        public override Karakter KopyaOlustur(string yeniAd) => new Cadi(yeniAd);
    }
}
