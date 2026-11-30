# AnketPortalı – Anket Hazırlama Portalı

İnternet Programcılığı I dersi proje ödevi (**Ara Sınav aşaması**).
Kullanıcıların hesap oluşturup anket hazırlayabildiği, yöneticinin tüm sistemi bir panelden kontrol ettiği web uygulaması.

| Teknoloji | Sürüm |
|---|---|
| ASP.NET Core MVC | **.NET 9.0** |
| Entity Framework Core (SQL Server, Code-First) | 9.0 |
| Bootstrap / Bootstrap Icons | 5.3 / 1.11 |
| jQuery (AJAX) | 3.7 |
| Chart.js (panel grafikleri) | 4.4 |

---

## Kurulum

### Gereksinimler
- **Visual Studio 2022 – 17.12 veya üzeri** (.NET 9 desteği bu sürümle gelir)
  Kurulumda *"ASP.NET and web development"* iş yükü seçili olmalı.
- **.NET 9 SDK**
- **SQL Server LocalDB** (Visual Studio ile birlikte gelir) veya SQL Server Express

### Adımlar
1. `AnketPortali.sln` dosyasını Visual Studio ile açın. NuGet paketleri otomatik yüklenir.
2. Gerekirse `appsettings.json` içindeki bağlantı cümlesini kendi SQL Server'ınıza göre düzenleyin:
   ```json
   "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=AnketPortaliDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
   ```
   SQL Server Express kullanıyorsanız: `Server=.\\SQLEXPRESS;...`
3. **Migration oluşturun** – *Tools › NuGet Package Manager › Package Manager Console*:
   ```powershell
   Add-Migration InitialCreate
   Update-Database
   ```
   (Komut satırından: `dotnet tool install --global dotnet-ef` sonra
   `dotnet ef migrations add InitialCreate` ve `dotnet ef database update`)
4. **F5** ile çalıştırın. Uygulama açılışta bekleyen migration'ları uygular ve örnek verileri ekler.

### Demo hesaplar
| Rol | E-posta | Şifre |
|---|---|---|
| Yönetici | `admin@anketportali.com` | `Admin123!` |
| Üye | `uye@anketportali.com` | `Uye123!` |

Yönetim paneli: `/Admin`

---

## Ara Sınav İş Paketleri ve Karşılıkları

| İş paketi | Projede nerede? |
|---|---|
| Veritabanının tasarımı | 7 tablo: `Users`, `Categories`, `Surveys`, `Questions`, `QuestionOptions`, `SurveyResponses`, `Answers` (şema aşağıda) |
| Model ve ViewModel'lerin oluşturulması | `Models/Entities/*`, `ViewModels/*` |
| Veritabanı bağlantısı ve Migration işlemleri | `Data/AppDbContext.cs` (Fluent API, ilişkiler, `HasData` ile kategori seed), `Program.cs`, `Data/DbSeeder.cs` (`MigrateAsync`) |
| Repository yapısının oluşturulması | `Repositories/IRepository.cs`, `Repository.cs` (generic) + `UserRepository`, `SurveyRepository`, `QuestionRepository` (özel sorgular) |
| Yönetici (Admin) panelin tasarımı | `Areas/Admin/Views/Shared/_AdminLayout.cshtml`, `wwwroot/css/admin.css` (sol menü, üst bar, mobil uyumlu) |
| Cookie bazlı oturum açma ve yetkilendirme | `Program.cs` (`AddCookie`), `Controllers/AccountController.cs` (Login/Register/Logout), `AdminBaseController` üzerinde `[Authorize(Roles = "Admin")]`, PBKDF2 şifre hash'i (`Helpers/PasswordHelper.cs`) |
| Yönetici sayfalarının kodlanması | Gösterge Paneli, Anketler (liste/filtre/ekle/düzenle/sil), Soru Yönetimi, Anket Sonuçları, Kategoriler, Kullanıcılar |
| En az bir bölümde AJAX kullanımı | **Kategoriler** (tam CRUD AJAX + modal), **Soru Yönetimi** (soru/seçenek ekle-sil, partial view yükleme), **Anketler** (yayın durumu, silme), **Kullanıcılar** (aktif/pasif, rol, silme) – `wwwroot/js/admin/*.js` |
| Kodların GitHub'a yüklenmesi | Aşağıdaki adımlar |

### Veritabanı şeması

```
Users (1) ──< Surveys (N) >── (1) Categories
                 │
                 ├──< Questions ──< QuestionOptions
                 │        │               │
                 └──< SurveyResponses     │
                          │               │
                          └──< Answers >──┘   (Answer → Question, Answer → Option)
Users (1) ──< SurveyResponses (anonim yanıtlarda UserId = NULL)
```

- Soru tipleri: Tek Seçim, Çoklu Seçim, Açık Uçlu.
- Çoklu seçimde her işaretlenen şık için ayrı `Answer` satırı tutulur.
- SQL Server'daki "multiple cascade paths" kısıtı nedeniyle `Answer → Question/Option` ilişkileri `Restrict`; silme işlemleri repository içinde transaction ile sırayla yapılır.

---

## Klasör Yapısı

```
AnketPortali/
├── Areas/Admin/            Yönetim paneli (controller + view)
├── Controllers/            Genel arayüz: Home, Account
├── Data/                   AppDbContext, DbSeeder
├── Helpers/                Şifre hash, claim/enum yardımcıları
├── Models/Entities/        Veritabanı tabloları
├── Repositories/           Generic + özel repository'ler
├── ViewModels/             Form ve liste modelleri
├── Views/                  Genel arayüz görünümleri
└── wwwroot/                css, js (AJAX betikleri)
```

---

## GitHub'a Yükleme

```bash
git init
git add .
git commit -m "Ara sınav: veritabanı, repository, cookie auth, admin paneli, AJAX"
git branch -M main
git remote add origin https://github.com/KULLANICI_ADINIZ/AnketPortali.git
git push -u origin main
```

Visual Studio'dan: *Git › Create Git Repository › GitHub* seçeneği ile de yapılabilir.

---

## Final Aşamasında Yapılacaklar
- Kullanıcı arayüzü: "Anketlerim", anket oluşturma sihirbazı, anket doldurma ve paylaşım bağlantısı
- Yönetici panelinde SignalR (yeni yanıtların canlı bildirimi)
- ASP.NET Identity üyelik sistemine geçiş
- Rol (yetki) yönetimi
- Tanıtım videosu (YouTube)
