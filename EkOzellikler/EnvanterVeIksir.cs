namespace SavasciOyunu.EkOzellikler
{
    /// <summary>
    /// Karakterlerin savaş sırasında kullanabileceği iksir envanteri.
    /// Ana Karakter sınıfına dokunmadan çalışır.
    /// </summary>
    public class EnvanterVeIksir
    {
        public int CanIksiriAdedi { get; private set; } = 2;
        public int GucIksiriAdedi { get; private set; } = 1;
        public bool GucIksiriAktif { get; private set; }

        public void Sifirla()
        {
            CanIksiriAdedi = 2;
            GucIksiriAdedi = 1;
            GucIksiriAktif = false;
        }

        /// <summary>
        /// Can iksiri kullanır; başarılı olursa kullanıldığını döndürür.
        /// (Ana Karakter.Can protected set olduğu için mevcut yapıda iksir bilgisini
        /// bonus savaş ekranında uygular.)
        /// </summary>
        public bool CanIksiriKullan(out int iyilesmeMiktari)
        {
            if (CanIksiriAdedi <= 0)
            {
                iyilesmeMiktari = 0;
                return false;
            }

            CanIksiriAdedi--;
            iyilesmeMiktari = 30;
            return true;
        }

        public bool GucIksiriKullan()
        {
            if (GucIksiriAdedi <= 0 || GucIksiriAktif)
                return false;

            GucIksiriAdedi--;
            GucIksiriAktif = true;
            return true;
        }

        public int BonusHasarHesapla()
        {
            if (!GucIksiriAktif) return 0;
            GucIksiriAktif = false;
            return 15;
        }
    }
}
