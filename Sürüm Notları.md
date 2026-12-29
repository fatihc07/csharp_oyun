# Sürüm Notları

## Son Güncellemeler (Suikastçı Sınıfı)
- **Yeni Karakter Sınıfı (`Suikastci`):** Hem `SavasciOyunu` hem de `KarakterHavuzu` projelerine `Karakter` sınıfından türeyen `Suikastci` sınıfı eklendi (%35 kritik vuruş şansı ile 2 kat hasar, arenada kapüşon ve çift hançer çizimi).
- **Derleme Düzeltmesi:** `SavasciOyunu.csproj` dosyasının `KarakterHavuzu` klasöründeki kaynak dosyaları yanlışlıkla derlemeye dahil etmesi engellendi.

## Son Güncellemeler (Tam Ekran Başlangıç)
- **Tam Ekran Açılış:** `KarakterHavuzu` penceresi ilk açıldığında tam ekran (`WindowState="Maximized"`) olarak açılacak şekilde güncellendi.

## Son Güncellemeler (Karakter Sesleri)
- **Karaktere Özel Ses Efektleri:** Karakter havuzundan Savaşçı (`Hero`), Büyücü (`Glass`) veya Okçu (`Pop`) seçildiğinde macOS üzerinde her karaktere özel sistem sesi çalma özelliği eklendi.

## İlk Sürüm (v1.0.0)
- **Karakter Havuzu (Avalonia UI):** Mac ve Windows uyumlu karakter seçim arayüzü oluşturuldu.
- **OOP Karakter Mimarisi:** `Karakter` ana sınıfı ve `Savasci`, `Buyucu`, `Okcu` alt sınıfları (`Saldir()` polimorfizmi ile) eklendi.
- **Koyu / Açık Mod:** Sol paneldeki tema butonuyla arka plan ve panel renklerini anlık değiştirme özelliği eklendi.
