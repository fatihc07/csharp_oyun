using System;
using System.Collections.Generic;
using System.Linq;

namespace KarakterHavuzu.Oyun
{
    /// <summary>
    /// 2D taktiksel ızgara savaşının tüm kurallarını yöneten, arayüzden bağımsız çekirdek motor.
    /// </summary>
    public class SavasMotoru
    {
        private readonly List<Birim> birimler = new();
        private readonly List<string> gunluk = new();
        private readonly Random rastgele;

        private int aktifSiraIndeksi;
        private int turIcindeOynananSayisi;
        private HareketKaydi? sonHareket;

        public Harita Harita { get; }
        public MacBoyutu MacBoyutu { get; }
        public RakipModu RakipModu { get; }
        public IReadOnlyList<Birim> Birimler => birimler;
        public IReadOnlyList<string> Gunluk => gunluk;

        public int TurSayisi { get; private set; } = 1;
        public Takim? Kazanan { get; private set; }
        public bool OyunBittiMi => Kazanan.HasValue;
        public Birim AktifBirim => birimler[aktifSiraIndeksi];
        public bool GeriAlinabilirMi => sonHareket != null && !AktifBirim.AksiyonYaptiMi && !OyunBittiMi;

        public SavasMotoru(
            Harita harita,
            IReadOnlyList<Karakter> maviTakim,
            IReadOnlyList<Karakter> kirmiziTakim,
            MacBoyutu macBoyutu,
            RakipModu rakipModu,
            Random? rastgele = null)
        {
            if (maviTakim.Count == 0 || kirmiziTakim.Count == 0)
                throw new ArgumentException("Her iki takımda da en az 1 karakter olmalıdır.");

            Harita = harita;
            MacBoyutu = macBoyutu;
            RakipModu = rakipModu;
            this.rastgele = rastgele ?? new Random();

            int id = 1;
            int maksimum = Math.Max(maviTakim.Count, kirmiziTakim.Count);
            Konum[] maviSpawn = maviTakim.Count == 1
                ? new[] { new Konum(2, 0) }
                : HaritaFabrikasi.MaviBaslangicKareleri;
            Konum[] kirmiziSpawn = kirmiziTakim.Count == 1
                ? new[] { new Konum(2, 6) }
                : HaritaFabrikasi.KirmiziBaslangicKareleri;

            // Dönüşümlü sıra: Mavi[0], Kırmızı[0], Mavi[1], Kırmızı[1]
            for (int i = 0; i < maksimum; i++)
            {
                if (i < maviTakim.Count)
                {
                    var k = maviTakim[i].Kopyala();
                    k.SavasaHazirla();
                    birimler.Add(new Birim(id++, k, Takim.Mavi, maviSpawn[i % maviSpawn.Length]));
                }

                if (i < kirmiziTakim.Count)
                {
                    var k = kirmiziTakim[i].Kopyala();
                    k.SavasaHazirla();
                    birimler.Add(new Birim(id++, k, Takim.Kirmizi, kirmiziSpawn[i % kirmiziSpawn.Length]));
                }
            }

            aktifSiraIndeksi = 0;
            GunlugeEkle($"⚔️ Maç başladı! Harita: {Harita.Ad} | Sıra: {AktifBirim.Karakter.Ad}");
        }

        /// <summary>
        /// Özel başlangıç konumlarıyla (birim testleri için) savaş motoru oluşturur.
        /// </summary>
        public SavasMotoru(
            Harita harita,
            IEnumerable<(Karakter Karakter, Takim Takim, Konum Konum)> yerlesim,
            RakipModu rakipModu = RakipModu.YapayZeka,
            Random? rastgele = null)
        {
            Harita = harita;
            RakipModu = rakipModu;
            this.rastgele = rastgele ?? new Random();

            int id = 1;
            foreach (var (karakter, takim, konum) in yerlesim)
            {
                var k = karakter.Kopyala();
                k.SavasaHazirla();
                birimler.Add(new Birim(id++, k, takim, konum));
            }

            int maviSayisi = birimler.Count(b => b.Takim == Takim.Mavi);
            MacBoyutu = maviSayisi > 1 ? MacBoyutu.IkiyeIki : MacBoyutu.BireBir;
            aktifSiraIndeksi = 0;
        }

