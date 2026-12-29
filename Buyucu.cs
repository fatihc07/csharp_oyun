using System;
using System.Drawing;

namespace SavasciOyunu
{
    public class Buyucu : Karakter
    {
        public override string OzelYetenekAdi => "Meteor Yağmuru";
        public override string OzelYetenekAciklama => "Yıkıcı ateş hasarı verir ve hedefi 2 tur yakar.";
        public override int OzelYetenekManaBedeli => 40;
        public override string UltiAdi => "SÜPERNOVA";

        public Buyucu(string ad)
            : base(ad, "Büyücü", maksimumCan: 105, maksimumMana: 100, temelGuc: 28, zirh: 1, temaRengi: Color.MediumPurple)
        {
        }

        public override int Saldir(Karakter hedef, double komboCarpani = 1.0)
        {
            SonSaldiriKritikMi = Rastgele.Next(0, 100) < (20 + KritikSansBonusu);
            int hasar = TemelGuc + Rastgele.Next(0, 11);
            if (SonSaldiriKritikMi) hasar = (int)(hasar * 1.5);

            ManaYenile(18);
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
            int hasar = TemelGuc + 24 + Rastgele.Next(0, 12);
            hedef.YanmaUygula(2);
            if (CanCalmaBonusu > 0) CanEkle(CanCalmaBonusu);
            return hedef.HasarAl(HasarDuzenle(hasar, hedef, komboCarpani), zirhDelici: true);
        }

        public override int UltiKullan(Karakter hedef)
        {
            Ofke = 0;
            SonSaldiriKritikMi = true;
            hedef.YanmaUygula(3);
            int hasar = (int)(TemelGuc * 3.0) + 12;
            return hedef.HasarAl(HasarDuzenle(hasar, hedef), zirhDelici: true);
        }
    }
}
