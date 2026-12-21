using System.Data;
using Npgsql;

namespace Inventory.Data;

/// <summary>
/// Pola umum aplikasi DataSet: Fill() untuk membaca, Update() untuk menyimpan semua perubahan
/// (baris Added/Modified/Deleted) sekaligus dalam satu transaksi.
/// </summary>
public abstract class RepositoryBase
{
    protected RepositoryBase(NpgsqlDataSource dataSource)
    {
        DataSource = dataSource ?? throw new ArgumentNullException(nameof(dataSource));
    }

    protected NpgsqlDataSource DataSource { get; }

    /// <summary>
    /// Baca data ke DataTable baru. Skema (tipe, panjang maksimal, primary key) diambil dulu
    /// dari database dengan FillSchema, lalu <paramref name="siapkanSkema"/> dipanggil
    /// SEBELUM data diisi (beberapa pengaturan kolom hanya bisa diubah saat tabel masih kosong).
    /// </summary>
    protected DataTable Isi(string namaTabel, string sql, Action<DataTable> siapkanSkema,
        Action<NpgsqlParameterCollection>? parameter = null)
    {
        ArgumentNullException.ThrowIfNull(siapkanSkema);
        using var koneksi = DataSource.OpenConnection();
        using var perintah = new NpgsqlCommand(sql, koneksi);
        parameter?.Invoke(perintah.Parameters);
        using var adapter = new NpgsqlDataAdapter(perintah);

        var tabel = new DataTable(namaTabel) { Locale = System.Globalization.CultureInfo.InvariantCulture };
        adapter.FillSchema(tabel, SchemaType.Source);

        foreach (DataColumn kolom in tabel.Columns)
        {
            // UNIQUE (selain primary key) dicek oleh database saat simpan, dan diterjemahkan
            // menjadi pesan ramah. Kalau dicek DataTable, grid akan melempar exception mentah.
            if (!tabel.PrimaryKey.Contains(kolom))
            {
                kolom.Unique = false;
            }

            // Aturan wajib-isi dicek oleh Validasi (pesan ramah), bukan oleh DataTable (exception di grid).
            kolom.AllowDBNull = true;
            kolom.ReadOnly = false;
            // timestamptz selalu UTC; tanpa ini DateTime kehilangan Kind dan Npgsql menolaknya.
            if (kolom.DataType == typeof(DateTime))
            {
                kolom.DateTimeMode = DataSetDateTime.Utc;
            }
        }

        var id = tabel.PrimaryKey.SingleOrDefault();
        if (id is not null)
        {
            // Baris baru mendapat id sementara negatif; id asli diisi dari RETURNING saat disimpan.
            id.AutoIncrement = true;
            id.AutoIncrementSeed = -1;
            id.AutoIncrementStep = -1;
        }

        siapkanSkema(tabel);
        adapter.Fill(tabel);
        return tabel;
    }

    /// <summary>
    /// Validasi semua baris yang berubah, lalu kirim ke database dalam satu transaksi.
    /// Jika gagal, transaksi di-rollback dan DataTable tetap menyimpan perubahan pengguna
    /// (tidak ada yang hilang), sehingga pengguna bisa memperbaiki lalu menyimpan ulang.
    /// </summary>
    /// <returns>Jumlah baris yang tersimpan.</returns>
    protected int SimpanPerubahan(
        DataTable tabel,
        Func<DataRow, IReadOnlyList<string>> validator,
        NpgsqlCommand insert,
        NpgsqlCommand update,
        NpgsqlCommand delete)
    {
        ArgumentNullException.ThrowIfNull(tabel);

        ValidasiSemua(tabel, validator);

        using var koneksi = DataSource.OpenConnection();
        using var transaksi = koneksi.BeginTransaction();
        foreach (var perintah in new[] { insert, update, delete })
        {
            perintah.Connection = koneksi;
            perintah.Transaction = transaksi;
        }

        using var adapter = new NpgsqlDataAdapter
        {
            InsertCommand = insert,
            UpdateCommand = update,
            DeleteCommand = delete,
        };

        // Update dijalankan pada SALINAN. Jika transaksi gagal, DataTable asli (yang tampil
        // di layar) tidak tersentuh sama sekali sehingga pengguna bisa memperbaiki & menyimpan ulang.
        var salinan = tabel.Copy();
        try
        {
            var jumlah = adapter.Update(salinan);
            transaksi.Commit();
            SalinHasilKeAsli(salinan, tabel);
            return jumlah;
        }
        catch (DBConcurrencyException ex)
        {
            transaksi.Rollback();
            throw new DataAccessException(
                "Data sudah diubah atau dihapus oleh pengguna lain sejak Anda memuatnya. Muat ulang data lalu ulangi perubahan Anda.", ex);
        }
        catch (PostgresException ex)
        {
            transaksi.Rollback();
            throw new DataAccessException(TerjemahkanPesan(ex), ex);
        }
    }

