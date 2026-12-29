namespace KarakterHavuzu.Oyun
{
    /// <summary>
    /// Izgaradaki her karenin taktiksel arazi tipini tanımlar.
    /// </summary>
    public enum AraziTuru
    {
        Duz,
        Kaya,
        Orman,
        SifaPinari,
        Lav
    }

    /// <summary>
    /// Arazi türlerine ait Türkçe açıklamalar, simgeler ve oyun mekaniği sabitleri.
    /// </summary>
    public static class AraziBilgisi
    {
        public const int SifaPinariIyilesme = 12;
        public const int LavHasari = 12;
        public const int CarpmaHasari = 12;

        public static bool GecilebilirMi(AraziTuru arazi) => arazi != AraziTuru.Kaya;

        public static string Ad(AraziTuru arazi) => arazi switch
        {
            AraziTuru.Kaya       => "Kaya",
            AraziTuru.Orman      => "Orman",
            AraziTuru.SifaPinari => "Şifa Pınarı",
            AraziTuru.Lav        => "Lav",
            _                    => "Düz Zemin"
        };

        public static string Simge(AraziTuru arazi) => arazi switch
        {
            AraziTuru.Kaya       => "🪨",
            AraziTuru.Orman      => "🌲",
            AraziTuru.SifaPinari => "💧",
            AraziTuru.Lav        => "🔥",
            _                    => ""
        };

        public static string KisaAciklama(AraziTuru arazi) => arazi switch
        {
            AraziTuru.Kaya       => "Geçilemez engel (çarpma +12)",
            AraziTuru.Orman      => "Gelen hasarı %25 azaltır",
            AraziTuru.SifaPinari => "Tur sonunda +12 HP iyileştirir",
            AraziTuru.Lav        => "Tur sonu veya itişte -12 HP",
            _                    => "Normal zemin"
        };
    }
}
