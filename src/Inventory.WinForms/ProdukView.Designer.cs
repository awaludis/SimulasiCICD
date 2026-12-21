namespace Inventory.WinForms;

partial class ProdukView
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

    #region Component Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        DataGridViewCellStyle styleAngka = new DataGridViewCellStyle();
        DataGridViewCellStyle styleHarga = new DataGridViewCellStyle();
        toolStrip = new ToolStrip();
        lblCari = new ToolStripLabel();
        txtCari = new ToolStripTextBox();
        btnCari = new ToolStripButton();
        sep1 = new ToolStripSeparator();
        btnMuatUlang = new ToolStripButton();
        btnSimpan = new ToolStripButton();
        btnHapus = new ToolStripButton();
        lblStatus = new ToolStripLabel();
        grid = new DataGridView();
        colSku = new DataGridViewTextBoxColumn();
        colNama = new DataGridViewTextBoxColumn();
        colKategori = new DataGridViewComboBoxColumn();
        colHarga = new DataGridViewTextBoxColumn();
        colStok = new DataGridViewTextBoxColumn();
        colDiubahPada = new DataGridViewTextBoxColumn();
        bindingSource = new BindingSource(components);
        toolStrip.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)bindingSource).BeginInit();
        SuspendLayout();
        //
        // toolStrip
        //
        toolStrip.GripStyle = ToolStripGripStyle.Hidden;
        toolStrip.Items.AddRange(new ToolStripItem[] { lblCari, txtCari, btnCari, sep1, btnMuatUlang, btnSimpan, btnHapus, lblStatus });
        toolStrip.Location = new Point(0, 0);
        toolStrip.Name = "toolStrip";
        toolStrip.Size = new Size(900, 25);
        toolStrip.TabIndex = 0;
        //
        // lblCari
        //
        lblCari.Name = "lblCari";
        lblCari.Text = "Cari SKU/Nama:";
        //
        // txtCari
        //
        txtCari.Name = "txtCari";
        txtCari.Size = new Size(180, 25);
        txtCari.KeyDown += TxtCari_KeyDown;
        //
        // btnCari
        //
        btnCari.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnCari.Name = "btnCari";
        btnCari.Text = "Cari";
        btnCari.Click += BtnCari_Click;
        //
        // sep1
        //
        sep1.Name = "sep1";
        //
        // btnMuatUlang
        //
        btnMuatUlang.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnMuatUlang.Name = "btnMuatUlang";
        btnMuatUlang.Text = "Muat Ulang (F5)";
        btnMuatUlang.Click += BtnMuatUlang_Click;
        //
        // btnSimpan
        //
        btnSimpan.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnSimpan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnSimpan.Name = "btnSimpan";
        btnSimpan.Text = "Simpan (Ctrl+S)";
        btnSimpan.Click += BtnSimpan_Click;
        //
        // btnHapus
        //
        btnHapus.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnHapus.Name = "btnHapus";
        btnHapus.Text = "Hapus Baris";
        btnHapus.Click += BtnHapus_Click;
        //
        // lblStatus
        //
        lblStatus.Alignment = ToolStripItemAlignment.Right;
        lblStatus.Name = "lblStatus";
        lblStatus.Text = "";
        //
        // grid
        //
        grid.AllowUserToAddRows = true;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.Columns.AddRange(new DataGridViewColumn[] { colSku, colNama, colKategori, colHarga, colStok, colDiubahPada });
        grid.DataSource = bindingSource;
        grid.Dock = DockStyle.Fill;
        grid.Location = new Point(0, 25);
        grid.Name = "grid";
        grid.Size = new Size(900, 425);
        grid.TabIndex = 1;
        //
        // colSku
        //
        colSku.DataPropertyName = "sku";
        colSku.FillWeight = 14F;
        colSku.HeaderText = "SKU";
        colSku.MaxInputLength = 50;
        colSku.Name = "colSku";
        //
        // colNama
        //
        colNama.DataPropertyName = "nama";
        colNama.FillWeight = 34F;
        colNama.HeaderText = "Nama Produk";
        colNama.MaxInputLength = 150;
        colNama.Name = "colNama";
        //
        // colKategori
        //
        colKategori.DataPropertyName = "kategori_id";
        colKategori.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;
        colKategori.FillWeight = 18F;
        colKategori.HeaderText = "Kategori";
        colKategori.Name = "colKategori";
        //
        // colHarga
        //
        colHarga.DataPropertyName = "harga";
        styleHarga.Alignment = DataGridViewContentAlignment.MiddleRight;
        styleHarga.Format = "N0";
        colHarga.DefaultCellStyle = styleHarga;
        colHarga.FillWeight = 12F;
        colHarga.HeaderText = "Harga (Rp)";
        colHarga.Name = "colHarga";
        //
        // colStok
        //
        colStok.DataPropertyName = "stok";
        styleAngka.Alignment = DataGridViewContentAlignment.MiddleRight;
        colStok.DefaultCellStyle = styleAngka;
        colStok.FillWeight = 8F;
        colStok.HeaderText = "Stok";
        colStok.Name = "colStok";
        //
        // colDiubahPada
        //
        colDiubahPada.DataPropertyName = "diubah_pada";
        colDiubahPada.FillWeight = 14F;
        colDiubahPada.HeaderText = "Terakhir Diubah";
        colDiubahPada.Name = "colDiubahPada";
        colDiubahPada.ReadOnly = true;
        //
        // ProdukView
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(grid);
        Controls.Add(toolStrip);
        Name = "ProdukView";
        Size = new Size(900, 450);
        toolStrip.ResumeLayout(false);
        toolStrip.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ((System.ComponentModel.ISupportInitialize)bindingSource).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private ToolStrip toolStrip;
    private ToolStripLabel lblCari;
    private ToolStripTextBox txtCari;
    private ToolStripButton btnCari;
    private ToolStripSeparator sep1;
    private ToolStripButton btnMuatUlang;
    private ToolStripButton btnSimpan;
    private ToolStripButton btnHapus;
    private ToolStripLabel lblStatus;
    private DataGridView grid;
    private DataGridViewTextBoxColumn colSku;
    private DataGridViewTextBoxColumn colNama;
    private DataGridViewComboBoxColumn colKategori;
    private DataGridViewTextBoxColumn colHarga;
    private DataGridViewTextBoxColumn colStok;
    private DataGridViewTextBoxColumn colDiubahPada;
    private BindingSource bindingSource;
}
