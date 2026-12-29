using System;
using System.Collections.Generic;

namespace KarakterHavuzu.Oyun
{
    /// <summary>
    /// Oyuncunun seçebileceği harita temaları.
    /// </summary>
    public enum HaritaTuru
    {
        AntikArena,
        KaranlikOrman,
        VolkanikGecit,
        Rastgele
    }

    /// <summary>
    /// Factory Pattern: Seçilen temaya göre dengeli veya bağlantılılık garantili rastgele harita üretir.
    /// </summary>
    public static class HaritaFabrikasi
    {
        public static readonly Konum[] MaviBaslangicKareleri =
        {
            new(1, 0),
            new(3, 0),
            new(2, 0)
        };

        public static readonly Konum[] KirmiziBaslangicKareleri =
        {
            new(1, 6),
            new(3, 6),
            new(2, 6)
        };

        public static Harita Olustur(HaritaTuru tur, Random? rastgele = null)
        {
            return tur switch
            {
                HaritaTuru.KaranlikOrman => KaranlikOrmanOlustur(),
                HaritaTuru.VolkanikGecit => VolkanikGecitOlustur(),
                HaritaTuru.Rastgele      => RastgeleHaritaOlustur(rastgele ?? new Random()),
                _                        => AntikArenaOlustur()
            };
        }

        private static Harita AntikArenaOlustur()
        {
            var g = BosIzgara();
            // Simetrik kaya sütunları
            g[1, 2] = AraziTuru.Kaya;
            g[3, 2] = AraziTuru.Kaya;
            g[1, 4] = AraziTuru.Kaya;
            g[3, 4] = AraziTuru.Kaya;

            // Merkezde stratejik Şifa Pınarı
            g[2, 3] = AraziTuru.SifaPinari;

            // Yan koridorlarda orman siperleri
            g[0, 3] = AraziTuru.Orman;
            g[4, 3] = AraziTuru.Orman;
            g[2, 1] = AraziTuru.Orman;
            g[2, 5] = AraziTuru.Orman;

            return new Harita(
                "Antik Arena",
                "Merkezde şifa pınarı, dört simetrik sütun ve yan siperler.",
                g);
        }

        private static Harita KaranlikOrmanOlustur()
        {
            var g = BosIzgara();
            // Yoğun orman örtüsü
            g[0, 2] = AraziTuru.Orman;
            g[1, 1] = AraziTuru.Orman;
            g[2, 2] = AraziTuru.Orman;
            g[3, 1] = AraziTuru.Orman;
            g[4, 2] = AraziTuru.Orman;

            g[0, 4] = AraziTuru.Orman;
            g[1, 5] = AraziTuru.Orman;
            g[2, 4] = AraziTuru.Orman;
            g[3, 5] = AraziTuru.Orman;
            g[4, 4] = AraziTuru.Orman;

            // Kuzey ve güney şifa pınarları
            g[0, 3] = AraziTuru.SifaPinari;
            g[4, 3] = AraziTuru.SifaPinari;

            // Merkezde iki engel kaya
            g[2, 3] = AraziTuru.Kaya;
            g[1, 3] = AraziTuru.Kaya;

            return new Harita(
                "Karanlık Orman",
                "Geniş siper alanları ve kuzey-güney şifa pınarları.",
                g);
        }

        private static Harita VolkanikGecitOlustur()
        {
            var g = BosIzgara();
            // Tehlikeli lav çukurları (geri itme için ideal!)
            g[1, 3] = AraziTuru.Lav;
            g[3, 3] = AraziTuru.Lav;
            g[0, 2] = AraziTuru.Lav;
            g[4, 4] = AraziTuru.Lav;

            // Merkez kaya ve geçitler
            g[2, 2] = AraziTuru.Kaya;
            g[2, 4] = AraziTuru.Kaya;

            // Merkezde tek şifa pınarı + iki küçük siper
            g[2, 3] = AraziTuru.SifaPinari;
            g[1, 1] = AraziTuru.Orman;
            g[3, 5] = AraziTuru.Orman;

            return new Harita(
                "Volkanik Geçit",
                "Lav çukurları ve dar geçitler: geri itme hamleleri ölümcüldür!",
                g);
        }

        private static Harita RastgeleHaritaOlustur(Random r)
        {
            // En fazla 20 denemede tüm başlangıç karelerinin birbirine bağlandığı harita üret
            for (int deneme = 0; deneme < 20; deneme++)
            {
                var g = BosIzgara();

                // Sol yarıyı rastgele doldurup sağ yarıya simetrik yansıt (adil harita)
                for (int s = 0; s < Harita.SatirSayisi; s++)
                {
                    for (int c = 1; c <= 3; c++)
                    {
                        int zar = r.Next(100);
                        AraziTuru tur = zar switch
                        {
                            < 16 => AraziTuru.Kaya,
                            < 36 => AraziTuru.Orman,
                            < 48 => AraziTuru.Lav,
                            < 56 => AraziTuru.SifaPinari,
                            _    => AraziTuru.Duz
                        };

                        g[s, c] = tur;
                        g[s, Harita.SutunSayisi - 1 - c] = tur;
                    }
                }

                // Başlangıç karelerini daima düz bırak
                foreach (var k in MaviBaslangicKareleri) g[k.Satir, k.Sutun] = AraziTuru.Duz;
                foreach (var k in KirmiziBaslangicKareleri) g[k.Satir, k.Sutun] = AraziTuru.Duz;

                var aday = new Harita(
                    "Rastgele Harita",
                    "Her maçta simetrik ve geçilebilir olarak yeniden üretilen arena.",
                    g);

                if (BaglantiliMi(aday))
                    return aday;
            }

            return AntikArenaOlustur();
        }

        private static bool BaglantiliMi(Harita harita)
        {
            var ziyaret = new HashSet<Konum>();
            var kuyruk = new Queue<Konum>();
            var baslangic = new Konum(2, 0);
            ziyaret.Add(baslangic);
            kuyruk.Enqueue(baslangic);

            while (kuyruk.Count > 0)
            {
                var mevcut = kuyruk.Dequeue();
                foreach (var (ds, dc) in Konum.Yonler)
                {
                    var komsu = mevcut.Ekle(ds, dc);
                    if (harita.GecilebilirMi(komsu) && ziyaret.Add(komsu))
                    {
                        kuyruk.Enqueue(komsu);
                    }
                }
            }

            foreach (var k in MaviBaslangicKareleri)
                if (!ziyaret.Contains(k)) return false;

            foreach (var k in KirmiziBaslangicKareleri)
                if (!ziyaret.Contains(k)) return false;

            return true;
        }

        private static AraziTuru[,] BosIzgara()
        {
            return new AraziTuru[Harita.SatirSayisi, Harita.SutunSayisi];
        }
    }
}
