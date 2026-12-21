using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace Inventory.Data;

public sealed class KategoriRepository : RepositoryBase
{
    public const string NamaTabel = "kategori";

    public KategoriRepository(NpgsqlDataSource dataSource) : base(dataSource) { }

    /// <summary>Ambil semua kategori, diurutkan berdasarkan nama.</summary>
    public DataTable AmbilSemua()
    {
        return Isi(NamaTabel, """
            SELECT id, nama, deskripsi, dibuat_pada
            FROM kategori
            ORDER BY nama
            """, SiapkanSkema);
    }

    /// <summary>Simpan semua perubahan (tambah/ubah/hapus) di DataTable ke database.</summary>
    public int Simpan(DataTable tabel)
    {
        var insert = new NpgsqlCommand("""
            INSERT INTO kategori (nama, deskripsi)
            VALUES (@nama, @deskripsi)
            RETURNING id, dibuat_pada
            """)
        { UpdatedRowSource = UpdateRowSource.FirstReturnedRecord };
        insert.Parameters.Add(Param("nama", NpgsqlDbType.Varchar, KolomKategori.Nama));
        insert.Parameters.Add(Param("deskripsi", NpgsqlDbType.Text, KolomKategori.Deskripsi));

        var update = new NpgsqlCommand("""
            UPDATE kategori SET nama = @nama, deskripsi = @deskripsi
            WHERE id = @id
            """);
        update.Parameters.Add(Param("nama", NpgsqlDbType.Varchar, KolomKategori.Nama));
        update.Parameters.Add(Param("deskripsi", NpgsqlDbType.Text, KolomKategori.Deskripsi));
        update.Parameters.Add(Param("id", NpgsqlDbType.Integer, KolomKategori.Id, DataRowVersion.Original));

        var delete = new NpgsqlCommand("DELETE FROM kategori WHERE id = @id");
        delete.Parameters.Add(Param("id", NpgsqlDbType.Integer, KolomKategori.Id, DataRowVersion.Original));

        using (insert)
        using (update)
        using (delete)
        {
            return SimpanPerubahan(tabel, Validasi.Kategori, insert, update, delete);
        }
    }

    private static void SiapkanSkema(DataTable tabel)
    {
        // Panjang maksimal & primary key sudah diambil dari database oleh FillSchema.
    }
}
