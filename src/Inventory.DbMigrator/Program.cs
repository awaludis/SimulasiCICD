using DbUp.Engine.Output;
using Inventory.DbMigrator;

// Pemakaian:
//   dotnet run --project src/Inventory.DbMigrator                 -> jalankan migrasi
//   dotnet run --project src/Inventory.DbMigrator -- --dry-run    -> hanya tampilkan skrip yang akan dijalankan
//   dotnet run --project src/Inventory.DbMigrator -- --verifikasi -> smoke test setelah deploy:
//                                                                     gagal jika masih ada skrip tertunda
//
// Connection string diambil dari environment variable INVENTORY_DB
// (di pipeline diisi dari GitHub Secrets). Default: database lokal docker-compose.
const string DefaultLokal = "Host=localhost;Port=5432;Database=inventory;Username=postgres;Password=postgres";

var connectionString = Environment.GetEnvironmentVariable("INVENTORY_DB");
if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.WriteLine("INVENTORY_DB tidak diisi, memakai database lokal (docker compose).");
    connectionString = DefaultLokal;
}

try
{
    if (args.Contains("--dry-run"))
    {
        var tertunda = DatabaseMigrator.SkripTertunda(connectionString);
        Console.WriteLine(tertunda.Count == 0
            ? "Database sudah up-to-date. Tidak ada skrip baru."
            : $"{tertunda.Count} skrip akan dijalankan:{Environment.NewLine}  " + string.Join(Environment.NewLine + "  ", tertunda));
        return 0;
    }

    if (args.Contains("--verifikasi"))
    {
        var tertunda = DatabaseMigrator.SkripTertunda(connectionString);
        if (tertunda.Count > 0)
        {
            Console.Error.WriteLine($"VERIFIKASI GAGAL: {tertunda.Count} skrip belum dijalankan.");
            return 1;
        }

        var ringkasan = DatabaseMigrator.RingkasanData(connectionString);
        Console.WriteLine($"Verifikasi OK. Skema up-to-date. {ringkasan}");
        return 0;
    }

    var hasil = DatabaseMigrator.Jalankan(connectionString, new ConsoleUpgradeLog());
    if (!hasil.Successful)
    {
        Console.Error.WriteLine($"MIGRASI GAGAL pada skrip '{hasil.ErrorScript?.Name}': {hasil.Error?.Message}");
        return 1;
    }

    Console.WriteLine($"Migrasi selesai. {hasil.Scripts.Count()} skrip dijalankan.");
    return 0;
}
#pragma warning disable CA1031 // Program console: semua error harus menjadi exit code != 0
catch (Exception ex)
#pragma warning restore CA1031
{
    Console.Error.WriteLine("MIGRASI GAGAL: " + ex.Message);
    return 1;
}
