using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using KarakterHavuzu.Oyun;

namespace KarakterHavuzu.Veri
{
    /// <summary>
    /// Maç istatistiklerini ve skor geçmişini yerel JSON dosyasında saklayan yönetici sınıf.
    /// </summary>
    public class SkorYoneticisi
    {
        private const int MaksimumKayitSayisi = 25;
        private static readonly JsonSerializerOptions JsonAyarlari = new()
        {
            WriteIndented = true
        };

        public string DosyaYolu { get; }

        public SkorYoneticisi(string? ozelDosyaYolu = null)
        {
            if (!string.IsNullOrWhiteSpace(ozelDosyaYolu))
            {
                DosyaYolu = ozelDosyaYolu;
            }
            else
            {
                string klasor = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "KarakterHavuzu");
                DosyaYolu = Path.Combine(klasor, "skor_gecmisi.json");
            }
        }

        public SkorVerisi Yukle()
        {
            try
            {
                if (!File.Exists(DosyaYolu))
                    return new SkorVerisi();

                string icerik = File.ReadAllText(DosyaYolu);
                return JsonSerializer.Deserialize<SkorVerisi>(icerik, JsonAyarlari) ?? new SkorVerisi();
            }
            catch
            {
                // Bozuk dosya durumunda uygulamanın çökmemesi için temiz veri döndür
                return new SkorVerisi();
            }
        }

        public SkorVerisi MacKaydet(MacOzeti ozet)
        {
            var veri = Yukle();
            veri.ToplamMac++;

            if (ozet.Kazanan == Takim.Mavi)
                veri.MaviGalibiyet++;
            else
                veri.KirmiziGalibiyet++;

            foreach (var sinif in ozet.MaviSiniflar)
            {
                veri.SinifSecimSayilari[sinif] = veri.SinifSecimSayilari.TryGetValue(sinif, out int mevcut)
                    ? mevcut + 1
                    : 1;
            }

            string modEtiketi = $"{(ozet.MacBoyutu == MacBoyutu.BireBir ? "1v1" : "2v2")} " +
                                $"{(ozet.RakipModu == RakipModu.YapayZeka ? "AI" : "PvP")}";

            veri.SonMaclar.Insert(0, new MacKaydi
            {
                Tarih = DateTime.Now,
                Kazanan = ozet.Kazanan == Takim.Mavi ? "Mavi Takım" : "Kırmızı Takım",
                TurSayisi = ozet.TurSayisi,
                HaritaAdi = ozet.HaritaAdi,
                Mod = modEtiketi,
                MaviTakim = string.Join(", ", ozet.MaviSiniflar),
                KirmiziTakim = string.Join(", ", ozet.KirmiziSiniflar),
                MaviHasar = ozet.MaviToplamHasar,
                KirmiziHasar = ozet.KirmiziToplamHasar,
                OzelYetenekSayisi = ozet.ToplamOzelYetenek
            });

            if (veri.SonMaclar.Count > MaksimumKayitSayisi)
            {
                veri.SonMaclar.RemoveRange(MaksimumKayitSayisi, veri.SonMaclar.Count - MaksimumKayitSayisi);
            }

            Kaydet(veri);
            return veri;
        }

        public void Sifirla()
        {
            try
            {
                if (File.Exists(DosyaYolu))
                {
                    File.Delete(DosyaYolu);
                }
            }
            catch
            {
                // Dosya silinemezse sessizce geç
            }
        }

        public string FavoriSinif(SkorVerisi? veri = null)
        {
            var kaynak = veri ?? Yukle();
            if (kaynak.SinifSecimSayilari.Count == 0)
                return "Henüz yok";

            var enCok = kaynak.SinifSecimSayilari
                .OrderByDescending(x => x.Value)
                .ThenBy(x => x.Key)
                .First();

            return $"{enCok.Key} ({enCok.Value} maç)";
        }

        private void Kaydet(SkorVerisi veri)
        {
            string? klasor = Path.GetDirectoryName(DosyaYolu);
            if (!string.IsNullOrWhiteSpace(klasor))
            {
                Directory.CreateDirectory(klasor);
            }

            string json = JsonSerializer.Serialize(veri, JsonAyarlari);
            File.WriteAllText(DosyaYolu, json);
        }
    }
}
