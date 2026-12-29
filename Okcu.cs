using System.Drawing;

namespace SavasciOyunu
{
    /// <summary>
    /// Karakter ana sınıfından KALITIM (Inheritance) alan OKÇU çocuk sınıfı.
    /// Özellikleri: Orta düzey can, hızlı ve kritik vuruş (2 kat hasar) şansı olan ok saldırısı.
    /// </summary>
    public class Okcu : Karakter
    {
        public override string OzelYetenekAdi => "Üçlü Ok Yağmuru";

        public Okcu(string ad)
            : base(ad, "Okçu", maksimumCan: 110, temelGuc: 18, temaRengi: Color.ForestGreen)
        {
        }

        /// <summary>
        /// Ana sınıftaki 'Saldir' metodunu Okçu'ya özel olarak eziyoruz (override).
        /// Okçu 18-25 arası hasar vurur; ancak %30 ihtimalle kritik ok atarak hasarı 2'ye katlar!
        /// </summary>
        public override int Saldir(Karakter hedef)
        {
            int verilenHasar = TemelGuc + Rastgele.Next(0, 8);

            // %30 kritik vuruş şansı (0 ile 99 arası sayı 30'dan küçükse)
            bool kritikVurus = Rastgele.Next(0, 100) < 30;
            if (kritikVurus)
            {
                verilenHasar *= 2;
            }

            return hedef.HasarAl(verilenHasar);
        }

        /// <summary>
        /// Okçu'nun özel yeteneği: Arka arkaya 3 ok fırlatarak toplam yüksek hasar verir.
        /// </summary>
        public override int OzelYetenekKullan(Karakter hedef)
        {
            if (OzelYetenekBekleme > 0) return 0;

            OzelYetenekBekleme = 3;
            int toplamHasar = 0;
            for (int i = 0; i < 3; i++)
            {
                toplamHasar += (int)(TemelGuc * 0.7) + Rastgele.Next(2, 7);
            }
            return hedef.HasarAl(toplamHasar);
        }
    }
}
