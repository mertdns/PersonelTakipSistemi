# Personel Takip Sistemi

**.NET 10** ve **Windows Forms** kullanılarak **çok katmanlı (N-Tier)** mimari prensipleriyle geliştirilmiş masaüstü personel ve bölüm takip uygulaması.

---

## Teknoloji Yığını

- **Platform:** .NET 10 (`net10.0` / `net10.0-windows`)
- **Arayüz (UI):** Windows Forms
- **ORM & Veritabanı:** Entity Framework Core `10.0.15` & Microsoft SQL Server (`Turkish_CI_AS`)
- **Nesne Eşleme:** AutoMapper `17.0.0`
- **Doğrulama:** `System.ComponentModel.DataAnnotations` (`ValidationException`)

---

## Mimari ve Çözüm Yapısı

Çözüm ([PersonelTakipSistemi_WinForms.slnx](PersonelTakipSistemi_WinForms.slnx)) 5 ayrı katmandan oluşur:

```text
PersonelTakipSistemi/
├── PersonelTakipSistemi_Entites/        # Varlık (Entity) modelleri (Base, Personel, Bolum, Adres)
├── PersonelTakipSistemi_DTO/            # Ekleme ve listeleme DTO'ları
├── PersonelTakipSistemi_DataAccess/     # PersonelDbContext, EF Core Migration'lar ve Repository katmanı
├── PersonelTakipSistemi_Presentation/   # İş kuralları, doğrulama, AutoMapper profilleri (PersonelTakipSistemi_Business)
└── PersonelTakipSistemi_UI/             # Windows Forms arayüzü (PersonellerForm, BolumlerForm, PersonelDetayForm)
```

### Katman Bağımlılıkları

- **Entities:** Hiçbir katmana bağımlı değildir.
- **DTO:** Yalnızca `Entities` katmanına referans verir.
- **DataAccess:** Yalnızca `Entities` katmanına referans verir; işlem bazlı `PersonelDbContext` yaşam döngüsü ve Repository deseni kullanır.
- **Business (`PersonelTakipSistemi_Presentation`):** `DataAccess`, `DTO` ve `Entities` katmanlarına referans verir; iş kurallarını doğrular ve DTO dönüşümlerini yönetir.
- **UI:** Yalnızca `Business` ve `DTO` katmanlarıyla konuşur; veri erişim detaylarından izoledir.

---

## Veri Modeli

Tüm varlıklar ortak `Id` (`Guid`), `OlusturulmaTarih` ve `GuncellenmeTarih` alanlarını içeren `Base` sınıfından türer:

- **Bolum (`1` — `N` `Personel`):** Bölüm adı ve ilişkili personel listesi.
- **Personel (`1` — `1` `Adres`):** Ad, soyad, maaş (`decimal(18,2)`), opsiyonel profil görsel adı (`PersonelResimAd`) ve `BolumId`.
- **Adres:** Ülke (varsayılan `Türkiye`), il, ilçe, mahalle, detay ve unique index ile `PersonelId`.

---

## Mevcut Özellikler

- **Personel Yönetimi (`PersonellerForm`):**
  - Personel ve adres bilgilerini doğrulama sonrası **tek atomik işlemde** (tek veritabanı transaction'ı) kaydetme.
  - Personelleri bölüm ve adres bilgileriyle birlikte `DataGridView` üzerinde listeleme.
- **Bölüm Yönetimi (`BolumlerForm`):**
  - Ana formdaki sağ tık bağlam menüsü (`Yeni Bölüm Oluştur`) üzerinden modal olarak bölüm ekleme ve listeleme.
  - Pencere kapandığında ana formdaki bölüm seçicisini (`ComboBox`) mevcut seçimi koruyarak otomatik güncelleme.
- **Geliştirme Aşamasında:**
  - `PersonelDetayForm` ve `Resources/Personel/ProfileImages/` klasör yapısı profil detayı ve görsel yönetimi için hazırlanmıştır.

---

## Kurulum ve Çalıştırma

1. **Veritabanı Bağlantısı:**
   Varsayılan bağlantı dizesi [PersonelDbContext.cs](PersonelTakipSistemi_DataAccess/Context/PersonelDbContext.cs) içinde tanımlıdır:
   ```text
   server=localhost; database=PersonelDb; Trusted_Connection=true; TrustServerCertificate=true;
   ```
   Gerekirse yerel SQL Server örneğinize göre güncelleyin.

2. **Migration'ları Uygulama:**
   ```powershell
   dotnet ef database update --project PersonelTakipSistemi_DataAccess --startup-project PersonelTakipSistemi_UI
   ```

3. **Derleme ve Çalıştırma:**
   ```powershell
   dotnet build PersonelTakipSistemi_WinForms.slnx
   dotnet run --project PersonelTakipSistemi_UI
   ```
