using KarakterHavuzu.Oyun;

namespace KarakterHavuzu.YapayZeka
{
    /// <summary>
    /// Yapay zekanın tek bir turda gerçekleştireceği hareket ve aksiyon kararını tutar.
    /// </summary>
    public record YapayZekaKarari(Konum? HareketKaresi, AksiyonTuru? Aksiyon, Konum? HedefKare);
}
