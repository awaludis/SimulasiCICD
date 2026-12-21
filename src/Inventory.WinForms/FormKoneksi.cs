using Npgsql;

namespace Inventory.WinForms;

/// <summary>
/// Muncul saat connection string belum diatur (misalnya pertama kali menjalankan hasil rilis).
/// Connection string disimpan ke appsettings.Local.json di komputer pengguna, BUKAN di repository.
/// Form kecil ini sengaja dibuat tanpa designer.
/// </summary>
internal sealed class FormKoneksi : Form
{
    private readonly TextBox _txtKoneksi = new() { Dock = DockStyle.Top, Multiline = true, Height = 60, UseSystemPasswordChar = false };
    private readonly Button _btnTes = new() { Text = "Tes && Simpan", Width = 120 };
    private readonly Button _btnBatal = new() { Text = "Batal", Width = 90, DialogResult = DialogResult.Cancel };

    public FormKoneksi()
    {
        Text = "Pengaturan Koneksi Database";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(560, 190);
        Padding = new Padding(12);

        var keterangan = new Label
        {
            Dock = DockStyle.Top,
            Height = 70,
            Text = "Connection string belum diatur." + Environment.NewLine +
                   "Ambil dari Supabase: Project Settings > Database > Connection string > Session pooler (.NET)." + Environment.NewLine +
                   "Contoh: Host=aws-0-ap-southeast-1.pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.xxxx;Password=...;SSL Mode=Require",
        };

        var tombol = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft, Height = 40 };
        tombol.Controls.Add(_btnBatal);
        tombol.Controls.Add(_btnTes);

        Controls.Add(_txtKoneksi);
        Controls.Add(keterangan);
        Controls.Add(tombol);
        AcceptButton = _btnTes;
        CancelButton = _btnBatal;

        _btnTes.Click += (_, _) => TesDanSimpan();
    }

    public string ConnectionString => _txtKoneksi.Text.Trim();

    private void TesDanSimpan()
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            using (var koneksi = new NpgsqlConnection(ConnectionString))
            {
                koneksi.Open();
            }

            Konfigurasi.SimpanConnectionStringLokal(ConnectionString);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) when (ex is NpgsqlException or ArgumentException or IOException or UnauthorizedAccessException)
        {
            Pesan.Error(ex);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }
}
