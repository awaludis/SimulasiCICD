using System.Reflection;
using Microsoft.Extensions.Configuration;

namespace Inventory.WinForms;

/// <summary>
/// Urutan sumber konfigurasi (yang belakangan menimpa yang sebelumnya):
///   1. appsettings.json        : ikut di-commit / ikut rilis, TANPA password
///   2. appsettings.Local.json  : dibuat di komputer pengguna, berisi connection string asli (di-.gitignore)
///   3. Environment variable    : INVENTORY_DB (connection string), INVENTORY_LINGKUNGAN
/// </summary>
public sealed class Konfigurasi
{
    public const string NamaFileLokal = "appsettings.Local.json";

    public required string Lingkungan { get; init; }

    public required string? ConnectionString { get; init; }

    public static string FolderAplikasi => AppContext.BaseDirectory;

    public static string Versi =>
        typeof(Konfigurasi).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
            .Split('+')[0] ?? "0.0.0";

    public bool IsProduction => string.Equals(Lingkungan, "Production", StringComparison.OrdinalIgnoreCase);

    public static Konfigurasi Muat()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(FolderAplikasi)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile(NamaFileLokal, optional: true)
            .AddEnvironmentVariables(prefix: "INVENTORY_")
            .Build();

        return new Konfigurasi
        {
            Lingkungan = config["LINGKUNGAN"] ?? config["Lingkungan"] ?? "Development",
            ConnectionString = config["DB"] ?? config.GetConnectionString("Inventory"),
        };
    }

    private static readonly System.Text.Json.JsonSerializerOptions _opsiJson = new() { WriteIndented = true };

    public static void SimpanConnectionStringLokal(string connectionString)
    {
        var json = System.Text.Json.JsonSerializer.Serialize(
            new { ConnectionStrings = new { Inventory = connectionString } }, _opsiJson);
        File.WriteAllText(Path.Combine(FolderAplikasi, NamaFileLokal), json);
    }
}
