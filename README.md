# 🚀 E-Ticaret Sipariş Yönetimi API — Clean Architecture (.NET 10)

[![CI](https://github.com/CengizhanSirin/ECommerceOrderManagementAPI/actions/workflows/ci.yml/badge.svg)](https://github.com/CengizhanSirin/ECommerceOrderManagementAPI/actions/workflows/ci.yml)

Ürün, stok, alışveriş sepeti, sipariş ve ödeme süreçlerini yönetmek için ASP.NET Core ve .NET 10 ile geliştirilmiş bir REST API projesidir. API'yi yönetmek için Blazor WebAssembly ile yazılmış bir admin paneli de bulunur.

Bu projeyi Clean Architecture, domain kuralları, CQRS ve harici servis entegrasyonlarıyla backend geliştirme pratiği yapmak için geliştirdim. Projede stok rezervasyonu, kupon doğrulama, JWT ile kimlik doğrulama, ödeme işlemleri ve asenkron e-posta bildirimleri bulunur.

---

## 📌 Projenin Özellikleri

| Alan | İşlevler |
| --- | --- |
| Kimlik doğrulama | Kayıt, giriş, JWT erişim token'ları, refresh token ve çıkış işlemleri |
| Katalog | Ürün, kategori ve marka yönetimi; filtreleme ve sayfalama ile ürün listeleme |
| Stok | Stok artırma ve azaltma, rezervasyon, rezervasyon serbest bırakma, yeniden sipariş seviyeleri ve hareket geçmişi |
| Adresler | Müşteri adresleri, varsayılan teslimat ve fatura adresi tercihleri |
| Alışveriş sepeti | Ürün ekleme, miktar güncelleme ve ürün silme; kullanılabilir stok kontrolü |
| Siparişler | Sepetten sipariş oluşturma, ürün ve adres bilgilerinin sipariş anındaki kopyalarını saklama, sipariş durumunu yönetme |
| Kuponlar | Yüzdelik ve sabit tutarlı indirimler, geçerlilik tarihleri, minimum sipariş tutarı ve kullanım limitleri |
| Ödemeler | Iyzico entegrasyonu, başarılı ve başarısız ödeme kayıtları, mevcut başarılı ödeme kontrolü |
| Bildirimler | Başarılı ödeme olayları, veritabanında outbox kayıtları, RabbitMQ ve MailKit ile e-posta gönderimi; gönderilemeyen bildirimleri tekrar gönderme veya yok sayma |
| Dashboard | Admin için sipariş, ciro, düşük stok ve gönderilemeyen bildirim özetleri |
| Admin paneli | Blazor WebAssembly ile sipariş, katalog, stok, kupon ve bildirim yönetimi |
| Güvenlik ve izleme | Giriş ve kimlik doğrulama endpoint'lerinde rate limiting, `/health` ile SQL Server ve RabbitMQ sağlık kontrolü |

---

## 🛠️ Kullanılan Teknolojiler

| Teknoloji | Kullanım amacı |
| --- | --- |
| .NET 10 / ASP.NET Core Web API | HTTP endpoint'leri ve uygulama altyapısı |
| Entity Framework Core / SQL Server | Veri erişimi, yapılandırmalar ve migration'lar |
| ASP.NET Core Identity / JWT | Kullanıcı yönetimi ve kimlik doğrulama |
| MediatR | Command ve query işlemlerinin handler'lara yönlendirilmesi |
| FluentValidation | İstek doğrulama |
| RabbitMQ | Asenkron mesajlaşma |
| Iyzico | Ödeme entegrasyonu |
| MailKit | SMTP üzerinden e-posta gönderimi |
| Swagger / OpenAPI | API dokümantasyonu ve endpoint'leri deneme |
| xUnit / Moq / coverlet.collector | Unit testler, mock nesneler ve kod kapsamı toplama |
| Docker / Docker Compose | API, SQL Server ve RabbitMQ'nun birlikte çalıştırılması |
| Blazor WebAssembly | Admin paneli arayüzü |
| GitHub Actions | Her push ve pull request'te derleme ve unit testlerin çalıştırılması |

NuGet paket sürümleri `Directory.Packages.props` dosyasında merkezi olarak yönetilir. DTO ve domain nesneleri arasındaki dönüşümler kod içinde açıkça yapılır.

---

## 🧱 Proje Mimarisi

Uygulama, sorumlulukları ayrı projelere ayıran Clean Architecture yaklaşımını kullanır.

Aşağıdaki oklar projelerin birbirine olan referanslarını gösterir:

```mermaid
flowchart TD
    API[API] --> Application[Application]
    API --> Persistence[Persistence]
    API --> Infrastructure[Infrastructure]
    Persistence --> Application
    Infrastructure --> Application
    Application --> Domain[Domain]
    Persistence --> Domain
    Infrastructure --> Domain
```

### 🔹 Domain

`src/ECommerceOrderManagement.Domain`

- Entity ve aggregate root sınıfları
- `Money` gibi value object'ler
- Stok rezervasyonu ve sipariş durum geçişleri gibi iş kuralları
- Domain event'ler

### 🔹 Application

`src/ECommerceOrderManagement.Application`

- MediatR command, query ve handler'ları
- Repository, ödeme, kimlik doğrulama ve diğer servis interface'leri
- Request/response modelleri ve DTO'lar
- FluentValidation validator'ları ve validation pipeline
- `Result` ve `Result<T>` modelleri

### 🔹 Persistence

`src/ECommerceOrderManagement.Persistence`

- Uygulama DbContext'i ve EF Core entity yapılandırmaları
- Repository ve sorgu implementasyonları
- Unit of Work ve transaction yönetimi
- Uygulama migration'ları
- Audit bilgileri, soft delete interceptor'ı ve outbox kayıtları

### 🔹 Infrastructure

`src/ECommerceOrderManagement.Infrastructure`

- ASP.NET Core Identity ve Identity migration'ları
- JWT üretimi ve refresh token işlemleri
- Iyzico ödeme entegrasyonu
- MailKit ile e-posta gönderimi
- RabbitMQ publisher ve consumer yapıları
- Outbox arka plan servisi

### 🔹 API

`src/ECommerceOrderManagement.API`

- Controller'lar ve HTTP istek/yanıt modelleri
- Authentication ve authorization pipeline
- Global exception handler ve Problem Details yanıtları
- Swagger ve dependency injection yapılandırması

### 🔹 Admin Paneli

`src/ECommerceOrderManagement.AdminPanel`

- Blazor WebAssembly uygulaması; API'ye yalnızca HTTP üzerinden bağlanır, diğer projelere referansı yoktur
- Admin rolüyle giriş, token'ların tarayıcıda saklanması ve süresi dolan erişim token'ının refresh token ile yenilenmesi
- Dashboard, sipariş, ürün, kategori, marka, stok, kupon ve gönderilemeyen bildirim sayfaları
- Üst bardaki bildirim zili, gönderilemeyen bildirim sayısını 60 saniyede bir yeniler

### 🔹 Test Projeleri

| Proje | Kapsam |
| --- | --- |
| `tests/ECommerceOrderManagement.UnitTests` | Domain kuralları ve application handler davranışları |
| `tests/ECommerceOrderManagement.IntegrationTests` | SQL Server üzerinde eşzamanlılık ve dashboard sorguları; health check ve rate limiting davranışı |

Domain projesi diğer uygulama projelerine bağımlı değildir. Application katmanındaki handler'lar interface'leri kullanır; bu interface'lerin uygulamaları Persistence ve Infrastructure katmanlarında bulunur. Command ve query işlemleri, tek bir API uygulaması içinde MediatR ile ayrılır.

---

## 🔄 Sipariş ve Ödeme Akışı

1. Müşteri sepete ürün ekler. Ürün eklenirken veya miktar güncellenirken kullanılabilir stok kontrol edilir.
2. Sipariş oluşturulurken sepet, müşteriye ait adresler, aktif ürünler ve kullanılabilir stok tekrar kontrol edilir. Kupon kullanılıyorsa geçerlilik tarihleri, minimum tutar ve kullanım limitleri doğrulanır.
3. Sipariş kaydedilirken ürün ve adres bilgilerinin o andaki kopyaları saklanır, stok rezerve edilir ve sepet temizlenir.
4. Ödeme handler'ı sipariş tutarını Iyzico'ya gönderir. Başarılı yanıtta ödeme `Succeeded`, sipariş ise `Paid` durumuna geçer. Reddedilen ödeme hata sebebiyle kaydedilir; sipariş `Pending` durumunda kalır.
5. Başarılı ödeme, `PaymentSucceededDomainEvent` olayını oluşturur. Bu olay uygulama verileriyle birlikte outbox'a kaydedilir. Arka plan servisi olayı RabbitMQ'ya gönderir; mesajı alan consumer, onay e-postasını gönderir.

Desteklenen sipariş durum geçişleri:

| Mevcut durum | İşlem | Yeni durum |
| --- | --- | --- |
| `Pending` | Başarılı ödeme | `Paid` |
| `Pending` | Siparişi iptal etme | `Cancelled` |
| `Paid` | Hazırlamaya başlama | `Processing` |
| `Processing` | Kargoya verme | `Shipped` |
| `Shipped` | Teslim etme | `Delivered` |

Bekleyen bir sipariş iptal edildiğinde stok rezervasyonu serbest bırakılır.

Outbox mesajlarının yayınlanmasında ve consumer tarafından işlenmesinde yeniden deneme mekanizmaları bulunur. Consumer'ın deneme limitini aşan mesajlar dead-letter kuyruğuna gönderilir. E-posta gönderimi asenkrondur; ödeme isteği tamamlandıktan sonra gerçekleşebilir.

---

## ✅ Doğrulama ve Hata Yönetimi

Beklenen uygulama sonuçları `Result` ve `Result<T>` modelleriyle döndürülür. Kayıt bulunamaması, stok yetersizliği veya aynı kupon kodunun kullanılması gibi durumlar bu yapı üzerinden ele alınır.

FluentValidation kontrolleri, MediatR pipeline üzerinden handler çalışmadan önce uygulanır. Yakalanmamış exception'lar ise `GlobalExceptionHandler` tarafından loglanır ve istemciye Problem Details biçiminde hata yanıtı gönderilir.

---

## 🗑️ Audit ve Soft Delete

EF Core interceptor'ı, `AuditableEntity` türündeki kayıtların oluşturulma ve güncellenme zamanlarını yönetir. `SoftDeletableAggregateRoot` kullanan modellerde silme işlemi fiziksel silme yerine kaydın silinmiş olarak işaretlenmesine dönüştürülür.

---

## 🐳 Docker ile Kurulum

### Gereksinimler

- Docker Compose destekleyen bir Docker kurulumu. Windows üzerinde Linux container'ları kullanan Docker Desktop uygundur.
- Projeyi yerelde derlemek veya testleri çalıştırmak için .NET 10 SDK.
- Ödeme işlemlerini denemek için Iyzico sandbox bilgileri.
- E-posta gönderimini denemek için bir SMTP hesabı.

Repository'yi klonlayın veya indirin. Ardından `ECommerceOrderManagementAPI.slnx` dosyasının bulunduğu klasörde terminal açın.

### 1. Ortam değişkenlerini ayarlayın

Repository'nin ana klasöründeki `.env.example` dosyasını `.env` adıyla kopyalayın. PowerShell için:

```powershell
Copy-Item .env.example .env
```

Docker Compose tarafından kullanılan değerleri doldurun:

| Değişken | Açıklama |
| --- | --- |
| `SQL_SA_PASSWORD` | SQL Server yönetici parolası; SQL Server gereksinimlerini karşılayan güçlü bir parola kullanın |
| `DATABASE_NAME` | Uygulama veritabanının adı |
| `RABBITMQ_USERNAME` | RabbitMQ kullanıcı adı |
| `RABBITMQ_PASSWORD` | RabbitMQ parolası |
| `JWT_SECRET_KEY` | HS256 için en az 32 bayt uzunluğunda, rastgele üretilmiş imzalama anahtarı |
| `IYZICO_API_KEY` | Iyzico sandbox API anahtarı |
| `IYZICO_SECRET_KEY` | Iyzico sandbox gizli anahtarı |
| `EMAIL_USERNAME` | SMTP kullanıcı adı |
| `EMAIL_PASSWORD` | SMTP parolası veya sağlayıcıya özel uygulama parolası |
| `EMAIL_FROM_EMAIL` | Gönderen e-posta adresi |
| `ADMIN_EMAIL` | Açılışta oluşturulacak yönetici hesabının e-posta adresi (isteğe bağlı) |
| `ADMIN_PASSWORD` | Yönetici hesabının parolası; Identity parola kurallarını karşılamalıdır (isteğe bağlı) |

`src/ECommerceOrderManagement.API/appsettings.Development.json` dosyasındaki gizli olmayan ayarları kontrol edin. Özellikle `Iyzico:BaseUrl`, `Email:Host` ve `Email:Port` değerlerinin kullandığınız sandbox ve SMTP sağlayıcısıyla uyumlu olduğundan emin olun.

API, başlangıçta e-posta ayarlarını doğrular. Bu nedenle yalnızca diğer endpoint'leri deneyecek olsanız bile SMTP alanları dolu olmalıdır. Gerçek ödeme ve e-posta işlemleri için geçerli servis bilgileri gerekir. Gizli bilgileri yerel ortamınızda tutun; `.env` dosyası Git takibinin dışındadır.

### 2. Servisleri başlatın

```bash
docker compose up --build -d
```

Docker Compose; API, SQL Server ve RabbitMQ servislerini başlatır. `Database:ApplyMigrationsOnStartup` ayarı etkin olduğu için API açılışta hem uygulama hem de Identity migration'larını uygular. Bu iki DbContext aynı SQL Server veritabanını kullanır; migration geçmişleri ayrı tablolarda tutulur.

Container durumlarını ve API loglarını kontrol edin:

```bash
docker compose ps -a
```

```bash
docker compose logs --tail=100 api
```

### 3. Swagger'ı açın

| Servis | Yerel adres |
| --- | --- |
| Swagger UI | http://localhost:8080/swagger/index.html |
| API | http://localhost:8080 |
| RabbitMQ yönetim paneli | http://localhost:15672 |
| SQL Server | `localhost,1434` |

RabbitMQ yönetim paneline `.env` dosyasındaki kullanıcı bilgileriyle giriş yapabilirsiniz. Swagger, Docker Compose'un kullandığı Development ortamında etkindir.

Servisleri durdurmak için:

```bash
docker compose down
```

SQL Server ve RabbitMQ verileri isimlendirilmiş Docker volume'larında saklanır ve bu komuttan sonra korunur.

---

## 💻 Docker Olmadan Yerel Geliştirme

API'yi Visual Studio veya `dotnet run` ile çalıştırmak için bu yolu kullanabilirsiniz. Gizli bilgiler [User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) ile saklanır; bu değerler repository'ye girmez.

### 1. RabbitMQ'yu başlatın

API açılışta RabbitMQ'ya bağlanır; RabbitMQ çalışmıyorsa arka plan servisleri hata verir ve API kapanır. Yalnızca RabbitMQ container'ını başlatmak yeterlidir:

```powershell
docker compose up -d rabbitmq
```

Bu komut da `.env` dosyasındaki `RABBITMQ_USERNAME` ve `RABBITMQ_PASSWORD` değerlerini kullanır.

### 2. User Secrets değerlerini ayarlayın

`src/ECommerceOrderManagement.API` klasöründe aşağıdaki anahtarları kendi değerlerinizle ayarlayın:

```powershell
dotnet user-secrets set "Jwt:SecretKey" "<en-az-32-bayt-rastgele-anahtar>"
```

| Anahtar | Açıklama |
| --- | --- |
| `ConnectionStrings:SqlServer` | Kendi SQL Server veya LocalDB bağlantınız; `appsettings.Development.json` içindeki değeri ezer |
| `Database:ApplyMigrationsOnStartup` | `true` yapılırsa API açılışta migration'ları uygular |
| `Jwt:SecretKey` | JWT imzalama anahtarı |
| `RabbitMq:UserName`, `RabbitMq:Password` | `.env` dosyasındaki RabbitMQ bilgileriyle aynı olmalı |
| `Iyzico:ApiKey`, `Iyzico:SecretKey` | Iyzico sandbox bilgileri |
| `Email:Username`, `Email:Password`, `Email:FromEmail` | SMTP bilgileri |
| `AdminUser:Email`, `AdminUser:Password` | Açılışta oluşturulacak yönetici hesabı (isteğe bağlı) |

### 3. API'yi çalıştırın

```powershell
dotnet run --project src/ECommerceOrderManagement.API --launch-profile https
```

API `https://localhost:7122` adresinde çalışır. Swagger: https://localhost:7122/swagger

---

## 🖥️ Admin Paneli

Admin paneli, API'den ayrı çalışan bir Blazor WebAssembly uygulamasıdır. Yalnızca `Admin` rolündeki kullanıcılar giriş yapabilir.

1. API'nin çalıştığından ve bir yönetici hesabı bulunduğundan emin olun (`AdminUser` ayarları).
2. Paneli başlatın:

```powershell
dotnet run --project src/ECommerceOrderManagement.AdminPanel --launch-profile https
```

3. Tarayıcıda https://localhost:7200 adresini açın ve yönetici hesabıyla giriş yapın.

| Ayar | Dosya | Varsayılan |
| --- | --- | --- |
| Panelin bağlandığı API adresi | `src/ECommerceOrderManagement.AdminPanel/wwwroot/appsettings.json` → `ApiBaseUrl` | `https://localhost:7122/` |
| API'nin izin verdiği panel adresleri (CORS) | `src/ECommerceOrderManagement.API/appsettings.Development.json` → `Cors:AllowedOrigins` | `https://localhost:7200`, `http://localhost:5200` |

API'yi Docker ile çalıştırıyorsanız `ApiBaseUrl` değerini `http://localhost:8080/` olarak değiştirin. Panel tarayıcıda çalıştığı için `wwwroot/appsettings.json` dosyasındaki her değer kullanıcı tarafından görülebilir; bu dosyaya gizli bilgi yazılmamalıdır.

| Sayfa | İşlevler |
| --- | --- |
| Dashboard | Sipariş durumlarına göre sayılar, toplam ciro, düşük ve tükenmiş stok, gönderilemeyen bildirim uyarısı |
| Siparişler | Durum ve arama filtresi; hazırlama, kargoya verme, teslim etme ve gerekçeyle iptal |
| Katalog | Ürün, kategori ve marka ekleme, düzenleme, silme |
| Stok | Stok artırma/azaltma, yeniden sipariş seviyesi, türe göre filtrelenebilen hareket geçmişi |
| Kuponlar | Kupon oluşturma, kullanım oranı ve geçerlilik durumu |
| Bildirimler | Gönderilemeyen e-postaları tekrar gönderme veya yok sayma |

---

## 📚 Swagger ve API Kullanımı

İstek şemaları ve endpoint açıklamaları Swagger üzerinden incelenebilir. Temel bir deneme akışı:

1. `POST /api/auth/register` ile kayıt olun, ardından `POST /api/auth/login` ile giriş yapın.
2. Dönen erişim token'ını Swagger'daki **Authorize** alanına yapıştırın.
3. Bir kategori, ürün ve ürüne ait stok kaydı oluşturun.
4. Müşteri adresi oluşturun ve `POST /api/cart/items` ile ürünü sepete ekleyin.
5. Kaydettiğiniz adres ID'lerini kullanarak `POST /api/orders` ile sipariş oluşturun.
6. Iyzico sandbox ayarları tamamlandıktan sonra `POST /api/payments/pay-order` ile ödeme isteği gönderin.
7. Siparişi sorgulayarak durumunu inceleyin. SMTP ayarları doğruysa başarılı ödeme sonrasında arka plandaki consumer onay e-postasını gönderir.

Yeni kayıt olan kullanıcılara `Customer` rolü atanır. Kupon, stok, dashboard ve bildirim yönetimi gibi endpoint'ler `Admin` rolü gerektirir. Roller migration ile eklenir. `AdminUser:Email` ve `AdminUser:Password` ayarları doluysa API açılışta bu bilgilerle bir yönetici hesabı oluşturur ve `Admin` rolünü atar; boşsa bu adım atlanır. Projede örnek katalog verisi bulunmaz.

| Endpoint grubu | Adres |
| --- | --- |
| Kimlik doğrulama | `/api/auth` |
| Katalog | `/api/products`, `/api/categories`, `/api/brands` |
| Stok | `/api/inventory`, `/api/products/{productId}/inventory` |
| Adresler | `/api/addresses` |
| Alışveriş sepeti | `/api/cart` |
| Siparişler | `/api/orders` |
| Ödemeler | `/api/payments` |
| Kuponlar | `/api/coupons` |
| Dashboard | `/api/dashboard` |
| Gönderilemeyen bildirimler | `/api/notifications/failed` |
| Sağlık kontrolü | `/health` |

### API Ekran Görüntüleri

<details>
<summary>Swagger endpoint'lerini görüntüle</summary>

**Adres, kimlik doğrulama, marka ve kategori işlemleri**

![Swagger: Adres, kimlik doğrulama, marka ve kategori endpoint'leri](docs/images/swagger-auth-catalog.png)

**Kupon, dashboard, stok ve bildirim işlemleri**

![Swagger: Kupon, dashboard, stok ve bildirim endpoint'leri](docs/images/swagger-coupons-notifications.png)

**Sipariş, ödeme ve ürün stoğu işlemleri**

![Swagger: Sipariş, ödeme ve ürün stoğu endpoint'leri](docs/images/swagger-orders-payments.png)

**Ürün ve alışveriş sepeti işlemleri**

![Swagger: Ürün ve alışveriş sepeti endpoint'leri](docs/images/swagger-products-cart.png)

</details>

---

## 🧪 Testler

### Unit Testler

![61 başarılı unit test sonucu](docs/images/unit-tests.png)

Unit test projesinde domain kurallarını, handler davranışlarını ve bildirim kayıtlarını kapsayan **61 test senaryosu** bulunur:

| Alan | Test sayısı |
| --- | ---: |
| Inventory | 18 |
| Orders | 14 |
| Notifications | 10 |
| Payments | 6 |
| ShoppingCart | 5 |
| Catalog ve Money | 4 |
| Coupons | 4 |
| **Toplam** | **61** |

Bu testler; rezerve edilmiş stoğun korunması, sepetteki aynı ürünün miktarlarının birleştirilmesi, sipariş toplamının hesaplanması ve durum geçişleri, tekrar eden kupon kodlarının reddedilmesi, başarılı ödemesi bulunan sipariş için ödeme servisinin tekrar çağrılmaması ve gönderilemeyen bildirimlerin tekrar gönderilmesi gibi davranışları kontrol eder.

Unit testler, GitHub Actions üzerinde her push ve pull request'te otomatik olarak çalışır (`.github/workflows/ci.yml`). Aynı workflow solution'ı Release modunda derler ve derleme uyarılarını hata olarak kabul eder.

Handler testlerinde repository'ler, unit of work, mevcut kullanıcı ve ödeme servisi için Moq kullanılır. Testler SQL Server, RabbitMQ veya harici ödeme/e-posta servislerine ihtiyaç duymadan çalışır.

Repository'nin ana klasöründe çalıştırın:

```bash
dotnet test tests/ECommerceOrderManagement.UnitTests/ECommerceOrderManagement.UnitTests.csproj
```

Projeyi Release modunda derlemek ve unit testleri çalıştırmak için:

```bash
dotnet build ECommerceOrderManagementAPI.slnx --configuration Release
```

```bash
dotnet test tests/ECommerceOrderManagement.UnitTests/ECommerceOrderManagement.UnitTests.csproj --configuration Release --no-build
```

### Integration Testler

Ayrı bir projede bulunan integration testler, gerçek SQL Server veritabanı üzerinde stok, sipariş ve refresh token işlemlerindeki eşzamanlılık davranışını ve dashboard sorgularını kontrol eder. Health check ve rate limiting testleri ise veritabanı gerektirmeden test sunucusu üzerinde çalışır.

Çalıştırmadan önce:

- Uygulama ve Identity migration'larının uygulandığı ayrı bir test veritabanı hazırlayın.
- `ECOMMERCE_INTEGRATION_TEST_CONNECTION_STRING` ortam değişkenini bu veritabanının bağlantı bilgisiyle ayarlayın.
- Stok testi için gerekli veriyi hazırlayın: `InventoryConcurrencyTests`, içindeki sabit `ProductId` değerine ait bir stok kaydının mevcut olmasını bekler. Bu ID'yi test veritabanınızdaki stok kaydı bulunan bir ürünün ID'siyle değiştirin veya beklenen kaydı oluşturun.

```bash
dotnet test tests/ECommerceOrderManagement.IntegrationTests/ECommerceOrderManagement.IntegrationTests.csproj
```

Yalnızca unit testleri çalıştırmak için doğrudan unit test projesini belirten komutu kullanın. Solution genelinde `dotnet test` çalıştırmak integration testleri de başlatır ve bu testlerin veritabanı hazırlığını gerektirir.

---

## 👨‍💻 Geliştirici

**Cengizhan Şirin**