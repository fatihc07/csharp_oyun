using System;
using System.Drawing;

namespace SavasciOyunu
{
    /// <summary>
    /// NEKROMANSER (Yeni 6. Sınıf — Diablo / Darkest Dungeon esintili):
    /// Can çalma ve rakibi Lanetleyerek (hasarını %25 düşürerek) zayıflatma uzmanı.
    /// </summary>
    public class Nekromanser : Karakter
    {
        public override string OzelYetenekAdi => "Ruh Sömürüsü";
        public override string OzelYetenekAciklama => "Hasarın %50'si kadar can çalar ve rakibi 2 tur lanetler.";
        public override int OzelYetenekManaBedeli => 35;
        public override string UltiAdi => "KARANLIK KIYAMET";

        public Nekromanser(string ad)
            : base(ad, "Nekromanser", maksimumCan: 115, maksimumMana: 95, temelGuc: 24, zirh: 2, temaRengi: Color.DarkMagenta)
        {
        }

        public override int Saldir(Karakter hedef, double komboCarpani = 1.0)
        {
            SonSaldiriKritikMi = Rastgele.Next(0, 100) < (20 + KritikSansBonusu);
            int hasar = TemelGuc + Rastgele.Next(0, 9);
            if (SonSaldiriKritikMi) hasar = (int)(hasar * 1.5);

            ManaYenile(16);
            OfkeEkle(20);
            int net = hedef.HasarAl(HasarDuzenle(hasar, hedef, komboCarpani));
            if (net > 0) CanEkle(4 + CanCalmaBonusu); // Pasif küçük can çalma
            return net;
        }

        public override int OzelYetenek(Karakter hedef, double komboCarpani = 1.0)
        {
            if (!ManaHarca(OzelYetenekManaBedeli)) return Saldir(hedef, komboCarpani);

            SonSaldiriKritikMi = true;
            OfkeEkle(25);
            int hasar = TemelGuc + 18 + Rastgele.Next(0, 10);
            hedef.LanetUygula(2);
            int net = hedef.HasarAl(HasarDuzenle(hasar, hedef, komboCarpani), zirhDelici: true);
            CanEkle((net / 2) + CanCalmaBonusu);
            return net;
        }

        public override int UltiKullan(Karakter hedef)
        {
            Ofke = 0;
            SonSaldiriKritikMi = true;
            hedef.LanetUygula(3);
            hedef.ZehirUygula(2);
            int hasar = (int)(TemelGuc * 2.6) + 12;
            int net = hedef.HasarAl(HasarDuzenle(hasar, hedef), zirhDelici: true);
            CanEkle(net / 2);
            return net;
        }
    }
}
