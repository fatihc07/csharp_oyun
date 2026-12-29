# Sürüm Notları

## Son Güncellemeler (Savunma Kalkanı ve İksir Mekanikleri)
- **Savunma (Kalkan) Sistemi:** `SavasciOyunu` arenasına `SAVUN` butonu eklendi; karakter savunma pozisyonuna geçtiğinde bir sonraki saldırıdan %50 daha az hasar alır ve arenada kalkan halkası gösterilir.
- **İyileşme İksiri Sistemi:** Her karakter savaşa 2 adet iyileşme iksiriyle (`IksirHakki`) başlar; `İKSİR` butonu ile +35 HP (maksimum canı aşmayacak şekilde) yenilenebilir.
- **Kritik Vuruş Vurgusu:** Okçu'nun %30 ihtimalle yaptığı kritik vuruşlar artık savaş günlüğünde ve arena üzerinde `KRİTİK!` etiketiyle vurgulanır.
- **Derleme Düzeltmesi:** `SavasciOyunu.csproj` içine `KarakterHavuzu/**` hariç tutma kuralı eklendi, böylece iki proje çakışmadan ayrı ayrı derlenebilir.

## Son Güncellemeler (Tam Ekran Başlangıç)
- **Tam Ekran Açılış:** `KarakterHavuzu` penceresi ilk açıldığında tam ekran (`WindowState="Maximized"`) olarak açılacak şekilde güncellendi.

## Son Güncellemeler (Karakter Sesleri)
- **Karaktere Özel Ses Efektleri:** Karakter havuzundan Savaşçı (`Hero`), Büyücü (`Glass`) veya Okçu (`Pop`) seçildiğinde macOS üzerinde her karaktere özel sistem sesi çalma özelliği eklendi.

## İlk Sürüm (v1.0.0)
- **Karakter Havuzu (Avalonia UI):** Mac ve Windows uyumlu karakter seçim arayüzü oluşturuldu.
- **OOP Karakter Mimarisi:** `Karakter` ana sınıfı ve `Savasci`, `Buyucu`, `Okcu` alt sınıfları (`Saldir()` polimorfizmi ile) eklendi.
- **Koyu / Açık Mod:** Sol paneldeki tema butonuyla arka plan ve panel renklerini anlık değiştirme özelliği eklendi.
