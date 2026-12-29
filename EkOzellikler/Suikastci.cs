using System.Drawing;

namespace SavasciOyunu.EkOzellikler
{
    /// <summary>
    /// Ana Karakter sınıfından türeyen yeni 'Suikastçı' sınıfı.
    /// Yüksek kritik vuruş şansına sahiptir, ancak canı daha düşüktür.
    /// </summary>
    public class Suikastci : Karakter
    {
        public double KritikSansi { get; private set; } = 0.35; // %35 kritik şans
        public int SonVurusKritikMi { get; private set; }

        public Suikastci(string ad)
            : base(ad, "Suikastçı", maksimumCan: 85, temelGuc: 24, temaRengi: Color.FromArgb(155, 89, 182))
        {
        }

        public override int Saldir(Karakter hedef)
        {
            int tabanHasar = TemelGuc + Rastgele.Next(-3, 7);
            bool kritik = Rastgele.NextDouble() < KritikSansi;

            int toplamHasar = kritik ? tabanHasar * 2 : tabanHasar;
            SonVurusKritikMi = kritik ? 1 : 0;

            hedef.HasarAl(toplamHasar);
            return toplamHasar;
        }
    }
}
