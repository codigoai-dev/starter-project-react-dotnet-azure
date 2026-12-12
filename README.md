# Free React + ASP.NET Core + Azure SQL Starter Template

A free React + ASP.NET Core + Azure SQL starter template and boilerplate for building websites or web apps with an AI coding agent. The starter project separates app wiring, core capabilities and optional features. A skeleton, not a finished product: no theme, content or optional features are included.

[Free React + ASP.NET Core + Azure SQL starter template: details and setup](https://codigoai.dev/library/stacks/react-dotnet-azure).

Related: [React + ASP.NET Core + SQL Server](https://github.com/codigoai-dev/starter-project-react-dotnet-sqlserver) · [Angular + ASP.NET Core + Azure SQL](https://github.com/codigoai-dev/starter-project-angular-dotnet-azure) · [React + Spring Boot](https://github.com/codigoai-dev/starter-project-react-springboot-postgres) · [All starter templates](https://codigoai.dev/library/stacks).

It keeps code in the right place. It doesn't check that the code works or is secure, so review what gets built.

**Stack:** React (TypeScript), ASP.NET Core (C#), Azure SQL. No UI library or ORM.

**Build tool:** Vite comes set up for the React frontend. You can replace it; `core/` and `features/` stay where they are.

**Search engines:** fixed public pages are built into real HTML. Pages showing database content get a proper title and description, but their content loads in the browser. If search traffic to that content is central, a server-rendered starter suits better.

## Structure

```
app/        wiring only: server, page rendering, menu, sitemap, error messages
core/       the project's essentials (home, products, checkout...) plus shared plumbing
features/   optional extras, one folder each (a payment method, reviews, a blog)
scripts/    new, remove, replace, switch, migrate, check
```

- **Core** is what the project can't work without. It works on its own.
- **Features** can be added, removed, turned off or swapped. They use core; core never uses them. A feature fills slots that core pages offer.
- Core and every feature have the same shape: `manifest.json`, `frontend/`, `backend/` (with `db/migrations`). The manifest creates the pages, menu links, icons and slot content, so nothing is wired by hand.
- Why: files have assigned places, changes stay inside one folder, parts can be removed or replaced safely, and people can work on separate features without conflicts. The build checks these rules.

## Run

Needs the .NET SDK (10 or newer), Node.js 24+, and an Azure SQL database once you store data. The first build downloads the C# libraries.

```bash
git clone https://github.com/codigoai-dev/starter-project-react-dotnet-azure.git
cd starter-project-react-dotnet-azure
npm install
npm run dev
```

Open http://localhost:3000 for a short manual page (`welcome.html`). Delete it when you build the home page. For production: `npm run build`, then `npm start` (set `PORT` or `ASPNETCORE_URLS` to change the address).

## Add things

```bash
npm run new -- core products products   # a core page
npm run new -- pay_card --slot checkout.payment   # a feature that fills a slot
npm run new -- docs docs                # a feature with a public page
npm run remove -- docs                  # remove a feature cleanly
```

Turn a feature off with `"enabled": false` in its manifest. Upgrade one beside the working version with `npm run replace` and `npm run switch`.

## Database

```bash
cp .env.example .env     # put your connection string in it
npm run migrate          # creates the tables and loads any sample data
```

No database yet? In the Azure portal, create a **SQL database** named `app`:

1. Check the price before creating it. Azure has offered a free serverless option; choose it if you see it.
2. Under the server's networking settings, allow your own IP address.
3. Copy the server name, user and password into `.env`.

A paused serverless database takes up to about a minute to answer the first request.

This starter doesn't set up hosting. To run it on Azure or elsewhere, set `DATABASE_URL` and `SITE_URL` (the exact public address; form posts from it are accepted) there, and keep `core/`, `features/`, `dist/` and `welcome.html` beside the app, which is started from the project folder.

## Where things go

- Site name, description, private mode: `core/site.json` (`"mode": "private"` keeps the whole project out of search engines).
- Colors, fonts, spacing, error-page look: `core/frontend/styles/theme.css`.
- Menu and footer markup: `core/frontend/shell/`.
- Fixed text or data: `content/` in the module. Tests: `*.test.ts` or `*Test.cs` beside the code.
- Agents: read `AGENTS.md`.

## License

MIT, see `LICENSE`. Made by Aileen Suarez. See more at [codigoai.dev](https://codigoai.dev).
