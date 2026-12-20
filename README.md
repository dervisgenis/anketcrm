# AnketPortalı – Anket Hazırlama Portalı

İnternet Programcılığı I dersi proje ödevi (**Final aşaması**).
Kullanıcıların üye olup anket hazırlayabildiği, anketleri doldurabildiği; yöneticinin tüm sistemi bir panelden canlı olarak izlediği web uygulaması.

| Teknoloji | Sürüm |
|---|---|
| ASP.NET Core MVC | **.NET 9.0** |
| Entity Framework Core (SQL Server, Code-First) | 9.0 |
| ASP.NET Core Identity (üyelik + roller) | 9.0 |
| SignalR (yönetim panelinde canlı bildirim) | 9.0 sunucu / 8.0 JS istemcisi |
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
1. `Internet-1.sln` dosyasını Visual Studio ile açın. NuGet paketleri otomatik yüklenir.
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
4. **F5** ile çalıştırın. Uygulama açılışta bekleyen migration'ları uygular; rolleri, giriş hesaplarını ve örnek verileri ekler.

### Ara sınav veritabanından geçiş (Identity)
Final aşamasında kullanıcı tablosu ASP.NET Identity'nin `AspNetUsers` tablosuna taşındı. Ara sınav sürümünde oluşturulmuş eski veritabanı bu yapıyla uyumlu değildir; bir kez sıfırlayın:
```powershell
Drop-Database            # "A" ile onaylayın
```
Ardından projedeki **`Migrations` klasörünü silin** ve 3. adımdaki iki komutu yeniden çalıştırın.

### Demo hesaplar
| Rol | E-posta | Şifre |
|---|---|---|
| Yönetici | `admin@anketportali.com` | `Admin123!` |
| Moderatör | `moderator@anketportali.com` | `Mod123!` |
| Üye | `uye@anketportali.com` | `Uye123!` |

Bu hesaplar `Program.cs` dosyasının başındaki `seedAccounts` listesinde tanımlıdır. Uygulama açılışta listedeki hesapları (veritabanında yoksa) Identity ile oluşturur ve geliştirme ortamında giriş bilgilerini konsola yazar.

Yönetim paneli: `/Admin`

---

## İş Paketleri ve Karşılıkları

### Ara sınav
| İş paketi | Projede nerede? |
|---|---|
| Veritabanının tasarımı | 7 uygulama tablosu: `Categories`, `Surveys`, `Questions`, `QuestionOptions`, `SurveyResponses`, `Answers` + kullanıcılar (`AspNetUsers`). Identity tabloları: `AspNetRoles`, `AspNetUserRoles` vb. |
| Model ve ViewModel'lerin oluşturulması | `Models/Entities/*`, `ViewModels/*` |
| Veritabanı bağlantısı ve Migration işlemleri | `Data/AppDbContext.cs` (`IdentityDbContext`, Fluent API, `HasData` ile kategori seed), `Program.cs`, `Data/DbSeeder.cs` (`MigrateAsync`) |
| Repository yapısının oluşturulması | Her tablo için bir interface + bir sınıf: `UserRepository`, `CategoryRepository`, `SurveyRepository`, `QuestionRepository`, `QuestionOptionRepository`, `SurveyResponseRepository`, `AnswerRepository`. Hepsi ortak CRUD'u `IRepository<T>` / `Repository<T>` tabanından alır; `Program.cs`'te tek tek kayıtlıdır |
| Yönetici (Admin) panelin tasarımı | `Areas/Admin/Views/Shared/_AdminLayout.cshtml`, `wwwroot/css/admin.css` |
| Cookie bazlı oturum açma ve yetkilendirme | Identity oturumu cookie'de tutar: `Program.cs` → `ConfigureApplicationCookie` (giriş/erişim sayfaları, süre, `HttpOnly`). `[Authorize(Roles = ...)]` ile yetkilendirme |
| Yönetici sayfalarının kodlanması | Gösterge Paneli, Anketler, Soru Yönetimi, Anket Sonuçları, Kategoriler, Kullanıcılar, Roller |
| En az bir bölümde AJAX kullanımı | Kategoriler, Soru Yönetimi, Anketler, Kullanıcılar, Roller ve kullanıcı tarafında Anketlerim. İstekler (`$.ajax`) ilgili view'ın `Scripts` bölümünde, cevap veren metotlar controller'da `[AJAX]` açıklamasıyla işaretli |
| Kodların GitHub'a yüklenmesi | Aşağıdaki adımlar |

