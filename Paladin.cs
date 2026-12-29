using System;
using System.Drawing;

namespace SavasciOyunu
{
    public class Paladin : Karakter
    {
        public override string OzelYetenekAdi => "Kutsal Çekiç";
        public override string OzelYetenekAciklama => "Hasar verir, 25 HP iyileştirir ve sersemletebilir.";
        public override int OzelYetenekManaBedeli => 35;
        public override string UltiAdi => "CENNETİN YARGISI";

        public Paladin(string ad)
            : base(ad, "Paladin", maksimumCan: 165, maksimumMana: 80, temelGuc: 20, zirh: 6, temaRengi: Color.Goldenrod)
        {
        }

        public override int Saldir(Karakter hedef, double komboCarpani = 1.0)
        {
            SonSaldiriKritikMi = Rastgele.Next(0, 100) < (15 + KritikSansBonusu);
            int hasar = TemelGuc + Rastgele.Next(0, 8);
            if (SonSaldiriKritikMi) hasar = (int)(hasar * 1.5);

            ManaYenile(14);
            OfkeEkle(20);
            int net = hedef.HasarAl(HasarDuzenle(hasar, hedef, komboCarpani));
            if (net > 0 && CanCalmaBonusu > 0) CanEkle(CanCalmaBonusu);
            return net;
        }

        public override int OzelYetenek(Karakter hedef, double komboCarpani = 1.0)
        {
            if (!ManaHarca(OzelYetenekManaBedeli)) return Saldir(hedef, komboCarpani);

            SonSaldiriKritikMi = true;
            OfkeEkle(25);
            int hasar = TemelGuc + 14 + Rastgele.Next(0, 8);
            CanEkle(25 + CanCalmaBonusu);

            if (Rastgele.Next(0, 100) < 60)
            {
                hedef.SersemletmeUygula(1);
            }

            return hedef.HasarAl(HasarDuzenle(hasar, hedef, komboCarpani));
        }

        public override int UltiKullan(Karakter hedef)
        {
            Ofke = 0;
            SonSaldiriKritikMi = true;
            CanEkle(45);
            hedef.SersemletmeUygula(1);
            int hasar = (int)(TemelGuc * 2.5) + 15;
            return hedef.HasarAl(HasarDuzenle(hasar, hedef), zirhDelici: true);
        }
    }
}
