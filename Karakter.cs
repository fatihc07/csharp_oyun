using System.Drawing;

namespace SavasciOyunu
{
    /// <summary>
    /// Tüm karakter sınıflarının (Savaşçı, Büyücü, Okçu) miras alacağı ANA SINIF (Base Class).
    /// 'abstract' (soyut) olarak tanımlanmıştır; yani doğrudan "new Karakter()" şeklinde nesne üretilemez,
    /// mutlaka alt sınıflardan (çocuk sınıflardan) biri üretilmelidir.
    /// </summary>
    public abstract class Karakter
    {
        // --- KAPSÜLLEME (Encapsulation) ---
        // Özelliklerin (Property) dışarıdan kontrolsüz değiştirilmesini engellemek için 'protected set' kullanıyoruz.
        // Böylece sadece bu sınıf ve bundan türeyen çocuk sınıflar bu değerleri değiştirebilir.

        public string Ad { get; protected set; }
        public string SinifAdi { get; protected set; }
        public int Can { get; protected set; }
        public int MaksimumCan { get; protected set; }
        public int TemelGuc { get; protected set; }
        public Color TemaRengi { get; protected set; }
        public bool SavunmadaMi { get; protected set; }
        public int IksirHakki { get; protected set; } = 2;
        public bool SonVurusKritikMi { get; protected set; }

        // İksir iyileştirme miktarı (tüm sınıflar için ortak)
        public const int IksirIyilesmeMiktari = 35;

        // Rastgele sayı üretimi için tüm alt sınıfların kullanabileceği ortak Random nesnesi
        protected static readonly Random Rastgele = new Random();

        /// <summary>
        /// Karakter hayatta mı? Canı 0'dan büyükse true, değilse false döner.
        /// </summary>
        public bool HayattaMi => Can > 0;

        /// <summary>
        /// Yapıcı Metot (Constructor): Bir karakter oluşturulduğunda ilk değerlerini atar.
        /// </summary>
        protected Karakter(string ad, string sinifAdi, int maksimumCan, int temelGuc, Color temaRengi)
        {
            Ad = ad;
            SinifAdi = sinifAdi;
            MaksimumCan = maksimumCan;
            Can = maksimumCan; // Başlangıçta canı tamdır
            TemelGuc = temelGuc;
            TemaRengi = temaRengi;
        }

        /// <summary>
        /// ÇOK BİÇİMLİLİK (Polymorphism):
        /// 'abstract' metot olduğu için gövdesi burada yazılmaz.
        /// Bu sınıftan türeyen her çocuk sınıf (Savaşçı, Büyücü, Okçu) bu metodu 'override' ederek
        /// kendi saldırı gücünü ve şeklini kendisi belirlemek ZORUNDADIR.
        /// </summary>
        /// <param name="hedef">Saldırılacak rakip karakter</param>
        /// <returns>Verilen toplam hasar miktarı</returns>
        public abstract int Saldir(Karakter hedef);

        /// <summary>
        /// Karakterin hasar almasını sağlayan ortak metot.
        /// Savunmadaysa alınan hasarı %50 azaltır ve can değerinin 0'ın altına düşmesini engeller.
        /// </summary>
        /// <returns>Gerçekte uygulanan hasar miktarı</returns>
        public int HasarAl(int miktar)
        {
            if (miktar < 0) return 0; // Negatif hasar olamaz

            if (SavunmadaMi)
            {
                miktar = (int)Math.Ceiling(miktar / 2.0);
                SavunmadaMi = false; // Kalkan bir saldırıyı karşıladıktan sonra kapanır
            }

            Can -= miktar;
            if (Can < 0)
            {
                Can = 0; // Can 0'ın altına düşerse 0'da sabitlenir
            }

            return miktar;
        }

        /// <summary>
        /// Karakteri savunma pozisyonuna alır; bir sonraki saldırıdan %50 daha az hasar alır.
        /// </summary>
        public void SavunmayaGec()
        {
            SavunmadaMi = true;
        }

        /// <summary>
        /// Karakterin iyileşme iksiri içmesini sağlar.
        /// İksir hakkı yoksa veya canı zaten tamamsa 0 döner ve iksir harcanmaz.
        /// </summary>
        /// <returns>İyileştirilen toplam can miktarı</returns>
        public int IksirIc()
        {
            if (IksirHakki <= 0 || Can >= MaksimumCan)
                return 0;

            int oncekiCan = Can;
            Can = Math.Min(MaksimumCan, Can + IksirIyilesmeMiktari);
            IksirHakki--;
            return Can - oncekiCan;
        }

        /// <summary>
        /// Oyunu yeniden başlatırken karakterin canını, iksir hakkını ve savunma durumunu sıfırlar.
        /// </summary>
        public void CanYenile()
        {
            Can = MaksimumCan;
            SavunmadaMi = false;
            IksirHakki = 2;
            SonVurusKritikMi = false;
        }
    }
}
