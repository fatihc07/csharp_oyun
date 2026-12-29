using System;
using System.Drawing;

namespace SavasciOyunu
{
    /// <summary>
    /// Tüm karakter sınıflarının (Savaşçı, Büyücü, Okçu, Suikastçı, Paladin, Nekromanser) miras alacağı ANA SINIF.
    /// Kapsülleme, Kalıtım ve Polimorfizm prensiplerini barındırır.
    /// </summary>
    public abstract class Karakter
    {
        public string Ad { get; protected set; }
        public string SinifAdi { get; protected set; }
        public int Seviye { get; protected set; } = 1;
        public int Deneyim { get; protected set; } = 0;
        public int SonrakiSeviyeXP => Seviye * 100;

        public int Can { get; protected set; }
        public int MaksimumCan { get; protected set; }
        public int Mana { get; protected set; }
        public int MaksimumMana { get; protected set; }
        public int Ofke { get; protected set; } = 0; // 0..100 arası Ulti barı
        public int TemelGuc { get; protected set; }
        public int Zirh { get; protected set; }

        public int CanIksiriSayisi { get; set; }
        public int ManaIksiriSayisi { get; set; }

        // Pasif Yadigar (Roguelike Relic) Bonusları
        public int CanCalmaBonusu { get; set; } = 0;
        public int KritikSansBonusu { get; set; } = 0;
        public int TurBasiManaBonusu { get; set; } = 0;
        public int DikenliZirhHasari { get; set; } = 0;
        public double AltinCarpani { get; set; } = 1.0;

        public bool SavunmaModundaMi { get; protected set; }
        public bool SonSaldiriKritikMi { get; protected set; }
        public bool BossMu { get; set; } = false;

        // Durum Etkileri (Status Effects)
        public int YanmaTuru { get; protected set; } = 0;
        public int ZehirTuru { get; protected set; } = 0;
        public int SersemletmeTuru { get; protected set; } = 0;
        public int LanetTuru { get; protected set; } = 0; // Rakibin hasarını %25 düşürür

        public Color TemaRengi { get; protected set; }

        public abstract string OzelYetenekAdi { get; }
        public abstract string OzelYetenekAciklama { get; }
        public abstract int OzelYetenekManaBedeli { get; }
        public abstract string UltiAdi { get; }

        protected static readonly Random Rastgele = new Random();

        public bool HayattaMi => Can > 0;
        public bool OzelYetenekKullanabilirMi => Mana >= OzelYetenekManaBedeli;
        public bool UltiHazirMi => Ofke >= 100;
        public bool SersemlemisMi => SersemletmeTuru > 0;

        protected Karakter(string ad, string sinifAdi, int maksimumCan, int maksimumMana, int temelGuc, int zirh, Color temaRengi)
        {
            Ad = ad;
            SinifAdi = sinifAdi;
            MaksimumCan = maksimumCan;
            Can = maksimumCan;
            MaksimumMana = maksimumMana;
            Mana = maksimumMana / 2;
            TemelGuc = temelGuc;
            Zirh = zirh;
            TemaRengi = temaRengi;
            CanIksiriSayisi = 2;
            ManaIksiriSayisi = 1;
        }

        /// <summary>
        /// Sınıf avantaj sistemi (Pokémon / Fire Emblem tarzı): Avantajlı eşleşmede +%15 hasar.
        /// </summary>
        public static double SinifAvantajCarpani(string saldiranSinif, string hedefSinif)
        {
            return (saldiranSinif, hedefSinif) switch
            {
                ("Savaşçı", "Suikastçı") => 1.15,
                ("Suikastçı", "Büyücü") => 1.15,
                ("Büyücü", "Paladin") => 1.15,
                ("Paladin", "Nekromanser") => 1.15,
                ("Nekromanser", "Okçu") => 1.15,
                ("Okçu", "Savaşçı") => 1.15,
                _ => 1.0
            };
        }

        public void ZorlukVeDalgaUygula(double canCarpani, double gucCarpani, bool bossMu = false)
        {
            BossMu = bossMu;
            MaksimumCan = Math.Max(50, (int)Math.Round(MaksimumCan * canCarpani));
            Can = MaksimumCan;
            TemelGuc = Math.Max(8, (int)Math.Round(TemelGuc * gucCarpani));
            if (bossMu)
            {
                Zirh += 3;
                CanIksiriSayisi = 2;
            }
        }

        public bool DeneyimKazan(int xp)
        {
            Deneyim += xp;
            bool seviyeAtladi = false;
            while (Deneyim >= SonrakiSeviyeXP)
            {
                Deneyim -= SonrakiSeviyeXP;
                Seviye++;
                MaksimumCan += 18;
                Can = MaksimumCan;
                MaksimumMana += 10;
                Mana = MaksimumMana;
                TemelGuc += 4;
                Zirh += 1;
                seviyeAtladi = true;
            }
            return seviyeAtladi;
        }

