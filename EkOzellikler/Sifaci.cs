using System.Drawing;

namespace SavasciOyunu.EkOzellikler
{
    /// <summary>
    /// Ana Karakter sınıfından türeyen yeni 'Şifacı' sınıfı.
    /// Her saldırıda verdiği hasarın bir kısmı kadar kendini iyileştirir.
    /// </summary>
    public class Sifaci : Karakter
    {
        public int SonIyilesmeMiktari { get; private set; }

        public Sifaci(string ad)
            : base(ad, "Şifacı", maksimumCan: 110, temelGuc: 15, temaRengi: Color.FromArgb(46, 204, 113))
        {
        }

        public override int Saldir(Karakter hedef)
        {
            int hasar = TemelGuc + Rastgele.Next(-2, 6);
            hedef.HasarAl(hasar);

            // Saldırıdan sonra kendini hafifçe iyileştirir (canı maksimumu aşmaz)
            int iyilesme = Math.Max(4, hasar / 3);
            int yeniCan = Math.Min(MaksimumCan, Can + iyilesme);
            SonIyilesmeMiktari = yeniCan - Can;
            Can = yeniCan;

            return hasar;
        }
    }
}
