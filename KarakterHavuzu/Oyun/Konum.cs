using System;

namespace KarakterHavuzu.Oyun
{
    /// <summary>
    /// 2D taktiksel ızgara üzerinde bir karenin satır ve sütun koordinatını temsil eder.
    /// </summary>
    public readonly record struct Konum(int Satir, int Sutun)
    {
        /// <summary>Ortogonal (yukarı, aşağı, sol, sağ) dört ana yön.</summary>
        public static readonly (int DSatir, int DSutun)[] Yonler =
        {
            (-1, 0),
            (1, 0),
            (0, -1),
            (0, 1)
        };

        /// <summary>İki kare arasındaki Manhattan (yatay + dikey) mesafeyi hesaplar.</summary>
        public int ManhattanMesafe(Konum diger)
        {
            return Math.Abs(Satir - diger.Satir) + Math.Abs(Sutun - diger.Sutun);
        }

        /// <summary>Belirtilen yön vektörünü ekleyerek komşu konumu üretir.</summary>
        public Konum Ekle(int dSatir, int dSutun) => new(Satir + dSatir, Sutun + dSutun);

        public override string ToString() => $"({Satir},{Sutun})";
    }
}
