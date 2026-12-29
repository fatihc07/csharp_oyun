using System.Collections.Generic;

namespace KarakterHavuzu.Oyun
{
    public enum Takim
    {
        Mavi,
        Kirmizi
    }

    public enum MacBoyutu
    {
        BireBir = 1,
        IkiyeIki = 2
    }

    public enum RakipModu
    {
        YapayZeka,
        IkiKisilikPvP
    }

    public enum AksiyonTuru
    {
        NormalSaldiri,
        OzelYetenek
    }

    /// <summary>Bir karenin üzerinde kısa süre gösterilecek anlık savaş efekti.</summary>
    public record GoruntulemeEfekti(Konum Konum, string Yazi, string RenkKodu);

    /// <summary>Savaş motorunun gerçekleştirdiği bir eylemin UI ve test dostu özeti.</summary>
    public record EylemSonucu(bool Basarili, string Ozet, List<GoruntulemeEfekti> Efektler);

    /// <summary>Fare bir hedefin üzerine geldiğinde gösterilecek canlı önizleme verisi.</summary>
    public record OnizlemeBilgisi(
        List<Konum> EtkilenenKareler,
        Konum? IkinciKonum,
        string Baslik,
        string Detay,
        string RenkKodu);

    /// <summary>Hareketi geri alma (Undo) için saklanan son adım kaydı.</summary>
    public record HareketKaydi(int BirimId, Konum OncekiKonum);

    /// <summary>Biten bir maçın skor kaydına ve özet ekranına aktarılacak istatistikleri.</summary>
    public record MacOzeti(
        Takim Kazanan,
        int TurSayisi,
        string HaritaAdi,
        MacBoyutu MacBoyutu,
        RakipModu RakipModu,
        List<string> MaviSiniflar,
        List<string> KirmiziSiniflar,
        int MaviToplamHasar,
        int KirmiziToplamHasar,
        int ToplamOzelYetenek);
}
