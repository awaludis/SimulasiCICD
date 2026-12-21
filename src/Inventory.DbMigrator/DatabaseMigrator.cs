using System.Reflection;
using DbUp;
using DbUp.Engine;
using DbUp.Engine.Output;

namespace Inventory.DbMigrator;

/// <summary>
/// Membungkus DbUp. DbUp mencatat skrip yang sudah dijalankan di tabel <c>schemaversions</c>,
/// sehingga setiap skrip hanya dijalankan SATU kali di setiap database.
/// </summary>
public static class DatabaseMigrator
{
    public static UpgradeEngine BuatEngine(string connectionString, IUpgradeLog? log = null)
    {
        var builder = DeployChanges.To
            .PostgresqlDatabase(connectionString)
            .WithScriptsEmbeddedInAssembly(Assembly.GetExecutingAssembly(), nama => nama.EndsWith(".sql", StringComparison.OrdinalIgnoreCase))
            // Satu skrip = satu transaksi. Jika skrip gagal, perubahannya dibatalkan seluruhnya.
            .WithTransactionPerScript();

        builder = log is null ? builder.LogToNowhere() : builder.LogTo(log);
        return builder.Build();
    }

    /// <summary>Daftar skrip yang belum pernah dijalankan di database tujuan.</summary>
    public static IReadOnlyList<string> SkripTertunda(string connectionString) =>
        BuatEngine(connectionString).GetScriptsToExecute().Select(s => s.Name).ToList();

    /// <summary>Query sederhana untuk smoke test: memastikan tabel utama bisa dibaca.</summary>
    public static string RingkasanData(string connectionString)
    {
        using var koneksi = new Npgsql.NpgsqlConnection(connectionString);
        koneksi.Open();
        using var cmd = new Npgsql.NpgsqlCommand(
            "SELECT (SELECT count(*) FROM kategori) AS kategori, (SELECT count(*) FROM produk) AS produk", koneksi);
        using var r = cmd.ExecuteReader();
        r.Read();
        return $"Jumlah kategori: {r.GetInt64(0)}, produk: {r.GetInt64(1)}.";
    }

    public static DatabaseUpgradeResult Jalankan(string connectionString, IUpgradeLog? log = null) =>
        BuatEngine(connectionString, log).PerformUpgrade();
}
