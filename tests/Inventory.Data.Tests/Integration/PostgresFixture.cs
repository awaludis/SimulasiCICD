using Inventory.DbMigrator;
using Npgsql;
using Testcontainers.PostgreSql;

namespace Inventory.Data.Tests.Integration;

/// <summary>
/// Menyalakan Postgres sungguhan di Docker (Testcontainers) satu kali untuk semua test integrasi,
/// lalu menjalankan SEMUA migrasi. Ini sekaligus membuktikan skrip migrasi valid
/// sebelum dijalankan ke staging/production.
/// </summary>
public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:17-alpine").Build();

    public NpgsqlDataSource DataSource { get; private set; } = null!;

    public string ConnectionString => _container.GetConnectionString();

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();
        var hasil = DatabaseMigrator.Jalankan(ConnectionString);
        if (!hasil.Successful)
        {
            throw new InvalidOperationException("Migrasi gagal: " + hasil.Error?.Message, hasil.Error);
        }

        DataSource = NpgsqlDataSource.Create(ConnectionString);
    }

    public async ValueTask DisposeAsync()
    {
        if (DataSource is not null)
        {
            await DataSource.DisposeAsync();
        }

        await _container.DisposeAsync();
    }
}

[CollectionDefinition(Nama)]
public sealed class GrupPostgres : ICollectionFixture<PostgresFixture>
{
    public const string Nama = "Postgres";
}
