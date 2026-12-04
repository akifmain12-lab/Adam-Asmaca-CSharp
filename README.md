# 🎮 Adam Asmaca Oyunu (C# Windows Forms)

Bu proje, **10. Sınıf Nesne Tabanlı Programlama (NTP)** dersi performans ödevi kapsamında **C#** ve **.NET Windows Forms** kullanılarak geliştirilmiştir.

## 🚀 Özellikler

* **Kullanıcı Kayıt ve Giriş Sistemi (`Form1`):**
  * Oyuncu adı girişi ve `ComboBox` üzerinde dinamik listeleme.
  * Aynı ismin tekrar kaydedilmesini engelleyen büyük/küçük harf duyarsız kontrol mekanizması.
  * Kayıt tamamlanmadan oyun ekranına geçişi kilitleyen buton kontrolü (`Enabled`).
* **Oyun Ekranı ve Mekanikler (`Form2`):**
  * 60 kelimelik havuzdan `Random` sınıfı ile rastgele kelime seçimi.
  * Seçilen harfin `ComboBox` listesinden otomatik silinmesi (`Items.Remove`) ile tekrar seçimin önlenmesi.
  * **GDI+ (`Graphics`) Çizim Motoru:** Dışarıdan resim dosyasına ihtiyaç duymadan, kalan hak azaldıkça darağacını ve çöp adamı koordinatlarla çizen `PictureBox` yapısı.

## 🛠️ Kullanılan Teknolojiler ve Yapılar

* **Dil:** C#
* **Arayüz:** Windows Forms (.NET Framework)
* **Kullanılan Programlama Kavramları:** Diziler (`Arrays`), Döngüler (`for`, `foreach`), Koşul İfadeleri (`if-else`), Metotlar, Olay Yönetimi (`Events`), `Random` ve `Graphics` sınıfları.

## 💻 Nasıl Çalıştırılır?

1. Sağ üstteki **Code -> Download ZIP** seçeneği ile projeyi indirin.
2. İndirdiğiniz klasörü ayıklayın ve **`performans.sln`** dosyasını **Visual Studio** ile açın.
3. **F5** (Start) tuşuna basarak oyunu başlatın.