        /// <summary>Verilen karedeki canlı birimi döndürür; yoksa null.</summary>
        public Birim? BirimKonumda(Konum konum)
        {
            return birimler.FirstOrDefault(b => b.HayattaMi && b.Konum == konum);
        }

        /// <summary>
        /// BFS algoritması ile birimin mevcut konumdan ulaşabileceği tüm boş ve geçilebilir kareleri bulur.
        /// </summary>
        public HashSet<Konum> UlasilabilirKareler(Birim birim, Konum? varsayilanKonum = null)
        {
            var sonuc = new HashSet<Konum>();
            if (!birim.HayattaMi)
                return sonuc;

            Konum baslangic = varsayilanKonum ?? birim.Konum;
            var ziyaret = new Dictionary<Konum, int> { [baslangic] = 0 };
            var kuyruk = new Queue<(Konum Konum, int Mesafe)>();
            kuyruk.Enqueue((baslangic, 0));

            while (kuyruk.Count > 0)
            {
                var (mevcut, mesafe) = kuyruk.Dequeue();
                if (mesafe >= birim.Karakter.HareketMenzili)
                    continue;

                foreach (var (ds, dc) in Konum.Yonler)
                {
                    var komsu = mevcut.Ekle(ds, dc);
                    if (!Harita.GecilebilirMi(komsu))
                        continue;

                    var engelBirim = BirimKonumda(komsu);
                    if (engelBirim != null && engelBirim.Id != birim.Id)
                        continue;

                    int yeniMesafe = mesafe + 1;
                    if (!ziyaret.TryGetValue(komsu, out int eskiMesafe) || yeniMesafe < eskiMesafe)
                    {
                        ziyaret[komsu] = yeniMesafe;
                        sonuc.Add(komsu);
                        kuyruk.Enqueue((komsu, yeniMesafe));
                    }
                }
            }

            return sonuc;
        }

        /// <summary>Artı (+) şeklindeki alan etkisi (AoE) karelerini döndürür.</summary>
        public List<Konum> AlanEtkisiKareleri(Konum merkez)
        {
            var kareler = new List<Konum>();
            if (Harita.SinirIcindeMi(merkez))
            {
                kareler.Add(merkez);
            }

            foreach (var (ds, dc) in Konum.Yonler)
            {
                var komsu = merkez.Ekle(ds, dc);
                if (Harita.SinirIcindeMi(komsu))
                {
                    kareler.Add(komsu);
                }
            }

            return kareler;
        }

        /// <summary>
        /// Gölge sınıfının ışınlanacağı kareyi bulur (hedefin arkası öncelikli, doluysa en uygun boş komşu).
        /// </summary>
        public Konum? IsinlanmaKaresiBul(Birim golge, Birim hedef, Konum? kaynakKonum = null)
        {
            Konum baslangic = kaynakKonum ?? golge.Konum;
            int ds = Math.Sign(hedef.Konum.Satir - baslangic.Satir);
            int dc = Math.Sign(hedef.Konum.Sutun - baslangic.Sutun);

            var adaylar = new List<Konum>();
            if (ds != 0 || dc != 0)
            {
                // Ana eksende hedefin tam arkası öncelikli
                if (Math.Abs(hedef.Konum.Sutun - baslangic.Sutun) >= Math.Abs(hedef.Konum.Satir - baslangic.Satir))
                {
                    adaylar.Add(hedef.Konum.Ekle(0, dc));
                    adaylar.Add(hedef.Konum.Ekle(ds, 0));
                }
                else
                {
                    adaylar.Add(hedef.Konum.Ekle(ds, 0));
                    adaylar.Add(hedef.Konum.Ekle(0, dc));
                }
            }

            foreach (var (ys, yc) in Konum.Yonler)
            {
                var k = hedef.Konum.Ekle(ys, yc);
                if (!adaylar.Contains(k))
                    adaylar.Add(k);
            }

            foreach (var aday in adaylar)
            {
                if (!Harita.GecilebilirMi(aday))
                    continue;

                var engel = BirimKonumda(aday);
                if (engel == null || engel.Id == golge.Id)
                    return aday;
            }

            return null;
        }

