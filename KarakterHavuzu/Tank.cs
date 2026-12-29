using System;

namespace KarakterHavuzu
{
    /// <summary>
    /// Karakter ana sınıfından KALITIM (Inheritance) alan TANK sınıfı.
    /// Özellikleri: En yüksek can (180 HP) ve en yüksek zırh (10).
    /// Ayrıca 'HasarAl' metodunu ezerek (override) pasif ağır zırh korumasını gösterir.
    /// </summary>
    public class Tank : Karakter
    {
        public Tank(string ad)
            : base(
                ad: ad,
                sinifAdi: "Tank",
                rol: "Ağır Zırh / Kale",
                maksimumCan: 180,
                temelGuc: 16,
                savunma: 10,
                kritikSansi: 10,
                renkKodu: "#3498DB",
                simge: "🛡️",
                aciklama: "Aşılmaz çelik zırhı ve 180 HP canıyla arenanın en dayanıklı sınıfıdır. Pasif ağır zırhı, zırh delici olmayan gelen hasarları ekstra %15 daha azaltır.",
                ozelYetenekAdi: "Aşılmaz Kale",
                ozelYetenekAciklamasi: "+22 HP toparlar, Kalkan açar (sonraki hasarı %50 azaltır) ve 24-32 kalkan darbesi vurur.")
        {
        }

        /// <summary>
        /// ÇOK BİÇİMLİLİK (Polymorphism) Örneği:
        /// Ana sınıftaki 'HasarAl' metodunu eziyoruz (override).
        /// Tank'ın ağır çelik zırhı, zırh delici olmayan saldırılarda ekstra %15 hasar emer.
        /// </summary>
        public override int HasarAl(int hamHasar, bool zirhDelici = false)
        {
            if (!zirhDelici && hamHasar > 0)
            {
                // Ağır zırh pasifi: Ham hasarı %15 hafifletip ana sınıfa gönder
                hamHasar = (int)Math.Round(hamHasar * 0.85);
            }

            return base.HasarAl(hamHasar, zirhDelici);
        }

        /// <summary>
        /// Tank'ın ağır kalkan vuruşu (16-22 hasar, %10 şansla 1.6x kritik).
        /// </summary>
        public override SaldiriSonucu Saldir()
        {
            int hasar = TemelGuc + Rastgele.Next(0, 7);
            bool kritik = KritikKontrol();

            if (kritik)
            {
                hasar = (int)Math.Round(hasar * 1.6);
            }

            return new SaldiriSonucu
            {
                Hasar = hasar,
                KritikMi = kritik,
                Mesaj = kritik
                    ? $"{Ad}, dev kalkanıyla sarsıcı bir KRİTİK darbe indirdi!"
                    : $"{Ad}, çelik kalkanıyla rakibi ezdi."
            };
        }

        /// <summary>
        /// Tank'ın Özel Yeteneği: Can yeniler, kalkan açar ve güçlü kalkan darbesi indirir.
        /// </summary>
        public override SaldiriSonucu OzelYetenek()
        {
            int hasar = 24 + Rastgele.Next(0, 9); // 24-32 hasar
            int iyilestirme = 22;
            KalkanAc();

            return new SaldiriSonucu
            {
                Hasar = hasar,
                KritikMi = false,
                Iyilestirme = iyilestirme,
                KalkanKazandiMi = true,
                Mesaj = $"{Ad}, AŞILMAZ KALE duruşuna geçti! (+{iyilestirme} HP & Kalkan)"
            };
        }

        public override Karakter KopyaOlustur(string yeniAd) => new Tank(yeniAd);
    }
}
