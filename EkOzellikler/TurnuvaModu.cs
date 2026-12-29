using System.Collections.Generic;

namespace SavasciOyunu.EkOzellikler
{
    /// <summary>
    /// Oyuncunun sırayla birden fazla rakiple savaştığı 3 turlu mini turnuva yöneticisi.
    /// </summary>
    public class TurnuvaModu
    {
        private readonly List<Karakter> _rakipler = new();
        public int MevcutTurIndex { get; private set; }
        public int ToplamTur => _rakipler.Count;
        public bool TurnuvaBittiMi => MevcutTurIndex >= _rakipler.Count;

        public Karakter? MevcutRakip => TurnuvaBittiMi ? null : _rakipler[MevcutTurIndex];

        public void Baslat()
        {
            _rakipler.Clear();
            _rakipler.Add(new Savasci("Rakip Şövalye"));
            _rakipler.Add(new Buyucu("Rakip Büyücü"));
            _rakipler.Add(new Suikastci("Gölge Suikastçı"));
            MevcutTurIndex = 0;
        }

        public bool SonrakiTuraGec()
        {
            MevcutTurIndex++;
            return !TurnuvaBittiMi;
        }
    }
}