        /// <summary>
        /// Verilen birim ve aksiyon türü için seçilebilir tüm hedef kareleri döndürür.
        /// </summary>
        public List<Konum> HedeflenebilirKareler(Birim birim, AksiyonTuru aksiyon, Konum? varsayilanKonum = null)
        {
            var hedefler = new List<Konum>();
            if (!birim.HayattaMi)
                return hedefler;

            Konum kaynak = varsayilanKonum ?? birim.Konum;

            if (aksiyon == AksiyonTuru.NormalSaldiri)
            {
                foreach (var diger in birimler)
                {
                    if (diger.HayattaMi && diger.Takim != birim.Takim &&
                        kaynak.ManhattanMesafe(diger.Konum) <= birim.Karakter.SaldiriMenzili)
                    {
                        hedefler.Add(diger.Konum);
                    }
                }
                return hedefler;
            }

            // Özel Yetenek
            if (!birim.Karakter.OzelYetenekHazirMi)
                return hedefler;

            int menzil = birim.Karakter.OzelYetenekMenzili;

            if (birim.Karakter.OzelYetenekDostHedeflerMi)
            {
                foreach (var dost in birimler)
                {
                    if (dost.HayattaMi && dost.Takim == birim.Takim &&
                        kaynak.ManhattanMesafe(dost.Konum) <= menzil)
                    {
                        hedefler.Add(dost.Konum);
                    }
                }
                return hedefler;
            }

            if (birim.Karakter.AlanEtkiliOzelYetenekMi)
            {
                for (int s = 0; s < Harita.SatirSayisi; s++)
                {
                    for (int c = 0; c < Harita.SutunSayisi; c++)
                    {
                        var merkez = new Konum(s, c);
                        if (Harita.Arazisi(merkez) == AraziTuru.Kaya)
                            continue;
                        if (kaynak.ManhattanMesafe(merkez) > menzil)
                            continue;

                        bool dusmanVar = AlanEtkisiKareleri(merkez)
                            .Select(BirimKonumda)
                            .Any(b => b != null && b.Takim != birim.Takim);

                        if (dusmanVar)
                            hedefler.Add(merkez);
                    }
                }
                return hedefler;
            }

            foreach (var diger in birimler)
            {
                if (!diger.HayattaMi || diger.Takim == birim.Takim)
                    continue;

                if (kaynak.ManhattanMesafe(diger.Konum) > menzil)
                    continue;

                if (birim.Karakter.IsinlanmaOzelYetenegiMi && IsinlanmaKaresiBul(birim, diger, kaynak) == null)
                    continue;

                hedefler.Add(diger.Konum);
            }

            return hedefler;
        }

