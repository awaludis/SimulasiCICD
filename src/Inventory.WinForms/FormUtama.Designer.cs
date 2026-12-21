namespace Inventory.WinForms;

partial class FormUtama
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        tabUtama = new TabControl();
        tabKategori = new TabPage();
        kategoriView = new KategoriView();
        tabProduk = new TabPage();
        produkView = new ProdukView();
        statusStrip = new StatusStrip();
        lblLingkungan = new ToolStripStatusLabel();
        lblHost = new ToolStripStatusLabel();
        tabUtama.SuspendLayout();
        tabKategori.SuspendLayout();
        tabProduk.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // tabUtama
        //
        tabUtama.Controls.Add(tabProduk);
        tabUtama.Controls.Add(tabKategori);
        tabUtama.Dock = DockStyle.Fill;
        tabUtama.Location = new Point(0, 0);
        tabUtama.Name = "tabUtama";
        tabUtama.SelectedIndex = 0;
        tabUtama.Size = new Size(984, 539);
        tabUtama.TabIndex = 0;
        tabUtama.SelectedIndexChanged += TabUtama_SelectedIndexChanged;
        //
        // tabProduk
        //
        tabProduk.Controls.Add(produkView);
        tabProduk.Location = new Point(4, 26);
        tabProduk.Name = "tabProduk";
        tabProduk.Padding = new Padding(3);
        tabProduk.Size = new Size(976, 509);
        tabProduk.TabIndex = 0;
        tabProduk.Text = "Produk";
        tabProduk.UseVisualStyleBackColor = true;
        //
        // produkView
        //
        produkView.Dock = DockStyle.Fill;
        produkView.Name = "produkView";
        //
        // tabKategori
        //
        tabKategori.Controls.Add(kategoriView);
        tabKategori.Location = new Point(4, 26);
        tabKategori.Name = "tabKategori";
        tabKategori.Padding = new Padding(3);
        tabKategori.Size = new Size(976, 509);
        tabKategori.TabIndex = 1;
        tabKategori.Text = "Kategori";
        tabKategori.UseVisualStyleBackColor = true;
        //
        // kategoriView
        //
        kategoriView.Dock = DockStyle.Fill;
        kategoriView.Name = "kategoriView";
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { lblLingkungan, lblHost });
        statusStrip.Location = new Point(0, 539);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(984, 22);
        statusStrip.TabIndex = 1;
        //
        // lblLingkungan
        //
        lblLingkungan.ForeColor = Color.White;
        lblLingkungan.Name = "lblLingkungan";
        lblLingkungan.Text = "Lingkungan";
        //
        // lblHost
        //
        lblHost.Name = "lblHost";
        lblHost.Text = "Server";
        //
        // FormUtama
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(984, 561);
        Controls.Add(tabUtama);
        Controls.Add(statusStrip);
        MinimumSize = new Size(800, 450);
        Name = "FormUtama";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Inventaris";
        tabUtama.ResumeLayout(false);
        tabKategori.ResumeLayout(false);
        tabProduk.ResumeLayout(false);
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TabControl tabUtama;
    private TabPage tabKategori;
    private TabPage tabProduk;
    private KategoriView kategoriView;
    private ProdukView produkView;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblLingkungan;
    private ToolStripStatusLabel lblHost;
}
