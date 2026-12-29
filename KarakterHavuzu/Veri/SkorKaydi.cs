using System;
using System.Collections.Generic;

namespace KarakterHavuzu.Veri
{
    /// <summary>Tek bir tamamlanmış maçın JSON kayıt satırı.</summary>
    public class MacKaydi
    {
        public DateTime Tarih { get; set; } = DateTime.Now;
        public string Kazanan { get; set; } = "";
        public int TurSayisi { get; set; }
        public string HaritaAdi { get; set; } = "";
        public string Mod { get; set; } = "";
        public string MaviTakim { get; set; } = "";
        public string KirmiziTakim { get; set; } = "";
        public int MaviHasar { get; set; }
        public int KirmiziHasar { get; set; }
        public int OzelYetenekSayisi { get; set; }
    }

    /// <summary>Kalıcı olarak JSON dosyasında saklanan toplam istatistik verisi.</summary>
    public class SkorVerisi
    {
        public int ToplamMac { get; set; }
        public int MaviGalibiyet { get; set; }
        public int KirmiziGalibiyet { get; set; }
        public Dictionary<string, int> SinifSecimSayilari { get; set; } = new();
        public List<MacKaydi> SonMaclar { get; set; } = new();
    }
}
