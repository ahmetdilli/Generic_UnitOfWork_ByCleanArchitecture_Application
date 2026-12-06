Here's the improved `README.md` file, incorporating the new content while maintaining the existing structure and information:

# Generic Unit of Work Application

.NET 9 ve ASP.NET Core Web API kullanýlarak geliþtirilen bu proje; Generic Repository ve Unit of Work tasarým desenlerini Clean Architecture yaklaþýmýyla bir araya getiren örnek bir uygulamadýr.

## Ýçindekiler

- [Projenin Amacý](#projenin-amacý)
- [Teknolojiler ve NuGet Paketleri](#teknolojiler-ve-nuget-paketleri)
- [Proje Yapýsý](#proje-yapýsý)
- [Clean Architecture Yaklaþýmý](#clean-architecture-yaklaþýmý)
- [Temel Bileþenler](#temel-bileþenler)
- [Çalýþma Akýþý](#çalýþma-akýþý)
- [Kurulum ve Çalýþtýrma](#kurulum-ve-çalýþtýrma)
- [API Uç Noktalarý](#api-uç-noktalarý)
- [Örnek Ýstekler](#örnek-istekler)
- [Veritabaný Yapýlandýrmasý](#veritabaný-yapýlandýrmasý)
- [Geliþtirme Notlarý](#geliþtirme-notlarý)

## Projenin Amacý

Uygulama, veri eriþim kodunu iþ kurallarýndan ayýrmayý ve tekrar eden CRUD iþlemlerini ortak bir repository üzerinden yönetmeyi amaçlar. Örnek senaryo `Product` varlýðý üzerinden ürün listeleme, ekleme ve silme iþlemlerini içerir.

## Teknolojiler ve NuGet Paketleri

| Paket | Sürüm | Kullaným amacý |
|---|---:|---|
| `Microsoft.EntityFrameworkCore` | `9.0.22` | EF Core temel ORM altyapýsý, `DbContext`, sorgulama ve deðiþiklik takibi |
| `Microsoft.EntityFrameworkCore.InMemory` | `9.0.22` | Geliþtirme ve örnek çalýþtýrmalarýnda bellek içi veritabaný |
| `Microsoft.EntityFrameworkCore.SqlServer` | `9.0.22` | SQL Server saðlayýcýsý; kalýcý veritabanýna geçiþ için |
| `Swashbuckle.AspNetCore` | `9.0.6` | Swagger/OpenAPI dokümantasyonu ve arayüzü |

Paket sürümleri proje dosyalarýndaki mevcut referanslara göre belirtilmiþtir. Uygulama `.NET 9` hedeflemektedir.

## Proje Yapýsý

Generic_UnitOfWork_Application/
??? GenericUnitOfWork.API/
?   ??? Controllers/
?   ??? Services/
?   ??? Program.cs
??? GenericUnitOfWork.Application/
?   ??? Interfaces/
?   ??? ModelDtos/
?   ??? GenericUnitOfWork.Application.csproj
??? GenericUnitOfWork.Domain/
?   ??? Models/
?   ?   ??? Common/
?   ?   ??? Entities/
?   ??? GenericUnitOfWork.Domain.csproj
??? Infrastructure/
    ??? Infra.Persistence/
        ??? Context/
        ??? Repositories/
        ??? UnitOfWorks/
        ??? Migrations/
        ??? Infra.Persistence.csproj

## Clean Architecture Yaklaþýmý

Proje baðýmlýlýklarýn iç katmanlara doðru yönelmesini esas alýr:

API ? Application ? Domain
  ???????????????? Infrastructure ? Application / Domain

### Domain

- Uygulamanýn temel iþ modellerini ve ortak varlýk özelliklerini içerir.
- `BaseEntity`; `Id`, `CreatedDate` ve `ModifiedDate` alanlarýný saðlar.
- Veritabaný, HTTP veya framework ayrýntýlarýna baðýmlý olmamalýdýr.

### Application

- Use-case servislerini ve repository/unit-of-work sözleþmelerini barýndýrýr.
- `IUnitOfWork`, `IGenericRepository<TEntity>` ve servis arayüzleri gibi soyutlamalar bu katmandadýr.
- Ýþ akýþlarý somut veri eriþim teknolojisini bilmeden tanýmlanýr.

### Infrastructure / Persistence

- `ApplicationDbContext`, EF Core repository implementasyonlarý ve transaction yönetimini içerir.
- Application katmanýndaki arayüzleri somutlaþtýrýr.
- SQL Server veya InMemory gibi veri saðlayýcýsý ayrýntýlarý bu katmanda tutulur.

### API

- HTTP isteklerini karþýlayan controller sýnýflarýný, DTO kullanýmýný ve dependency injection kayýtlarýný içerir.
- Controller, doðrudan EF Core veya `DbContext` kullanmak yerine application servisleriyle iletiþim kurar.

Bu yapý, katmanlarýn sorumluluklarýný ayýrýr; test edilebilirliði, bakým yapýlabilirliði ve veri eriþim teknolojisinin deðiþtirilebilirliðini artýrýr.

## Temel Bileþenler

### `BaseEntity`

Tüm repository varlýklarý için ortak temel sýnýftýr. `GenericRepository<TEntity>` yalnýzca `BaseEntity` türevi sýnýflarla çalýþýr. `Id` varsayýlan olarak yeni bir `Guid` ile oluþturulur; `CreatedDate` constructor içinde UTC zamaný ile baþlatýlýr.

### `GenericRepository<TEntity>`

`ApplicationDbContext` ve ilgili `DbSet<TEntity>` üzerinden genel veri eriþimi saðlar. Repository örnekleri baþlatýldýðý `UnitOfWork` içinde entity türüne göre önbelleðe alýnýr.

Desteklenen baþlýca iþlemler:

- Sorgulama: `Query`
- Listeleme: `GetAllAsync`, `GetWhereAsync`
- Tek kayýt: `GetByIdAsync`, `GetFirstOrDefaultAsync`, `GetSingleOrDefaultAsync`
- Kontrol ve sayým: `AnyAsync`, `CountAsync`
- Ekleme: `AddAsync`, `AddRangeAsync`
- Güncelleme: `Update`, `UpdateRange`
- Silme: `Delete`, `DeleteRange`, `DeleteByIdAsync`

Liste ve koþullu sorgular varsayýlan olarak `AsNoTracking()` kullanýr. `GetAllAsync`, `GetFirstOrDefaultAsync`, `GetSingleOrDefaultAsync` ve `GetWhereAsync` metotlarý `queryModifier` aracýlýðýyla filtre, sýralama veya `Include` gibi sorgu deðiþikliklerini destekler. Deðiþikliklerin veritabanýna yazýlmasý repository tarafýndan deðil, `UnitOfWork.SaveChangesAsync()` tarafýndan yapýlýr.

### `UnitOfWork`

Tek bir `ApplicationDbContext` yaþam döngüsü içinde repository kullanýmýný ve deðiþikliklerin birlikte kaydedilmesini yönetir.

- `Repository<TEntity>()`: Entity türü baþýna tek bir generic repository örneði döndürür.
- `SaveChangesAsync()`: Tüm ekleme, güncelleme ve silme deðiþikliklerini tek seferde kaydeder.
- `BeginTransactionAsync()`: Transaction baþlatýr.
- `CommitTransactionAsync()`: Deðiþiklikleri kaydeder, transaction'ý commit eder; hata durumunda rollback yapar.
- `RollbackTransactionAsync()`: Aktif transaction'ý geri alýr.
- `DisposeAsync()`: Aktif transaction kaynaklarýný serbest býrakýr.

### `ApplicationDbContext`

EF Core `DbContext` sýnýfýdýr ve `Product` için `DbSet` tanýmý içerir. `Program.cs` içinde dependency injection ile kaydedilir. Mevcut yapý varsayýlan olarak `GenericUnitOfWorkDb` isimli InMemory veritabanýný kullanýr.

### `ProductService` ve `ProductController`

`ProductService`, `IUnitOfWork` üzerinden ürün repository'sine eriþerek ürün listeleme, ekleme ve silme use-case'lerini yürütür. `ProductController` HTTP isteklerini bu servise yönlendirir; böylece controller veri eriþim ayrýntýlarýndan ayrýlmýþ olur.

## Çalýþma Akýþý

1. Ýstek `ProductController` tarafýndan alýnýr.
2. Controller, `IProductService` üzerinden application servis çaðrýsý yapar.
3. Servis, `IUnitOfWork.Repository<Product>()` ile repository alýr.
4. Repository, EF Core üzerinden sorgu veya deðiþiklik iþlemini gerçekleþtirir.
5. Ekleme ve silme sonrasýnda servis `SaveChangesAsync()` çaðýrýr.
6. API sonucu HTTP yanýtý olarak döndürür.

## Kurulum ve Çalýþtýrma

### Ön koþullar

- .NET 9 SDK
- Visual Studio 2022 veya .NET CLI
- SQL Server yalnýzca SQL Server saðlayýcýsý kullanýlacaksa gereklidir.

### CLI ile çalýþtýrma

dotnet restore
dotnet build
dotnet run --project GenericUnitOfWork.API

Swagger arayüzü geliþtirme ortamýnda `/swagger` adresinden açýlýr. HTTPS portu `launchSettings.json` dosyasýndaki yapýlandýrmaya göre deðiþebilir.

## API Uç Noktalarý

| HTTP metodu | Uç nokta | Açýklama |
|---|---|---|
| `GET` | `/api/Product/all` | Tüm ürünleri getirir |
| `POST` | `/api/Product/add` | Yeni ürün ekler |
| `DELETE` | `/api/Product/delete/{id}` | ID deðerine göre ürün siler |

### Örnek ürün ekleme isteði

POST /api/Product/add
Content-Type: application/json

{
  "name": "Keyboard",
  "price": 1250.50,
  "stock": 20
}

### Örnek cURL

curl -X POST "https://localhost:5001/api/Product/add" \
  -H "Content-Type: application/json" \
  -d '{"name":"Keyboard","price":1250.50,"stock":20}'

## Veritabaný Yapýlandýrmasý

Mevcut `Program.cs` yapýlandýrmasý InMemory saðlayýcýsýný kullanýr:

options.UseInMemoryDatabase("GenericUnitOfWorkDb");


SQL Server'a geçmek için `UseSqlServer` satýrýný etkinleþtirin ve baðlantý dizesini uygulama yapýlandýrmasýna ekleyin:

options.UseSqlServer(
    builder.Configuration.GetConnectionString("DefaultConnection"));

Üretim ortamýnda InMemory saðlayýcýsý yerine kalýcý bir veritabaný, güvenli connection string yönetimi ve uygun EF Core migration süreci kullanýlmalýdýr.

## Geliþtirme Notlarý

- Repository ve Unit of Work yaþam döngüleri dependency injection üzerinden yönetilmelidir.
- Transaction yalnýzca birden fazla iþlemin atomik olarak yürütülmesi gerektiðinde kullanýlmalýdýr.
- API katmanýna entity yerine DTO döndürmek, sözleþmeyi ve veri güvenliðini iyileþtirir.
- Yeni entity'ler `BaseEntity` sýnýfýndan türetilerek generic repository ile kullanýlabilir.
- Ýþ kurallarý controller'a deðil application servislerine eklenmelidir.
- `CancellationToken` destekli asenkron metotlar uzun süren veritabaný iþlemlerinde kullanýlmalýdýr.

This version maintains the original structure while ensuring clarity and coherence throughout the document.