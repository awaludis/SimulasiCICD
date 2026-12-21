using Inventory.Data;

namespace Inventory.WinForms;

/// <summary>Satu tempat untuk menampilkan pesan, supaya gaya pesan konsisten di semua form.</summary>
internal static class Pesan
{
    public static void Info(string teks) =>
        MessageBox.Show(teks, "Inventaris", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static bool Konfirmasi(string teks) =>
        MessageBox.Show(teks, "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    public static void Error(Exception ex)
    {
        var (judul, teks, ikon) = ex switch
        {
            ValidasiException v => ("Data belum valid", v.Message, MessageBoxIcon.Warning),
            DataAccessException d => ("Gagal menyimpan", d.Message, MessageBoxIcon.Warning),
            Npgsql.NpgsqlException n => ("Koneksi database bermasalah", "Tidak dapat terhubung ke database." + Environment.NewLine + n.Message, MessageBoxIcon.Error),
            _ => ("Kesalahan tak terduga", ex.ToString(), MessageBoxIcon.Error),
        };
        MessageBox.Show(teks, judul, MessageBoxButtons.OK, ikon);
    }
}
