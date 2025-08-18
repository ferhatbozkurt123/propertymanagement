# REMS - Real Estate Management System

## 🏗️ **Proje Açıklaması**

REMS (Real Estate Management System), gayrimenkul yönetimi için geliştirilmiş modern bir web uygulamasıdır. Sistem, mülk sahipleri ve yöneticiler için kapsamlı gayrimenkul yönetim araçları sunar.

## 🚀 **Teknolojiler**

### **Backend**
- **.NET 8** - ASP.NET Core Web API
- **Entity Framework Core** - ORM
- **PostgreSQL** - Veritabanı
- **JWT** - Kimlik doğrulama
- **Swagger** - API dokümantasyonu

### **Frontend**
- **Angular 15** - Frontend framework
- **TypeScript** - Programlama dili
- **Bootstrap 5** - UI framework
- **OpenLayers** - Harita entegrasyonu
- **RxJS** - Reactive programming

## 📁 **Proje Yapısı**

```
REMS-Project/
├── Backend/
│   └── REMS.API/          # .NET Web API
├── Frontend/
│   └── REMS-Frontend/     # Angular uygulaması
└── Database/               # Veritabanı scriptleri
```

## 🛠️ **Kurulum**

### **Backend Kurulumu**
```bash
cd Backend/REMS.API
dotnet restore
dotnet run
```

### **Frontend Kurulumu**
```bash
cd Frontend/REMS-Frontend
npm install
npm start
```

## 🌐 **API Endpoints**

- **Authentication:** `/api/user/login`, `/api/user/register`
- **Properties:** `/api/property/all`, `/api/property/my-properties`
- **Users:** `/api/user/all`, `/api/user/register`
- **Logs:** `/api/logs/all`

## 🔐 **Kullanıcı Rolleri**

- **Admin:** Tüm sistem yönetimi
- **User:** Kendi mülklerini yönetimi

## 📊 **Özellikler**

- ✅ Kullanıcı kimlik doğrulama ve yetkilendirme
- ✅ Mülk ekleme, düzenleme, silme
- ✅ Mülk arama ve filtreleme
- ✅ Harita entegrasyonu
- ✅ Excel/PDF export
- ✅ Sistem logları
- ✅ Alan analizi

## 🚧 **Geliştirme Durumu**

- [x] Backend API geliştirme
- [x] Frontend temel yapısı
- [x] Kullanıcı yönetimi
- [x] Mülk yönetimi
- [x] Dashboard
- [ ] Harita entegrasyonu
- [ ] Raporlama sistemi

## 👥 **Geliştirici**

**Ferhat Bozkurt** - [GitHub](https://github.com/ferhatbozkurt123)

## 📄 **Lisans**

Bu proje MIT lisansı altında lisanslanmıştır.
