# Mr. A's Ice-Cream Parlour

ASP.NET Core MVC (.NET 8) website with a real login/register system and an
admin panel for managing the site.

## What was added

- **Database**: EF Core + SQLite (`icecreamparlour.db`, created automatically
  on first run — no separate database server needed).
- **Register / Login**: `/Account/Register` and `/Account/Login`. Passwords
  are hashed with `PasswordHasher<User>` (ASP.NET Core's standard hasher) and
  sessions are handled with cookie authentication.
- **Admin panel** at `/Admin` (only visible/accessible to users with the
  `Admin` role):
  - **Dashboard** — quick stats (users, pending recipes, unread messages, orders).
  - **Users** — promote/demote Admin ↔ Customer, enable/disable, delete.
  - **Recipe Submissions** — approve/reject recipes submitted via "Adding
    Recipe" (approved ones show up on the Free Recipe page automatically).
  - **Contact Messages** — everything submitted via "Contact Us".
  - **Feedback** — everything submitted via "Feedback".
  - **Book Orders** — orders placed via "Order Books", with a status dropdown.
  - **FAQ** — add/edit/delete the questions shown on the public FAQ page.
- All forms that previously said `// TODO: persist to a database` now save
  real rows (Contact, Feedback, Book Orders, Recipe submissions).

## Default admin account

On first run the app seeds one admin account:

- **Email:** `admin@icecreamparlour.com`
- **Password:** `Admin@12345`

You can change these before first run in `appsettings.json` under
`SeedAdmin`, or just log in and change your password later (via the Users
admin page, or by editing the database — there's no self-service "change
password" page yet).

**Change the seeded password before deploying anywhere public.**

## Running the project

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
cd IceCreamParlour
dotnet restore
dotnet run
```

Then open the URL shown in the console (typically `https://localhost:5001`
or `http://localhost:5000`). The SQLite database file is created
automatically the first time the app starts.

To reset all data, stop the app and delete `icecreamparlour.db` (and the
`-shm`/`-wal` files if present) — it will be recreated with fresh seed data
next run.

### Optional: use EF Core migrations instead of auto-create

The app currently calls `Database.EnsureCreated()` on startup, which is
enough to get going with zero setup. If you'd rather manage schema changes
with proper migrations:

```bash
dotnet tool install --global dotnet-ef   # once
dotnet ef migrations add InitialCreate
dotnet ef database update
```

and then swap `DbInitializer`'s `db.Database.EnsureCreated();` for
`db.Database.Migrate();`.

## How roles work

- New accounts created via `/Account/Register` are always `Customer`.
- Admins can promote any user to `Admin` from `/Admin/Users`.
- Admin-only pages are protected with `[Authorize(Roles = "Admin")]`; anyone
  else who tries to visit `/Admin` is redirected to an "Access Denied" page.
