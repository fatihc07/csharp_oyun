using System.Drawing;

namespace SavasciOyunu
{
    /// <summary>
    /// Kullanıcının arayüz üzerinden kendi adı ve özellikleriyle oluşturduğu özel karakter sınıfı.
    /// </summary>
    public class OzelKarakter : Karakter
    {
        private readonly int ekHasarSiniri;

        public OzelKarakter(string ad, string sinifAdi, int maksimumCan, int temelGuc, int ekHasarSiniri, Color temaRengi)
            : base(ad, sinifAdi, maksimumCan, temelGuc, temaRengi)
        {
            this.ekHasarSiniri = ekHasarSiniri < 0 ? 0 : ekHasarSiniri;
        }

        public override int Saldir(Karakter hedef)
        {
            int verilenHasar = TemelGuc + Rastgele.Next(0, ekHasarSiniri + 1);
            hedef.HasarAl(verilenHasar);
            return verilenHasar;
        }
    }
}
