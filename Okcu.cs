using System;
using System.Drawing;

namespace SavasciOyunu
{
    public class Okcu : Karakter
    {
        public override string OzelYetenekAdi => "Zehirli Ok";
        public override string OzelYetenekAciklama => "Çift ok atar ve hedefi 3 tur zehirler.";
        public override int OzelYetenekManaBedeli => 35;
        public override string UltiAdi => "OK FIRTINASI";

        public Okcu(string ad)
            : base(ad, "Okçu", maksimumCan: 120, maksimumMana: 75, temelGuc: 20, zirh: 2, temaRengi: Color.ForestGreen)
        {
        }

        public override int Saldir(Karakter hedef, double komboCarpani = 1.0)
        {
            int hasar = TemelGuc + Rastgele.Next(0, 8);
            SonSaldiriKritikMi = Rastgele.Next(0, 100) < (30 + KritikSansBonusu);
            if (SonSaldiriKritikMi) hasar *= 2;

            ManaYenile(15);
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
            int ok1 = TemelGuc + Rastgele.Next(3, 9);
            int ok2 = TemelGuc + Rastgele.Next(3, 9);
            hedef.ZehirUygula(3);
            if (CanCalmaBonusu > 0) CanEkle(CanCalmaBonusu);
            return hedef.HasarAl(HasarDuzenle(ok1 + ok2, hedef, komboCarpani));
        }

        public override int UltiKullan(Karakter hedef)
        {
            Ofke = 0;
            SonSaldiriKritikMi = true;
            hedef.ZehirUygula(3);
            int toplam = (TemelGuc * 3) + Rastgele.Next(15, 28);
            return hedef.HasarAl(HasarDuzenle(toplam, hedef));
        }
    }
}
