using KarakterHavuzu.Oyun;

namespace KarakterHavuzu.YapayZeka
{
    /// <summary>
    /// Strategy Pattern: Farklı yapay zeka davranışlarının uygulayacağı ortak arayüz.
    /// </summary>
    public interface IYapayZekaStratejisi
    {
        string Ad { get; }
        string Aciklama { get; }
        YapayZekaKarari KararVer(SavasMotoru motor, Birim birim);
    }
}
