# Sürüm Notları

## Son Güncellemeler (Tam Kapsamlı RPG & Roguelike Arena Güncellemesi)
Popüler sıra tabanlı RPG ve roguelike arena oyunları (*Hades*, *Slay the Spire*, *Swords and Sandals*, *Pokémon*, *Darkest Dungeon*, *Diablo*) ile yapılan kıyaslama sonucunda projeye aşağıdaki tüm sistemler eklendi:

- **6 Oynanabilir OOP Sınıfı:** Mevcut `Savasci`, `Buyucu`, `Okcu` sınıflarına ek olarak `Suikastci` (kritik + kaçınma), `Paladin` (zırh + iyileşme + sersemletme) ve `Nekromanser` (can çalma + lanetleme) sınıfları eklendi.
- **Öfke (Rage) Barı ve Nihai Yetenekler (Ulti):** Saldırı yaptıkça ve hasar aldıkça dolan Öfke barı %100 olduğunda `[6]` tuşuyla her sınıfa özel **Ulti** (*Titan Kıyımı, Süpernova, Ok Fırtınası, Ölüm Gölgesi, Cennetin Yargısı, Karanlık Kıyamet*) kullanılabiliyor.
- **Roguelike Yadigar (Pasif Kart) Seçimi:** Turnuva modunda her dalga galibiyetinden sonra 3 rastgele pasif güçlendirmeden (*Vampir Dişi, Kritik Gözlük, Mana Pınarı, Dikenli Zırh, Altın Kese, Savaşçı Ruhu*) biri seçilerek karaktere kalıcı olarak ekleniyor.
- **Sınıf Avantaj Sistemi & Kombo Sayacı:** Sınıflar arası +%15 avantajlı eşleşme sistemi ve üst üste saldırılarda artan **Kombo (+%5/kombo)** bonusu eklendi.
- **Durum Etkileri (Status Effects):** Yanma (🔥), Zehir (☠), Sersemletme (⚡) ve Lanet (💀 -%25 hasar) etkileri eklendi.
- **Turnuva (Dalga) Modu, BOSS Savaşları & Arena Marketi:** Her 3. dalgada özel taçlı **BOSS** gelir; kazanılan Altın ve XP ile seviye atlama ve marketten ekipman/iksir geliştirme yapılabilir.
- **Başarımlar (Achievements) & İstatistikler:** 5 farklı başarım ve canlı istatistik penceresi (`🏆 Başarımlar`) eklendi.
- **Koyu/Açık Tema, Ses Kontrolü & Klavye Kısayolları:** Tek tıkla tema/ses geçişi, titremesiz `DoubleBufferedPanel` GDI+ çizimi, Ulti ekran parlaması ve `[1]-[6]` klavye kısayolları eklendi.

## İlk Sürüm (v1.0.0)
- **OOP Karakter Mimarisi:** `Karakter` ana sınıfı ve `Savasci`, `Buyucu`, `Okcu` alt sınıfları (`Saldir()` polimorfizmi ile) eklendi.
