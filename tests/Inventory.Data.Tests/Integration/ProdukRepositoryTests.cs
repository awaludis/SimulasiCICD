using System.Data;

namespace Inventory.Data.Tests.Integration;

[Collection(GrupPostgres.Nama)]
[Trait("Category", "Integration")]
public class ProdukRepositoryTests(PostgresFixture db)
{
    private ProdukRepository Repo => new(db.DataSource);

    private int KategoriElektronik =>
        new KategoriRepository(db.DataSource).AmbilSemua().AsEnumerable()
            .First(r => r.Field<string>(KolomKategori.Nama) == "Elektronik").Field<int>(KolomKategori.Id);

    private static string SkuUnik() => "TST-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();

    private DataRow TambahDanSimpan(string sku, string nama = "Produk Uji", decimal harga = 15000m, int stok = 3)
    {
        var t = Repo.AmbilSemua(sku);
        var r = t.NewRow();
        r[KolomProduk.Sku] = sku;
        r[KolomProduk.Nama] = nama;
        r[KolomProduk.KategoriId] = KategoriElektronik;
        r[KolomProduk.Harga] = harga;
        r[KolomProduk.Stok] = stok;
        t.Rows.Add(r);
        Repo.Simpan(t);
        return r;
    }

    [Fact]
    public void Tambah_produk_mengisi_id_dan_nama_kategori()
    {
        var baris = TambahDanSimpan(SkuUnik());

        Assert.True((int)baris[KolomProduk.Id] > 0);
        Assert.Equal("Elektronik", baris[KolomProduk.KategoriNama]);
        Assert.False(baris.IsNull(KolomProduk.DiubahPada));
    }

    [Fact]
    public void Pencarian_berdasarkan_sku_atau_nama()
    {
        var sku = SkuUnik();
        TambahDanSimpan(sku, nama: "Keyboard Mekanik Cari");

        Assert.Single(Repo.AmbilSemua(sku.ToLowerInvariant()).Rows);   // tidak case-sensitive
        Assert.NotEmpty(Repo.AmbilSemua("mekanik cari").Rows);
        Assert.Empty(Repo.AmbilSemua("zzz-tidak-ada-zzz").Rows);
    }

    [Fact]
    public void Ubah_produk_memperbarui_diubah_pada()
    {
        var sku = SkuUnik();
        TambahDanSimpan(sku);

        var t = Repo.AmbilSemua(sku);
        var baris = t.Rows[0];
        var sebelum = baris.Field<DateTime>(KolomProduk.DiubahPada);
        baris[KolomProduk.Stok] = 99;
        Repo.Simpan(t);

        var sesudah = Repo.AmbilSemua(sku).Rows[0];
        Assert.Equal(99, sesudah[KolomProduk.Stok]);
        Assert.True(sesudah.Field<DateTime>(KolomProduk.DiubahPada) > sebelum);
    }

    [Fact]
    public void Dua_pengguna_mengubah_data_yang_sama_yang_kedua_ditolak()
    {
        var sku = SkuUnik();
        TambahDanSimpan(sku);

        // Pengguna A dan B membuka data yang sama.
        var layarA = Repo.AmbilSemua(sku);
        var layarB = Repo.AmbilSemua(sku);

        layarA.Rows[0][KolomProduk.Stok] = 10;
        Repo.Simpan(layarA);                     // A menyimpan lebih dulu: berhasil

        layarB.Rows[0][KolomProduk.Stok] = 20;
        var ex = Assert.Throws<DataAccessException>(() => Repo.Simpan(layarB));
        Assert.Contains("pengguna lain", ex.Message, StringComparison.Ordinal);

        Assert.Equal(10, Repo.AmbilSemua(sku).Rows[0][KolomProduk.Stok]); // data A tidak tertimpa
    }

    [Fact]
    public void Hapus_produk()
    {
        var sku = SkuUnik();
        TambahDanSimpan(sku);

        var t = Repo.AmbilSemua(sku);
        t.Rows[0].Delete();
        Repo.Simpan(t);

        Assert.Empty(Repo.AmbilSemua(sku).Rows);
    }
}
