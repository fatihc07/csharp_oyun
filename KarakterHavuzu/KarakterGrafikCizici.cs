using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;

namespace KarakterHavuzu
{
    /// <summary>
    /// Her karakter sınıfını Avalonia Canvas üzerine vektörel şekillerle çizen yardımcı sınıf.
    /// Harici resim dosyası gerektirmez; Mac ve Windows'ta her çözünürlükte net görünür.
    /// </summary>
    public static class KarakterGrafikCizici
    {
        /// <summary>
        /// Verilen Canvas'ı temizler ve karakterin sınıfına özel vektör çizimini oluşturur.
        /// Canvas boyutu 140x140 olarak tasarlanmıştır (Viewbox içinde otomatik ölçeklenir).
        /// </summary>
        /// <param name="canvas">Çizim yapılacak Avalonia Canvas</param>
        /// <param name="karakter">Çizilecek karakter nesnesi</param>
        /// <param name="solaBaksin">True ise karakter sola (rakip yönüne) çevrilir</param>
        /// <param name="hayattaMi">False ise karakter yenilmiş (soluk) çizilir</param>
        public static void Ciz(Canvas canvas, Karakter karakter, bool solaBaksin = false, bool hayattaMi = true)
        {
            canvas.Children.Clear();
            canvas.Opacity = hayattaMi ? 1.0 : 0.35;

            // Rakip karakteri yatayda aynalayarak oyuncuya bakmasını sağla
            canvas.RenderTransformOrigin = RelativePoint.Center;
            canvas.RenderTransform = solaBaksin ? new ScaleTransform(-1, 1) : new ScaleTransform(1, 1);

            IBrush anaRenk = hayattaMi ? Brush.Parse(karakter.RenkKodu) : Brushes.SlateGray;
            IBrush koyuGovde = Brush.Parse("#1F2538");
            IBrush tenRengi = Brush.Parse("#F5CBA7");
            IBrush altin = Brush.Parse("#F5B942");
            IBrush celik = Brush.Parse("#CBD5E1");
            IBrush koyuCelik = Brush.Parse("#64748B");

            // 1. Arka plan sınıf aurası (parıltı halkası)
            canvas.Children.Add(DaireOlustur(14, 14, 112, 112, anaRenk, opacity: 0.14));
            canvas.Children.Add(DaireOlustur(26, 26, 88, 88, anaRenk, opacity: 0.18));

            // 2. Zemin gölgesi
            canvas.Children.Add(DaireOlustur(34, 116, 72, 14, Brushes.Black, opacity: 0.35));

            // 3. Pelerin / Arka katman (sınıfa göre)
            if (karakter is Savasci or Buyucu or Cadi or Suikastci)
            {
                canvas.Children.Add(CokgenOlustur(new[]
                {
                    new Point(50, 62),
                    new Point(90, 62),
                    new Point(98, 115),
                    new Point(42, 115)
                }, anaRenk, opacity: 0.55));
            }

            // 4. Bacaklar
            canvas.Children.Add(KutuOlustur(54, 96, 12, 24, koyuGovde, 4));
            canvas.Children.Add(KutuOlustur(74, 96, 12, 24, koyuGovde, 4));

            // 5. Gövde (Tank daha geniş zırhlı gövdeye sahiptir)
            double govdeX = karakter is Tank ? 42 : 48;
            double govdeGenislik = karakter is Tank ? 56 : 44;
            canvas.Children.Add(KutuOlustur(govdeX, 58, govdeGenislik, 44, anaRenk, 10));

            // Gövde içi zırh / kemer detayı
            canvas.Children.Add(KutuOlustur(govdeX + 6, 66, govdeGenislik - 12, 16, Brushes.White, 5, opacity: 0.18));
            canvas.Children.Add(KutuOlustur(govdeX, 86, govdeGenislik, 7, koyuGovde, 2));
            canvas.Children.Add(KutuOlustur(65, 85, 10, 9, altin, 2)); // Kemer tokası

            // 6. Kafa
            canvas.Children.Add(DaireOlustur(53, 25, 34, 34, tenRengi));

            // Gözler (karakter sağa bakar)
            canvas.Children.Add(DaireOlustur(65, 39, 4, 5, Brushes.Black));
            canvas.Children.Add(DaireOlustur(76, 39, 4, 5, Brushes.Black));

            // 7. Sınıfa Özel Başlık, Silah ve Efektler (Polimorfik görsel ayrım)
            switch (karakter)
            {
                case Savasci:
                    SavasciDetayCiz(canvas, anaRenk, celik, altin);
                    break;
                case Buyucu:
                    BuyucuDetayCiz(canvas, anaRenk, altin);
                    break;
                case Okcu:
                    OkcuDetayCiz(canvas, anaRenk, altin);
                    break;
                case Suikastci:
                    SuikastciDetayCiz(canvas, anaRenk, celik);
                    break;
                case Sifaci:
                    SifaciDetayCiz(canvas, anaRenk, altin);
                    break;
                case Tank:
                    TankDetayCiz(canvas, anaRenk, celik, koyuCelik, altin);
                    break;
                case Cadi:
                    CadiDetayCiz(canvas, anaRenk, altin);
                    break;
            }
        }