        /// <summary>
        /// Fare bir hedef karenin üzerine geldiğinde UI'da gösterilecek canlı hasar/etki önizlemesini hesaplar.
        /// </summary>
        public OnizlemeBilgisi? OnizlemeHesapla(Birim birim, Konum hedefKare, AksiyonTuru aksiyon)
        {
            if (aksiyon == AksiyonTuru.NormalSaldiri)
            {
                var hedef = BirimKonumda(hedefKare);
                if (hedef == null || hedef.Takim == birim.Takim)
                    return null;

                bool orman = Harita.Arazisi(hedef.Konum) == AraziTuru.Orman;
                string siperNotu = orman ? " (🌲 Orman -%25)" : "";
                string kalkanNotu = hedef.Karakter.Kalkan > 0 ? $" | 🛡️{hedef.Karakter.Kalkan}" : "";
                int min = orman ? (int)Math.Round(birim.Karakter.MinimumHasar * 0.75, MidpointRounding.AwayFromZero) : birim.Karakter.MinimumHasar;
                int max = orman ? (int)Math.Round(birim.Karakter.MaksimumHasar * 0.75, MidpointRounding.AwayFromZero) : birim.Karakter.MaksimumHasar;

                return new OnizlemeBilgisi(
                    new List<Konum> { hedefKare },
                    null,
                    $"⚔️ {birim.Karakter.Ad} → {hedef.Karakter.Ad}",
                    $"Tahmini hasar: {min}-{max}{siperNotu}{kalkanNotu}",
                    "#E74C3C");
            }

            if (birim.Karakter.OzelYetenekDostHedeflerMi)
            {
                var dost = BirimKonumda(hedefKare);
                if (dost == null || dost.Takim != birim.Takim)
                    return null;

                return new OnizlemeBilgisi(
                    new List<Konum> { hedefKare },
                    null,
                    $"✨ {birim.Karakter.OzelYetenekAdi} → {dost.Karakter.Ad}",
                    $"+{RunKoruyucu.IyilesmeMiktari} HP iyileşme ve +{RunKoruyucu.KalkanMiktari} Kalkan",
                    "#2ECC71");
            }

            if (birim.Karakter.AlanEtkiliOzelYetenekMi)
            {
                var alan = AlanEtkisiKareleri(hedefKare);
                int dusmanSayisi = alan.Select(BirimKonumda).Count(b => b != null && b.Takim != birim.Takim);
                return new OnizlemeBilgisi(
                    alan,
                    null,
                    $"🔥 {birim.Karakter.OzelYetenekAdi} ({dusmanSayisi} düşman etkilenecek)",
                    "Merkez: 26-34 | Komşu kareler: 16-22 hasar (orman siperi geçerli)",
                    "#E67E22");
            }

            if (birim.Karakter.GeriItmeOzelYetenegiMi)
            {
                var hedef = BirimKonumda(hedefKare);
                if (hedef == null || hedef.Takim == birim.Takim)
                    return null;

                var (varis, carpma, lavaDustu) = GeriItmeHesapla(birim.Konum, hedef.Konum);
                string ek = carpma
                    ? $" | 💥 Kaya/engel/birim çarpma +{AraziBilgisi.CarpmaHasari}"
                    : lavaDustu
                        ? $" | 🔥 Lav karesine düşüş +{AraziBilgisi.LavHasari}"
                        : " | 1 kare geri itilir";

                return new OnizlemeBilgisi(
                    new List<Konum> { hedefKare },
                    varis,
                    $"🛡️ {birim.Karakter.OzelYetenekAdi} → {hedef.Karakter.Ad}",
                    $"18-24 hasar{ek}",
                    "#F39C12");
            }

            if (birim.Karakter.IsinlanmaOzelYetenegiMi)
            {
                var hedef = BirimKonumda(hedefKare);
                if (hedef == null || hedef.Takim == birim.Takim)
                    return null;

                var inis = IsinlanmaKaresiBul(birim, hedef);
                return new OnizlemeBilgisi(
                    new List<Konum> { hedefKare },
                    inis,
                    $"🌑 {birim.Karakter.OzelYetenekAdi} → {hedef.Karakter.Ad}",
                    "Engelleri aşarak ışınlanır ve 32-40 pusu hasarı vurur",
                    "#1ABC9C");
            }

            if (birim.Karakter is Okcu)
            {
                var hedef = BirimKonumda(hedefKare);
                if (hedef == null || hedef.Takim == birim.Takim)
                    return null;

                return new OnizlemeBilgisi(
                    new List<Konum> { hedefKare },
                    null,
                    $"🎯 {birim.Karakter.OzelYetenekAdi} → {hedef.Karakter.Ad}",
                    "26-32 hasar (%50 1.5x kritik) — Kalkan ve orman siperini yoksayar!",
                    "#2ECC71");
            }

            return null;
        }

        /// <summary>Aktif birimi belirtilen kareye taşır ve Undo kaydı tutar.</summary>
        public EylemSonucu HareketEt(Konum hedef)
        {
            if (OyunBittiMi)
                return Basarisiz("Maç sona erdi.");

            var birim = AktifBirim;
            if (birim.HareketEttiMi)
                return Basarisiz("Bu birim bu tur zaten hareket etti.");

            var ulasilabilir = UlasilabilirKareler(birim);
            if (!ulasilabilir.Contains(hedef))
                return Basarisiz("Bu kareye hareket edilemez.");

            Konum eski = birim.Konum;
            sonHareket = new HareketKaydi(birim.Id, eski);
            birim.Konum = hedef;
            birim.HareketEttiMi = true;

            var arazi = Harita.Arazisi(hedef);
            string araziNotu = arazi switch
            {
                AraziTuru.Orman      => " (🌲 Siperde: -%25 hasar)",
                AraziTuru.SifaPinari => $" (💧 Tur sonu +{AraziBilgisi.SifaPinariIyilesme} HP)",
                AraziTuru.Lav        => $" (⚠️ Tur sonunda -{AraziBilgisi.LavHasari} HP!)",
                _                    => ""
            };

            string mesaj = $"{birim.Karakter.Ad} {eski} → {hedef} karesine ilerledi.{araziNotu}";
            GunlugeEkle(mesaj);
            return new EylemSonucu(true, mesaj, new List<GoruntulemeEfekti>());
        }

