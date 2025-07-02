# ACD Support Manager

## Overview

ACD Support Manager, modern ve güvenli bir dosya dağıtım ve yönetim sistemidir. Proje, **ASP.NET 8 MVC** ile geliştirilmiş olup, 4 katmanlı mimari (Core, Business, DataAccess, Web) ve yalnızca **ADO.NET** kullanır (Entity Framework yoktur). Tüm iş mantığı, veri erişimi ve kullanıcı arayüzü katmanları ayrıştırılmıştır. Proje, rol tabanlı erişim, JWT ve cookie authentication, modern Bootstrap 5.3 arayüzü ve güvenli parola yönetimi (BCrypt) içerir.

---

## Setup Instructions

### 1. Database Setup

- `AcdSupportManager.DataAccess/DatabaseScripts/01_CreateDatabase.sql` dosyasını çalıştırarak veritabanını ve tabloları oluşturun.
- Script, `AcdSupportManager` veritabanını, `Users` tablosunu ve varsayılan kullanıcıları (admin, developer, user) oluşturur.

### 2. Connection String

`AcdSupportManager.Web/appsettings.json` dosyasındaki `DefaultConnection` alanını kendi ortamınıza göre güncelleyin:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=localhost;Initial Catalog=AcdSupportManager;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True;Connection Timeout=300;"
  }
}
```

### 3. Client-Side Libraries

LibMan ile istemci kütüphanelerini yükleyin:

```bash
cd AcdSupportManager.Web
libman restore
```

### 4. Build and Run

```bash
dotnet build
dotnet run --project AcdSupportManager.Web
```

---

## Test Accounts

| Username  | Password   | Role      | Description                |
|-----------|------------|-----------|----------------------------|
| admin     | Admin123!  | Admin     | Full system access         |
| developer | Dev123!    | Developer | Can upload/manage files    |
| user      | User123!   | User      | View/download access only  |

---

## Solution Architecture

```
AcdSupportManager/
├── AcdSupportManager.Core/        # Temel varlıklar ve arayüzler
├── AcdSupportManager.Business/    # Servisler, DTO'lar, validasyon
├── AcdSupportManager.DataAccess/  # Repository'ler, SQL, bağlantı yönetimi
└── AcdSupportManager.Web/         # Controller'lar, View'lar, UI, middleware
```

---

## Layer-by-Layer & Component Documentation

### 1. AcdSupportManager.Core

**Amaç:** Tüm domain varlıklarını (Entities) ve katmanlar arası bağımlılıkları azaltan arayüzleri içerir.

#### - Entities/
- **User.cs**: Kullanıcı bilgileri, roller, parola hash'i, tema gibi alanlar.
- **Project.cs**: Proje bilgileri, açıklama, oluşturulma tarihi, ilişkili dosyalar.
- **DeployFile.cs**: Yüklenen dosyaların meta verileri (dosya adı, boyut, proje, yükleyen kullanıcı).
- **Menu.cs**: Dinamik menü sistemi için menü tanımları.

#### - Interfaces/Repositories/
- **IUserRepository.cs**: Kullanıcı CRUD işlemleri, kullanıcı adı/email kontrolü, tema güncelleme.
- **IProjectRepository.cs**: Proje CRUD işlemleri, kullanıcıya göre projeler, aktif projeler.
- **IDeployFileRepository.cs**: Dosya CRUD, proje/kullanıcıya göre dosya listesi, dosya sayısı/alanı.
- **IMenuRepository.cs**: Menü CRUD ve rol bazlı menü sorguları.

#### - Configuration/
- **DatabaseSettings.cs**: Veritabanı bağlantı ayarları.
- **FileUploadSettings.cs**: Maksimum dosya boyutu, izin verilen uzantılar, geçici dizin gibi ayarlar.

---

### 2. AcdSupportManager.Business

**Amaç:** Tüm iş mantığı, servisler, DTO'lar ve validasyon burada bulunur. Controller'lar yalnızca servisleri çağırır.

#### - DTOs/
- **UserDto, CreateUserDto, UpdateUserDto, ChangePasswordDto, ProfileDto**: Kullanıcı işlemleri için veri transfer nesneleri.
- **ProjectDto**: Proje işlemleri için DTO.
- **DeployFileDto, UploadFileDto**: Dosya yükleme ve listeleme için DTO'lar.
- **MenuDto**: Menü işlemleri için DTO.

#### - Services/
- **AuthenticationService.cs**: Giriş, kayıt, parola doğrulama, JWT üretimi, parola hash işlemleri.
- **UserService.cs**: Kullanıcı yönetimi, profil işlemleri, parola değiştirme.
- **ProjectService.cs**: Proje oluşturma, güncelleme, silme, proje dosya sayısı/alanı hesaplama.
- **FileManagementService.cs**: Dosya yükleme, indirme, silme, dosya doğrulama, sıkıştırma, dosya meta verisi yönetimi.
- **MenuService.cs**: Rol bazlı menülerin yönetimi ve sorgulanması.
- **JwtService.cs**: JWT token üretimi ve doğrulama.

#### - Validation/
- **LoginDtoValidator.cs, RegisterDtoValidator.cs, UploadFileDtoValidator.cs**: Giriş, kayıt ve dosya yükleme işlemleri için validasyon kuralları.

#### - Interfaces/
- **IAuthenticationService, IUserService, IProjectService, IFileManagementService, IMenuService, IJwtService**: Servislerin arayüzleri.

---

### 3. AcdSupportManager.DataAccess

**Amaç:** Tüm veri erişim işlemleri, repository pattern ile ADO.NET üzerinden yapılır. SQL injection'a karşı parametreli sorgular zorunludur.

#### - ConnectionFactory/
- **SqlConnectionFactory.cs**: Veritabanı bağlantılarını yöneten singleton sınıf.

#### - Repositories/
- **BaseRepository.cs**: Ortak ADO.NET işlemleri (ExecuteScalar, ExecuteNonQuery, ExecuteReader).
- **UserRepository.cs, ProjectRepository.cs, DeployFileRepository.cs, MenuRepository.cs**: Her varlık için CRUD ve özel sorgular.
  - Örnek: `DeployFileRepository` dosya ekleme, silme, proje bazlı dosya sayısı/alanı, dosya detayları gibi işlemleri içerir.

#### - DatabaseScripts/
- **01_CreateDatabase.sql**: Tüm tablo ve varsayılan veri oluşturma scripti.
- **Diğer SQL dosyaları**: Menü, proje, tema desteği gibi ek scriptler.

---

### 4. AcdSupportManager.Web

**Amaç:** Kullanıcı arayüzü, controller'lar, view'lar, viewcomponent'ler ve middleware burada bulunur.

#### - Controllers/
- **AccountController.cs**: Giriş, kayıt, çıkış, yetkilendirme işlemleri.
- **HomeController.cs**: Ana sayfa ve genel sayfalar.
- **ProjectsController.cs**: Proje ve dosya yönetimi, dosya yükleme/indirme, filtreleme.
- **DeploymentController.cs**: Dosya yükleme, indirme, silme işlemleri (rol bazlı erişim).
- **UsersController.cs**: Kullanıcı yönetimi (sadece admin).
- **MenuManagementController.cs**: Menü yönetimi (sadece admin).
- **ProfileController.cs**: Kullanıcı profil ve ayarları.

#### - Views/
- **Account/**: Login, Register, AccessDenied sayfaları.
- **Home/**: Ana sayfa.
- **Projects/**: Proje ve dosya listeleme, detay, yükleme.
- **MenuManagement/**: Menü yönetimi.
- **Profile/**: Profil ve ayarlar.
- **Shared/**: Ortak layout, navbar, hata sayfaları, partial view'lar.
- **ViewComponents/**: Dinamik menü gibi bileşenler.

#### - Services/
- **DatabaseInitializer.cs**: Uygulama başlatılırken veritabanı ve tabloların varlığını kontrol eder.

#### - wwwroot/
- **css/**: Bootstrap 5.3, özel tema ve kart tabanlı modern stiller.
- **js/**: Toastr.js ile bildirimler, tema yönetimi, dosya yükleme scriptleri.
- **lib/**: Bootstrap, jQuery, Flatpickr gibi kütüphaneler.

#### - appsettings.json
- Tüm bağlantı, JWT, dosya yükleme ve log ayarları burada tutulur.

#### - web.config
- Maksimum dosya boyutu ve request timeout gibi IIS ayarları.

---

## UI/UX & Güvenlik

- **Bootstrap 5.3** ile tamamen responsive ve modern arayüz.
- **Toastr.js** ile toast bildirimler.
- **Kullanıcı rolleri**: Admin, Developer, User.
- **Parola güvenliği**: BCrypt ile hashlenmiş parolalar.
- **JWT ve Cookie Authentication** desteği.
- **Tüm veri erişimi parametreli ve async/await ile yapılır.**

---

## Geliştirici Notları

- Katmanlar arası bağımlılık sadece arayüzler üzerinden sağlanır.
- Controller'lar doğrudan repository ile değil, servisler ile konuşur.
- Her katman kendi sorumluluğunda kod içerir, kod tekrarına izin verilmez.
- SQL scriptleri ve migration işlemleri kod ile birlikte gelir.
- Her yeni özellik için önce test edilir, sonra bir sonraki faza geçilir.

---

Bu dokümantasyon, projeyi eline alan bir yazılımcının tüm katmanları, dosyaları ve işleyişi anlamasını sağlar. 