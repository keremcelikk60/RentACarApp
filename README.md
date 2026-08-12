# 🚗 Rent A Car - Araç Kiralama Otomasyonu

Bu proje, ASP.NET Core MVC (C#) ile geliştirilmiş tam kapsamlı, modern ve kurumsal bir Araç Kiralama (Rent A Car) web uygulamasıdır. Kullanıcıların araçları tarih bazlı arayabildiği, rezervasyon yapabildiği ve yöneticilerin tüm süreci şık bir kontrol panelinden yönetebildiği uçtan uca bir sistem sunar.

## ✨ Öne Çıkan Özellikler

### 👤 Kullanıcı (Müşteri) Deneyimi
- **Tarih Bazlı Akıllı Arama:** Kullanıcılar alış ve teslim tarihlerini seçerek o tarihlerde **gerçekten müsait** olan araçları filtreleyebilir. Gelişmiş çakışma (overlap) algoritması ile dolu araçlar gizlenir.
- **Dinamik Filtreleme:** Araçlar Kategori, Vites Türü ve Yakıt Türüne göre anında filtrelenebilir.
- **Modern ve Responsive Arayüz:** Bootstrap 5 ile hazırlanan, mobil cihazlara tam uyumlu kurumsal (mavi/beyaz) UI tasarımı.
- **İletişim Sistemi:** Müşterilerin yetkililerle doğrudan iletişime geçebileceği mesajlaşma altyapısı.

### 🛡️ Yönetici (Admin) Paneli
- **Gelişmiş Dashboard (Kontrol Merkezi):** Toplam araç, müsait araç ve bekleyen rezervasyonları anlık gösteren istatistik ekranı.
- **Araç ve Kategori Yönetimi:** Yeni araçlar ve kategoriler eklenebilir, silinebilir veya güncellenebilir. İçerisinde araç bulunan kategorilerin silinmesini engelleyen güvenlik önlemleri mevcuttur.
- **Rezervasyon Yönetimi:** Gelen kiralama taleplerini onaylama veya reddetme işlemleri.
- **Mesaj Takibi:** Müşterilerden gelen iletişim formu mesajlarını okuma ve silme.

## 🛠️ Kullanılan Teknolojiler
- **Backend:** C#, ASP.NET Core MVC
- **Veritabanı:** Entity Framework Core (Code-First) & SQL Server
- **Frontend:** HTML5, CSS3, JavaScript, Bootstrap 5, Bootstrap Icons
- **Kimlik Doğrulama:** ASP.NET Core Identity (Role-based Authorization)

## 🚀 Kurulum ve Çalıştırma

Projeyi yerel makinenizde çalıştırmak için aşağıdaki adımları izleyin:

1. Bu depoyu klonlayın:
   ```bash
   git clone https://github.com/kullanici-adiniz/RentACarApp.git
   ```
2. Proje dizinine gidin ve Visual Studio (veya VS Code) ile açın.
3. Gerekli kütüphaneleri yükleyin (Visual Studio otomatik yükleyecektir):
   ```bash
   dotnet restore
   ```
4. Veritabanını oluşturmak için Entity Framework Core Migrations'ı çalıştırın:
   ```bash
   dotnet ef database update
   ```
5. Projeyi ayağa kaldırın:
   ```bash
   dotnet run
   ```

*(Not: Varsayılan veritabanı bağlantı dizesi `appsettings.json` içerisinde LocalDB olarak yapılandırılmıştır.)*

## 📸 Ekran Görüntüleri
*(Buraya daha sonra projenin ana sayfası, araç listesi ve admin panelinin ekran görüntülerini ekleyebilirsiniz.)*

---
*Bu proje modern web standartlarına (Clean Code prensipleri) uygun olarak geliştirilmiştir.*