        public void SilahGelistir(int ekGuc) => TemelGuc += ekGuc;

        public void ZirhGelistir(int ekCan, int ekZirh)
        {
            MaksimumCan += ekCan;
            Can = Math.Min(MaksimumCan, Can + ekCan);
            Zirh += ekZirh;
        }

        public void CanEkle(int miktar)
        {
            if (miktar <= 0 || !HayattaMi) return;
            Can = Math.Min(MaksimumCan, Can + miktar);
        }

        public void OfkeEkle(int miktar)
        {
            Ofke = Math.Min(100, Math.Max(0, Ofke + miktar));
        }

        protected int HasarDuzenle(int hamHasar, Karakter hedef, double komboCarpani = 1.0)
        {
            double sonuc = hamHasar * SinifAvantajCarpani(this.SinifAdi, hedef.SinifAdi) * komboCarpani;
            if (LanetTuru > 0) sonuc *= 0.75;
            return Math.Max(1, (int)Math.Round(sonuc));
        }

        public abstract int Saldir(Karakter hedef, double komboCarpani = 1.0);
        public abstract int OzelYetenek(Karakter hedef, double komboCarpani = 1.0);
        public abstract int UltiKullan(Karakter hedef);

        public void SavunmayaGec()
        {
            SavunmaModundaMi = true;
            ManaYenile(22);
            OfkeEkle(15);
        }

        public int CanIksiriIc()
        {
            if (CanIksiriSayisi <= 0 || !HayattaMi) return 0;
            CanIksiriSayisi--;
            int onceki = Can;
            Can = Math.Min(MaksimumCan, Can + 45);
            return Can - onceki;
        }

        public int ManaIksiriIc()
        {
            if (ManaIksiriSayisi <= 0 || !HayattaMi) return 0;
            ManaIksiriSayisi--;
            int onceki = Mana;
            Mana = Math.Min(MaksimumMana, Mana + 45);
            return Mana - onceki;
        }

        public void YanmaUygula(int tur) => YanmaTuru = Math.Max(YanmaTuru, tur);
        public void ZehirUygula(int tur) => ZehirTuru = Math.Max(ZehirTuru, tur);
        public void SersemletmeUygula(int tur) => SersemletmeTuru = Math.Max(SersemletmeTuru, tur);
        public void LanetUygula(int tur) => LanetTuru = Math.Max(LanetTuru, tur);

        public (int toplamHasar, string ozet) DurumEtkileriniIsle()
        {
            int toplam = 0;
            string ozet = "";

            if (TurBasiManaBonusu > 0)
            {
                ManaYenile(TurBasiManaBonusu);
            }

            if (YanmaTuru > 0)
            {
                int hasar = 8;
                Can = Math.Max(0, Can - hasar);
                YanmaTuru--;
                toplam += hasar;
                ozet += $"🔥Yanma(-{hasar}) ";
            }

            if (ZehirTuru > 0 && HayattaMi)
            {
                int hasar = 7;
                Can = Math.Max(0, Can - hasar);
                ZehirTuru--;
                toplam += hasar;
                ozet += $"☠Zehir(-{hasar}) ";
            }

            if (LanetTuru > 0)
            {
                LanetTuru--;
            }

            return (toplam, ozet.Trim());
        }

        public bool SersemletmeTuket()
        {
            if (SersemletmeTuru > 0)
            {
                SersemletmeTuru--;
                return true;
            }
            return false;
        }

        public virtual int HasarAl(int miktar, bool zirhDelici = false)
        {
            if (miktar <= 0) return 0;

            int azaltilmis = zirhDelici ? miktar : Math.Max(1, miktar - Zirh);
            if (SavunmaModundaMi)
            {
                azaltilmis = (int)Math.Ceiling(azaltilmis * 0.5);
                SavunmaModundaMi = false;
            }

            Can -= azaltilmis;
            if (Can < 0) Can = 0;

            OfkeEkle(18); // Hasar aldıkça Öfke dolar
            return azaltilmis;
        }

        public void ManaYenile(int miktar) => Mana = Math.Min(MaksimumMana, Mana + miktar);

        protected bool ManaHarca(int miktar)
        {
            if (Mana < miktar) return false;
            Mana -= miktar;
            return true;
        }

        public void SavasIcinHazirla()
        {
            Can = MaksimumCan;
            Mana = Math.Max(Mana, MaksimumMana / 2);
            SavunmaModundaMi = false;
            YanmaTuru = 0;
            ZehirTuru = 0;
            SersemletmeTuru = 0;
            LanetTuru = 0;
        }
    }
}
