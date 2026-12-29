using System;

namespace KarakterHavuzu
{
    /// <summary>
    /// Tek bir saldırı hamlesinin detaylı sonucunu taşıyan veri modeli.
    /// </summary>
    public record SaldiriDetay(int Hasar, bool KritikMi, bool ZirhDelerMi, string Aciklama);

    /// <summary>
    /// Tüm karakterlerin miras alacağı ANA SINIF (Base Class).
    /// Soyutlama, kapsülleme, kalıtım, çok biçimlilik ve Prototype (Kopyala) desenini uygular.
    /// </summary>
    public abstract class Karakter
    {
        public string Ad { get; protected set; }
        public string SinifAdi { get; protected set; }
        public int MaksimumCan { get; protected set; }
        public int Can { get; protected set; }
        public int Kalkan { get; protected set; }
        public int TemelGuc { get; protected set; }
        public int HareketMenzili { get; protected set; }
        public int SaldiriMenzili { get; protected set; }
        public string RenkKodu { get; protected set; }
        public string Simge { get; protected set; }
        public string Aciklama { get; protected set; }

        public string OzelYetenekAdi { get; protected set; }
        public string OzelYetenekAciklama { get; protected set; }
        public int OzelYetenekBeklemeSuresi { get; protected set; }
        public int KalanBeklemeSuresi { get; protected set; }

        protected static readonly Random Rastgele = new Random();

        /// <summary>Karakterin hayatta olup olmadığını bildirir.</summary>
        public bool HayattaMi => Can > 0;

        /// <summary>Özel yeteneğin bu tur kullanılabilir olup olmadığını bildirir.</summary>
        public bool OzelYetenekHazirMi => KalanBeklemeSuresi == 0;

        // Taktiksel önizleme ve yapay zeka için alt sınıfların özelleştirebildiği sanal özellikler
        public virtual int MinimumHasar => TemelGuc;
        public virtual int MaksimumHasar => TemelGuc + 6;
        public virtual int OzelYetenekMenzili => SaldiriMenzili;
        public virtual bool OzelYetenekDostHedeflerMi => false;
        public virtual bool AlanEtkiliOzelYetenekMi => false;
        public virtual bool GeriItmeOzelYetenegiMi => false;
        public virtual bool IsinlanmaOzelYetenegiMi => false;

        protected Karakter(
            string ad,
            string sinifAdi,
            int maksimumCan,
            int temelGuc,
            int hareketMenzili,
            int saldiriMenzili,
            string renkKodu,
            string simge,
            string aciklama,
            string ozelYetenekAdi,
            string ozelYetenekAciklama,
            int ozelYetenekBeklemeSuresi)
        {
            Ad = ad;
            SinifAdi = sinifAdi;
            MaksimumCan = maksimumCan;
            Can = maksimumCan;
            Kalkan = 0;
            TemelGuc = temelGuc;
            HareketMenzili = hareketMenzili;
            SaldiriMenzili = saldiriMenzili;
            RenkKodu = renkKodu;
            Simge = simge;
            Aciklama = aciklama;
            OzelYetenekAdi = ozelYetenekAdi;
            OzelYetenekAciklama = ozelYetenekAciklama;
            OzelYetenekBeklemeSuresi = ozelYetenekBeklemeSuresi;
            KalanBeklemeSuresi = 0;
        }

        /// <summary>
        /// Mevcut proje imzasını koruyan temel soyut saldırı metodu.
        /// </summary>
        public abstract int Saldir();

        /// <summary>
        /// Maç başlatırken lobideki önizleme nesnesinden taze bir kopya üretir (Prototype Pattern).
        /// </summary>
        public abstract Karakter Kopyala(string? ozelAd = null);

        /// <summary>
        /// Karakterin adını güvenli şekilde (boşluk temizliği ve en fazla 24 karakter) günceller.
        /// </summary>
        public void AdDegistir(string yeniAd)
        {
            if (string.IsNullOrWhiteSpace(yeniAd))
                return;

            string temizAd = yeniAd.Trim();
            Ad = temizAd.Length > 24 ? temizAd[..24] : temizAd;
        }

        /// <summary>
        /// Normal saldırı sonucunu kritik/zırh delme bilgisiyle üretir.
        /// </summary>
        public virtual SaldiriDetay NormalSaldir(Random? rastgele = null)
        {
            int hasar = Saldir();
            return new SaldiriDetay(hasar, false, false, $"{SinifAdi} normal saldırısı");
        }

        /// <summary>
        /// Özel yetenek hasar/etki değerini hesaplar.
        /// </summary>
        public virtual SaldiriDetay OzelSaldiriHesapla(Random? rastgele = null)
        {
            return NormalSaldir(rastgele);
        }

        /// <summary>
        /// Karaktere hasar uygular. Orman siperi (%25 azaltma) ve kalkan emme kurallarını işletir.
        /// </summary>
        /// <returns>Can değerinden fiilen düşen miktar.</returns>
        public int HasarAl(int hamHasar, bool ormanSiperiVar = false, bool zirhDelerMi = false)
        {
            if (hamHasar <= 0)
                return 0;

            int etkiliHasar = hamHasar;
            if (ormanSiperiVar && !zirhDelerMi)
            {
                // Orman karesi saldırıları %25 hafifletir
                etkiliHasar = (int)Math.Round(etkiliHasar * 0.75, MidpointRounding.AwayFromZero);
            }

            if (!zirhDelerMi && Kalkan > 0)
            {
                int emilen = Math.Min(Kalkan, etkiliHasar);
                Kalkan -= emilen;
                etkiliHasar -= emilen;
            }

            int oncekiCan = Can;
            Can = Math.Max(0, Can - etkiliHasar);
            return oncekiCan - Can;
        }

        /// <summary>
        /// Karakteri en fazla MaksimumCan değerine kadar iyileştirir.
        /// </summary>
        public int Iyiles(int miktar)
        {
            if (miktar <= 0 || !HayattaMi)
                return 0;

            int oncekiCan = Can;
            Can = Math.Min(MaksimumCan, Can + miktar);
            return Can - oncekiCan;
        }

        /// <summary>
        /// Karaktere en fazla 40 birim olacak şekilde kalkan ekler.
        /// </summary>
        public void KalkanEkle(int miktar)
        {
            if (miktar <= 0 || !HayattaMi)
                return;

            Kalkan = Math.Min(40, Kalkan + miktar);
        }

        /// <summary>Özel yetenek kullanıldıktan sonra bekleme süresini başlatır.</summary>
        public void BeklemeSuresiBaslat()
        {
            KalanBeklemeSuresi = OzelYetenekBeklemeSuresi;
        }

        /// <summary>Tur başında bekleme süresini 1 azaltır.</summary>
        public void TurBasiGuncelle()
        {
            if (KalanBeklemeSuresi > 0)
            {
                KalanBeklemeSuresi--;
            }
        }

        /// <summary>Karakteri yeni bir savaşa tam can ve sıfır bekleme süresiyle hazırlar.</summary>
        public void SavasaHazirla()
        {
            Can = MaksimumCan;
            Kalkan = 0;
            KalanBeklemeSuresi = 0;
        }

        /// <summary>Hareket geri alma (Undo) senaryosu için can ve kalkan durumunu geri yükler.</summary>
        internal void DurumGeriYukle(int can, int kalkan)
        {
            Can = Math.Clamp(can, 0, MaksimumCan);
            Kalkan = Math.Clamp(kalkan, 0, 40);
        }
    }
}
