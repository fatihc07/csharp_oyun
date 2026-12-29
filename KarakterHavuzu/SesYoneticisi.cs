using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace KarakterHavuzu
{
    /// <summary>
    /// Windows ve macOS üzerinde harici paket gerektirmeden çalışan çapraz platform ses yöneticisi.
    /// - macOS: Sistem seslerini 'afplay' ile çalar (hocanın mevcut yaklaşımı korunur).
    /// - Windows: 'Console.Beep' ile arka planda arayüzü dondurmadan kısa melodiler çalar.
    /// </summary>
    public static class SesYoneticisi
    {
        /// <summary>Kullanıcı arayüzdeki butondan sesi açıp kapatabilir.</summary>
        public static bool SesAcik { get; set; } = true;

        /// <summary>
        /// Havuzdan bir karakter seçildiğinde o sınıfa özel ses efekti çalar.
        /// </summary>
        public static void KarakterSecimSesiCal(Karakter karakter)
        {
            if (!SesAcik) return;

            if (OperatingSystem.IsMacOS())
            {
                string macSesYolu = karakter switch
                {
                    Savasci   => "/System/Library/Sounds/Hero.aiff",
                    Buyucu    => "/System/Library/Sounds/Glass.aiff",
                    Okcu      => "/System/Library/Sounds/Pop.aiff",
                    Suikastci => "/System/Library/Sounds/Tink.aiff",
                    Sifaci    => "/System/Library/Sounds/Submarine.aiff",
                    Tank      => "/System/Library/Sounds/Basso.aiff",
                    Cadi      => "/System/Library/Sounds/Purr.aiff",
                    _         => "/System/Library/Sounds/Tink.aiff"
                };
                MacSesCal(macSesYolu);
            }
            else if (OperatingSystem.IsWindows())
            {
                // Her karakter sınıfına özgü kısa bir nota (frekans Hz, süre ms)
                (int frekans, int sure)[] notalar = karakter switch
                {
                    Savasci   => new[] { (440, 70), (554, 90) },
                    Buyucu    => new[] { (659, 60), (880, 90) },
                    Okcu      => new[] { (784, 55), (988, 65) },
                    Suikastci => new[] { (920, 45), (1180, 55) },
                    Sifaci    => new[] { (523, 70), (659, 70), (784, 90) },
                    Tank      => new[] { (220, 90), (262, 110) },
                    Cadi      => new[] { (466, 65), (370, 95) },
                    _         => new[] { (523, 70) }
                };
                WindowsMelodiCal(notalar);
            }
        }

        /// <summary>
        /// Normal saldırı, kritik vuruş veya özel yetenek ses efektini çalar.
        /// </summary>
        public static void SaldiriSesiCal(bool kritikMi, bool ozelYetenekMi)
        {
            if (!SesAcik) return;

            if (OperatingSystem.IsMacOS())
            {
                string yol = ozelYetenekMi
                    ? "/System/Library/Sounds/Funk.aiff"
                    : (kritikMi ? "/System/Library/Sounds/Glass.aiff" : "/System/Library/Sounds/Pop.aiff");
                MacSesCal(yol);
            }
            else if (OperatingSystem.IsWindows())
            {
                if (ozelYetenekMi)
                {
                    WindowsMelodiCal(new[] { (523, 60), (659, 60), (784, 60), (1046, 120) });
                }
                else if (kritikMi)
                {
                    WindowsMelodiCal(new[] { (880, 60), (1175, 110) });
                }
                else
                {
                    WindowsMelodiCal(new[] { (390, 55), (310, 55) });
                }
            }
        }

        /// <summary>
        /// Savunma / kalkan açma ses efektini çalar.
        /// </summary>
        public static void SavunmaSesiCal()
        {
            if (!SesAcik) return;

            if (OperatingSystem.IsMacOS())
            {
                MacSesCal("/System/Library/Sounds/Submarine.aiff");
            }
            else if (OperatingSystem.IsWindows())
            {
                WindowsMelodiCal(new[] { (330, 75), (440, 100) });
            }
        }

        /// <summary>
        /// 1v1 Savaş Arenası bittiğinde zafer veya mağlubiyet sesi çalar.
        /// </summary>
        public static void OyunSonuSesiCal(bool kazandiMi)
        {
            if (!SesAcik) return;

            if (OperatingSystem.IsMacOS())
            {
                string yol = kazandiMi
                    ? "/System/Library/Sounds/Hero.aiff"
                    : "/System/Library/Sounds/Basso.aiff";
                MacSesCal(yol);
            }
            else if (OperatingSystem.IsWindows())
            {
                if (kazandiMi)
                {
                    WindowsMelodiCal(new[] { (523, 80), (659, 80), (784, 80), (1046, 180) });
                }
                else
                {
                    WindowsMelodiCal(new[] { (392, 110), (349, 110), (294, 180) });
                }
            }
        }

        private static void MacSesCal(string sesYolu)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "afplay",
                    Arguments = sesYolu,
                    UseShellExecute = false,
                    CreateNoWindow = true
                });
            }
            catch
            {
                // Ses çalınamazsa uygulamayı durdurma
            }
        }

        private static void WindowsMelodiCal((int frekans, int sure)[] notalar)
        {
            // Arayüz (UI) akıcılığını bozmamak için sesi arka plan iş parçacığında çal
            Task.Run(() =>
            {
                try
                {
                    if (!OperatingSystem.IsWindows()) return;

                    foreach (var (frekans, sure) in notalar)
                    {
                        Console.Beep(frekans, sure);
                    }
                }
                catch
                {
                    // Ses aygıtı yoksa veya erişilemiyorsa uygulamayı durdurma
                }
            });
        }
    }
}
