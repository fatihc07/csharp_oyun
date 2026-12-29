namespace KarakterHavuzu
{
    /// <summary>
    /// Karakter ana sınıfından türeyen SUİKASTÇI sınıfı.
    /// </summary>
    public class Suikastci : Karakter
    {
        public Suikastci(string ad)
            : base(
                ad,
                "Suikastçi",
                maksimumCan: 100,
                temelGuc: 24,
                renkKodu: "#1ABC9C",
                simge: "🗡️",
                aciklama: "Gölgelerden saldıran hızlı karakter. 24-30 arası hasar verir, %25 şansla 1.75 katı kritik hançer darbesi indirir.")
        {
        }

        public override int Saldir()
        {
            int hasar = TemelGuc + Rastgele.Next(0, 7);
            if (Rastgele.Next(0, 100) < 25)
            {
                hasar = (int)(hasar * 1.75);
            }
            return hasar;
        }
    }
}
