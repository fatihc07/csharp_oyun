using System.Drawing;

namespace SavasciOyunu
{
    /// <summary>
    /// Karakter ana sınıfından KALITIM (Inheritance) alan SAVAŞÇI çocuk sınıfı.
    /// Özellikleri: Yüksek can, dayanıklı zırh ve güçlü yakın dövüş saldırısı.
    /// </summary>
    public class Savasci : Karakter
    {
        // Yapıcı metot, 'base(...)' ile ana sınıfın (Karakter) yapıcı metoduna kendi değerlerini gönderir.
        public Savasci(string ad)
            : base(ad, "Savaşçı", maksimumCan: 140, temelGuc: 22, temaRengi: Color.Crimson)
        {
        }

        /// <summary>
        /// Ana sınıftaki 'Saldir' metodunu Savaşçı'ya özel olarak eziyoruz (override).
        /// Savaşçı kılıcıyla 22 ile 30 arasında güçlü bir hasar vurur.
        /// </summary>
        public override int Saldir(Karakter hedef)
        {
            SonVurusKritikMi = false;

            // Temel güç (22) üzerine 0 ile 8 arası rastgele ek hasar eklenir
            int verilenHasar = TemelGuc + Rastgele.Next(0, 9);

            // Hedef karaktere hesaplanan hasarı uygula
            return hedef.HasarAl(verilenHasar);
        }
    }
}
