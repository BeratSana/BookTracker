# 📚 BookTracker - Kişisel Kitap Takip Uygulaması


**BookTracker**, kişisel kitap koleksiyonunuzu yönetmenizi, okuma durumlarınızı takip etmenizi ve yeni kitaplar keşfetmenizi sağlayan modern bir web uygulamasıdır. Google Books API entegrasyonu ile binlerce kitaba anında erişim sağlar.

## 🌟 Özellikler

### 📖 Kitap Yönetimi
- ✅ **Kitap Ekleme**: Google Books API ile otomatik kitap arama ve ekleme
- ✅ **Manuel Kitap Ekleme**: API'de bulunmayan kitapları manuel olarak ekleme
- ✅ **Kitap Durumu Takibi**: Okumak istiyorum, Okuyorum, Okudum, Yarım bıraktım
- ✅ **Hızlı Durum Değişikliği**: Tek tıkla kitap durumu güncelleme
- ✅ **Kitap Detayları**: Sayfa sayısı, yazar, yayın tarihi, ISBN bilgileri
- ✅ **Kitap Kapağı**: Otomatik kapak resmi yükleme ve görüntüleme

### 📊 İstatistikler ve Analiz
- 📈 **Kişisel İstatistikler**: Okunan kitap sayısı, okuma hızı, favori kategoriler
- 📊 **Dashboard**: Görsel grafikler ve okuma trendleri
- 🎯 **Hedef Takibi**: Aylık/yıllık okuma hedefleri
- 📅 **Okuma Takvimi**: Başlama ve bitirme tarihleri

### 👤 Kullanıcı Yönetimi
- 🔐 **Güvenli Giriş**: ASP.NET Core Identity ile güvenli kimlik doğrulama
- 🔒 **Rol Tabanlı Yetkilendirme**: Admin ve User rolleri
- 📱 **Responsive Tasarım**: Tüm cihazlarda mükemmel görünüm

### 🔍 Arama ve Keşif
- 🔎 **Google Books API**: Milyonlarca kitap arasında arama
- 🏆 **Popüler Kitaplar**: Trend olan kitapları keşfetme
- 📚 **Kategori Filtreleme**: Tür ve kategori bazında filtreleme
- 🎯 **Akıllı Öneriler**: Okuma geçmişinize göre kitap önerileri

### ⭐ Değerlendirme ve Notlar
- ⭐ **5 Yıldızlı Değerlendirme**: Kitap puanlama sistemi
- 💝 **Favori İşaretleme**: En sevdiğiniz kitapları favori olarak işaretleme
- 📝 **Kişisel Notlar**: Kitap hakkında notlar ve yorumlar
- 📖 **Okuma İlerlemesi**: Şu anda okunan kitaplar için ilerleme takibi

## 🚀 Teknolojiler

### Backend
- **ASP.NET Core 9.0** - Modern web framework
- **Entity Framework Core** - ORM ve veritabanı yönetimi
- **SQLite** - Hafif ve güvenilir veritabanı
- **ASP.NET Core Identity** - Kullanıcı kimlik doğrulama ve yetkilendirme
- **AutoMapper** - Object mapping
- **Newtonsoft.Json** - JSON işlemleri

### Frontend
- **Bootstrap 5** - Modern CSS framework
- **FontAwesome** - İkon kütüphanesi
- **jQuery** - JavaScript kütüphanesi
- **Chart.js** - Grafik ve istatistik görselleştirme
- **Toast Notifications** - Kullanıcı bildirimleri

### API Entegrasyonu
- **Google Books API** - Kitap arama ve bilgi alma
- **HttpClient** - HTTP istekleri
- **JSON Serialization** - API veri işleme

## 📋 Gereksinimler

- **.NET 9.0 SDK** veya üzeri
- **Visual Studio 2022** veya **Visual Studio Code**
- **Git** - Versiyon kontrolü

## 🛠️ Kurulum

### 1. Projeyi Klonlayın
```bash
git clone https://github.com/yourusername/BookTracker.git
cd BookTracker
```

### 2. Bağımlılıkları Yükleyin
```bash
dotnet restore
```

> **Not**: Bu proje migration dosyaları ve veritabanı dosyası olmadan paylaşılmıştır. İlk çalıştırmada migration'ları oluşturmanız gerekmektedir.

### 3. Migration'ları Oluşturun
```bash
dotnet ef migrations add InitialCreate
```

