using Microsoft.Data.Sqlite;

static class DatabaseSeeder
{
    private static readonly string[] Categories =
        ["Electronics", "Books", "Clothing", "Sports", "Home", "Garden", "Toys", "Food", "Automotive", "Beauty"];

    private static readonly string[][] Prefixes =
    [
        ["Pro", "Ultra", "Smart", "Wireless", "Nano", "Digital", "Pixel", "Apex"],
        ["Clean", "Pragmatic", "Effective", "Design", "Learning", "Advanced", "Modern", "Core"],
        ["Trail", "Winter", "Sport", "Flex", "Active", "Urban", "Peak", "Swift"],
        ["Power", "Elite", "Max", "Speed", "Endurance", "Force", "Titan", "Blaze"],
        ["Smart", "Classic", "Premium", "Compact", "Modern", "Essential", "Cozy", "Sleek"],
        ["Eco", "Pro", "All-Season", "Harvest", "Heavy Duty", "Green", "Terra", "Garden"],
        ["Fun", "Creative", "Mini", "Mega", "Adventure", "Stellar", "Magic", "Wild"],
        ["Organic", "Pure", "Natural", "Artisan", "Select", "Farm Fresh", "Rich", "Bold"],
        ["Pro", "Performance", "Heavy Duty", "Premium", "Elite", "Speed", "Shield", "Track"],
        ["Pure", "Radiant", "Natural", "Glow", "Soft", "Revive", "Bloom", "Serene"],
    ];

    private static readonly string[][] Suffixes =
    [
        ["Laptop", "Headphones", "Speaker", "Hub", "Watch", "Tablet", "Monitor", "Charger"],
        ["Code", "Patterns", "Architecture", "Guide", "Handbook", "Principles", "Craft", "Journal"],
        ["Jacket", "Shoes", "Gloves", "Hoodie", "Pants", "Cap", "Shirt", "Vest"],
        ["Mat", "Bands", "Rope", "Weights", "Gloves", "Bag", "Shoes", "Tracker"],
        ["Lamp", "Chair", "Shelf", "Organizer", "Pillow", "Blanket", "Clock", "Rug"],
        ["Hose", "Planter", "Rake", "Trimmer", "Pot", "Trowel", "Sprinkler", "Net"],
        ["Puzzle", "Robot", "Blocks", "Game", "Kit", "Set", "Doll", "Car"],
        ["Coffee", "Tea", "Honey", "Olive Oil", "Pasta", "Sauce", "Spice Mix", "Granola"],
        ["Wax", "Cleaner", "Mat", "Mount", "Cover", "Kit", "Polish", "Adapter"],
        ["Cream", "Serum", "Mask", "Oil", "Lotion", "Toner", "Balm", "Scrub"],
    ];

    private static readonly DateTime _start = new(2022, 1, 1);

    public static void Seed(SqliteConnection conn, int count = 1_000_000)
    {
        EnsureSchema(conn);

        long existing = CountProducts(conn);
        if (existing >= count)
        {
            Console.WriteLine($"Products table already has {existing:N0} rows — nothing to seed.");
            return;
        }

        int toInsert = count - (int)existing;
        var rng = new Random(42);
        int rangeDays = (DateTime.Now - _start).Days;

        var sw = System.Diagnostics.Stopwatch.StartNew();
        Console.WriteLine($"Seeding {toInsert:N0} products (batch size 50 000) ...\n");

        const int batchSize = 50_000;
        int inserted = 0;

        while (inserted < toInsert)
        {
            int batch = Math.Min(batchSize, toInsert - inserted);

            using var tx = conn.BeginTransaction();
            using var cmd = conn.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = """
                INSERT INTO Products (Name, Category, Price, Stock, IsActive, CreatedAt)
                VALUES (@name, @cat, @price, @stock, @active, @date)
                """;

            var pName   = cmd.Parameters.Add("@name",   SqliteType.Text);
            var pCat    = cmd.Parameters.Add("@cat",    SqliteType.Text);
            var pPrice  = cmd.Parameters.Add("@price",  SqliteType.Real);
            var pStock  = cmd.Parameters.Add("@stock",  SqliteType.Integer);
            var pActive = cmd.Parameters.Add("@active", SqliteType.Integer);
            var pDate   = cmd.Parameters.Add("@date",   SqliteType.Text);

            for (int i = 0; i < batch; i++)
            {
                int c       = rng.Next(Categories.Length);
                pName.Value   = $"{Prefixes[c][rng.Next(8)]} {Suffixes[c][rng.Next(8)]} {existing + inserted + i + 1}";
                pCat.Value    = Categories[c];
                pPrice.Value  = Math.Round(rng.NextDouble() * 1995 + 5, 2);
                pStock.Value  = rng.Next(0, 501);
                pActive.Value = rng.Next(10) < 9 ? 1 : 0;   // 90 % active
                pDate.Value   = _start.AddDays(rng.Next(rangeDays))
                                      .AddSeconds(rng.Next(86_400))
                                      .ToString("yyyy-MM-ddTHH:mm:ss");
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
            inserted += batch;

            Console.Write(
                $"\r  {inserted,10:N0} / {toInsert:N0}   " +
                $"{100.0 * inserted / toInsert,5:F1}%   " +
                $"{sw.Elapsed.TotalSeconds:F1}s elapsed    ");
        }

        sw.Stop();
        Console.WriteLine($"\n\nDone — {inserted:N0} rows inserted in {sw.Elapsed.TotalSeconds:F1}s " +
                          $"({inserted / sw.Elapsed.TotalSeconds:F0} rows/sec)");
    }

    private static long CountProducts(SqliteConnection conn)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Products";
        return (long)(cmd.ExecuteScalar() ?? 0L);
    }

    private static void EnsureSchema(SqliteConnection conn)
    {
        // WAL mode gives much faster concurrent writes than the default DELETE journal.
        using var pragma = conn.CreateCommand();
        pragma.CommandText = "PRAGMA journal_mode=WAL; PRAGMA synchronous=NORMAL;";
        pragma.ExecuteNonQuery();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS Products (
                Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                Name      TEXT    NOT NULL,
                Category  TEXT    NOT NULL,
                Price     REAL    NOT NULL,
                Stock     INTEGER NOT NULL DEFAULT 0,
                IsActive  INTEGER NOT NULL DEFAULT 1,
                CreatedAt TEXT    NOT NULL
            );
            CREATE INDEX IF NOT EXISTS idx_products_category ON Products(Category);
            CREATE INDEX IF NOT EXISTS idx_products_price    ON Products(Price);
            CREATE INDEX IF NOT EXISTS idx_products_active   ON Products(IsActive);
            CREATE INDEX IF NOT EXISTS idx_products_stock    ON Products(Stock);
            """;
        cmd.ExecuteNonQuery();
    }
}
