using System.Data;

namespace Inventory.Data.Tests.Integration;

[Collection(GrupPostgres.Nama)]
[Trait("Category", "Integration")]
public class KategoriRepositoryTests(PostgresFixture db)
{
    private KategoriRepository Repo => new(db.DataSource);

    private static string Unik(string awalan) => $"{awalan} {Guid.NewGuid():N}"[..30];

    private static DataRow Tambah(DataTable t, string nama, string? deskripsi = null)
    {
        var r = t.NewRow();
        r[KolomKategori.Nama] = nama;
        r[KolomKategori.Deskripsi] = (object?)deskripsi ?? DBNull.Value;
        t.Rows.Add(r);
        return r;
    }

    private DataRow? Cari(string nama) =>
        Repo.AmbilSemua().AsEnumerable().SingleOrDefault(r => r.Field<string>(KolomKategori.Nama) == nama);

    [Fact]
    public void Tambah_ubah_hapus_kategori()
    {
        var nama = Unik("Kat");
        var t = Repo.AmbilSemua();
        var baris = Tambah(t, nama, "awal");
        Assert.True((int)baris[KolomKategori.Id] < 0); // id sementara

        Assert.Equal(1, Repo.Simpan(t));
        Assert.True((int)baris[KolomKategori.Id] > 0); // id asli dari database
        Assert.Equal(DataRowState.Unchanged, baris.RowState);

        // Ubah
        var t2 = Repo.AmbilSemua();
        var b2 = t2.Rows.Find(baris[KolomKategori.Id])!;
        b2[KolomKategori.Deskripsi] = "diubah";
        Repo.Simpan(t2);
        Assert.Equal("diubah", Cari(nama)![KolomKategori.Deskripsi]);

        // Hapus
        var t3 = Repo.AmbilSemua();
        t3.Rows.Find(baris[KolomKategori.Id])!.Delete();
        Repo.Simpan(t3);
        Assert.Null(Cari(nama));
    }

    [Fact]
    public void Nama_duplikat_ditolak_dengan_pesan_ramah()
    {
        var t = Repo.AmbilSemua();
        Tambah(t, "Elektronik"); // sudah ada dari seed

        var ex = Assert.Throws<DataAccessException>(() => Repo.Simpan(t));
        Assert.Equal("Nama kategori sudah dipakai.", ex.Message);
    }

    [Fact]
    public void Validasi_gagal_tidak_menyentuh_database_dan_menandai_baris()
    {
        var t = Repo.AmbilSemua();
        var baris = Tambah(t, "  ");

        Assert.Throws<ValidasiException>(() => Repo.Simpan(t));
        Assert.True(baris.HasErrors);
        Assert.Equal(DataRowState.Added, baris.RowState);
    }

    [Fact]
    public void Jika_satu_baris_gagal_semua_dibatalkan_dan_perubahan_tidak_hilang()
    {
        var namaBaru = Unik("Rollback");
        var t = Repo.AmbilSemua();
        var valid = Tambah(t, namaBaru);
        Tambah(t, "Elektronik"); // duplikat -> gagal

        Assert.Throws<DataAccessException>(() => Repo.Simpan(t));

        Assert.Null(Cari(namaBaru));                          // transaksi di-rollback
        Assert.Equal(DataRowState.Added, valid.RowState);      // perubahan pengguna masih ada
    }

    [Fact]
    public void Kategori_yang_dipakai_produk_tidak_bisa_dihapus()
    {
        var kategori = Repo.AmbilSemua();
        var kat = Tambah(kategori, Unik("Dipakai"));
        Repo.Simpan(kategori);

        var produkRepo = new ProdukRepository(db.DataSource);
        var produk = produkRepo.AmbilSemua("tidak-ada-yang-cocok");
        var p = produk.NewRow();
        p[KolomProduk.Sku] = "DPK-" + Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        p[KolomProduk.Nama] = "Produk pemakai";
        p[KolomProduk.KategoriId] = kat[KolomKategori.Id];
        produk.Rows.Add(p);
        produkRepo.Simpan(produk);

        var t = Repo.AmbilSemua();
        t.Rows.Find(kat[KolomKategori.Id])!.Delete();
        var ex = Assert.Throws<DataAccessException>(() => Repo.Simpan(t));
        Assert.Contains("masih dipakai", ex.Message, StringComparison.Ordinal);
    }
}
