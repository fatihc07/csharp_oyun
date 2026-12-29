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
        public int Seviye { get; protected set; } = 1;
        public bool SavunmadaMi { get; protected set; }
        public int IksirHakki { get; protected set; } = 2;
        public int OzelYetenekBekleme { get; protected set; } = 0;

        /// <summary>
        /// Her alt sınıfın kendine özgü özel yetenek adı.
        /// </summary>
        public abstract string OzelYetenekAdi { get; }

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
        /// Her sınıfın kendine özgü özel yeteneğini kullandığı polimorfik metot.
        /// </summary>
        public abstract int OzelYetenekKullan(Karakter hedef);

        /// <summary>
        /// Karakteri bir sonraki gelen saldırıya karşı savunma pozisyonuna geçirir (%50 hasar azaltma).
        /// </summary>
        public void SavunmayaGec()
        {
            SavunmadaMi = true;
        }

        /// <summary>
        /// Can iksiri içerek can yeniler. İksir hakkı yoksa 0 döner.
        /// </summary>
        public int IksirIc()
        {
            if (IksirHakki <= 0 || !HayattaMi) return 0;

            IksirHakki--;
            int yenilemeMiktari = 35 + (Seviye - 1) * 5;
            int oncekiCan = Can;
            Can = Math.Min(MaksimumCan, Can + yenilemeMiktari);
            return Can - oncekiCan;
        }

        /// <summary>
        /// Karakterin seviyesini ayarlar ve can/güç değerlerini seviyeye göre artırır.
        /// </summary>
        public void SeviyeUygula(int hedefSeviye)
        {
            if (hedefSeviye <= 1) return;

            int artis = hedefSeviye - Seviye;
            if (artis <= 0) return;

            Seviye = hedefSeviye;
            MaksimumCan += artis * 15;
            TemelGuc += artis * 4;
            Can = MaksimumCan;
        }

        /// <summary>
        /// Tur sonunda özel yetenek bekleme süresini 1 azaltır.
        /// </summary>
        public void TurGecir()
        {
            if (OzelYetenekBekleme > 0)
            {
                OzelYetenekBekleme--;
            }
        }

        /// <summary>
        /// Karakterin hasar almasını sağlayan ortak metot.
        /// Savunma aktifse hasarı yarıya düşürür ve canın 0'ın altına düşmesini engeller.
        /// </summary>
        public int HasarAl(int miktar)
        {
            if (miktar < 0) return 0; // Negatif hasar olamaz

            if (SavunmadaMi)
            {
                miktar = Math.Max(1, miktar / 2);
                SavunmadaMi = false;
            }

            Can -= miktar;
            if (Can < 0)
            {
                Can = 0; // Can 0'ın altına düşerse 0'da sabitlenir
            }

            return miktar;
        }

        /// <summary>
        /// Oyunu yeniden başlatırken karakterin canını tekrar doldurur.
        /// </summary>
        public void CanYenile()
        {
            Can = MaksimumCan;
        }
    }
}
