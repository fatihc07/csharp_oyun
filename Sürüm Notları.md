# Sürüm Notları

## v2.0.0 — Yeni Karakter Sınıfları, 1v1 Savaş Arenası ve Yenilenen Tema
- **4 Yeni OOP Karakter Sınıfı:** `Karakter` soyut sınıfından kalıtım alan **Suikastçı** (%45 kritik, Gölge Darbesi), **Şifacı** (saldırı + iyileştirme, Kutsal Yenilenme), **Tank** (180 HP, ağır zırh `HasarAl` override, Aşılmaz Kale) ve **Cadı** (can çalma/lifesteal, Kan Laneti) sınıfları eklendi (toplam 7 sınıf).
- **1v1 Savaş Arenası / Düello Modu:** Havuzdan seçilen karakterle rastgele veya seçilebilir rakibe karşı sıra tabanlı 1v1 düello modu, Savunma (Kalkan + Enerji), Enerji dolum barı, Tur/Skor sayacı ve canlı Savaş Günlüğü eklendi.
- **Özel Yetenek (Ultimate) ve Kritik Vuruş Göstergesi:** Her sınıfa özgü polimorfik `OzelYetenek()` metodu, `SaldiriSonucu` modeli ve kritik vuruş anında öne çıkan görsel `💥 KRİTİK VURUŞ!` rozeti eklendi.
- **Çapraz Platform Ses Desteği (Windows & macOS):** `SesYoneticisi` sınıfı ile macOS (`afplay`) yanında Windows'ta da (`Console.Beep` arka plan melodileri) karakter seçimi, saldırı, kritik, özel yetenek, savunma ve zafer/mağlubiyet sesleri eklendi; üst bara Ses Aç/Kapat butonu konuldu.
- **Modern Tema ve Vektör Karakter Grafikleri:** `KarakterGrafikCizici` ile 7 sınıfın her biri için özel Avalonia vektör çizimleri oluşturuldu; Koyu ve Açık mod tüm paneller, kartlar ve arena bileşenleriyle tam uyumlu hale getirildi.

## Son Güncellemeler (Tam Ekran Başlangıç)
- **Tam Ekran Açılış:** `KarakterHavuzu` penceresi ilk açıldığında tam ekran (`WindowState="Maximized"`) olarak açılacak şekilde güncellendi.

## Son Güncellemeler (Karakter Sesleri)
- **Karaktere Özel Ses Efektleri:** Karakter havuzundan Savaşçı (`Hero`), Büyücü (`Glass`) veya Okçu (`Pop`) seçildiğinde macOS üzerinde her karaktere özel sistem sesi çalma özelliği eklendi.

## İlk Sürüm (v1.0.0)
- **Karakter Havuzu (Avalonia UI):** Mac ve Windows uyumlu karakter seçim arayüzü oluşturuldu.
- **OOP Karakter Mimarisi:** `Karakter` ana sınıfı ve `Savasci`, `Buyucu`, `Okcu` alt sınıfları (`Saldir()` polimorfizmi ile) eklendi.
- **Koyu / Açık Mod:** Sol paneldeki tema butonuyla arka plan ve panel renklerini anlık değiştirme özelliği eklendi.
