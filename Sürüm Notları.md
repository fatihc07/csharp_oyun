# Sürüm Notları

## Son Güncellemeler (Savaşçı Arenası Geliştirmeleri)
- **Özel Yetenekler:** Her sınıfa özel polimorfik yetenek eklendi (`Ağır Kılıç Darbesi`, `Alev Fırtınası`, `Üçlü Ok Yağmuru`) ve 3 turluk bekleme süresi eklendi.
- **Savunma ve İksir:** Gelen saldırı hasarını %50 azaltan **Savun** butonu (mavi kalkan efektiyle) ve savaş başına 2 kullanımlık **İksir** (can yenileme) butonu eklendi.
- **Skor ve Seviye Sistemi:** Galibiyet/mağlubiyet sayacı ile galibiyetlerde seviye atlama (`Sv.`) ve can/güç artışı eklendi.
- **Proje Derleme Düzeltmesi:** `SavasciOyunu.csproj` içine `KarakterHavuzu` klasörünü hariç tutan ayar eklendi.

## Son Güncellemeler (Tam Ekran Başlangıç)
- **Tam Ekran Açılış:** `KarakterHavuzu` penceresi ilk açıldığında tam ekran (`WindowState="Maximized"`) olarak açılacak şekilde güncellendi.

## Son Güncellemeler (Karakter Sesleri)
- **Karaktere Özel Ses Efektleri:** Karakter havuzundan Savaşçı (`Hero`), Büyücü (`Glass`) veya Okçu (`Pop`) seçildiğinde macOS üzerinde her karaktere özel sistem sesi çalma özelliği eklendi.

## İlk Sürüm (v1.0.0)
- **Karakter Havuzu (Avalonia UI):** Mac ve Windows uyumlu karakter seçim arayüzü oluşturuldu.
- **OOP Karakter Mimarisi:** `Karakter` ana sınıfı ve `Savasci`, `Buyucu`, `Okcu` alt sınıfları (`Saldir()` polimorfizmi ile) eklendi.
- **Koyu / Açık Mod:** Sol paneldeki tema butonuyla arka plan ve panel renklerini anlık değiştirme özelliği eklendi.
