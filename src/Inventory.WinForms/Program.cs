using Npgsql;

namespace Inventory.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => Pesan.Error(e.Exception);

        var konfigurasi = Konfigurasi.Muat();
        var connectionString = konfigurasi.ConnectionString;

        // Rilis (zip) sengaja tidak membawa password database. Minta pengguna mengisinya sekali.
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            using var formKoneksi = new FormKoneksi();
            if (formKoneksi.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            connectionString = formKoneksi.ConnectionString;
        }

        using var dataSource = NpgsqlDataSource.Create(connectionString!);
        Application.Run(new FormUtama(dataSource, konfigurasi));
    }
}
