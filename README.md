# DynamicSqlBuilder

A fluent, expression-tree-based SQL query builder for .NET. Write strongly-typed C# lambdas and get back parameterized SQL — no ORM, no raw string concatenation.

## Features

- Strongly-typed `WHERE`, `SELECT`, `ORDER BY`, `SKIP`/`TAKE` via lambda expressions
- AND / OR connectors between conditions, including grouped OR: `(A OR B) AND C`
- `DISTINCT` support
- Registry-driven dynamic filters — map a JSON-style `{property: {Value, Operator}}` request to SQL without writing lambdas in calling code
- String operators → `LIKE` (`StartsWith`, `EndsWith`, `Contains`)
- `IN (...)` from `List.Contains`
- `IS NULL` / `IS NOT NULL` from null checks
- `BETWEEN` for numeric and date ranges
- Pagination via `TOP` / `OFFSET … FETCH`

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Run the demo

```bash
dotnet run --project src/DynamicSqlBuilder.App
```

---

## SQLite Sample Database

A seed script at [data/seed.sql](data/seed.sql) creates and populates two tables — `Products` (20 rows) and `Orders` (15 rows) — that match the `Product` and `Order` C# models exactly.

### Step 1 — Install the sqlite3 CLI

**Linux (Debian/Ubuntu)**
```bash
sudo apt-get install -y sqlite3
```

**macOS**
```bash
brew install sqlite
```

**Windows**
Download `sqlite-tools-win-x64-*.zip` from [sqlite.org/download](https://www.sqlite.org/download.html) and add the folder to your `PATH`.

### Step 2 — Create the database and load the seed data

Run from the repo root:

```bash
sqlite3 data/dynamicsql.db < data/seed.sql
```

This creates `data/dynamicsql.db` with both tables already populated.

### Step 3 — Verify the data

```bash
sqlite3 data/dynamicsql.db
```

Inside the SQLite prompt:

```sql
-- list tables
.tables

-- check Products
SELECT Id, Name, Category, Price, IsActive FROM Products LIMIT 5;

-- check Orders
SELECT * FROM Orders LIMIT 5;

-- grouped-OR query (matches the WhereOr builder feature)
SELECT * FROM Products
WHERE (Category = 'Electronics' OR Category = 'Books')
  AND Price > 50;

-- exit
.quit
```

### Step 4 (optional) — GUI browser

**DB Browser for SQLite** is a free cross-platform GUI for exploring tables and running queries.

| Platform | Install |
|---|---|
| Linux | `sudo apt-get install -y sqlitebrowser` |
| macOS | `brew install --cask db-browser-for-sqlite` |
| Windows | [sqlitebrowser.org](https://sqlitebrowser.org/) |

Open it and point it at `data/dynamicsql.db`.

### What's in the database

| Table | Rows | Notes |
|---|---|---|
| `Products` | 20 | 5 categories: Electronics, Books, Clothing, Sports. Mix of active/inactive and in/out-of-stock rows |
| `Orders` | 15 | 9 customers, statuses: Completed / Pending / Processing / Cancelled |

`IsActive` is stored as `1`/`0` (SQLite has no native boolean) and dates as ISO-8601 text strings, both of which are compatible with the generated SQL from this builder.