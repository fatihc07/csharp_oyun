using System;
using System.Drawing;

namespace SavasciOyunu
{
    public class Suikastci : Karakter
    {
        public override string OzelYetenekAdi => "Gölge Hançeri";
        public override string OzelYetenekAciklama => "Zırhı delerek yüksek kritik hasar verir.";
        public override int OzelYetenekManaBedeli => 35;
        public override string UltiAdi => "ÖLÜM GÖLGESİ";

        public Suikastci(string ad)
            : base(ad, "Suikastçı", maksimumCan: 110, maksimumMana: 75, temelGuc: 22, zirh: 2, temaRengi: Color.Teal)
        {
        }

        public override int Saldir(Karakter hedef, double komboCarpani = 1.0)
        {
            int hasar = TemelGuc + Rastgele.Next(0, 8);
            SonSaldiriKritikMi = Rastgele.Next(0, 100) < (40 + KritikSansBonusu);
            if (SonSaldiriKritikMi) hasar = (int)(hasar * 1.8);

            ManaYenile(15);
            OfkeEkle(22);
            int net = hedef.HasarAl(HasarDuzenle(hasar, hedef, komboCarpani));
            if (net > 0 && CanCalmaBonusu > 0) CanEkle(CanCalmaBonusu);
            return net;
        }

        public override int OzelYetenek(Karakter hedef, double komboCarpani = 1.0)
        {
            if (!ManaHarca(OzelYetenekManaBedeli)) return Saldir(hedef, komboCarpani);

            SonSaldiriKritikMi = true;
            OfkeEkle(25);
            int hasar = (int)(TemelGuc * 2.1) + Rastgele.Next(5, 12);
            if (CanCalmaBonusu > 0) CanEkle(CanCalmaBonusu);
            return hedef.HasarAl(HasarDuzenle(hasar, hedef, komboCarpani), zirhDelici: true);
        }

        public override int UltiKullan(Karakter hedef)
        {
            Ofke = 0;
            SonSaldiriKritikMi = true;
            int hasar = (int)(TemelGuc * 3.1) + 10;
            return hedef.HasarAl(HasarDuzenle(hasar, hedef), zirhDelici: true);
        }

        public override int HasarAl(int miktar, bool zirhDelici = false)
        {
            if (Rastgele.Next(0, 100) < 20)
            {
                OfkeEkle(12);
                return 0; // Dodge
            }
            return base.HasarAl(miktar, zirhDelici);
        }
    }
}
