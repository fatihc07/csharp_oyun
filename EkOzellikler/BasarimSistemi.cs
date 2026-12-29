using System;
using System.Collections.Generic;

namespace SavasciOyunu.EkOzellikler
{
    /// <summary>
    /// Oyun içi başarımları (Achievements) takip eden eklenti sınıfı.
    /// </summary>
    public class BasarimSistemi
    {
        private readonly HashSet<string> _acilanBasarimlar = new();

        public IReadOnlyCollection<string> AcilanBasarimlar => _acilanBasarimlar;

        public event Action<string>? BasarimAcildi;

        public void KontrolEt(string kod, bool kosul)
        {
            if (kosul && _acilanBasarimlar.Add(kod))
            {
                BasarimAcildi?.Invoke(kod);
            }
        }

        public void Sifirla()
        {
            _acilanBasarimlar.Clear();
        }

        public static string AciklamaGetir(string kod) => kod switch
        {
            "ILK_SALDIRI" => "İlk Hamle: İlk saldırını yaptın!",
            "KRITIK_USTA" => "Kritik Usta: Tek vuruşta 40+ hasar verdin!",
            "IKSIR_KULLANDIN" => "Simyacı: Savaşta iksir kullandın!",
            "ILK_ZAFER" => "İlk Zafer: Bir rakibi mağlup ettin!",
            "TURNUVA_SAMPIYONU" => "Turnuva Şampiyonu: Tüm turları kazandın!",
            _ => kod
        };
    }
}
