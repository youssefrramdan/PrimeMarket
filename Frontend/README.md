# Cartora Frontend

Angular storefront for **Cartora** — a multi-vendor marketplace where shoppers browse brands, sellers manage catalog & stock, and admins oversee users, orders, and promotions.

## What this app does

| Role | Main surfaces |
|------|----------------|
| Customer | Catalog, product details, cart, wishlist, checkout (Stripe), orders, notifications |
| Seller | Brand registration, seller dashboard, products & inventory, order fulfillment |
| Admin | Users, brands verification, categories, promo codes, platform orders |

## Stack

- Angular 21 + TypeScript
- Bootstrap 5 + custom CSS (teal brand theme)
- RxJS services + Angular signals
- SignalR (live notifications)
- Stripe.js Elements (checkout)
- Google One Tap (optional sign-in)
- Leaflet (maps where used)
- ngx-toastr

## Quick start

```bash
cd Frontend
npm install
npm start
```

App runs at `http://localhost:4200`. Point `apiUrl` at a running Cartora API (see environments below).

### Scripts

| Command | Purpose |
|---------|---------|
| `npm start` | Dev server |
| `npm run build` | Production build |
| `npm test` | Unit tests |

## Environment

Edit:

- `src/environments/environment.development.ts` — local / staging API
- `src/environments/environment.ts` — production API

```ts
export const environment = {
  production: false,
  apiUrl: 'https://your-cartora-api.example.com',
};
```

Keep Stripe publishable keys and Google client IDs out of git when possible; use your own values for local runs.

## App layout (high level)

```
src/app/
  features/     # home, cart, auth, seller request, dashboards…
  shared/       # navbar, footer, guards, interceptors, services, models
  layouts/      # shell layouts per area
```

Guards separate guest, authenticated, and role-based routes (`Customer` / `Seller` / `Admin`).

## Brand & UI

- Product name: **Cartora**
- Logo: `public/Logo.png`
- Accent palette: teal (`#0d9488`) on soft mint surfaces
- Fonts: Fraunces (display) + Outfit (UI) via Google Fonts in `styles.css`

## Talking to the backend

REST under `{apiUrl}/api/...` plus SignalR hub `{apiUrl}/hubs/notifications`. Auth uses JWT (Bearer) via the auth interceptor; refresh handling lives in the auth service.

## Notes

- Static assets live in `public/` (logo, favicon, redirects for hosting).
- For a matching API, open the sibling `Backend` folder and follow its README.
