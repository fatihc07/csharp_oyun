using System;

namespace KarakterHavuzu
{
    /// <summary>
    /// Tüm karakter sınıflarının (Savaşçı, Büyücü, Okçu, Suikastçı, Şifacı, Tank, Cadı)
    /// miras alacağı ANA SINIF (Base Class).
    ///
    /// OOP İlkeleri:
    /// - Soyutlama (Abstraction): 'abstract' sınıf olduğu için doğrudan 'new Karakter()' yazılamaz.
    /// - Kapsülleme (Encapsulation): Özellikler 'protected set' ile korunur, can değişimi metotlarla yapılır.
    /// - Çok Biçimlilik (Polymorphism): 'Saldir()' ve 'OzelYetenek()' her alt sınıfta farklı çalışır.
    /// </summary>
    public abstract class Karakter
    {
        // --- KAPSÜLLEME (Encapsulation) ---
        // Değerlerin dışarıdan rastgele bozulmasını engellemek için 'protected set' kullanıyoruz.
        public string Ad { get; protected set; }
        public string SinifAdi { get; protected set; }
        public string Rol { get; protected set; }
        public int MaksimumCan { get; protected set; }
        public int Can { get; protected set; }
        public int TemelGuc { get; protected set; }
        public int Savunma { get; protected set; }
        public int KritikSansi { get; protected set; } // Yüzde cinsinden (örn: 35 = %35)
        public string RenkKodu { get; protected set; }
        public string Simge { get; protected set; }
        public string Aciklama { get; protected set; }

        // Özel Yetenek (Ultimate) bilgileri
        public string OzelYetenekAdi { get; protected set; }
        public string OzelYetenekAciklamasi { get; protected set; }

        // 1v1 Savaş Arenası durum değişkenleri
        public int Enerji { get; protected set; }
        public const int MaksimumEnerji = 100;
        public bool KalkanAktif { get; protected set; }

        /// <summary>Karakterin canı 0'dan büyükse hayattadır.</summary>
        public bool HayattaMi => Can > 0;

        /// <summary>Enerji %100 dolduğunda özel yetenek kullanılabilir.</summary>
        public bool OzelYetenekHazirMi => Enerji >= MaksimumEnerji;

        // Tüm alt sınıfların ortak kullanacağı rastgele sayı üreticisi
        protected static readonly Random Rastgele = new Random();

        /// <summary>
        /// Yapıcı Metot (Constructor): Alt sınıflar 'base(...)' ile bu metodu çağırarak
        /// karakterin temel özelliklerini başlatır.
        /// </summary>
        protected Karakter(
            string ad,
            string sinifAdi,
            string rol,
            int maksimumCan,
            int temelGuc,
            int savunma,
            int kritikSansi,
            string renkKodu,
            string simge,
            string aciklama,
            string ozelYetenekAdi,
            string ozelYetenekAciklamasi)
        {
            Ad = ad;
            SinifAdi = sinifAdi;
            Rol = rol;
            MaksimumCan = maksimumCan;
            Can = maksimumCan;
            TemelGuc = temelGuc;
            Savunma = savunma;
            KritikSansi = kritikSansi;
            RenkKodu = renkKodu;
            Simge = simge;
            Aciklama = aciklama;
            OzelYetenekAdi = ozelYetenekAdi;
            OzelYetenekAciklamasi = ozelYetenekAciklamasi;
            Enerji = 0;
            KalkanAktif = false;
        }

        /// <summary>
        /// ÇOK BİÇİMLİLİK (Polymorphism):
        /// Her alt sınıf kendi normal saldırısını ve kritik vuruş kuralını bu metotta yazar.
        /// </summary>
        public abstract SaldiriSonucu Saldir();

        /// <summary>
        /// ÇOK BİÇİMLİLİK (Polymorphism):
        /// Enerji %100 olduğunda kullanılan, her sınıfa özgü Özel Yetenek (Ultimate) metodu.
        /// </summary>
        public abstract SaldiriSonucu OzelYetenek();

        /// <summary>
        /// 1v1 Savaş Arenası için bu karakterin tam canlı, bağımsız bir kopyasını üretir.
        /// Böylece havuzdaki orijinal karakterin değerleri savaş sırasında bozulmaz.
        /// </summary>
        public abstract Karakter KopyaOlustur(string yeniAd);

        /// <summary>
        /// Karakterin hasar almasını hesaplar.
        /// 'virtual' tanımlandığı için Tank gibi özel sınıflar bu metodu ezerek (override)
        /// kendi zırh/savunma davranışını ekleyebilir.
        /// </summary>
        /// <param name="hamHasar">Rakibin gönderdiği hasar</param>
        /// <param name="zirhDelici">True ise zırh savunması yok sayılır</param>
        /// <returns>Karakterin gerçekten kaybettiği net can miktarı</returns>
        public virtual int HasarAl(int hamHasar, bool zirhDelici = false)
        {
            if (hamHasar <= 0) return 0;

            // Zırh delici değilse karakterin savunma değeri hasarı azaltır (en az 5 hasar geçer)
            int netHasar = zirhDelici ? hamHasar : Math.Max(5, hamHasar - Savunma);

            // Eğer karakter savunmaya geçtiyse veya kalkan açtıysa hasar yarıya iner
            if (KalkanAktif)
            {
                netHasar = Math.Max(2, (int)Math.Ceiling(netHasar * 0.5));
                KalkanAktif = false; // Kalkan bu saldırıyı engelledikten sonra kapanır
            }

            Can -= netHasar;
            if (Can < 0)
            {
                Can = 0;
            }

            return netHasar;
        }

        /// <summary>
        /// Karakterin canını MaksimumCan sınırını aşmadan artırır.
        /// </summary>
        public int Iyiles(int miktar)
        {
            if (miktar <= 0 || !HayattaMi) return 0;

            int oncekiCan = Can;
            Can = Math.Min(MaksimumCan, Can + miktar);
            return Can - oncekiCan;
        }

        /// <summary>
        /// Karakterin özel yetenek enerjisini artırır (en fazla 100).
        /// </summary>
        public void EnerjiEkle(int miktar)
        {
            Enerji = Math.Min(MaksimumEnerji, Enerji + miktar);
        }

        /// <summary>
        /// Özel yetenek kullanıldıktan sonra enerjiyi sıfırlar.
        /// </summary>
        public void EnerjiSifirla()
        {
            Enerji = 0;
        }

        /// <summary>
        /// Sonraki gelen saldırının hasarını yarıya indirecek kalkanı aktif eder.
        /// </summary>
        public void KalkanAc()
        {
            KalkanAktif = true;
        }

        /// <summary>
        /// Yeni bir savaş başlamadan önce can, enerji ve kalkan değerlerini başlangıca döndürür.
        /// </summary>
        public void DurumuSifirla()
        {
            Can = MaksimumCan;
            Enerji = 0;
            KalkanAktif = false;
        }

        /// <summary>
        /// Alt sınıfların kritik vuruş şansını kolayca kontrol etmesi için yardımcı metot.
        /// </summary>
        protected bool KritikKontrol()
        {
            return Rastgele.Next(0, 100) < KritikSansi;
        }
    }
}
