namespace Inventory.WinForms;

partial class KategoriView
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
        toolStrip = new ToolStrip();
        btnMuatUlang = new ToolStripButton();
        btnSimpan = new ToolStripButton();
        btnHapus = new ToolStripButton();
        lblStatus = new ToolStripLabel();
        grid = new DataGridView();
        colNama = new DataGridViewTextBoxColumn();
        colDeskripsi = new DataGridViewTextBoxColumn();
        colDibuatPada = new DataGridViewTextBoxColumn();
        bindingSource = new BindingSource(components);
        toolStrip.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)bindingSource).BeginInit();
        SuspendLayout();
        //
        // toolStrip
        //
        toolStrip.GripStyle = ToolStripGripStyle.Hidden;
        toolStrip.Items.AddRange(new ToolStripItem[] { btnMuatUlang, btnSimpan, btnHapus, lblStatus });
        toolStrip.Location = new Point(0, 0);
        toolStrip.Name = "toolStrip";
        toolStrip.Size = new Size(800, 25);
        toolStrip.TabIndex = 0;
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
        grid.Columns.AddRange(new DataGridViewColumn[] { colNama, colDeskripsi, colDibuatPada });
        grid.DataSource = bindingSource;
        grid.Dock = DockStyle.Fill;
        grid.Location = new Point(0, 25);
        grid.Name = "grid";
        grid.Size = new Size(800, 425);
        grid.TabIndex = 1;
        //
        // colNama
        //
        colNama.DataPropertyName = "nama";
        colNama.FillWeight = 35F;
        colNama.HeaderText = "Nama";
        colNama.MaxInputLength = 100;
        colNama.Name = "colNama";
        //
        // colDeskripsi
        //
        colDeskripsi.DataPropertyName = "deskripsi";
        colDeskripsi.FillWeight = 50F;
        colDeskripsi.HeaderText = "Deskripsi";
        colDeskripsi.Name = "colDeskripsi";
        //
        // colDibuatPada
        //
        colDibuatPada.DataPropertyName = "dibuat_pada";
        colDibuatPada.FillWeight = 15F;
        colDibuatPada.HeaderText = "Dibuat";
        colDibuatPada.Name = "colDibuatPada";
        colDibuatPada.ReadOnly = true;
        //
        // KategoriView
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(grid);
        Controls.Add(toolStrip);
        Name = "KategoriView";
        Size = new Size(800, 450);
        toolStrip.ResumeLayout(false);
        toolStrip.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ((System.ComponentModel.ISupportInitialize)bindingSource).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private ToolStrip toolStrip;
    private ToolStripButton btnMuatUlang;
    private ToolStripButton btnSimpan;
    private ToolStripButton btnHapus;
    private ToolStripLabel lblStatus;
    private DataGridView grid;
    private DataGridViewTextBoxColumn colNama;
    private DataGridViewTextBoxColumn colDeskripsi;
    private DataGridViewTextBoxColumn colDibuatPada;
    private BindingSource bindingSource;
}
