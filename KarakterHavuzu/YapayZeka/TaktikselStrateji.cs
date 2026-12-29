using System;
using System.Collections.Generic;
using System.Linq;
using KarakterHavuzu.Oyun;

namespace KarakterHavuzu.YapayZeka
{
    /// <summary>
    /// Arazi avantajlarını (orman siperi, şifa pınarı, lavdan kaçınma), geri itme çarpmalarını,
    /// menzil korumayı ve çoklu hedef AoE fırsatlarını değerlendiren taktiksel AI stratejisi.
    /// </summary>
    public class TaktikselStrateji : IYapayZekaStratejisi
    {
        public string Ad => "Taktiksel AI";
        public string Aciklama => "Şifa pınarı ve orman siperini kullanır, lavdan kaçınır, kombo ve menzil avantajı arar.";

        public YapayZekaKarari KararVer(SavasMotoru motor, Birim birim)
        {
            var adayKareler = new List<Konum> { birim.Konum };
            adayKareler.AddRange(motor.UlasilabilirKareler(birim));

            YapayZekaKarari enIyiKarar = new(null, null, null);
            double enIyiPuan = double.MinValue;

            var dusmanlar = motor.Birimler.Where(b => b.HayattaMi && b.Takim != birim.Takim).ToList();
            if (dusmanlar.Count == 0)
                return enIyiKarar;

            foreach (var kare in adayKareler)
            {
                Konum? hareket = kare == birim.Konum ? null : kare;
                double pozisyonPuani = PozisyonDegerlendir(motor, birim, kare, dusmanlar);

                // Hiç aksiyon yapmadan savunmayı da aday olarak değerlendir
                double savunmaPuani = pozisyonPuani + 6;
                if (savunmaPuani > enIyiPuan)
                {
                    enIyiPuan = savunmaPuani;
                    enIyiKarar = new YapayZekaKarari(hareket, null, null);
                }

                foreach (var aksiyon in new[] { AksiyonTuru.OzelYetenek, AksiyonTuru.NormalSaldiri })
                {
                    var hedefler = motor.HedeflenebilirKareler(birim, aksiyon, kare);
                    foreach (var hedef in hedefler)
                    {
                        double toplam = pozisyonPuani + AksiyonDegerlendir(motor, birim, kare, aksiyon, hedef);
                        if (toplam > enIyiPuan)
                        {
                            enIyiPuan = toplam;
                            enIyiKarar = new YapayZekaKarari(hareket, aksiyon, hedef);
                        }
                    }
                }
            }

            return enIyiKarar;
        }

        private static double PozisyonDegerlendir(SavasMotoru motor, Birim birim, Konum kare, List<Birim> dusmanlar)
        {
            double puan = 0;
            var arazi = motor.Harita.Arazisi(kare);
            double canOrani = (double)birim.Karakter.Can / birim.Karakter.MaksimumCan;

            if (arazi == AraziTuru.Lav)
                puan -= 45;
            else if (arazi == AraziTuru.Orman)
                puan += 12;
            else if (arazi == AraziTuru.SifaPinari && canOrani < 0.85)
                puan += canOrani < 0.65 ? 38 : 18;

            int enYakinMesafe = dusmanlar.Min(d => kare.ManhattanMesafe(d.Konum));
            if (birim.Karakter.SaldiriMenzili >= 3)
            {
                // Menzilli sınıflar yakın dövüşten kaçınır (kiting)
                if (enYakinMesafe >= 2 && enYakinMesafe <= birim.Karakter.SaldiriMenzili)
                    puan += 15;
                else if (enYakinMesafe == 1)
                    puan -= 12;
                else
                    puan -= enYakinMesafe * 2;
            }
            else
            {
                // Yakın dövüşçüler düşmana kontrollü şekilde yaklaşır
                puan -= enYakinMesafe * 3;
            }

            return puan;
        }

        private static double AksiyonDegerlendir(SavasMotoru motor, Birim birim, Konum kare, AksiyonTuru aksiyon, Konum hedefKare)
        {
            // Rün Koruyucu: canı düşük dostu iyileştir + kalkanla
            if (aksiyon == AksiyonTuru.OzelYetenek && birim.Karakter.OzelYetenekDostHedeflerMi)
            {
                var dost = motor.BirimKonumda(hedefKare);
                if (dost == null || dost.Takim != birim.Takim)
                    return -100;

                double canOrani = (double)dost.Karakter.Can / dost.Karakter.MaksimumCan;
                return canOrani < 0.65 ? 45 + (1 - canOrani) * 20 : 10;
            }

            // Büyücü AoE: çoklu hedef bonusu
            if (aksiyon == AksiyonTuru.OzelYetenek && birim.Karakter.AlanEtkiliOzelYetenekMi)
            {
                var etki = motor.AlanEtkisiKareleri(hedefKare)
                    .Select(motor.BirimKonumda)
                    .Where(b => b != null && b.Takim != birim.Takim)
                    .ToList();

                if (etki.Count == 0) return -100;
                double puan = 32 + (etki.Count - 1) * 35;
                if (etki.Any(d => d!.Karakter.Can <= 26))
                    puan += 100;
                return puan;
            }

            var hedef = motor.BirimKonumda(hedefKare);
            if (hedef == null || hedef.Takim == birim.Takim)
                return -100;

            bool hedefOrmanda = motor.Harita.Arazisi(hedef.Konum) == AraziTuru.Orman;
            double tahmin = aksiyon == AksiyonTuru.NormalSaldiri
                ? (birim.Karakter.MinimumHasar + birim.Karakter.MaksimumHasar) / 2.0
                : birim.Karakter.IsinlanmaOzelYetenegiMi ? 36
                : birim.Karakter is Okcu ? 36
                : 22;

            if (hedefOrmanda && !(aksiyon == AksiyonTuru.OzelYetenek && birim.Karakter is Okcu))
            {
                tahmin *= 0.75;
            }

            double skor = tahmin;

            // Savaşçı geri itme çarpma veya lav bonusu
            if (aksiyon == AksiyonTuru.OzelYetenek && birim.Karakter.GeriItmeOzelYetenegiMi)
            {
                var (_, carpma, lav) = motor.GeriItmeHesapla(kare, hedef.Konum);
                if (carpma || lav)
                {
                    skor += 30;
                    tahmin += 12;
                }
            }

            // Gölge ışınlanma varış karesi lav ise dikkat et
            if (aksiyon == AksiyonTuru.OzelYetenek && birim.Karakter.IsinlanmaOzelYetenegiMi)
            {
                var inis = motor.IsinlanmaKaresiBul(birim, hedef, kare);
                if (inis.HasValue && motor.Harita.Arazisi(inis.Value) == AraziTuru.Lav)
                    skor -= 30;
                else if (inis.HasValue && motor.Harita.Arazisi(inis.Value) == AraziTuru.Orman)
                    skor += 10;
            }

            if (hedef.Karakter.Can <= tahmin + hedef.Karakter.Kalkan)
                skor += 100; // Öldürücü vuruş

            return skor;
        }
    }
}
