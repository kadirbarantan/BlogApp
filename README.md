# BlogApp ✍️

Bu proje, ASP.NET Core MVC ve Entity Framework Core kullanarak geliştirilmiş, modern ve modüler bir Blog uygulamasıdır. Proje mimarisinde genişletilebilirliği artırmak ve veri erişim standartlarını sağlamak için "Repository Design Pattern" kullanılmıştır.

## 🚀 Projenin Özellikleri

- **Kimlik Doğrulama ve Yetkilendirme:**
  - Sayfa bazlı yetkilendirme ve Cookie Authentication destekli kullanıcı sistemi.
  - Sadece giriş yapmış kullanıcıların yorum yapabilmesi.

- **Gönderi (Post) Yönetimi:**
  - Blog yazılarını listeleme, popüler/yeni yazıları görüntüleme.
  - Gönderi detayları sayfası ve gönderilere resim ekleyebilme desteği.

- **Kategori ve Etiket Sistemi:**
  - Dinamik "Tags Menu" bileşeni (ViewComponents kullanarak).
  - İlgili etikete (`/posts/tag/{tag}`) tıklandığında sadece o etikete ait gönderileri getirme yeteneği.

- **Kullanıcı Etkileşim ve Yorum Sistemi:**
  - Kullanıcıların gönderiler altına yorum ekleyebilmesi.
  - Yorumlarda kullanıcı görsellerinin gösterilmesi.

- **Kullanıcı Profil Sayfaları:**
  - `/profile/{username}` yapısıyla kullanıcıya özel bir sayfada önceki yazılarının ve yorumlarının listelenmesi.

## 🛠 Kullanılan Teknolojiler

- **Backend:** C#, ASP.NET Core MVC (.NET 9.0)
- **Veritabanı ve ORM:** SQLite, Entity Framework Core (Code-First yaklaşımı)
- **Mimari Katmanlar:** Repository Pattern (`IPostRepository`, `IUserRepository` vb.)
- **Frontend / Arayüz:** HTML5, CSS3, Bootstrap 5, Razor View Engine & ViewComponents

## 📁 Kurulum ve Çalıştırma

1. Projeyi bilgisayarınıza klonlayın veya indirin.
2. Terminal üzerinden proje klasörüne (`...\BlogApp\BlogApp`) gidin.
3. Gerekli paketleri geri yüklemek ve uygulamayı başlatmak için uygulamayı derleyin:
   ```bash
   dotnet run
   ```
4. Uygulama, belirtilen lokal adreslerde çalışmaya başlayacaktır (Örn: `http://localhost:5009`).
