namespace KarakterHavuzu
{
    /// <summary>
    /// Bir karakterin yaptığı saldırı veya özel yetenek sonucunu tek bir nesnede toplar.
    /// Hasar miktarı, kritik vuruş durumu, iyileştirme ve savaş günlüğü mesajını taşır.
    /// </summary>
    public class SaldiriSonucu
    {
        /// <summary>Rakibe gönderilen ham hasar miktarı.</summary>
        public int Hasar { get; set; }

        /// <summary>Saldırı kritik vuruş (extra hasar) oldu mu?</summary>
        public bool KritikMi { get; set; }

        /// <summary>Saldırıyı yapan karakterin kazandığı can miktarı (Şifacı, Cadı, Tank vb.).</summary>
        public int Iyilestirme { get; set; }

        /// <summary>Saldırı rakibin zırh/savunmasını yok sayar mı? (Örn: Büyücü Meteoru)</summary>
        public bool ZirhDelici { get; set; }

        /// <summary>Yetenek kullanımı sonrası karakter kalkan kazandı mı?</summary>
        public bool KalkanKazandiMi { get; set; }

        /// <summary>Ekranda ve savaş günlüğünde gösterilecek kısa açıklama.</summary>
        public string Mesaj { get; set; } = string.Empty;
    }
}
