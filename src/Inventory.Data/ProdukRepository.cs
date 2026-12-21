using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace Inventory.Data;

public sealed class ProdukRepository : RepositoryBase
{
    public const string NamaTabel = "produk";

    public ProdukRepository(NpgsqlDataSource dataSource) : base(dataSource) { }

    /// <summary>
    /// Ambil produk beserta nama kategorinya. Jika <paramref name="kataKunci"/> diisi,
    /// hanya produk yang SKU atau namanya mengandung kata kunci tersebut.
    /// </summary>
    public DataTable AmbilSemua(string? kataKunci = null)
    {
        return Isi(NamaTabel, """
            SELECT p.id, p.sku, p.nama, p.kategori_id, k.nama AS kategori_nama,
                   p.harga, p.stok, p.diubah_pada
            FROM produk p
            JOIN kategori k ON k.id = p.kategori_id
            WHERE @kunci IS NULL OR p.sku ILIKE @pola OR p.nama ILIKE @pola
            ORDER BY p.nama
            """,
            SiapkanSkema,
            p =>
            {
                var kunci = string.IsNullOrWhiteSpace(kataKunci) ? null : kataKunci.Trim();
                p.Add(new NpgsqlParameter("kunci", NpgsqlDbType.Text) { Value = (object?)kunci ?? DBNull.Value });
                p.Add(new NpgsqlParameter("pola", NpgsqlDbType.Text) { Value = kunci is null ? DBNull.Value : $"%{kunci}%" });
            });
    }

    /// <summary>
    /// Simpan semua perubahan. Memakai optimistic concurrency: UPDATE/DELETE hanya berhasil
    /// jika <c>diubah_pada</c> masih sama dengan saat data dimuat. Jika pengguna lain sudah
    /// mengubahnya lebih dulu, akan muncul <see cref="DataAccessException"/>.
    /// </summary>
    public int Simpan(DataTable tabel)
    {
        var insert = new NpgsqlCommand("""
            INSERT INTO produk (sku, nama, kategori_id, harga, stok)
            VALUES (@sku, @nama, @kategori_id, @harga, @stok)
            RETURNING id, diubah_pada,
                      (SELECT nama FROM kategori WHERE id = @kategori_id) AS kategori_nama
            """)
        { UpdatedRowSource = UpdateRowSource.FirstReturnedRecord };
        TambahParameterIsi(insert);

        var update = new NpgsqlCommand("""
            UPDATE produk
            SET sku = @sku, nama = @nama, kategori_id = @kategori_id,
                harga = @harga, stok = @stok, diubah_pada = clock_timestamp()
            WHERE id = @id AND diubah_pada = @diubah_pada_asli
            RETURNING diubah_pada,
                      (SELECT nama FROM kategori WHERE id = @kategori_id) AS kategori_nama
            """)
        { UpdatedRowSource = UpdateRowSource.FirstReturnedRecord };
        TambahParameterIsi(update);
        update.Parameters.Add(Param("id", NpgsqlDbType.Integer, KolomProduk.Id, DataRowVersion.Original));
        update.Parameters.Add(Param("diubah_pada_asli", NpgsqlDbType.TimestampTz, KolomProduk.DiubahPada, DataRowVersion.Original));

        var delete = new NpgsqlCommand("DELETE FROM produk WHERE id = @id AND diubah_pada = @diubah_pada_asli");
        delete.Parameters.Add(Param("id", NpgsqlDbType.Integer, KolomProduk.Id, DataRowVersion.Original));
        delete.Parameters.Add(Param("diubah_pada_asli", NpgsqlDbType.TimestampTz, KolomProduk.DiubahPada, DataRowVersion.Original));

        using (insert)
        using (update)
        using (delete)
        {
            return SimpanPerubahan(tabel, Validasi.Produk, insert, update, delete);
        }
    }

    private static void TambahParameterIsi(NpgsqlCommand perintah)
    {
        perintah.Parameters.Add(Param("sku", NpgsqlDbType.Varchar, KolomProduk.Sku));
        perintah.Parameters.Add(Param("nama", NpgsqlDbType.Varchar, KolomProduk.Nama));
        perintah.Parameters.Add(Param("kategori_id", NpgsqlDbType.Integer, KolomProduk.KategoriId));
        perintah.Parameters.Add(Param("harga", NpgsqlDbType.Numeric, KolomProduk.Harga));
        perintah.Parameters.Add(Param("stok", NpgsqlDbType.Integer, KolomProduk.Stok));
    }

    private static void SiapkanSkema(DataTable tabel)
    {
        tabel.Columns[KolomProduk.Harga]!.DefaultValue = 0m;
        tabel.Columns[KolomProduk.Stok]!.DefaultValue = 0;
    }
}
