using System;
using System.Drawing;

namespace SavasciOyunu
{
    public class Savasci : Karakter
    {
        public override string OzelYetenekAdi => "Öfke Darbesi";
        public override string OzelYetenekAciklama => "Yüksek hasar vurur ve 18 HP yeniler.";
        public override int OzelYetenekManaBedeli => 30;
        public override string UltiAdi => "TİTAN KIYIMI";

        public Savasci(string ad)
            : base(ad, "Savaşçı", maksimumCan: 155, maksimumMana: 60, temelGuc: 23, zirh: 4, temaRengi: Color.Crimson)
        {
        }

        public override int Saldir(Karakter hedef, double komboCarpani = 1.0)
        {
            SonSaldiriKritikMi = Rastgele.Next(0, 100) < (15 + KritikSansBonusu);
            int hasar = TemelGuc + Rastgele.Next(0, 9);
            if (SonSaldiriKritikMi) hasar = (int)(hasar * 1.5);

            ManaYenile(12);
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
            int hasar = TemelGuc + 18 + Rastgele.Next(0, 10);
            CanEkle(18 + CanCalmaBonusu);
            return hedef.HasarAl(HasarDuzenle(hasar, hedef, komboCarpani));
        }

        public override int UltiKullan(Karakter hedef)
        {
            Ofke = 0;
            SonSaldiriKritikMi = true;
            CanEkle(30);
            int hasar = (int)(TemelGuc * 2.8) + 15;
            return hedef.HasarAl(HasarDuzenle(hasar, hedef), zirhDelici: true);
        }
    }
}