        /// <summary>Aktif birim henüz aksiyon yapmadıysa son hareketini geri alır (Undo).</summary>
        public bool HareketiGeriAl()
        {
            if (!GeriAlinabilirMi || sonHareket == null)
                return false;

            var birim = AktifBirim;
            if (sonHareket.BirimId != birim.Id)
                return false;

            Konum onceki = birim.Konum;
            birim.Konum = sonHareket.OncekiKonum;
            birim.HareketEttiMi = false;
            sonHareket = null;

            GunlugeEkle($"↩ {birim.Karakter.Ad} hareketini geri aldı ({onceki} → {birim.Konum}).");
            return true;
        }

        /// <summary>
        /// Aktif birimin seçilen normal veya özel aksiyonunu hedef kare üzerinde uygular,
        /// tur sonu arazi etkilerini işletir ve sırayı sonraki birime devreder.
        /// </summary>
        public EylemSonucu AksiyonUygula(Konum hedefKare, AksiyonTuru aksiyon)
        {
            if (OyunBittiMi)
                return Basarisiz("Maç sona erdi.");

            var birim = AktifBirim;
            if (birim.AksiyonYaptiMi)
                return Basarisiz("Bu birim bu tur zaten aksiyon kullandı.");

            var gecerliHedefler = HedeflenebilirKareler(birim, aksiyon);
            if (!gecerliHedefler.Contains(hedefKare))
                return Basarisiz("Seçilen kare geçerli bir hedef değil.");

            sonHareket = null; // Aksiyon yapıldığı anda Undo kapanır
            birim.AksiyonYaptiMi = true;

            var efektler = new List<GoruntulemeEfekti>();
            string ozet;

            if (aksiyon == AksiyonTuru.NormalSaldiri)
            {
                var hedef = BirimKonumda(hedefKare)!;
                ozet = NormalSaldiriUygula(birim, hedef, efektler);
            }
            else
            {
                birim.Karakter.BeklemeSuresiBaslat();
                birim.OzelYetenekSayisi++;
                ozet = OzelYetenekUygula(birim, hedefKare, efektler);
            }

            GunlugeEkle(ozet);
            TuruSonlandirVeIlerle(efektler);
            return new EylemSonucu(true, ozet, efektler);
        }

        /// <summary>Aktif birim aksiyon yapmadan savunmaya geçer (+6 Kalkan) ve turu bitirir.</summary>
        public EylemSonucu TuruBitirVeSavun()
        {
            if (OyunBittiMi)
                return Basarisiz("Maç sona erdi.");

            var birim = AktifBirim;
            sonHareket = null;
            var efektler = new List<GoruntulemeEfekti>();
            string ozet;

            if (!birim.AksiyonYaptiMi)
            {
                birim.AksiyonYaptiMi = true;
                birim.Karakter.KalkanEkle(6);
                ozet = $"🛡️ {birim.Karakter.Ad} savunma duruşu aldı (+6 Kalkan).";
                efektler.Add(new GoruntulemeEfekti(birim.Konum, "+6 🛡️", "#3498DB"));
            }
            else
            {
                ozet = $"{birim.Karakter.Ad} turunu tamamladı.";
            }

            GunlugeEkle(ozet);
            TuruSonlandirVeIlerle(efektler);
            return new EylemSonucu(true, ozet, efektler);
        }

