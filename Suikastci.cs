using System.Drawing;

namespace SavasciOyunu
{
    /// <summary>
    /// Karakter ana sınıfından KALITIM (Inheritance) alan SUİKASTÇI çocuk sınıfı.
    /// Özellikleri: Düşük can, yüksek hız ve %35 ihtimalle 2 kat kritik hançer hasarı.
    /// </summary>
    public class Suikastci : Karakter
    {
        public Suikastci(string ad)
            : base(ad, "Suikastçı", maksimumCan: 100, temelGuc: 24, temaRengi: Color.MediumPurple)
        {
        }

        /// <summary>
        /// Suikastçı gölgeden saldırır: %35 ihtimalle kritik vuruş yaparak 2 kat hasar (48-52) vurur,
        /// normal saldırıda ise 24-30 arası hasar verir.
        /// </summary>
        public override int Saldir(Karakter hedef)
        {
            bool kritikMi = Rastgele.Next(0, 100) < 35;
            int verilenHasar = kritikMi
                ? (TemelGuc * 2) + Rastgele.Next(0, 5)
                : TemelGuc + Rastgele.Next(0, 7);

            hedef.HasarAl(verilenHasar);
            return verilenHasar;
        }
    }
}
