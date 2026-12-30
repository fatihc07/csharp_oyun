using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SavasciOyunu.EkOzellikler
{
    /// <summary>
    /// Ana oyun kodlarına (Form1.cs, Karakter.cs vb.) dokunmadan eklenen
    /// yeni özellikleri (Suikastçı, Şifacı, İksirler, Turnuva Modu ve Başarımlar)
    /// GDI+ görsel savaş arenası ve karakter çizimleriyle bir arada sunan ekran.
    /// </summary>
    public class BonusArenaForm : Form
    {
        private readonly TurnuvaModu _turnuva = new();
        private readonly EnvanterVeIksir _envanter = new();
        private readonly BasarimSistemi _basarimlar = new();

        private Karakter? _oyuncu;
        private int _bonusKalkan;

        private ComboBox _cmbSinif = null!;
        private Button _btnBaslat = null!;
        private Button _btnSaldir = null!;
        private Button _btnCanIksiri = null!;
        private Button _btnGucIksiri = null!;
        private Label _lblTur = null!;
        private PictureBox _pbArena = null!;
        private ListBox _lstGunluk = null!;
        private ListBox _lstBasarim = null!;

        private System.Windows.Forms.Timer _animTimer = null!;
        private int _efektAdimi;
        private bool _oyuncuSaldiriyor = true;
        private string _sonHasarYazisi = "";

        public BonusArenaForm()
        {
            ArayuzuHazirla();
            _basarimlar.BasarimAcildi += kod =>
            {
                _lstBasarim.Items.Add("★ " + BasarimSistemi.AciklamaGetir(kod));
            };
            TurnuvayiBaslat();
        }

        private void ArayuzuHazirla()
        {
            Text = "SavasciOyunu - Bonus Turnuva Arenası";
            Size = new Size(920, 680);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(24, 26, 36);
            ForeColor = Color.WhiteSmoke;
            Font = new Font("Segoe UI", 10F);

            _cmbSinif = new ComboBox
            {
                Location = new Point(20, 17),
                Width = 170,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(40, 44, 60),
                ForeColor = Color.White
            };
            _cmbSinif.Items.AddRange(new object[] { "Suikastçı", "Şifacı", "Savaşçı", "Büyücü", "Okçu" });
            _cmbSinif.SelectedIndex = 0;

            _btnBaslat = new Button
            {
                Text = "Turnuvayı Başlat",
                Location = new Point(205, 15),
                Size = new Size(155, 32),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnBaslat.FlatAppearance.BorderSize = 0;
            _btnBaslat.Click += (_, _) => TurnuvayiBaslat();

            _lblTur = new Label
            {
                Location = new Point(380, 18),
                Size = new Size(500, 26),
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Color.Gold,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            };

            _pbArena = new PictureBox
            {
                Location = new Point(20, 60),
                Size = new Size(860, 310),
                BackColor = Color.FromArgb(32, 36, 50),
                BorderStyle = BorderStyle.FixedSingle
            };
            _pbArena.Paint += ArenaCiz;

            _btnSaldir = new Button
            {
                Text = "Saldır!",
                Location = new Point(20, 382),
                Size = new Size(160, 38),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnSaldir.FlatAppearance.BorderSize = 0;
            _btnSaldir.Click += (_, _) => SaldirTikla();

            _btnCanIksiri = new Button
            {
                Text = "Kalkan İksiri (2)",
                Location = new Point(195, 382),
                Size = new Size(175, 38),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            _btnCanIksiri.FlatAppearance.BorderSize = 0;
            _btnCanIksiri.Click += (_, _) => CanIksiriTikla();

            _btnGucIksiri = new Button
            {
                Text = "Güç İksiri (1)",
                Location = new Point(385, 382),
                Size = new Size(160, 38),
                BackColor = Color.FromArgb(155, 89, 182),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            _btnGucIksiri.FlatAppearance.BorderSize = 0;
            _btnGucIksiri.Click += (_, _) => GucIksiriTikla();

            _lstGunluk = new ListBox
            {
                Location = new Point(20, 434),
                Size = new Size(560, 190),
                BackColor = Color.FromArgb(32, 36, 50),
                ForeColor = Color.WhiteSmoke
            };

            _lstBasarim = new ListBox
            {
                Location = new Point(595, 434),
                Size = new Size(285, 190),
                BackColor = Color.FromArgb(32, 36, 50),
                ForeColor = Color.Gold
            };

            _animTimer = new System.Windows.Forms.Timer { Interval = 45 };
            _animTimer.Tick += (_, _) =>
            {
                _efektAdimi++;
                if (_efektAdimi > 10)
                {
                    _efektAdimi = 0;
                    _animTimer.Stop();
                }
                _pbArena.Invalidate();
            };

            Controls.AddRange(new Control[]
            {
                _cmbSinif, _btnBaslat, _lblTur,
                _pbArena, _btnSaldir, _btnCanIksiri, _btnGucIksiri,
                _lstGunluk, _lstBasarim
            });
        }

        private Karakter OyuncuOlustur(string secim) => secim switch
        {
            "Suikastçı" => new Suikastci("Oyuncu"),
            "Şifacı" => new Sifaci("Oyuncu"),
            "Büyücü" => new Buyucu("Oyuncu"),
            "Okçu" => new Okcu("Oyuncu"),
            _ => new Savasci("Oyuncu")
        };

        private void TurnuvayiBaslat()
        {
            _oyuncu = OyuncuOlustur(_cmbSinif.SelectedItem?.ToString() ?? "Suikastçı");
            _turnuva.Baslat();
            _envanter.Sifirla();
            _basarimlar.Sifirla();
            _bonusKalkan = 0;
            _efektAdimi = 0;
            _sonHasarYazisi = "";
            _lstGunluk.Items.Clear();
            _lstBasarim.Items.Clear();
            _btnSaldir.Enabled = true;
            Guncelle();
            _lstGunluk.Items.Add($"Turnuva başladı! Seçilen sınıf: {_oyuncu.SinifAdi}");
        }

        private void CanIksiriTikla()
        {
            if (!_envanter.CanIksiriKullan(out int miktar)) return;
            _bonusKalkan += miktar;
            _basarimlar.KontrolEt("IKSIR_KULLANDIN", true);
            _lstGunluk.Items.Add($"Kalkan iksiri içildi! (+{miktar} geçici kalkan)");
            Guncelle();
        }

        private void GucIksiriTikla()
        {
            if (!_envanter.GucIksiriKullan()) return;
            _basarimlar.KontrolEt("IKSIR_KULLANDIN", true);
            _lstGunluk.Items.Add("Güç iksiri aktif! Sonraki saldırı +15 bonus hasar verecek.");
            Guncelle();
        }

        private void SaldirTikla()
        {
            if (_oyuncu == null || _turnuva.MevcutRakip == null) return;
            var rakip = _turnuva.MevcutRakip;

            int hasar = _oyuncu.Saldir(rakip);
            int bonus = _envanter.BonusHasarHesapla();
            if (bonus > 0)
            {
                rakip.HasarAl(bonus);
                hasar += bonus;
            }

            _oyuncuSaldiriyor = true;
            _sonHasarYazisi = $"-{hasar} HP";
            _efektAdimi = 1;
            _animTimer.Start();

            _basarimlar.KontrolEt("ILK_SALDIRI", true);
            _basarimlar.KontrolEt("KRITIK_USTA", hasar >= 40);
            _lstGunluk.Items.Add($"{_oyuncu.SinifAdi}, {rakip.Ad} rakibine {hasar} hasar verdi!");

            if (!rakip.HayattaMi)
            {
                _basarimlar.KontrolEt("ILK_ZAFER", true);
                _lstGunluk.Items.Add($"✔ {rakip.Ad} yenildi!");
                if (!_turnuva.SonrakiTuraGec())
                {
                    _basarimlar.KontrolEt("TURNUVA_SAMPIYONU", true);
                    _lstGunluk.Items.Add("🏆 Tebrikler! Turnuvanın şampiyonu oldunuz!");
                    _btnSaldir.Enabled = false;
                }
                else
                {
                    _oyuncu.CanYenile();
                    _lstGunluk.Items.Add($"➡ Yeni tur başladı: {_turnuva.MevcutRakip?.Ad}");
                }
                Guncelle();
                return;
            }

            int rakipHasar = rakip.Saldir(_oyuncu);
            if (_bonusKalkan > 0)
            {
                int emilen = Math.Min(_bonusKalkan, rakipHasar);
                _bonusKalkan -= emilen;
                rakipHasar -= emilen;
                _lstGunluk.Items.Add($"Kalkan {emilen} hasarı engelledi.");
            }

            if (!_oyuncu.HayattaMi)
            {
                _lstGunluk.Items.Add("✖ Yenildiniz! Tekrar denemek için Turnuvayı Başlat'a tıklayın.");
                _btnSaldir.Enabled = false;
            }
            else
            {
                _lstGunluk.Items.Add($"{rakip.Ad}, size karşı hamle yaptı!");
            }

            Guncelle();
        }

        private void Guncelle()
        {
            var rakip = _turnuva.MevcutRakip;
            _lblTur.Text = rakip != null
                ? $"Tur {_turnuva.MevcutTurIndex + 1} / {_turnuva.ToplamTur}  •  Karşılaşma: {_oyuncu?.SinifAdi} vs {rakip.SinifAdi}"
                : "🏆 Turnuva Tamamlandı!";

            _btnCanIksiri.Text = $"Kalkan İksiri ({_envanter.CanIksiriAdedi})";
            _btnCanIksiri.Enabled = _envanter.CanIksiriAdedi > 0 && _btnSaldir.Enabled;
            _btnGucIksiri.Text = $"Güç İksiri ({_envanter.GucIksiriAdedi})";
            _btnGucIksiri.Enabled = _envanter.GucIksiriAdedi > 0 && !_envanter.GucIksiriAktif && _btnSaldir.Enabled;

            _pbArena.Invalidate();
        }

        private void ArenaCiz(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Zemin çizgisi
            using (var zeminBrush = new SolidBrush(Color.FromArgb(44, 50, 68)))
            {
                g.FillRectangle(zeminBrush, 0, 245, _pbArena.Width, 65);
            }
            using (var cizgiPen = new Pen(Color.FromArgb(72, 82, 110), 2))
            {
                g.DrawLine(cizgiPen, 0, 245, _pbArena.Width, 245);
            }

            if (_oyuncu != null)
            {
                int ofset = (_efektAdimi > 0 && _oyuncuSaldiriyor) ? 18 : 0;
                KarakterCiz(g, _oyuncu, 150 + ofset, 120, sagTaraf: false, _bonusKalkan);
            }

            var rakip = _turnuva.MevcutRakip;
            if (rakip != null)
            {
                int ofset = (_efektAdimi > 0 && !_oyuncuSaldiriyor) ? -18 : 0;
                KarakterCiz(g, rakip, 630 + ofset, 120, sagTaraf: true, 0);
            }

            // Karaktere özel saldırı animasyonu ve uçan hasar yazısı
            if (_efektAdimi > 0 && _oyuncu != null && !string.IsNullOrEmpty(_sonHasarYazisi))
            {
                float t = _efektAdimi / 10f;
                int basX = 240, basY = 170, hedefX = 640;
                int curX = (int)(basX + (hedefX - basX) * t);

                switch (_oyuncu.SinifAdi)
                {
                    case "Savaşçı":
                        using (var kPen = new Pen(Color.FromArgb(220, 255, 215, 100), 6))
                        {
                            g.DrawArc(kPen, hedefX - 45, 105, 95, 120, -70 + (int)(t * 30), 120);
                        }
                        using (var sPen = new Pen(Color.White, 2))
                        {
                            g.DrawLine(sPen, hedefX - 20, 145, hedefX + 25, 125);
                            g.DrawLine(sPen, hedefX - 15, 185, hedefX + 28, 200);
                        }
                        break;

                    case "Büyücü":
                        using (var aura = new SolidBrush(Color.FromArgb(110, 80, 180, 255)))
                        {
                            g.FillEllipse(aura, curX - 26, basY - 26, 52, 52);
                        }
                        using (var cekirdek = new SolidBrush(Color.Cyan))
                        {
                            g.FillEllipse(cekirdek, curX - 13, basY - 13, 26, 26);
                        }
                        using (var halka = new Pen(Color.WhiteSmoke, 2))
                        {
                            g.DrawEllipse(halka, curX - 20, basY - 20, 40, 40);
                        }
                        break;

                    case "Okçu":
                        using (var okGovde = new Pen(Color.SaddleBrown, 4))
                        {
                            g.DrawLine(okGovde, curX - 38, basY, curX + 10, basY);
                        }
                        Point[] okUcu = { new(curX + 10, basY - 7), new(curX + 24, basY), new(curX + 10, basY + 7) };
                        g.FillPolygon(Brushes.Silver, okUcu);
                        using (var tuyPen = new Pen(Color.Gold, 2))
                        {
                            g.DrawLine(tuyPen, curX - 38, basY, curX - 46, basY - 7);
                            g.DrawLine(tuyPen, curX - 38, basY, curX - 46, basY + 7);
                        }
                        break;

                    case "Suikastçı":
                        using (var xPen = new Pen(Color.MediumOrchid, 5))
                        {
                            g.DrawLine(xPen, hedefX - 30, 130, hedefX + 45, 205);
                            g.DrawLine(xPen, hedefX + 45, 130, hedefX - 30, 205);
                        }
                        using (var iPen = new Pen(Color.White, 2))
                        {
                            g.DrawLine(iPen, hedefX - 24, 136, hedefX + 39, 199);
                            g.DrawLine(iPen, hedefX + 39, 136, hedefX - 24, 199);
                        }
                        break;

                    case "Şifacı":
                        using (var dalga = new Pen(Color.FromArgb(200, 46, 204, 113), 4))
                        {
                            g.DrawEllipse(dalga, curX - 18, basY - 18, 36, 36);
                        }
                        using (var sBrush = new SolidBrush(Color.LightGreen))
                        {
                            g.FillRectangle(sBrush, 180, 108 - _efektAdimi * 2, 6, 20);
                            g.FillRectangle(sBrush, 173, 115 - _efektAdimi * 2, 20, 6);
                        }
                        break;

                    default:
                        using (var pen = new Pen(Color.OrangeRed, 4))
                        {
                            g.DrawArc(pen, hedefX - 35, 115, 70, 100, -60, 120);
                        }
                        break;
                }

                using var yaziFont = new Font("Segoe UI", 16F, FontStyle.Bold);
                using var golgeBrush = new SolidBrush(Color.Black);
                using var yaziBrush = new SolidBrush(Color.Yellow);
                g.DrawString(_sonHasarYazisi, yaziFont, golgeBrush, 617, 77 - _efektAdimi * 3);
                g.DrawString(_sonHasarYazisi, yaziFont, yaziBrush, 615, 75 - _efektAdimi * 3);
            }
        }

        private static void KarakterCiz(Graphics g, Karakter k, int x, int y, bool sagTaraf, int kalkan)
        {
            int yon = sagTaraf ? -1 : 1;

            // Gölge
            using (var golge = new SolidBrush(Color.FromArgb(80, 0, 0, 0)))
            {
                g.FillEllipse(golge, x - 8, y + 118, 86, 16);
            }

            // Pelerin (Büyücü / Suikastçı)
            if (k.SinifAdi is "Büyücü" or "Suikastçı")
            {
                Point[] pelerin = sagTaraf
                    ? new[] { new Point(x + 48, y + 40), new Point(x + 86, y + 118), new Point(x + 30, y + 118) }
                    : new[] { new Point(x + 22, y + 40), new Point(x - 16, y + 118), new Point(x + 40, y + 118) };
                using var pBrush = new SolidBrush(Color.FromArgb(190, ControlPaint.Dark(k.TemaRengi)));
                g.FillPolygon(pBrush, pelerin);
            }

            // Gövde ve bacaklar
            using (var bacakBrush = new SolidBrush(Color.FromArgb(38, 42, 56)))
            {
                g.FillRectangle(bacakBrush, x + 16, y + 104, 14, 22);
                g.FillRectangle(bacakBrush, x + 40, y + 104, 14, 22);
            }
            using (var govdeBrush = new SolidBrush(k.TemaRengi))
            {
                g.FillRectangle(govdeBrush, x + 8, y + 40, 54, 68);
                g.FillEllipse(govdeBrush, x + 8, y + 32, 54, 18);
            }
            using (var kemerBrush = new SolidBrush(Color.FromArgb(90, 60, 30)))
            {
                g.FillRectangle(kemerBrush, x + 8, y + 80, 54, 8);
            }

            // Kafa
            using (var kafaBrush = new SolidBrush(Color.Bisque))
            {
                g.FillEllipse(kafaBrush, x + 15, y, 40, 40);
            }

            // Sınıfa özel şapka / miğfer / kapüşon
            switch (k.SinifAdi)
            {
                case "Savaşçı":
                    g.FillPie(Brushes.SteelBlue, x + 13, y - 4, 44, 34, 180, 180);
                    g.FillRectangle(Brushes.Gold, x + 32, y - 10, 6, 14);
                    break;
                case "Büyücü":
                    Point[] sapka = { new(x + 6, y + 12), new(x + 35, y - 28), new(x + 64, y + 12) };
                    g.FillPolygon(Brushes.MidnightBlue, sapka);
                    g.FillEllipse(Brushes.MidnightBlue, x + 4, y + 8, 62, 10);
                    break;
                case "Okçu":
                    g.FillPie(Brushes.DarkOliveGreen, x + 12, y - 3, 46, 36, 175, 190);
                    break;
                case "Suikastçı":
                    g.FillPie(Brushes.Indigo, x + 12, y - 4, 46, 36, 175, 190);
                    g.FillRectangle(Brushes.DarkSlateGray, x + 18, y + 22, 34, 12);
                    break;
                case "Şifacı":
                    using (var halePen = new Pen(Color.Gold, 3))
                    {
                        g.DrawEllipse(halePen, x + 15, y - 12, 40, 10);
                    }
                    break;
            }

            // Gözler
            int gozX = sagTaraf ? x + 22 : x + 38;
            g.FillEllipse(Brushes.Black, gozX, y + 14, 6, 6);

            // Sınıfa özel silah
            int elX = sagTaraf ? x + 4 : x + 66;
            int elY = y + 66;
            switch (k.SinifAdi)
            {
                case "Savaşçı":
                    using (var kilicPen = new Pen(Color.LightGray, 5))
                    {
                        g.DrawLine(kilicPen, elX, elY, elX + 34 * yon, elY - 38);
                    }
                    g.DrawLine(Pens.Gold, elX - 6, elY - 4, elX + 10, elY + 6);
                    break;
                case "Büyücü":
                    using (var asaPen = new Pen(Color.SaddleBrown, 4))
                    {
                        g.DrawLine(asaPen, elX, elY + 34, elX + 12 * yon, elY - 26);
                    }
                    g.FillEllipse(Brushes.DeepSkyBlue, elX + 12 * yon - 9, elY - 36, 18, 18);
                    break;
                case "Okçu":
                    using (var yayPen = new Pen(Color.BurlyWood, 4))
                    {
                        g.DrawArc(yayPen, elX - 18, elY - 28, 36, 56, sagTaraf ? 90 : -90, 180);
                    }
                    break;
                case "Suikastçı":
                    using (var hancerPen = new Pen(Color.Silver, 3))
                    {
                        g.DrawLine(hancerPen, elX, elY, elX + 24 * yon, elY - 14);
                        g.DrawLine(hancerPen, x + (sagTaraf ? 60 : 10), elY + 4, x + (sagTaraf ? 80 : -12), elY - 10);
                    }
                    break;
                case "Şifacı":
                    using (var sAsa = new Pen(Color.Goldenrod, 4))
                    {
                        g.DrawLine(sAsa, elX, elY + 32, elX + 10 * yon, elY - 24);
                    }
                    g.FillEllipse(Brushes.SpringGreen, elX + 10 * yon - 8, elY - 34, 16, 16);
                    break;
            }

            // Kalkan halkası
            if (kalkan > 0)
            {
                using var kalkanPen = new Pen(Color.FromArgb(46, 204, 113), 3);
                g.DrawEllipse(kalkanPen, x - 14, y - 14, 98, 150);
            }

            // İsim ve Can Barı
            using var adFont = new Font("Segoe UI", 10F, FontStyle.Bold);
            string baslik = $"{k.SinifAdi} ({k.Can}/{k.MaksimumCan})" + (kalkan > 0 ? $" +{kalkan}" : "");
            g.DrawString(baslik, adFont, Brushes.WhiteSmoke, x - 28, y - 54);

            g.FillRectangle(Brushes.DimGray, x - 25, y - 30, 120, 14);
            float oran = k.MaksimumCan > 0 ? Math.Clamp((float)k.Can / k.MaksimumCan, 0f, 1f) : 0f;
            Color barRenk = oran > 0.5f ? Color.LimeGreen : oran > 0.25f ? Color.Orange : Color.Crimson;
            using var barBrush = new SolidBrush(barRenk);
            g.FillRectangle(barBrush, x - 25, y - 30, (int)(120 * oran), 14);
        }
    }
}
