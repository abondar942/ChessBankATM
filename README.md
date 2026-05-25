# ♔ ChessBank ATM

A full-stack chess-themed ATM application built with Vue 3, C# ASP.NET Core 8, and MySQL.

---

## Tech Stack

| Layer    | Technology           |
|----------|----------------------|
| Frontend | Vue 3 + Vite         |
| Backend  | C# ASP.NET Core 8    |
| Database | MySQL 8+             |

---

## Prerequisites

Install these before starting:

1. **Node.js** (v18+) — https://nodejs.org
2. **.NET 8 SDK** — https://dotnet.microsoft.com/download
3. **MySQL 8+** — https://dev.mysql.com/downloads/
4. **VS Code** — with C# Dev Kit and Volar (Vue) extensions

---

## Setup Instructions

### Step 1 — MySQL Database

1. Open MySQL Workbench or your MySQL client
2. Run the setup script:
   ```
   database/setup.sql
   ```
   This creates the `chess_atm` database, tables, and a default account.

**Default Account:**
- Card Number: `4532015112830366`
- PIN: `2013`
- Holder: Magnus Carlsen
- Checking: $2,500.00
- Savings: $10,000.00

### Step 2 — Backend Configuration

Open `backend/appsettings.json` and update your MySQL password:

```json
"DefaultConnection": "Server=localhost;Port=3306;Database=chess_atm;User=root;Password=YOUR_PASSWORD_HERE;"
```

### Step 3 — Install Frontend Dependencies

In a terminal, from the project root:
```bash
cd frontend
npm install
```

---

## Running the Application

You need **two terminals** running simultaneously:

### Terminal 1 — Start the C# Backend
```bash
cd backend
dotnet run --urls http://localhost:5000
```

### Terminal 2 — Start the Vue Frontend
```bash
cd frontend
npm run dev
```

Then open your browser at: **http://localhost:5173**

---

## Using VS Code Tasks

Use `Ctrl+Shift+P` → "Tasks: Run Task":
- **run-backend** — starts the C# API on port 5000
- **run-frontend** — starts the Vue dev server on port 5173
- **install-frontend** — installs npm packages

---

## Application Flow

```
Home Screen
  └─ [Insert Card] button
       └─ PIN Entry (enter: 1234)
            └─ Dashboard
                 ├─ Withdraw (from Checking)
                 ├─ Deposit (to Checking)
                 ├─ Transfer (Checking ↔ Savings)
                 └─ Transaction History
```

---

## API Endpoints

| Method | Endpoint                        | Description              |
|--------|---------------------------------|--------------------------|
| POST   | /api/atm/validate-pin           | Authenticate with PIN    |
| GET    | /api/atm/account/{id}           | Get account details      |
| POST   | /api/atm/withdraw               | Withdraw from checking   |
| POST   | /api/atm/deposit                | Deposit to checking      |
| POST   | /api/atm/transfer               | Transfer between accounts|
| GET    | /api/atm/transactions/{id}      | Get transaction history  |

---

## Project Structure

```
chess-atm/
├── .vscode/
│   ├── launch.json          # Debug configuration
│   └── tasks.json           # VS Code tasks
├── backend/
│   ├── Controllers/
│   │   └── AtmController.cs # API endpoints
│   ├── Data/
│   │   └── DatabaseService.cs # MySQL queries
│   ├── Models/
│   │   └── Models.cs        # Data models & DTOs
│   ├── appsettings.json     # Configuration (set DB password here)
│   ├── ChessATM.csproj      # Project file
│   └── Program.cs           # App entry point
├── database/
│   └── setup.sql            # Database schema + seed data
├── frontend/
│   ├── src/
│   │   ├── assets/main.css  # Global chess theme styles
│   │   ├── components/
│   │   │   └── AmountPanel.vue
│   │   ├── services/
│   │   │   ├── api.js       # Axios API calls
│   │   │   └── store.js     # Reactive state
│   │   ├── views/
│   │   │   ├── HomeView.vue       # Card insert screen
│   │   │   ├── PinView.vue        # PIN entry
│   │   │   ├── DashboardView.vue  # Main ATM operations
│   │   │   └── TransactionsView.vue
│   │   ├── App.vue
│   │   └── main.js
│   ├── index.html
│   ├── package.json
│   └── vite.config.js
└── chess-atm.code-workspace
```

---

## Security Notes

- PINs are stored as SHA-256 hashes in the database
- All operations use MySQL transactions for data integrity
- CORS is configured to only allow the Vue dev server origin
- In production, use HTTPS and environment variables for secrets