        /// <summary>Mevcut maçın özet istatistiklerini üretir.</summary>
        public MacOzeti MacOzetiOlustur()
        {
            return new MacOzeti(
                Kazanan ?? Takim.Mavi,
                TurSayisi,
                Harita.Ad,
                MacBoyutu,
                RakipModu,
                birimler.Where(b => b.Takim == Takim.Mavi).Select(b => b.Karakter.SinifAdi).ToList(),
                birimler.Where(b => b.Takim == Takim.Kirmizi).Select(b => b.Karakter.SinifAdi).ToList(),
                birimler.Where(b => b.Takim == Takim.Mavi).Sum(b => b.VerilenToplamHasar),
                birimler.Where(b => b.Takim == Takim.Kirmizi).Sum(b => b.VerilenToplamHasar),
                birimler.Sum(b => b.OzelYetenekSayisi));
        }

        /// <summary>Bir geri itme hamlesinin varış karesini ve çarpma/lav sonucunu hesaplar.</summary>
        public (Konum Varis, bool Carpma, bool LavaDustu) GeriItmeHesapla(Konum kaynak, Konum hedef)
        {
            int ds = Math.Sign(hedef.Satir - kaynak.Satir);
            int dc = Math.Sign(hedef.Sutun - kaynak.Sutun);
            var itisKaresi = hedef.Ekle(ds, dc);

            if (!Harita.SinirIcindeMi(itisKaresi) || Harita.Arazisi(itisKaresi) == AraziTuru.Kaya || BirimKonumda(itisKaresi) != null)
            {
                return (hedef, true, false);
            }

            bool lav = Harita.Arazisi(itisKaresi) == AraziTuru.Lav;
            return (itisKaresi, false, lav);
        }

        private string NormalSaldiriUygula(Birim saldiran, Birim hedef, List<GoruntulemeEfekti> efektler)
        {
            var detay = saldiran.Karakter.NormalSaldir(rastgele);
            bool orman = Harita.Arazisi(hedef.Konum) == AraziTuru.Orman;
            int dusenCan = hedef.Karakter.HasarAl(detay.Hasar, orman, detay.ZirhDelerMi);
            saldiran.VerilenToplamHasar += dusenCan;

            string kritikNot = detay.KritikMi ? " 💥 KRİTİK!" : "";
            string ormanNot = orman && !detay.ZirhDelerMi ? " (🌲 siper)" : "";
            efektler.Add(new GoruntulemeEfekti(
                hedef.Konum,
                detay.KritikMi ? $"-{detay.Hasar} 💥" : $"-{detay.Hasar}",
                detay.KritikMi ? "#F1C40F" : "#E74C3C"));

            return $"{saldiran.Karakter.Simge} {saldiran.Karakter.Ad} → {hedef.Karakter.Ad}: {detay.Aciklama} ({detay.Hasar} hasar, -{dusenCan} HP){kritikNot}{ormanNot}";
        }