    /// <summary>Salin nilai dari database (id baru, timestamp) ke tabel asli, lalu tandai semua tersimpan.</summary>
    private static void SalinHasilKeAsli(DataTable salinan, DataTable asli)
    {
        for (var i = 0; i < asli.Rows.Count; i++)
        {
            var baris = asli.Rows[i];
            if (baris.RowState is not (DataRowState.Added or DataRowState.Modified))
            {
                continue;
            }

            foreach (DataColumn kolom in asli.Columns)
            {
                var nilaiBaru = salinan.Rows[i][kolom.ColumnName];
                if (!Equals(baris[kolom], nilaiBaru))
                {
                    baris[kolom] = nilaiBaru;
                }
            }
        }

        asli.AcceptChanges();
    }

    private static void ValidasiSemua(DataTable tabel, Func<DataRow, IReadOnlyList<string>> validator)
    {
        var semuaKesalahan = new List<string>();
        foreach (DataRow baris in tabel.Rows)
        {
            baris.ClearErrors();
            if (baris.RowState is not (DataRowState.Added or DataRowState.Modified))
            {
                continue;
            }

            var kesalahan = validator(baris);
            if (kesalahan.Count > 0)
            {
                // RowError membuat ikon merah muncul di DataGridView.
                baris.RowError = string.Join(" ", kesalahan);
                semuaKesalahan.AddRange(kesalahan);
            }
        }

        if (semuaKesalahan.Count > 0)
        {
            throw new ValidasiException(semuaKesalahan.Distinct().ToList());
        }
    }

    internal static string TerjemahkanPesan(PostgresException ex) => ex.SqlState switch
    {
        PostgresErrorCodes.UniqueViolation => ex.ConstraintName switch
        {
            "uq_kategori_nama" => "Nama kategori sudah dipakai.",
            "uq_produk_sku" => "SKU sudah dipakai produk lain.",
            _ => "Data yang sama sudah ada.",
        },
        // "update or delete on table ... violates foreign key" = baris induk masih direferensikan.
        PostgresErrorCodes.ForeignKeyViolation => ex.MessageText.StartsWith("update or delete", StringComparison.OrdinalIgnoreCase)
            ? "Data tidak bisa dihapus karena masih dipakai data lain (misalnya kategori yang masih punya produk)."
            : "Data terkait tidak ditemukan (misalnya kategori sudah dihapus pengguna lain).",
        PostgresErrorCodes.CheckViolation => "Nilai tidak memenuhi aturan (misalnya harga/stok negatif).",
        _ => "Terjadi kesalahan database: " + ex.MessageText,
    };

    protected static NpgsqlParameter Param(string nama, NpgsqlTypes.NpgsqlDbType tipe, string kolomSumber,
        DataRowVersion versi = DataRowVersion.Current) =>
        new(nama, tipe) { SourceColumn = kolomSumber, SourceVersion = versi };
}
