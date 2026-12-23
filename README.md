<div align="center">

# Personel Takip Sistemi

**Çok katmanlı (N-Tier) mimari** ile geliştirilmiş, **.NET 10** ve **Windows Forms** tabanlı masaüstü personel & bölüm yönetim uygulaması.

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/UI-Windows%20Forms-0B5394)
![EF Core](https://img.shields.io/badge/EF%20Core-10.0.15-68217A?logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![AutoMapper](https://img.shields.io/badge/AutoMapper-17.0.0-BE2222)
![Platform](https://img.shields.io/badge/Platform-Windows-0078D6?logo=windows&logoColor=white)

</div>

---

## İçindekiler

- [Genel Bakış](#genel-bakış)
- [Özellikler](#özellikler)
- [Teknoloji Yığını](#teknoloji-yığını)
- [Mimari](#mimari)
- [Veri Modeli](#veri-modeli)
- [Katmanların Görevleri](#katmanların-görevleri)
- [Kimlik Doğrulama](#kimlik-doğrulama)
- [Kurulum ve Çalıştırma](#kurulum-ve-çalıştırma)
- [İlk Yönetici Hesabı](#ilk-yönetici-hesabı)
- [Proje Yapısı](#proje-yapısı)
- [Lisans](#lisans)

---

## Genel Bakış

Personel Takip Sistemi; personel kayıtlarının, bağlı oldukları bölümlerin ve adres bilgilerinin yönetilmesini sağlayan bir masaüstü uygulamasıdır. Proje, katmanlar arası bağımlılıkların tek yönlü tutulduğu **temiz bir N-Tier mimarisi** üzerine kurulmuştur:

- Entity ve DTO'lar birbirinden ayrılmıştır.
- Veri erişimi **Repository deseni** ile soyutlanmıştır.
- İş kuralları ve doğrulamalar **Business** katmanında toplanmıştır.
- Arayüz (**UI**) yalnızca Business katmanıyla konuşur; veri erişim detaylarından izoledir.
- Nesne dönüşümleri **AutoMapper** profilleri ile merkezîleştirilmiştir.

---

## Özellikler

### Yönetici Girişi
- E-posta + şifre ile kimlik doğrulama.
- Şifre, veritabanında **SHA-256** ile hash'lenerek saklanır.
- Şifreyi göster/gizle desteği ve giriş öncesi alan doğrulamaları (e-posta formatı, şifre uzunluğu).

### Personel Yönetimi
- Personel ve adres bilgilerini doğrulama sonrası **tek atomik işlemde** kaydetme.
- Personelleri bölüm bilgisiyle birlikte `DataGridView` üzerinde listeleme.
- **Ada göre** veya **bölüme göre** arama ve aramayı temizleme.
- Personele profil fotoğrafı ekleme / kaldırma.

### Personel Detayı
- Kayıt görüntüleme ve **"Düzenle" modu** (`chkDuzenle`) ile kontrollü güncelleme.
- **Değişiklik takibi:** Form alanları ilk hâliyle karşılaştırılır (`FormDurumu` record'u); değişiklik yoksa "Güncelle" butonu pasif kalır.
- Düzenleme kapatıldığında yapılan değişiklikleri otomatik geri alma.
- Onaylı kayıt silme ve resim ekleme / değiştirme / temizleme.

### Bölüm Yönetimi
- Bölüm ekleme, listeleme ve **onaylı** silme.
- `DataGridView` üzerinde **sağ tık bağlam menüsü** ile işlem seçimi.
- `BolumGuncelleForm` üzerinden bölüm adı güncelleme (değişiklik yoksa buton pasif).

### Arayüz & Deneyim
- Giriş → Ana Ekran → Personel / Bölüm İşlemleri akışı.
- Ana ekran ve alt formlar arasında seçim korunarak geçiş.
- Doğrulama hatalarının kullanıcıya anlaşılır mesaj kutuları ile bildirilmesi.

### Profil Görselleri
- Seçilen görseller `Resources/Personel/ProfileImages/` klasörüne **GUID önekli** isimle kopyalanır.
- Görsel değiştirildiğinde veya silindiğinde eski dosya diskten otomatik temizlenir.

---

## Teknoloji Yığını

| Katman / Alan | Teknoloji |
| --- | --- |
| Platform | .NET 10 (`net10.0` / `net10.0-windows`) |
| Arayüz (UI) | Windows Forms |
| ORM | Entity Framework Core `10.0.15` |
| Veritabanı | Microsoft SQL Server (`Turkish_CI_AS` collation) |
| Nesne Eşleme | AutoMapper `17.0.0` |
| Doğrulama | `System.ComponentModel.DataAnnotations` (`ValidationException`) |
| Dil | C# (nullable & implicit usings açık) |

---

## Mimari

Çözüm ([PersonelTakipSistemi_WinForms.slnx](PersonelTakipSistemi_WinForms.slnx)) **5 katmandan** oluşur. Bağımlılıklar yalnızca aşağı yönlüdür:

```text
┌──────────────────────────────────────────────────────────────┐
│                          UI (WinForms)                       │
└───────────────┬──────────────────────────────────────────────┘
                │  (Business + DTO)
┌───────────────▼──────────────────────────────────────────────┐
│                            Business                          │
│   (Servisler · Doğrulama · AutoMapper)                       │
└───────────────┬──────────────────────────────────────────────┘
                │  (DataAccess + DTO + Entities)
┌───────────────▼──────────────┐     ┌──────────────────────────┐
│          DataAccess          │────▶│          Entities        │
│ (DbContext · Repository)     │     │   (Domain modelleri)     │
└──────────────────────────────┘     └──────────────────────────┘
                                                  ▲
                       ┌──────────────────────────┘
                       │
                 ┌─────┴─────┐
                 │    DTO    │  (Entities'e bağımlı)
                 └───────────┘
```

### Katman Bağımlılık Kuralları

| Katman | Referans Verdiği Katmanlar |
| --- | --- |
| `Entities` | — (bağımsız) |
| `DTO` | `Entities` |
| `DataAccess` | `Entities` |
| `Business` | `DataAccess`, `DTO`, `Entities` |
| `UI` | `Business`, `DTO` |

---

## Veri Modeli

Tüm varlıklar; `Id` (`Guid`), `OlusturulmaTarih` ve `GuncellenmeTarih` alanlarını içeren `Base` sınıfından türer.

```text
Bolum 1 ────── N Personel 1 ────── 1 Adres

Yonetici  (bağımsız)
```

| Varlık | Tablo | Önemli Alanlar | İlişki |
| --- | --- | --- | --- |
| `Bolum` | `Bolumler` | `BolumAd` | `1 → N` Personel |
| `Personel` | `Personeller` | `PersonelAd`, `PersonelSoyad`, `PersonelMaas` (`decimal(18,2)`), `PersonelResimAd`, `BolumId` | `N → 1` Bolum, `1 → 1` Adres |
| `Adres` | `Adresler` | `Ulke` (varsayılan `Türkiye`), `Il`, `Ilce`, `Mahalle`, `Detay`, `PersonelId` | `1 → 1` Personel (unique index) |
| `Yonetici` | `Yoneticiler` | `YoneticiAd`, `YoneticiSoyad`, `YoneticiEposta`, `YoneticiSifre` (hash) | — |

> **Not:** `Adres.PersonelId` üzerinde **unique index** tanımlıdır (bire-bir ilişki). Silme işlemleri `Cascade` olarak yapılandırılmıştır; bir personel silindiğinde adresi de silinir.

---

## Katmanların Görevleri

### Entities
Bağımsız domain modelleri: `Base`, `Personel`, `Bolum`, `Adres`, `Yonetici`. Veri doğrulama niteliği olarak `StringLength` vb. kullanılır.

### DTO
Katmanlar arası veri taşıma nesneleri. Her varlık için **Ekle / Güncelle / Listele** varyantları bulunur (ör. `PersonelEkleDTO`, `PersonelGuncelleDTO`, `PersonelListDTO`).

### DataAccess
- **`PersonelDbContext`:** Bağlantı ve model yapılandırması (`Turkish_CI_AS` collation). Tablolar: `Personeller`, `Bolumler`, `Adresler`, `Yoneticiler`.
- **`GenericRepository<T>`:** `EKle`, `Guncelle`, `Id`, `Listele`, `Sil`, `TekilFiltre`, `CogulFiltre`.
- **Özel Repository'ler:** `PersonelRepository` gibi sınıflar, gerekli `Include` ile ilişkili verileri getirir.
- **Context yaşam döngüsü:** Her operasyon kendi `PersonelDbContext` örneğini oluşturur ve işi bitince serbest bırakır.
- **Otomatik zaman damgası:** `Guncelle` sırasında, durumu değişen tüm `Base` nesnelerinin `GuncellenmeTarih` alanı güncellenir; `OlusturulmaTarih` korunur.

### Business
- **Servisler:** `GenericService<T>` temel CRUD'u sağlar; `PersonelService`, `BolumService`, `AdresService`, `YoneticiService` iş kurallarını ve doğrulamaları ekler.
- **Doğrulama:** Başarısız durumlar `ValidationException` ile fırlatılır.
- **AutoMapper:** `MapperConfig` aracılığıyla assembly içindeki profiller (`PersonelMap`, `BolumMap`, `AdresMap`, `YoneticiMap`) otomatik taranır.
- **`SifreleHelper`:** Şifre hash'leme ve doğrulama yardımcıları.

### UI (Windows Forms)
- **Formlar:** `YoneticiGirisForm`, `AnaEkranForm`, `PersonellerForm`, `PersonelDetayForm`, `BolumlerForm`, `BolumGuncelleForm`.
- **Yardımcılar (`Helper/`):** Arayüz tekrarlarını azaltan statik sınıflar.
  - `PersonelHelper` → personel listeleme ve arama
  - `BolumHelper` → bölüm `ComboBox` yükleme
  - `DataGridViewHelper` → kolon gizleme
  - `TextBoxHelper` → metin kutularını temizleme
  - `PersonelResimHelper` → görsel seçme / kaydetme / gösterme / silme

---

## Kimlik Doğrulama

1. Kullanıcı **Yönetici Girişi** ekranından e-posta ve şifresini girer.
2. `YoneticiService.GirisDogrula`; alanları doğrular, kullanıcıyı e-posta ile bulur ve girilen şifrenin SHA-256 hash'ini veritabanındaki hash ile karşılaştırır.
3. Doğrulama başarılıysa **Ana Ekran** açılır.

> **Güvenlik notu:** Şifreler SHA-256 ile hash'lenir. Üretim ortamında, **salt + yinelemeli (iterative)** hash algoritmaları (ör. PBKDF2, BCrypt, Argon2) tercih edilmelidir.

---

## Kurulum ve Çalıştırma

### Gereksinimler
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Microsoft SQL Server (LocalDB veya tam sürüm)
- Migration işlemleri için EF Core CLI aracı:
  ```powershell
  dotnet tool install --global dotnet-ef
  ```

### 1. Veritabanı Bağlantısı
Varsayılan bağlantı dizesi [PersonelDbContext.cs](PersonelTakipSistemi_DataAccess/Context/PersonelDbContext.cs) içinde tanımlıdır:

```text
server=localhost; database=PersonelDb; Trusted_Connection=true; TrustServerCertificate=true;
```

Gerekirse yerel SQL Server örneğinize göre güncelleyin.

### 2. Migration'ları Uygulama
```powershell
dotnet ef database update --project PersonelTakipSistemi_DataAccess --startup-project PersonelTakipSistemi_UI
```

### 3. Derleme ve Çalıştırma
```powershell
dotnet build PersonelTakipSistemi_WinForms.slnx
dotnet run --project PersonelTakipSistemi_UI
```

---

## İlk Yönetici Hesabı

Uygulamaya giriş yapabilmek için veritabanında bir yönetici kaydı bulunmalıdır. İlk yöneticiyi oluşturmak için [YoneticiGirisForm.cs](PersonelTakipSistemi_UI/Formlar/YoneticiGiris/YoneticiGirisForm.cs) içindeki `YoneticiGirisForm_Load` metodundaki örnek `SEKle` çağrısının yorumunu kaldırıp uygulamayı bir kez çalıştırmanız yeterlidir:

```csharp
await yoneticiService.SEKle(new YoneticiEkleDTO()
{
    YoneticiAd = "Yönetici",
    YoneticiSoyad = "Hesap",
    YoneticiEposta = "yonetici@gmail.com",
    YoneticiSifre = "yonetici_123"   // saklanırken SHA-256 ile hash'lenir
});
```

Örnek giriş bilgileri: **E-posta:** `yonetici@gmail.com` · **Şifre:** `yonetici_123`

> Kayıt oluşturulduktan sonra bu çağrıyı tekrar yorum satırına alın; aksi hâlde her açılışta yeniden eklenmeye çalışılır.

---

## Proje Yapısı

```text
PersonelTakipSistemi/
├── PersonelTakipSistemi_Entites/        # Domain modelleri
│   └── Model/                           # Base, Personel, Bolum, Adres, Yonetici
│
├── PersonelTakipSistemi_DTO/            # Veri Transfer Nesneleri
│   └── DTOs/                            # Personel · Bolum · Adres · Yonetici
│
├── PersonelTakipSistemi_DataAccess/     # EF Core veri erişim katmanı
│   ├── Context/                         # PersonelDbContext
│   ├── Concrete/                        # Generic + özel Repository'ler
│   ├── Repoistory/                      # Repository arayüzleri
│   └── Migrations/                      # EF Core migration'ları
│
├── PersonelTakipSistemi_Business/       # İş mantığı katmanı
│   ├── Abstract/                        # Servis arayüzleri
│   ├── Concrete/                        # Generic + özel Servisler
│   ├── Config/                          # MapperConfig
│   ├── Mapping/                         # AutoMapper profilleri
│   └── Helper/                          # SifreleHelper
│
└── PersonelTakipSistemi_UI/             # Windows Forms arayüzü
    ├── Formlar/                         # Giriş · Ana Ekran · Personel · Bölüm formları
    ├── Helper/                          # Arayüz yardımcı sınıfları
    └── Resources/                       # Profil görselleri (ProfileImages)
```

---

## Lisans

Bu proje **eğitim / ödev** amacıyla geliştirilmiştir.
