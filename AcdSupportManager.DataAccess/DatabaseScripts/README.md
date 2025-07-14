# ACD Support Manager - Database Scripts

Bu klasördeki SQL scriptleri sırasıyla çalıştırılmalıdır. Aşağıdaki sırayı takip ediniz:

## 🔢 Çalıştırma Sırası

### 1. **01_CreateDatabase.sql**
- **Amaç**: AcdSupportManager database'ini ve Users tablosunu oluşturur
- **İçerik**: 
  - Database oluşturma
  - Users tablosu (Id, UserName, Email, PasswordHash, FullName, CreatedAt, IsActive, Role)
  - Default kullanıcılar (admin, developer, user) ekleme
- **Çalıştırma**: 
  ```sql
  sqlcmd -S localhost -E -i "01_CreateDatabase.sql"
  ```

### 2. **02_UpdateDefaultPasswords.sql**
- **Amaç**: Default kullanıcıların şifrelerini güncellenmiş BCrypt hash'leriyle değiştirir
- **İçerik**:
  - admin: Admin123!
  - developer: Dev123!
  - user: User123!
- **Çalıştırma**:
  ```sql
  sqlcmd -S localhost -d AcdSupportManager -E -i "02_UpdateDefaultPasswords.sql"
  ```

### 3. **03_CreateMenusTable.sql**
- **Amaç**: Menus tablosunu oluşturur ve yeni menü yapısını ekler
- **İçerik**:
  - Menus tablosu (Controller/Action kolonlarıyla)
  - Yeni menü yapısı: Home, Projects, Customers, Definitions
  - Role-based erişim kuralları
  - Performance için index'ler
- **Çalıştırma**:
  ```sql
  sqlcmd -S localhost -d AcdSupportManager -E -i "03_CreateMenusTable.sql"
  ```

## 🎯 Menü Yapısı

### Ana Menüler:
- **Home** (User, Developer, Admin)
- **Projects** (Developer, Admin)  
- **Customers** (Developer, Admin)
- **Definitions** (Admin)
  - Users (Admin)
  - Menus (Admin)
  - Projects (Admin)
  - Customers (Admin)

### Role Erişimleri:
- **User**: Sadece Home
- **Developer**: Home, Projects, Customers
- **Admin**: Tüm menüler (Home, Projects, Customers, Definitions + alt menüler)

## 🚀 Test Hesapları

| Kullanıcı | Şifre | Role | Erişim |
|-----------|-------|------|--------|
| admin | Admin123! | Admin | Tüm menüler |
| developer | Dev123! | Developer | Home, Projects, Customers |
| user | User123! | User | Sadece Home |

## ⚠️ Önemli Notlar

1. **Sıralı Çalıştırma**: Scriptleri mutlaka yukarıdaki sırayla çalıştırın
2. **Database Bağlantısı**: SQL Server'ın localhost'ta çalıştığından emin olun
3. **Yetki**: Çalıştıran kullanıcının database oluşturma yetkisi olmalı
4. **Test Etme**: Her script sonrası test edin

## 🔧 Sorun Giderme

- **Connection Error**: SQL Server çalışıyor mu? Port 1433 açık mı?
- **Permission Error**: Windows Authentication kullanıyor musunuz?
- **Already Exists**: Script'ler tekrar çalıştırılabilir, existing check'ler var 

## 2024-XX-XX: Soft Delete Desteği
- DeployFiles ve DocumentFiles tablolarına IsDeleted (bit, default 0) sütunu eklendi.
- Silme işlemleri artık satırı silmek yerine IsDeleted=1 yapıyor.
- Tüm sorgular IsDeleted=0 filtresiyle güncellendi. 