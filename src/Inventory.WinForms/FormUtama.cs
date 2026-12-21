using Inventory.Data;
using Npgsql;

namespace Inventory.WinForms;

public partial class FormUtama : Form
{
    private readonly Konfigurasi _konfigurasi;

    public FormUtama(NpgsqlDataSource dataSource, Konfigurasi konfigurasi)
    {
        ArgumentNullException.ThrowIfNull(dataSource);
        _konfigurasi = konfigurasi ?? throw new ArgumentNullException(nameof(konfigurasi));
        InitializeComponent();

        kategoriView.Inisialisasi(new KategoriRepository(dataSource));
        produkView.Inisialisasi(new ProdukRepository(dataSource), new KategoriRepository(dataSource));

        // Penanda lingkungan: supaya tester tidak salah mengubah data PRODUCTION.
        Text = $"Inventaris v{Konfigurasi.Versi}" + (_konfigurasi.IsProduction ? "" : $"  [{_konfigurasi.Lingkungan.ToUpperInvariant()}]");
        lblLingkungan.Text = "Lingkungan: " + _konfigurasi.Lingkungan;
        lblLingkungan.BackColor = _konfigurasi.IsProduction ? Color.Firebrick : Color.DarkOrange;
        lblHost.Text = "Server: " + new NpgsqlConnectionStringBuilder(dataSource.ConnectionString).Host;
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        kategoriView.MuatData();
        produkView.MuatData();
    }

    private void TabUtama_SelectedIndexChanged(object? sender, EventArgs e)
    {
        // Kategori bisa saja baru ditambah di tab sebelah; segarkan pilihan kategori di tab produk.
        if (tabUtama.SelectedTab == tabProduk)
        {
            produkView.SegarkanPilihanKategori();
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        if ((kategoriView.AdaPerubahan || produkView.AdaPerubahan) &&
            !Pesan.Konfirmasi("Ada perubahan yang belum disimpan. Tetap keluar?"))
        {
            e.Cancel = true;
        }

        base.OnFormClosing(e);
    }
}
