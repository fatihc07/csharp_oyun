using System.Drawing;

namespace SavasciOyunu
{
    /// <summary>
    /// Karakter ana sınıfından KALITIM (Inheritance) alan BÜYÜCÜ çocuk sınıfı.
    /// Özellikleri: Düşük can ama çok yüksek büyü hasarı.
    /// </summary>
    public class Buyucu : Karakter
    {
        public override string OzelYetenekAdi => "Alev Fırtınası";

        public Buyucu(string ad)
            : base(ad, "Büyücü", maksimumCan: 95, temelGuc: 28, temaRengi: Color.MediumPurple)
        {
        }

        /// <summary>
        /// Ana sınıftaki 'Saldir' metodunu Büyücü'ye özel olarak eziyoruz (override).
        /// Büyücü ateş topu fırlatarak 28 ile 38 arasında yüksek bir hasar vurur.
        /// </summary>
        public override int Saldir(Karakter hedef)
        {
            // Temel güç (28) üzerine 0 ile 10 arası rastgele büyü hasarı eklenir
            int verilenHasar = TemelGuc + Rastgele.Next(0, 11);

            return hedef.HasarAl(verilenHasar);
        }

        /// <summary>
        /// Büyücü'nün özel yeteneği: Alev Fırtınası ile yüksek hasar verir ve 15 HP can çalar.
        /// </summary>
        public override int OzelYetenekKullan(Karakter hedef)
        {
            if (OzelYetenekBekleme > 0) return 0;

            OzelYetenekBekleme = 3;
            int verilenHasar = (int)(TemelGuc * 1.6) + Rastgele.Next(8, 16);
            Can = Math.Min(MaksimumCan, Can + 15);
            return hedef.HasarAl(verilenHasar);
        }
    }
}
