using System.Data;
using Inventory.DbMigrator;
using Npgsql;

namespace Inventory.Data.Tests.Integration;

[Collection(GrupPostgres.Nama)]
[Trait("Category", "Integration")]
public class MigrasiTests(PostgresFixture db)
{
    [Fact]
    public void Migrasi_di_database_kosong_berhasil_dan_bisa_diulang()
    {
        // Buat database baru yang benar-benar kosong.
        var namaDb = "migrasi_" + Guid.NewGuid().ToString("N")[..8];
        using (var koneksi = db.DataSource.OpenConnection())
        using (var cmd = new NpgsqlCommand($"CREATE DATABASE {namaDb}", koneksi))
        {
            cmd.ExecuteNonQuery();
        }

        var cs = new NpgsqlConnectionStringBuilder(db.ConnectionString) { Database = namaDb }.ConnectionString;

        var pertama = DatabaseMigrator.Jalankan(cs);
        Assert.True(pertama.Successful, pertama.Error?.Message);
        Assert.NotEmpty(pertama.Scripts);

        // Dijalankan ulang: tidak boleh ada skrip yang dieksekusi dua kali.
        Assert.Empty(DatabaseMigrator.SkripTertunda(cs));
        var kedua = DatabaseMigrator.Jalankan(cs);
        Assert.True(kedua.Successful);
        Assert.Empty(kedua.Scripts);
    }

    [Fact]
    public void Seed_kategori_awal_tersedia()
    {
        var tabel = new KategoriRepository(db.DataSource).AmbilSemua();
        var nama = tabel.AsEnumerable().Select(r => r.Field<string>(KolomKategori.Nama)).ToList();
        Assert.Contains("Elektronik", nama);
        Assert.Contains("Alat Tulis", nama);
    }
}
