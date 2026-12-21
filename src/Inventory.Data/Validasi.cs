using System.Data;
using System.Text.RegularExpressions;

namespace Inventory.Data;

/// <summary>
/// Aturan bisnis. Sengaja dibuat tanpa database supaya bisa di-unit test dengan cepat.
/// Database tetap punya constraint (CHECK/UNIQUE) sebagai pertahanan terakhir.
/// </summary>
public static partial class Validasi
{
    public const int PanjangMaksNamaKategori = 100;
    public const int PanjangMaksSku = 50;
    public const int PanjangMaksNamaProduk = 150;

    [GeneratedRegex("^[A-Z0-9-]+$")]
    private static partial Regex PolaSku();

    public static IReadOnlyList<string> Kategori(DataRow baris)
    {
        ArgumentNullException.ThrowIfNull(baris);
        var kesalahan = new List<string>();

        var nama = Teks(baris, KolomKategori.Nama);
        if (string.IsNullOrWhiteSpace(nama))
        {
            kesalahan.Add("Nama kategori wajib diisi.");
        }
        else if (nama.Length > PanjangMaksNamaKategori)
        {
            kesalahan.Add($"Nama kategori maksimal {PanjangMaksNamaKategori} karakter.");
        }

        return kesalahan;
    }

    public static IReadOnlyList<string> Produk(DataRow baris)
    {
        ArgumentNullException.ThrowIfNull(baris);
        var kesalahan = new List<string>();

        var sku = Teks(baris, KolomProduk.Sku);
        if (string.IsNullOrWhiteSpace(sku))
        {
            kesalahan.Add("SKU wajib diisi.");
        }
        else if (sku.Length > PanjangMaksSku)
        {
            kesalahan.Add($"SKU maksimal {PanjangMaksSku} karakter.");
        }
        else if (!PolaSku().IsMatch(sku))
        {
            kesalahan.Add("SKU hanya boleh huruf besar, angka, dan tanda minus (contoh: ELK-001).");
        }

        var nama = Teks(baris, KolomProduk.Nama);
        if (string.IsNullOrWhiteSpace(nama))
        {
            kesalahan.Add("Nama produk wajib diisi.");
        }
        else if (nama.Length > PanjangMaksNamaProduk)
        {
            kesalahan.Add($"Nama produk maksimal {PanjangMaksNamaProduk} karakter.");
        }

        if (baris.IsNull(KolomProduk.KategoriId))
        {
            kesalahan.Add("Kategori wajib dipilih.");
        }

        if (baris.IsNull(KolomProduk.Harga) || Convert.ToDecimal(baris[KolomProduk.Harga], System.Globalization.CultureInfo.InvariantCulture) < 0)
        {
            kesalahan.Add("Harga tidak boleh kosong atau negatif.");
        }

        if (baris.IsNull(KolomProduk.Stok) || Convert.ToInt32(baris[KolomProduk.Stok], System.Globalization.CultureInfo.InvariantCulture) < 0)
        {
            kesalahan.Add("Stok tidak boleh kosong atau negatif.");
        }

        return kesalahan;
    }

    private static string? Teks(DataRow baris, string kolom) =>
        baris.IsNull(kolom) ? null : Convert.ToString(baris[kolom], System.Globalization.CultureInfo.InvariantCulture);
}
