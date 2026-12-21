using System.Data;

namespace Inventory.Data.Tests.Unit;

/// <summary>Unit test: cepat, tanpa database. Dijalankan di setiap Pull Request.</summary>
public class ValidasiTests
{
    private static DataRow BarisKategori(string? nama)
    {
        var t = new DataTable();
        t.Columns.Add(KolomKategori.Nama, typeof(string));
        var r = t.NewRow();
        r[KolomKategori.Nama] = (object?)nama ?? DBNull.Value;
        return r;
    }

    private static DataRow BarisProduk(string? sku = "ELK-001", string? nama = "Mouse", int? kategoriId = 1,
        decimal? harga = 10000m, int? stok = 5)
    {
        var t = new DataTable();
        t.Columns.Add(KolomProduk.Sku, typeof(string));
        t.Columns.Add(KolomProduk.Nama, typeof(string));
        t.Columns.Add(KolomProduk.KategoriId, typeof(int));
        t.Columns.Add(KolomProduk.Harga, typeof(decimal));
        t.Columns.Add(KolomProduk.Stok, typeof(int));
        var r = t.NewRow();
        r[KolomProduk.Sku] = (object?)sku ?? DBNull.Value;
        r[KolomProduk.Nama] = (object?)nama ?? DBNull.Value;
        r[KolomProduk.KategoriId] = (object?)kategoriId ?? DBNull.Value;
        r[KolomProduk.Harga] = (object?)harga ?? DBNull.Value;
        r[KolomProduk.Stok] = (object?)stok ?? DBNull.Value;
        return r;
    }

    [Fact]
    public void Kategori_valid_tidak_ada_kesalahan() =>
        Assert.Empty(Validasi.Kategori(BarisKategori("Elektronik")));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Kategori_nama_kosong_ditolak(string? nama) =>
        Assert.Contains("Nama kategori wajib diisi.", Validasi.Kategori(BarisKategori(nama)));

    [Fact]
    public void Kategori_nama_terlalu_panjang_ditolak() =>
        Assert.Single(Validasi.Kategori(BarisKategori(new string('x', Validasi.PanjangMaksNamaKategori + 1))));

    [Fact]
    public void Produk_valid_tidak_ada_kesalahan() =>
        Assert.Empty(Validasi.Produk(BarisProduk()));

    [Theory]
    [InlineData("elk-001")]   // huruf kecil
    [InlineData("ELK 001")]   // spasi
    [InlineData("ELK_001")]   // underscore
    public void Produk_format_sku_salah_ditolak(string sku) =>
        Assert.Contains(Validasi.Produk(BarisProduk(sku: sku)), k => k.StartsWith("SKU hanya boleh", StringComparison.Ordinal));

    [Fact]
    public void Produk_harga_negatif_ditolak() =>
        Assert.Contains("Harga tidak boleh kosong atau negatif.", Validasi.Produk(BarisProduk(harga: -1m)));

    [Fact]
    public void Produk_stok_negatif_ditolak() =>
        Assert.Contains("Stok tidak boleh kosong atau negatif.", Validasi.Produk(BarisProduk(stok: -1)));

    [Fact]
    public void Produk_tanpa_kategori_ditolak() =>
        Assert.Contains("Kategori wajib dipilih.", Validasi.Produk(BarisProduk(kategoriId: null)));

    [Fact]
    public void Produk_banyak_kesalahan_dilaporkan_semua() =>
        Assert.Equal(5, Validasi.Produk(BarisProduk(sku: null, nama: null, kategoriId: null, harga: null, stok: null)).Count);
}
