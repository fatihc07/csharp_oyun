using System;

namespace KarakterHavuzu.Oyun
{
    /// <summary>
    /// 5 satır x 7 sütunluk taktiksel savaş haritası modelidir.
    /// </summary>
    public class Harita
    {
        public const int SatirSayisi = 5;
        public const int SutunSayisi = 7;

        private readonly AraziTuru[,] kareler;

        public string Ad { get; }
        public string Aciklama { get; }

        public Harita(string ad, string aciklama, AraziTuru[,] kareler)
        {
            if (kareler.GetLength(0) != SatirSayisi || kareler.GetLength(1) != SutunSayisi)
                throw new ArgumentException($"Harita boyutu {SatirSayisi}x{SutunSayisi} olmalıdır.");

            Ad = ad;
            Aciklama = aciklama;
            this.kareler = (AraziTuru[,])kareler.Clone();
        }

        public bool SinirIcindeMi(Konum konum)
        {
            return konum.Satir >= 0 && konum.Satir < SatirSayisi &&
                   konum.Sutun >= 0 && konum.Sutun < SutunSayisi;
        }

        public AraziTuru Arazisi(Konum konum)
        {
            if (!SinirIcindeMi(konum))
                return AraziTuru.Kaya;

            return kareler[konum.Satir, konum.Sutun];
        }

        public bool GecilebilirMi(Konum konum)
        {
            return SinirIcindeMi(konum) && AraziBilgisi.GecilebilirMi(kareler[konum.Satir, konum.Sutun]);
        }
    }
}
