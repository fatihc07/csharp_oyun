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
                "Suikastçı",
                maksimumCan: 100,
                temelGuc: 24,
                renkKodu: "#9B59B6",
                simge: "🗡️",
                aciklama: "Gölge teknikleriyle saldıran çevik sınıf. %35 ihtimalle 2 kat kritik hançer hasarı (48-52) vurur, normalde 24-30 hasar verir.")
        {
        }

        public override int Saldir()
        {
            bool kritikMi = Rastgele.Next(0, 100) < 35;
            return kritikMi
                ? (TemelGuc * 2) + Rastgele.Next(0, 5)
                : TemelGuc + Rastgele.Next(0, 7);
        }
    }
}
