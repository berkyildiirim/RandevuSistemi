# Randevu Sistemi

Klinik/muayenehane gibi işletmeler için basit, çoklu-kiracılı (multi-tenant) randevu sistemi. V1 kapsamı: klinik kaydı, çalışma saatleri, hizmet tanımlama, randevu alma/iptal.

## Çalıştırma

1. Bu klasörü (`RandevuSistemi.csproj`) Visual Studio ile aç (Dosya → Aç → Proje/Çözüm).
2. İlk açılışta NuGet paketleri otomatik indirilecek (EF Core + SQLite).
3. F5'e bas / "Başlat" butonuna tıkla.
4. Tarayıcıda "Randevu Sistemi çalışıyor 🎉" yazısını görmelisin — veritabanı (`randevu.db`) ilk çalıştırmada otomatik oluşturulur.

## Yapı

- `Models/` — Klinik, CalismaSaati, Hizmet, Randevu veritabanı tabloları
- `Data/AppDbContext.cs` — Entity Framework Core bağlantısı
- `Pages/` — Razor Pages (ekranlar)

## Sıradaki adımlar

- Klinik kayıt/giriş sayfası
- Çalışma saatleri ve hizmet tanımlama ekranı
- Herkese açık randevu alma sayfası
- Klinik paneli (takvim görünümü)
