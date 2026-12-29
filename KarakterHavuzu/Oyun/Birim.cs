namespace KarakterHavuzu.Oyun
{
    /// <summary>
    /// Harita üzerinde yer alan, bir takıma bağlı oynanabilir karakter örneği.
    /// </summary>
    public class Birim
    {
        public int Id { get; }
        public Karakter Karakter { get; }
        public Takim Takim { get; }
        public Konum Konum { get; internal set; }

        public bool HareketEttiMi { get; internal set; }
        public bool AksiyonYaptiMi { get; internal set; }

        public int VerilenToplamHasar { get; internal set; }
        public int OzelYetenekSayisi { get; internal set; }

        public bool HayattaMi => Karakter.HayattaMi;

        public Birim(int id, Karakter karakter, Takim takim, Konum baslangicKonumu)
        {
            Id = id;
            Karakter = karakter;
            Takim = takim;
            Konum = baslangicKonumu;
        }

        public void TurBasiSifirla()
        {
            HareketEttiMi = false;
            AksiyonYaptiMi = false;
            Karakter.TurBasiGuncelle();
        }
    }
}
