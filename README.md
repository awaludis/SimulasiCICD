# SimulasiCICD: Aplikasi Inventaris (WinForms + Supabase)

Proyek latihan untuk mempelajari **proses CI/CD lengkap** pada aplikasi bisnis yang
dikerjakan **banyak developer**. Aplikasinya sengaja sederhana (CRUD Kategori & Produk)
dan memakai pola yang umum di aplikasi bisnis lama: **WinForms + DataSet/DataTable + ADO.NET**,
terhubung langsung ke **PostgreSQL (Supabase)**.

```
WinForms (DataGridView ⇄ BindingSource ⇄ DataTable)
        │  ADO.NET: NpgsqlDataAdapter.Fill() / Update()
        ▼
Supabase Postgres  (staging / production)          Postgres di Docker (lokal & test)
        ▲
Inventory.DbMigrator (DbUp)  ← dijalankan oleh pipeline CD, bukan oleh aplikasi
```

## Isi repository

| Folder | Isi |
|---|---|
| `src/Inventory.Data` | Akses data ADO.NET (repository → `DataTable`), validasi aturan bisnis |
| `src/Inventory.WinForms` | Aplikasi desktop: tab Produk & Kategori |
| `src/Inventory.DbMigrator` | Console app yang menjalankan file SQL migrasi (DbUp) |
| `db/migrations` | Skema database sebagai file SQL berurutan (`0001_...sql`) |
| `tests/Inventory.Data.Tests` | Unit test + integration test ke Postgres sungguhan (Testcontainers) |
| `.github/workflows` | Pipeline CI, CD, CodeQL, cek judul PR |
| `scripts/` | Skrip bantu yang dipakai pipeline |
| `docs/` | Panduan proses tim & pipeline |

## Mulai cepat (developer)

Prasyarat: **.NET SDK 10**, **Docker Desktop**, dan **Windows** untuk menjalankan aplikasinya
(Visual Studio 2026 / Rider / VS Code).

```bash
git clone https://github.com/awaludis/SimulasiCICD.git
```

```bash
docker compose up -d
```

```bash
dotnet run --project src/Inventory.DbMigrator
```

```bash
dotnet run --project src/Inventory.WinForms
```

Langkah di atas: menyalakan Postgres lokal, membuat tabel (migrasi), lalu menjalankan aplikasi.
`appsettings.json` bawaan sudah mengarah ke database lokal tersebut.

Menjalankan semua test (butuh Docker menyala):

```bash
dotnet test
```

## Dokumentasi

1. [Alur kerja tim](docs/alur-kerja-tim.md): branching, commit, Pull Request, review
2. [Pipeline CI/CD](docs/pipeline-ci-cd.md): apa yang terjadi dari PR sampai rilis
3. [Migrasi database](docs/migrasi-database.md): cara mengubah skema dengan aman
4. [Setup GitHub & Supabase](docs/setup-github.md): langkah sekali-jalan untuk pemilik repo
5. [Latihan skenario](docs/latihan-skenario.md): simulasi kejadian nyata di tim
6. [CONTRIBUTING.md](CONTRIBUTING.md): ringkasan aturan kontribusi

## Keterbatasan (disengaja, karena ini simulasi)

- Aplikasi terhubung **langsung** ke database, jadi setiap pengguna memegang password database.
  Di sistem produksi sungguhan sebaiknya ada lapisan API di tengah.
- Zip rilis **tidak** berisi password. Saat pertama dibuka, aplikasi meminta connection string
  dan menyimpannya di `appsettings.Local.json` di komputer pengguna.