### Final
| İş paketi | Projede nerede? |
|---|---|
| Kullanıcı arayüzünün tasarımı | `Views/Shared/_Layout.cshtml` (menü, kullanıcı menüsü), `wwwroot/css/site.css`, ortak parçalar: `_SurveyCard`, `_SurveyForm`, `_QuestionList`, `_SurveyResults` |
| Kullanıcı sayfalarının kodlanması | **Anketler** (arama + kategori filtresi), **Anket Doldurma** (tek/çoklu seçim, açık uçlu, zorunlu soru kontrolü, tekrar yanıt engeli), **Anketlerim** (oluştur, düzenle, sorular, sonuçlar, paylaşım bağlantısı), **Profil** ve **Şifre Değiştir**. Controller'lar: `SurveyController`, `MySurveyController`, `AccountController` |
| Yönetici panelinde SignalR kullanımı | `Hubs/AdminHub.cs` (`/hubs/admin`). Yeni yanıt, yeni üye ve yeni anket bildirimleri; gösterge panelinde sayaçlar, bugünün grafiği ve "Son Yanıtlar" listesi sayfa yenilenmeden güncellenir; üst çubukta bağlantı durumu ve çevrimiçi yönetici sayısı. İstemci kodu: `_AdminLayout.cshtml` ve `Areas/Admin/Views/Home/Index.cshtml` |
| ASP.NET Identity üyelik sisteminin kurulumu | `User : IdentityUser<int>`, `AppDbContext : IdentityDbContext`, `Program.cs` → `AddIdentity` (şifre kuralları, benzersiz e-posta, 5 hatalı girişte kilit), `UserManager` / `SignInManager` ile giriş-kayıt (`AccountController`), Türkçe hata mesajları (`Helpers/TurkishIdentityErrorDescriber.cs`), ad soyad claim'i (`Helpers/AppClaimsPrincipalFactory.cs`) |
| Rol (yetki) yönetimi | Roller: **Admin** (tüm panel), **Moderator** (panel; kullanıcı ve rol sayfaları hariç), **User** (site). `Areas/Admin/Controllers/RoleController.cs` (rol ekle/sil), `UserController` (kullanıcıya çoklu rol atama penceresi), `RoleManager` ile |
| Kodların GitHub'da güncellenmesi | Aşağıdaki adımlar |

### Veritabanı şeması

```
AspNetUsers (1) ──< Surveys (N) >── (1) Categories
      │                 │
      │                 ├──< Questions ──< QuestionOptions
      │                 │        │               │
      │                 └──< SurveyResponses     │
      │                          │               │
      │                          └──< Answers >──┘   (Answer → Question, Answer → Option)
      ├──< SurveyResponses (anonim yanıtlarda UserId = NULL)
      └──< AspNetUserRoles >── AspNetRoles
```

- Soru tipleri: Tek Seçim, Çoklu Seçim, Açık Uçlu.
- Çoklu seçimde her işaretlenen şık için ayrı `Answer` satırı tutulur.
- SQL Server'daki "multiple cascade paths" kısıtı nedeniyle `Answer → Question/Option` ilişkileri `Restrict`; silme işlemleri repository içinde transaction ile sırayla yapılır.

---

## Klasör Yapısı

```
Internet-1/
├── Internet-1.sln
└── Internet-1/
    ├── Areas/Admin/
    │   ├── Controllers/        Yönetim paneli controller'ları (AdminBaseController'dan türer)
    │   └── Views/              Yönetim paneli sayfaları
    ├── Controllers/            Genel arayüz: Home, Account, Survey (doldurma), MySurvey (Anketlerim), BaseController
    ├── Data/                   AppDbContext, DbSeeder
    ├── Helpers/                Eşleme (MappingExtensions), rapor oluşturucu, claim/Identity yardımcıları
    ├── Hubs/                   SignalR hub'ı (AdminHub)
    ├── Models/Entities/        Veritabanı tabloları (dosya başına bir sınıf)
    ├── Repositories/
    │   ├── Abstract/           Interface'ler: IRepository<T> + her tablo için I…Repository
    │   └── Concrete/           Sınıflar: Repository<T> + her tablo için …Repository
    ├── ViewModels/             Form ve liste modelleri (dosya başına bir sınıf)
    ├── Views/                  Genel arayüz sayfaları + ortak parçalar (Shared)
    └── wwwroot/css/            site.css, admin.css
```

---

## GitHub'a Yükleme / Güncelleme

İlk yükleme:
```bash
git init
git add .
git commit -m "Ara sınav: veritabanı, repository, cookie auth, admin paneli, AJAX"
git branch -M main
git remote add origin https://github.com/KULLANICI_ADINIZ/Internet-1.git
git push -u origin main
```

Final güncellemesi:
```bash
git add .
git commit -m "Final: Identity, rol yönetimi, kullanıcı sayfaları, SignalR"
git push
```

Visual Studio'dan: *Git › Commit or Stash* ve *Push* ile de yapılabilir.