        private static void SavasciDetayCiz(Canvas c, IBrush anaRenk, IBrush celik, IBrush altin)
        {
            // Şövalye miğferi, üst kırmızı sorguç ve altın siperlik
            c.Children.Add(CokgenOlustur(new[]
            {
                new Point(66, 8), new Point(78, 13), new Point(75, 22), new Point(63, 20)
            }, anaRenk));
            c.Children.Add(KutuOlustur(51, 20, 38, 16, celik, 9));
            c.Children.Add(KutuOlustur(50, 32, 40, 4, altin, 2)); // Altın alın bandı
            c.Children.Add(KutuOlustur(68, 22, 4, 20, altin, 1)); // Miğfer burun koruması

            // Sağ elde parlayan büyük kılıç
            c.Children.Add(CokgenOlustur(new[]
            {
                new Point(108, 18), new Point(115, 22), new Point(100, 76), new Point(93, 73)
            }, celik));
            c.Children.Add(KutuOlustur(86, 70, 22, 6, altin, 2)); // Kabza koruyucu
            c.Children.Add(KutuOlustur(93, 75, 7, 14, Brush.Parse("#7F4F24"), 2)); // Kabza

            // Sol tarafta yuvarlak kalkan
            c.Children.Add(DaireOlustur(24, 62, 26, 32, celik));
            c.Children.Add(DaireOlustur(29, 67, 16, 22, anaRenk));
            c.Children.Add(DaireOlustur(34, 75, 6, 6, altin));
        }

        private static void BuyucuDetayCiz(Canvas c, IBrush anaRenk, IBrush altin)
        {
            // Sivri büyücü şapkası
            c.Children.Add(CokgenOlustur(new[]
            {
                new Point(42, 32), new Point(98, 32), new Point(70, 4)
            }, Brush.Parse("#5B2C6F")));
            c.Children.Add(KutuOlustur(40, 29, 60, 6, altin, 3));

            // Sağ elde büyü asası ve parlayan ateş küresi
            c.Children.Add(KutuOlustur(101, 36, 6, 76, Brush.Parse("#8D5524"), 3));
            c.Children.Add(DaireOlustur(91, 18, 26, 26, Brush.Parse("#FF6B35"), opacity: 0.35));
            c.Children.Add(DaireOlustur(96, 23, 16, 16, Brush.Parse("#FF9F1C")));
            c.Children.Add(DaireOlustur(100, 27, 8, 8, Brushes.Yellow));

            // Sol elde küçük büyü kıvılcımı
            c.Children.Add(DaireOlustur(24, 62, 16, 16, anaRenk, opacity: 0.45));
            c.Children.Add(DaireOlustur(28, 66, 8, 8, Brushes.Cyan));
        }

