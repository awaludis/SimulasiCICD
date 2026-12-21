namespace Inventory.Data;

/// <summary>
/// Nama kolom DataTable (sama dengan nama kolom di database).
/// Karena memakai untyped DataSet, nama kolom dikumpulkan di sini
/// supaya tidak ada "string ajaib" yang tersebar di form.
/// </summary>
public static class KolomKategori
{
    public const string Id = "id";
    public const string Nama = "nama";
    public const string Deskripsi = "deskripsi";
    public const string DibuatPada = "dibuat_pada";
}

public static class KolomProduk
{
    public const string Id = "id";
    public const string Sku = "sku";
    public const string Nama = "nama";
    public const string KategoriId = "kategori_id";
    /// <summary>Kolom hasil JOIN, hanya untuk tampilan (tidak disimpan).</summary>
    public const string KategoriNama = "kategori_nama";
    public const string Harga = "harga";
    public const string Stok = "stok";
    public const string DiubahPada = "diubah_pada";
}