        private string OzelYetenekUygula(Birim saldiran, Konum hedefKare, List<GoruntulemeEfekti> efektler)
        {
            // 1. Rün Koruyucu: İyileştirme + Kalkan
            if (saldiran.Karakter.OzelYetenekDostHedeflerMi)
            {
                var dost = BirimKonumda(hedefKare)!;
                int iyilesen = dost.Karakter.Iyiles(RunKoruyucu.IyilesmeMiktari);
                dost.Karakter.KalkanEkle(RunKoruyucu.KalkanMiktari);
                efektler.Add(new GoruntulemeEfekti(dost.Konum, $"+{iyilesen} HP / +{RunKoruyucu.KalkanMiktari} 🛡️", "#2ECC71"));
                return $"✨ {saldiran.Karakter.Ad}, {dost.Karakter.Ad} üzerine Koruma Rünü kullandı (+{iyilesen} HP, +{RunKoruyucu.KalkanMiktari} Kalkan).";
            }

            // 2. Büyücü: Artı (+) Şeklinde Alan Etkili Ateş Patlaması
            if (saldiran.Karakter is Buyucu buyucu)
            {
                var alan = AlanEtkisiKareleri(hedefKare);
                var merkezDetay = buyucu.OzelSaldiriHesapla(rastgele);
                int vurulanSayisi = 0;
                int toplamHasar = 0;

                foreach (var kare in alan)
                {
                    var hedef = BirimKonumda(kare);
                    if (hedef == null || hedef.Takim == saldiran.Takim)
                        continue;

                    int ham = kare == hedefKare ? merkezDetay.Hasar : buyucu.AlanCevreHasariHesapla(rastgele);
                    bool orman = Harita.Arazisi(kare) == AraziTuru.Orman;
                    int dusenCan = hedef.Karakter.HasarAl(ham, orman, zirhDelerMi: false);
                    saldiran.VerilenToplamHasar += dusenCan;
                    toplamHasar += dusenCan;
                    vurulanSayisi++;

                    efektler.Add(new GoruntulemeEfekti(kare, $"-{ham} 🔥", "#E67E22"));
                }

                return $"🔥 {saldiran.Karakter.Ad} Ateş Patlaması kullandı! {vurulanSayisi} düşmana toplam {toplamHasar} HP hasar.";
            }

            // 3. Savaşçı: Kalkan Darbesi + Geri İtme + Çarpma/Lav
            if (saldiran.Karakter.GeriItmeOzelYetenegiMi)
            {
                var hedef = BirimKonumda(hedefKare)!;
                var detay = saldiran.Karakter.OzelSaldiriHesapla(rastgele);
                bool orman = Harita.Arazisi(hedef.Konum) == AraziTuru.Orman;
                int dusenCan = hedef.Karakter.HasarAl(detay.Hasar, orman, false);
                saldiran.VerilenToplamHasar += dusenCan;

                string ekMesaj = "";
                if (hedef.HayattaMi)
                {
                    var (varis, carpma, lavaDustu) = GeriItmeHesapla(saldiran.Konum, hedef.Konum);
                    if (carpma)
                    {
                        int ekHasar = hedef.Karakter.HasarAl(AraziBilgisi.CarpmaHasari, false, true);
                        saldiran.VerilenToplamHasar += ekHasar;
                        ekMesaj = $" 💥 Engele çarptı (+{AraziBilgisi.CarpmaHasari} hasar)!";
                        efektler.Add(new GoruntulemeEfekti(hedef.Konum, $"-{detay.Hasar + AraziBilgisi.CarpmaHasari} 💥", "#F39C12"));
                    }
                    else
                    {
                        hedef.Konum = varis;
                        if (lavaDustu)
                        {
                            int lavHasar = hedef.Karakter.HasarAl(AraziBilgisi.LavHasari, false, true);
                            saldiran.VerilenToplamHasar += lavHasar;
                            ekMesaj = $" 🔥 Lava itildi (+{AraziBilgisi.LavHasari} yanma)!";
                            efektler.Add(new GoruntulemeEfekti(varis, $"-{AraziBilgisi.LavHasari} 🔥", "#FF5722"));
                        }
                        else
                        {
                            ekMesaj = $" ({varis} karesine itildi)";
                            efektler.Add(new GoruntulemeEfekti(varis, $"-{detay.Hasar} ↩", "#F39C12"));
                        }
                    }
                }
                else
                {
                    efektler.Add(new GoruntulemeEfekti(hedef.Konum, $"-{detay.Hasar}", "#E74C3C"));
                }

                return $"🛡️ {saldiran.Karakter.Ad}, {hedef.Karakter.Ad} üzerinde Kalkan Darbesi kullandı ({detay.Hasar} hasar).{ekMesaj}";
            }

            // 4. Gölge: Gölge Sıçraması (Işınlanma + Pusu)
            if (saldiran.Karakter.IsinlanmaOzelYetenegiMi)
            {
                var hedef = BirimKonumda(hedefKare)!;
                var inis = IsinlanmaKaresiBul(saldiran, hedef);
                if (inis.HasValue)
                {
                    saldiran.Konum = inis.Value;
                }

                var detay = saldiran.Karakter.OzelSaldiriHesapla(rastgele);
                bool orman = Harita.Arazisi(hedef.Konum) == AraziTuru.Orman;
                int dusenCan = hedef.Karakter.HasarAl(detay.Hasar, orman, false);
                saldiran.VerilenToplamHasar += dusenCan;

                efektler.Add(new GoruntulemeEfekti(hedef.Konum, $"-{detay.Hasar} 🌑", "#1ABC9C"));
                return $"🌑 {saldiran.Karakter.Ad} Gölge Sıçraması ile {hedef.Karakter.Ad} arkasına ışınlandı ({detay.Hasar} hasar, -{dusenCan} HP).";
            }

            // 5. Okçu: Keskin Atış (Kalkan ve Orman Siperi Deler)
            {
                var hedef = BirimKonumda(hedefKare)!;
                var detay = saldiran.Karakter.OzelSaldiriHesapla(rastgele);
                int dusenCan = hedef.Karakter.HasarAl(detay.Hasar, ormanSiperiVar: false, zirhDelerMi: detay.ZirhDelerMi);
                saldiran.VerilenToplamHasar += dusenCan;

                string kritikNot = detay.KritikMi ? " 💥 KRİTİK!" : "";
                efektler.Add(new GoruntulemeEfekti(hedef.Konum, $"-{detay.Hasar} 🎯", "#2ECC71"));
                return $"🎯 {saldiran.Karakter.Ad} → {hedef.Karakter.Ad}: Keskin Atış ({detay.Hasar} delici hasar, -{dusenCan} HP){kritikNot}";
            }
        }

