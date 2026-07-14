# Cartora Backend API

ASP.NET Core Web API that powers **Cartora** — products, brands, carts, orders, payments, reviews, promotions, and real-time notifications for a multi-role marketplace.

## Roles

- **Customer** — browse, cart/wishlist, checkout, orders, reviews  
- **Seller** — brand onboarding, catalog, inventory, seller orders  
- **Admin** — users, brand verification, categories, promo codes, oversight  

## Stack

- .NET / ASP.NET Core Web API  
- Entity Framework Core + SQL Server  
- JWT authentication + role authorization  
- SignalR notification hub  
- Stripe payments + webhooks  
- Cloudinary (media)  
- Hangfire (background jobs / email queue)  
- Serilog  

## Quick start

```bash
cd Backend
dotnet restore Cartora.slnx
dotnet run --project Cartora/Cartora.csproj
```

Swagger UI is available in Development (see launchSettings for the local HTTPS port). Hangfire dashboard: `/jobs` (credentials from config).

### Database

1. Set `ConnectionStrings:DefaultConnection` (and Hangfire connection if separate).  
2. Apply migrations (`dotnet ef database update` from the `Cartora` project).  
3. Seeded admin email follows your migration data (normalize to your Cartora domain).

## Configuration (`appsettings.json` / User Secrets)

| Section | Purpose |
|---------|---------|
| `ConnectionStrings` | SQL Server |
| `Jwt` | Issuer `Cartora`, audience, signing key, expiry |
| `Cloudinary` | Image upload |
| `Stripe` | Secret key + webhook handling |
| `MailSettings` | Transactional mail |
| `Google:ClientId` | Google sign-in validation |
| `AllowedOrigins` | CORS (e.g. `http://localhost:4200`) |
| `HangFireSettings` | Dashboard basic-auth |

Prefer **User Secrets** or environment variables for keys — do not commit production secrets.

```json
"Jwt": {
  "Issuer": "Cartora",
  "Audience": "Cartora users",
  "ExpiryMinutes": 30
}
```

## Solution layout

```
Backend/
  Cartora.slnx
  Cartora/
    Controllers/
    Services/
    Entities/
    Persistence/
    Hubs/
    Templates/     # email HTML
    Program.cs
```

Namespace root: `Cartora`.

## Main capabilities

- Auth: register, email confirmation, password reset, refresh tokens, Google login  
- Catalog: products, categories, brands, images, reviews  
- Commerce: cart, wishlist, promo codes, orders, Stripe checkout  
- Ops: inventory adjustments, seller/admin order views, notifications over SignalR  
- Jobs: Hangfire-backed email and deferred work  

## Frontend pairing

Point the Angular app `apiUrl` at this host. SignalR: `/hubs/notifications`. CORS must include the SPA origin.

## License / status

Private course / portfolio API for Cartora. Configure your own cloud keys before deploying.
