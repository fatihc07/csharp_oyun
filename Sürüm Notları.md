# Sürüm Notları

## v2.0.0 — 2D Taktiksel Izgara Arenası, Strateji AI, xUnit Testleri ve JSON Skor Geçmişi
- **2D Taktiksel Izgara (7×5 Grid) Savaş Motoru (`KarakterHavuzu/Oyun/`):** Sıra tabanlı hareket (BFS menzil hesaplama), arazi mekanikleri (`Kaya`, `Orman` -%25 siper, `Şifa Pınarı` +12 HP, `Lav` -12 HP), geri itme çarpma fiziği, alan etkili (AoE) büyüler ve ışınlanma desteği eklendi.
- **2 Yeni Harita-Odaklı OOP Sınıfı (`Golge`, `RunKoruyucu`):**
  - `Gölge`: Engellerin üzerinden düşmanın arkasına ışınlanıp pusu hasarı vuran suikastçı (`Gölge Sıçraması`).
  - `Rün Koruyucu`: Takım arkadaşını veya kendini iyileştirip kalkanlayan destek sınıfı (`Koruma Rünü`).
  - Mevcut sınıflara (`Savaşçı`, `Büyücü`, `Okçu`) harita etkileşimli özel yetenekler (`Kalkan Darbesi`, `Ateş Patlaması`, `Keskin Atış`) ve Prototype deseni (`Kopyala()`) eklendi.
- **Oyun Modları & Haritalar:** 1v1 Düello / 2v2 Takım Savaşı, aynı ekranda 2 Kişilik PvP, 3 hazır simetrik harita (`Antik Arena`, `Karanlık Orman`, `Volkanik Geçit`) + bağlantılılık doğrulamalı `Rastgele Harita` üreteci (`HaritaFabrikasi`).
- **Strategy Pattern Yapay Zeka (`IYapayZekaStratejisi`):** Doğrudan saldırı odaklı `AgresifStrateji` ve siper/şifa pınarı/lav/menzil/AoE hesabı yapan `TaktikselStrateji`.
- **Kullanıcı Deneyimi:** Canlı hover hasar/AoE/geri itme/ışınlanma önizlemesi, hareketi geri alma (`Undo`), anlık savaş efekt rozetleri, isteğe bağlı özel karakter adı ve tam Koyu/Açık mod uyumu.
- **JSON Skor & İstatistik Geçmişi (`SkorYoneticisi`):** Tamamlanan maçların, takım hasarlarının, galibiyet sayılarının ve favori sınıfın yerel JSON dosyasında kalıcı takibi ve İstatistikler ekranı.
- **Otomatik Birim Testleri (`KarakterHavuzu.Tests`):** xUnit ile OOP karakter hiyerarşisi, harita bağlantılılığı, tüm özel yetenekler, Undo, AI stratejileri ve JSON skor yöneticisi test edildi.

## Son Güncellemeler (Tam Ekran Başlangıç)
- **Tam Ekran Açılış:** `KarakterHavuzu` penceresi ilk açıldığında tam ekran (`WindowState="Maximized"`) olarak açılacak şekilde güncellendi.

## Son Güncellemeler (Karakter Sesleri)
- **Karaktere Özel Ses Efektleri:** Karakter havuzundan Savaşçı (`Hero`), Büyücü (`Glass`) veya Okçu (`Pop`) seçildiğinde macOS üzerinde her karaktere özel sistem sesi çalma özelliği eklendi.

## İlk Sürüm (v1.0.0)
- **Karakter Havuzu (Avalonia UI):** Mac ve Windows uyumlu karakter seçim arayüzü oluşturuldu.
- **OOP Karakter Mimarisi:** `Karakter` ana sınıfı ve `Savasci`, `Buyucu`, `Okcu` alt sınıfları (`Saldir()` polimorfizmi ile) eklendi.
- **Koyu / Açık Mod:** Sol paneldeki tema butonuyla arka plan ve panel renklerini anlık değiştirme özelliği eklendi.
