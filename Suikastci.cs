using System.Drawing;

namespace SavasciOyunu
{
    /// <summary>
    /// Karakter ana sınıfından KALITIM (Inheritance) alan SUİKASTÇI çocuk sınıfı.
    /// Özellikleri: Düşük-orta can, yüksek temel güç ve %25 ihtimalle kritik hançer darbesi (1.75x hasar).
    /// </summary>
    public class Suikastci : Karakter
    {
        public Suikastci(string ad)
            : base(ad, "Suikastçi", maksimumCan: 100, temelGuc: 24, temaRengi: Color.Teal)
        {
        }

        /// <summary>
        /// Ana sınıftaki 'Saldir' metodunu Suikastçi'ye özel olarak eziyoruz (override).
        /// Suikastçi hançerleriyle 24-30 arası hasar vurur; %25 ihtimalle kritik darbe indirerek hasarı 1.75 katına çıkarır.
        /// </summary>
        public override int Saldir(Karakter hedef)
        {
            int verilenHasar = TemelGuc + Rastgele.Next(0, 7);

            // %25 kritik hançer darbesi şansı
            bool kritikDarbe = Rastgele.Next(0, 100) < 25;
            if (kritikDarbe)
            {
                verilenHasar = (int)(verilenHasar * 1.75);
            }

            hedef.HasarAl(verilenHasar);

            return verilenHasar;
        }
    }
}
