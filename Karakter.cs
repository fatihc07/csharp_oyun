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
        public int Kalkan { get; protected set; }
        public int TemelGuc { get; protected set; }
        public Color TemaRengi { get; protected set; }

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
        /// Önce Kalkan varsa hasarı kalkandan düşer, kalan hasarı candan düşer.
        /// </summary>
        public void HasarAl(int miktar)
        {
            if (miktar < 0) return; // Negatif hasar olamaz

            if (Kalkan > 0)
            {
                if (Kalkan >= miktar)
                {
                    Kalkan -= miktar;
                    return;
                }
                miktar -= Kalkan;
                Kalkan = 0;
            }

            Can -= miktar;
            if (Can < 0)
            {
                Can = 0; // Can 0'ın altına düşerse 0'da sabitlenir
            }
        }

        /// <summary>
        /// Karaktere belirtilen miktarda geçici kalkan ekler.
        /// </summary>
        public void KalkanEkle(int miktar)
        {
            if (miktar <= 0) return;
            Kalkan += miktar;
        }

        /// <summary>
        /// İksir kullanarak karakterin canını MaksimumCan sınırını aşmadan yeniler.
        /// </summary>
        public int IksirIc(int miktar)
        {
            if (miktar <= 0 || !HayattaMi) return 0;
            int oncekiCan = Can;
            Can = Math.Min(MaksimumCan, Can + miktar);
            return Can - oncekiCan;
        }

        /// <summary>
        /// Oyunu yeniden başlatırken karakterin canını tekrar doldurur ve kalkanı sıfırlar.
        /// </summary>
        public void CanYenile()
        {
            Can = MaksimumCan;
            Kalkan = 0;
        }
    }
}