### 4. Veritabanını Oluşturun
```bash
dotnet ef database update
```

### 5. Uygulamayı Çalıştırın
```bash
dotnet run
```

### 6. Tarayıcıda Açın
```
http://localhost:5000
```

## 👤 Varsayılan Hesaplar

Uygulama ilk çalıştırıldığında otomatik olarak oluşturulan hesaplar:

> **Önemli**: Veritabanı oluşturulduktan sonra uygulama ilk kez çalıştırıldığında bu hesaplar otomatik olarak oluşturulacaktır.

### Admin Hesabı
- **Email**: admin@booktracker.com
- **Şifre**: Admin123!
- **Rol**: Admin (Tam yetki)

### Demo Kullanıcı
- **Email**: demo@email.com
- **Şifre**: Demo123!
- **Rol**: User (Normal kullanıcı)

## 📱 Kullanım Kılavuzu

### 🏠 Ana Sayfa
- **Dashboard**: Kişisel istatistikler ve son eklenen kitaplar
- **Hızlı Erişim**: Kitap arama ve manuel ekleme butonları
- **Şu Anda Okunanlar**: Aktif okuma listesi

### 📚 Kütüphane Yönetimi
1. **Kitap Ekleme**:
   - "Kitap Ara" butonuna tıklayın
   - Google Books API'de arama yapın
   - İstediğiniz kitabı seçin ve kütüphaneye ekleyin

2. **Durum Güncelleme**:
   - Kitap kartındaki "Hızlı Durum" dropdown'ını kullanın
   - Durum anında güncellenir ve istatistikler yenilenir

3. **Kitap Düzenleme**:
   - "Düzenle" butonuna tıklayın
   - Notlar, puanlama, tarihler ekleyin
   - Değişiklikleri kaydedin

### 🔍 Kitap Arama
- **Google Books API**: Milyonlarca kitap arasında arama
- **Filtreleme**: Durum, kategori, yazar bazında filtreleme
- **Sıralama**: Tarih, isim, popülerlik bazında sıralama

### 📊 İstatistikler
- **Kişisel Dashboard**: Okuma istatistikleri ve grafikler
- **Yıllık Raporlar**: Okuma performansı analizi
- **Kategori Dağılımı**: En çok okunan türler

## 🏗️ Proje Yapısı

```
BookTracker/
├── Areas/
│   └── Admin/                 # Admin paneli
│       ├── Controllers/       # Admin controller'ları
│       ├── Views/            # Admin view'ları
│       └── Models/           # Admin model'leri
├── Controllers/              # Ana controller'lar
├── Data/                     # Veritabanı context
├── Migrations/               # Entity Framework migrations (ilk kurulumda boş)
├── Models/                   # Entity model'leri
├── Services/                 # Business logic servisleri
├── ViewModels/              # View model'leri
├── Views/                    # Razor view'ları
├── wwwroot/                 # Statik dosyalar
│   ├── css/                 # CSS dosyaları
│   ├── js/                  # JavaScript dosyaları
│   └── images/              # Resim dosyaları
└── Program.cs               # Uygulama başlangıç noktası
```

## 🔧 Konfigürasyon

### appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=BookTracker.db"
  },
  "GoogleBooksApi": {
    "BaseUrl": "https://www.googleapis.com/books/v1/",
    "ApiKey": "YOUR_API_KEY"
  }
}
```

> **Not**: `BookTracker.db` dosyası migration'lar çalıştırıldıktan sonra otomatik olarak oluşturulacaktır.

### Google Books API Kurulumu
1. [Google Cloud Console](https://console.cloud.google.com/)'a gidin
2. Yeni bir proje oluşturun
3. Books API'yi etkinleştirin
4. API anahtarı oluşturun
5. `appsettings.json` dosyasına API anahtarınızı ekleyin

## 🚀 Deployment


### Docker (Opsiyonel)
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["BookTracker.csproj", "./"]
RUN dotnet restore "BookTracker.csproj"
COPY . .
RUN dotnet build "BookTracker.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "BookTracker.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BookTracker.dll"]
```

## 🔒 Güvenlik

- **HTTPS**: Tüm iletişim şifrelenmiş
- **CSRF Protection**: Anti-forgery token'ları
- **Input Validation**: Tüm kullanıcı girdileri doğrulanır
- **SQL Injection Protection**: Entity Framework ile güvenli sorgular
- **XSS Protection**: Razor view engine ile otomatik encoding