        private static void OkcuDetayCiz(Canvas c, IBrush anaRenk, IBrush altin)
        {
            // Orman kapüşonu ve tüy
            c.Children.Add(CokgenOlustur(new[]
            {
                new Point(47, 36), new Point(54, 18), new Point(88, 22), new Point(88, 35)
            }, Brush.Parse("#1E8449")));
            c.Children.Add(CokgenOlustur(new[]
            {
                new Point(54, 22), new Point(42, 10), new Point(62, 18)
            }, altin)); // Şapka tüyü

            // Kavisli ahşap yay (sağ tarafta)
            var yay = new Path
            {
                Data = Geometry.Parse("M 96,34 Q 124,70 96,106"),
                Stroke = Brush.Parse("#D4A373"),
                StrokeThickness = 5,
                StrokeLineCap = PenLineCap.Round
            };
            c.Children.Add(yay);

            // Yay ipi
            c.Children.Add(new Line
            {
                StartPoint = new Point(96, 36),
                EndPoint = new Point(96, 104),
                Stroke = Brushes.LightGray,
                StrokeThickness = 1.5
            });

            // Gerilmiş ok
            c.Children.Add(new Line
            {
                StartPoint = new Point(86, 70),
                EndPoint = new Point(124, 70),
                Stroke = altin,
                StrokeThickness = 3
            });
            c.Children.Add(CokgenOlustur(new[]
            {
                new Point(128, 70), new Point(118, 64), new Point(118, 76)
            }, anaRenk));
        }

        private static void SuikastciDetayCiz(Canvas c, IBrush anaRenk, IBrush celik)
        {
            // Gölge kapüşonu ve yüz maskesi
            c.Children.Add(CokgenOlustur(new[]
            {
                new Point(48, 38), new Point(54, 17), new Point(86, 19), new Point(90, 38)
            }, Brush.Parse("#16212E")));
            c.Children.Add(KutuOlustur(54, 44, 32, 13, Brush.Parse("#16212E"), 4)); // Yüz maskesi
            c.Children.Add(KutuOlustur(46, 56, 48, 8, anaRenk, 4)); // Dalgalanan atkı

            // Sağ ve sol ellerde ikiz gölge hançeri
            c.Children.Add(CokgenOlustur(new[]
            {
                new Point(94, 72), new Point(122, 52), new Point(108, 78)
            }, celik));
            c.Children.Add(CokgenOlustur(new[]
            {
                new Point(46, 74), new Point(18, 56), new Point(32, 82)
            }, celik));

            // Parlayan göz efekti
            c.Children.Add(DaireOlustur(65, 39, 4, 4, anaRenk));
            c.Children.Add(DaireOlustur(76, 39, 4, 4, anaRenk));
        }

        private static void SifaciDetayCiz(Canvas c, IBrush anaRenk, IBrush altin)
        {
            // Başın üstünde parlayan altın ışık halesi
            var hale = new Ellipse
            {
                Width = 38,
                Height = 10,
                Stroke = altin,
                StrokeThickness = 3
            };
            Canvas.SetLeft(hale, 51);
            Canvas.SetTop(hale, 10);
            c.Children.Add(hale);

            // Beyaz-altın pelerin yakası
            c.Children.Add(KutuOlustur(50, 56, 40, 10, Brushes.White, 5, opacity: 0.85));

            // Sağ elde kutsal şifa asası ve ışık artısı
            c.Children.Add(KutuOlustur(100, 34, 6, 78, altin, 3));
            c.Children.Add(DaireOlustur(90, 18, 26, 26, altin, opacity: 0.30));
            c.Children.Add(KutuOlustur(100, 22, 6, 18, Brushes.White, 2));
            c.Children.Add(KutuOlustur(94, 28, 18, 6, Brushes.White, 2));

            // Sol elde şifa parıltısı
            c.Children.Add(DaireOlustur(24, 62, 16, 16, Brush.Parse("#2ECC71"), opacity: 0.45));
            c.Children.Add(KutuOlustur(30, 65, 4, 10, Brushes.White, 1));
            c.Children.Add(KutuOlustur(27, 68, 10, 4, Brushes.White, 1));
        }