        private void TuruSonlandirVeIlerle(List<GoruntulemeEfekti> efektler)
        {
            var mevcut = AktifBirim;

            // Tur sonu arazi etkisi (birim hâlâ hayattaysa)
            if (mevcut.HayattaMi)
            {
                var arazi = Harita.Arazisi(mevcut.Konum);
                if (arazi == AraziTuru.SifaPinari && mevcut.Karakter.Can < mevcut.Karakter.MaksimumCan)
                {
                    int iyilesen = mevcut.Karakter.Iyiles(AraziBilgisi.SifaPinariIyilesme);
                    efektler.Add(new GoruntulemeEfekti(mevcut.Konum, $"+{iyilesen} 💧", "#2ECC71"));
                    GunlugeEkle($"💧 {mevcut.Karakter.Ad} Şifa Pınarı'ndan +{iyilesen} HP yeniledi.");
                }
                else if (arazi == AraziTuru.Lav)
                {
                    int yanan = mevcut.Karakter.HasarAl(AraziBilgisi.LavHasari, false, true);
                    efektler.Add(new GoruntulemeEfekti(mevcut.Konum, $"-{AraziBilgisi.LavHasari} 🔥", "#FF5722"));
                    GunlugeEkle($"🔥 {mevcut.Karakter.Ad} lavda -{yanan} HP yandı!");
                }
            }

            if (ZaferKontrolEt())
                return;

            // Sıradaki canlı birime geç
            int deneme = 0;
            do
            {
                aktifSiraIndeksi = (aktifSiraIndeksi + 1) % birimler.Count;
                turIcindeOynananSayisi++;
                if (turIcindeOynananSayisi >= birimler.Count)
                {
                    turIcindeOynananSayisi = 0;
                    TurSayisi++;
                }
                deneme++;
            }
            while (!birimler[aktifSiraIndeksi].HayattaMi && deneme <= birimler.Count);

            AktifBirim.TurBasiSifirla();
        }

        private bool ZaferKontrolEt()
        {
            bool maviCanli = birimler.Any(b => b.Takim == Takim.Mavi && b.HayattaMi);
            bool kirmiziCanli = birimler.Any(b => b.Takim == Takim.Kirmizi && b.HayattaMi);

            if (!maviCanli && !kirmiziCanli)
            {
                Kazanan = Takim.Mavi;
                GunlugeEkle("🏁 İki takım da düştü! Maç sona erdi.");
                return true;
            }

            if (!kirmiziCanli)
            {
                Kazanan = Takim.Mavi;
                GunlugeEkle($"🏆 ZAFER! Mavi Takım {TurSayisi}. turda kazandı!");
                return true;
            }

            if (!maviCanli)
            {
                Kazanan = Takim.Kirmizi;
                GunlugeEkle($"🏆 Kırmızı Takım {TurSayisi}. turda kazandı!");
                return true;
            }

            return false;
        }

        private void GunlugeEkle(string mesaj)
        {
            gunluk.Add($"[T{TurSayisi}] {mesaj}");
        }

        private static EylemSonucu Basarisiz(string mesaj)
        {
            return new EylemSonucu(false, mesaj, new List<GoruntulemeEfekti>());
        }
    }
}
