using System.Data;
using System.Globalization;
using Inventory.Data;

namespace Inventory.WinForms;

/// <summary>Layar CRUD kategori: DataGridView ⇄ BindingSource ⇄ DataTable.</summary>
public partial class KategoriView : UserControl
{
    private KategoriRepository? _repo;
    private DataTable? _tabel;

    public KategoriView()
    {
        InitializeComponent();
        grid.AutoGenerateColumns = false;
        grid.DataError += (_, e) => { e.ThrowException = false; lblStatus.Text = "Isian tidak valid: " + e.Exception?.Message; };
        grid.CellFormatting += FormatTanggal;
    }

    public bool AdaPerubahan => _tabel?.GetChanges() is not null;

    public void Inisialisasi(KategoriRepository repo) => _repo = repo;

    public void MuatData()
    {
        if (_repo is null || (AdaPerubahan && !Pesan.Konfirmasi("Perubahan yang belum disimpan akan hilang. Lanjutkan?")))
        {
            return;
        }

        Jalankan(() =>
        {
            _tabel = _repo.AmbilSemua();
            bindingSource.DataSource = _tabel;
            lblStatus.Text = $"{_tabel.Rows.Count} kategori dimuat.";
        });
    }

    private void Simpan()
    {
        if (_repo is null || _tabel is null)
        {
            return;
        }

        grid.EndEdit();
        bindingSource.EndEdit();
        if (!AdaPerubahan)
        {
            lblStatus.Text = "Tidak ada perubahan.";
            return;
        }

        Jalankan(() =>
        {
            var jumlah = _repo.Simpan(_tabel);
            lblStatus.Text = $"{jumlah} perubahan tersimpan.";
        });
    }

    private void HapusBaris()
    {
        if (bindingSource.Current is DataRowView baris &&
            Pesan.Konfirmasi($"Hapus kategori \"{baris[KolomKategori.Nama]}\"? (Tekan Simpan untuk menerapkan)"))
        {
            bindingSource.RemoveCurrent();
        }
    }

    private void Jalankan(Action aksi)
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            aksi();
        }
        catch (Exception ex) when (ex is ValidasiException or DataAccessException or Npgsql.NpgsqlException)
        {
            Pesan.Error(ex);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private static void FormatTanggal(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.Value is DateTime waktu)
        {
            e.Value = waktu.ToLocalTime().ToString("dd/MM/yyyy HH:mm", CultureInfo.CurrentCulture);
            e.FormattingApplied = true;
        }
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.F5:
                MuatData();
                return true;
            case Keys.Control | Keys.S:
                Simpan();
                return true;
            default:
                return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    private void BtnMuatUlang_Click(object? sender, EventArgs e) => MuatData();

    private void BtnSimpan_Click(object? sender, EventArgs e) => Simpan();

    private void BtnHapus_Click(object? sender, EventArgs e) => HapusBaris();
}