        private static void TankDetayCiz(Canvas c, IBrush anaRenk, IBrush celik, IBrush koyuCelik, IBrush altin)
        {
            // Kalın çelik omuzluklar
            c.Children.Add(DaireOlustur(32, 54, 22, 22, celik));
            c.Children.Add(DaireOlustur(86, 54, 22, 22, celik));

            // Kapalı ağır şövalye miğferi
            c.Children.Add(KutuOlustur(50, 20, 40, 38, celik, 10));
            c.Children.Add(KutuOlustur(58, 36, 26, 6, Brush.Parse("#0F172A"), 2)); // Vizör aralığı
            c.Children.Add(KutuOlustur(67, 12, 6, 14, altin, 3)); // Miğfer tepesi

            // Ön tarafta devasa kule kalkan
            c.Children.Add(KutuOlustur(86, 48, 34, 62, koyuCelik, 8));
            c.Children.Add(KutuOlustur(90, 52, 26, 54, anaRenk, 6));
            c.Children.Add(KutuOlustur(100, 58, 6, 42, altin, 2));
            c.Children.Add(KutuOlustur(94, 72, 18, 6, altin, 2));
        }

        private static void CadiDetayCiz(Canvas c, IBrush anaRenk, IBrush altin)
        {
            // Kıvrık cadı şapkası
            c.Children.Add(CokgenOlustur(new[]
            {
                new Point(40, 32), new Point(100, 32), new Point(84, 10), new Point(62, 4)
            }, Brush.Parse("#2D1436")));
            c.Children.Add(KutuOlustur(38, 29, 64, 6, anaRenk, 3));
            c.Children.Add(KutuOlustur(66, 26, 8, 8, altin, 2)); // Şapka tokası

            // Sağ elde karanlık rün asası
            c.Children.Add(KutuOlustur(101, 36, 5, 76, Brush.Parse("#3B1F47"), 3));
            c.Children.Add(DaireOlustur(92, 20, 24, 24, anaRenk, opacity: 0.35));
            c.Children.Add(DaireOlustur(97, 25, 14, 14, Brush.Parse("#FF4DA6")));

            // Sol elde köpüren zehir / can çalma iksiri şişesi
            c.Children.Add(DaireOlustur(22, 68, 20, 20, Brush.Parse("#A29BFE"), opacity: 0.35));
            c.Children.Add(DaireOlustur(25, 71, 14, 14, Brush.Parse("#00E676")));
            c.Children.Add(KutuOlustur(29, 64, 6, 8, Brushes.White, 1));
            c.Children.Add(DaireOlustur(28, 56, 5, 5, anaRenk));
            c.Children.Add(DaireOlustur(36, 52, 4, 4, Brush.Parse("#00E676")));
        }

        // --- SADE ŞEKİL OLUŞTURMA YARDIMCILARI ---

        private static Ellipse DaireOlustur(double x, double y, double w, double h, IBrush renk, double opacity = 1.0)
        {
            var el = new Ellipse { Width = w, Height = h, Fill = renk, Opacity = opacity };
            Canvas.SetLeft(el, x);
            Canvas.SetTop(el, y);
            return el;
        }

        private static Rectangle KutuOlustur(double x, double y, double w, double h, IBrush renk, double radius = 0, double opacity = 1.0)
        {
            var rect = new Rectangle { Width = w, Height = h, Fill = renk, RadiusX = radius, RadiusY = radius, Opacity = opacity };
            Canvas.SetLeft(rect, x);
            Canvas.SetTop(rect, y);
            return rect;
        }

        private static Polygon CokgenOlustur(IEnumerable<Point> noktalar, IBrush renk, double opacity = 1.0)
        {
            return new Polygon { Points = new Points(noktalar), Fill = renk, Opacity = opacity };
        }
    }
}
