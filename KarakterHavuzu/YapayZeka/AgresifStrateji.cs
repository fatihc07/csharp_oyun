using System;
using System.Collections.Generic;
using System.Linq;
using KarakterHavuzu.Oyun;

namespace KarakterHavuzu.YapayZeka
{
    /// <summary>
    /// Doğrudan en yüksek hasarı ve en yakın rakibe baskıyı hedefleyen agresif AI stratejisi.
    /// </summary>
    public class AgresifStrateji : IYapayZekaStratejisi
    {
        public string Ad => "Agresif AI";
        public string Aciklama => "En kısa yoldan rakibe yaklaşır ve en yüksek hasar veren saldırıyı seçer.";

        public YapayZekaKarari KararVer(SavasMotoru motor, Birim birim)
        {
            var adayKareler = new List<Konum> { birim.Konum };
            adayKareler.AddRange(motor.UlasilabilirKareler(birim));

            YapayZekaKarari? enIyiKarar = null;
            double enIyiPuan = double.MinValue;

            foreach (var kare in adayKareler)
            {
                Konum? hareket = kare == birim.Konum ? null : kare;

                foreach (var aksiyon in new[] { AksiyonTuru.OzelYetenek, AksiyonTuru.NormalSaldiri })
                {
                    var hedefler = motor.HedeflenebilirKareler(birim, aksiyon, kare);
                    foreach (var hedef in hedefler)
                    {
                        double puan = Degerlendir(motor, birim, kare, aksiyon, hedef);
                        if (puan > enIyiPuan)
                        {
                            enIyiPuan = puan;
                            enIyiKarar = new YapayZekaKarari(hareket, aksiyon, hedef);
                        }
                    }
                }
            }

            if (enIyiKarar != null)
                return enIyiKarar;

            // Menzilde hedef yoksa en yakın düşmana yaklaş
            var dusmanlar = motor.Birimler.Where(b => b.HayattaMi && b.Takim != birim.Takim).ToList();
            if (dusmanlar.Count == 0)
                return new YapayZekaKarari(null, null, null);

            Konum enYakinKare = adayKareler
                .OrderBy(k => dusmanlar.Min(d => k.ManhattanMesafe(d.Konum)))
                .ThenBy(k => motor.Harita.Arazisi(k) == AraziTuru.Lav ? 1 : 0)
                .First();

            return new YapayZekaKarari(enYakinKare == birim.Konum ? null : enYakinKare, null, null);
        }

        private static double Degerlendir(SavasMotoru motor, Birim birim, Konum kare, AksiyonTuru aksiyon, Konum hedefKare)
        {
            double puan = 0;

            if (aksiyon == AksiyonTuru.OzelYetenek && birim.Karakter.OzelYetenekDostHedeflerMi)
            {
                var dost = motor.BirimKonumda(hedefKare);
                if (dost == null) return -100;
                double canOrani = (double)dost.Karakter.Can / dost.Karakter.MaksimumCan;
                return canOrani < 0.7 ? 20 + (1 - canOrani) * 20 : 5;
            }

            if (aksiyon == AksiyonTuru.OzelYetenek && birim.Karakter.AlanEtkiliOzelYetenekMi)
            {
                var dusmanlar = motor.AlanEtkisiKareleri(hedefKare)
                    .Select(motor.BirimKonumda)
                    .Where(b => b != null && b.Takim != birim.Takim)
                    .ToList();

                puan = dusmanlar.Count * 24;
                if (dusmanlar.Any(d => d!.Karakter.Can <= 26)) puan += 40;
                return puan;
            }

            var hedef = motor.BirimKonumda(hedefKare);
            if (hedef == null || hedef.Takim == birim.Takim)
                return -100;

            int tahmin = aksiyon == AksiyonTuru.NormalSaldiri
                ? (birim.Karakter.MinimumHasar + birim.Karakter.MaksimumHasar) / 2
                : birim.Karakter.IsinlanmaOzelYetenegiMi ? 36
                : birim.Karakter is Okcu ? 34
                : 24;

            puan = tahmin;
            if (hedef.Karakter.Can <= tahmin)
                puan += 60; // Bitirici vuruş bonusu

            if (motor.Harita.Arazisi(kare) == AraziTuru.Lav)
                puan -= 10;

            return puan;
        }
    }
}
