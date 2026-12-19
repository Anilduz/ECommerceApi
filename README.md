# ECommerceApi

[![CI](https://github.com/Anilduz/ECommerceApi/actions/workflows/ci.yml/badge.svg)](https://github.com/Anilduz/ECommerceApi/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)

A layered e-commerce REST API built with ASP.NET Core: products, users and orders with stock control.

🇹🇷 [Türkçe açıklama](#türkçe)

## Highlights

- **Layered design**: Controllers → Services (business rules) → Repositories (data access behind interfaces)
- **DTOs** for input, entities kept internal; validation with data annotations
- **Business rules** in services: an order checks the user and product, rejects insufficient stock and calculates the total
- **Global exception middleware** maps domain exceptions to HTTP status codes (`NotFoundException` → 404, `InsufficientStockException` → 400)
- **In-memory repositories** behind interfaces, so a database (EF Core, Dapper…) can be plugged in without touching services
- **Swagger UI** and an `.http` file for manual testing
- **Integration tests** with `WebApplicationFactory`

## Endpoints

| Method | Route | Description |
|---|---|---|
| GET | `/products` | List products |
| GET | `/products/{id}` | Get a product |
| POST | `/products` | Create a product |
| PUT | `/products/{id}/stock` | Update stock |
| POST | `/users` | Create a user (unique e-mail) |
| GET | `/users/{id}` | Get a user |
| POST | `/orders` | Place an order |
| GET | `/orders/user/{userId}` | A user's orders |

## Run

```bash
dotnet run --project src/ECommerceApi
```

Swagger UI: `http://localhost:5204/swagger`

## Test

```bash
dotnet test
```

## Structure

```
src/ECommerceApi
├── Controllers/     HTTP layer
├── Services/        business rules
├── Repositories/    data access interfaces + in-memory implementations
├── Entities/  Dtos/  Exceptions/
└── Middlewares/     global exception handling
tests/ECommerceApi.Tests
```

## Türkçe

**ECommerceApi**, ASP.NET Core ile yazılmış katmanlı bir e-ticaret REST API'sidir. Ürün, kullanıcı ve sipariş yönetimini stok kontrolüyle birlikte sunar.

### Öne çıkanlar

- **Katmanlı mimari**: Controller → Service (iş kuralları) → Repository (interface arkasında veri erişimi).
- Girdi için **DTO**'lar kullanılır, entity'ler dışarı açılmaz; doğrulama data annotation'larla yapılır.
- **İş kuralları** servis katmanında: sipariş verilirken kullanıcı ve ürün kontrol edilir, stok yetersizse sipariş reddedilir ve toplam tutar hesaplanır.
- **Global exception middleware**, domain hatalarını HTTP durum kodlarına çevirir (`NotFoundException` → 404, `InsufficientStockException` → 400).
- Repository'ler şimdilik bellek içi; interface arkasında oldukları için servislere dokunmadan EF Core, Dapper gibi bir veritabanı katmanı takılabilir.
- Elle test için **Swagger UI** ve `.http` dosyası, otomatik test için `WebApplicationFactory` ile **entegrasyon testleri**.

### Endpoint'ler

Ürünler (`/products`: listeleme, getirme, ekleme, stok güncelleme), kullanıcılar (`/users`: benzersiz e-posta ile kayıt, getirme) ve siparişler (`/orders`: sipariş verme, kullanıcının siparişlerini listeleme). Ayrıntılar yukarıdaki tabloda.

### Çalıştırma ve test

```bash
dotnet run --project src/ECommerceApi
dotnet test
```

Swagger arayüzü: `http://localhost:5204/swagger`
