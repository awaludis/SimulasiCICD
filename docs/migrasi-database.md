# Migrasi Database

Skema database dikelola sebagai **file SQL berurutan** di `db/migrations/` dan dijalankan oleh
**DbUp** (`src/Inventory.DbMigrator`). DbUp mencatat skrip yang sudah dijalankan di tabel
`schemaversions`, sehingga setiap skrip hanya dijalankan **sekali** di setiap database
(lokal, test, staging, production).

## Aturan emas

1. **Satu perubahan = satu file baru** dengan nomor berikutnya: `0004_tambah_kolom_satuan.sql`.
2. **File yang sudah masuk `main` tidak boleh diubah, dihapus, atau di-rename.** File itu mungkin
   sudah dijalankan di production; mengubahnya membuat database berbeda-beda. CI menolaknya.
3. Nama file: `NNNN_deskripsi_huruf_kecil.sql`. Nomor tidak boleh dobel. Ini juga dicek CI.
4. Perubahan harus **aman untuk data yang sudah ada** dan sebaiknya **kompatibel ke belakang**.

> Nama skrip yang dicatat DbUp mengandung nama project (`Inventory.DbMigrator.migrations.0001_...`).
> Jangan me-rename project `Inventory.DbMigrator`, karena semua skrip akan dianggap baru.

## Membuat migrasi baru

```bash
git switch -c db/18-kolom-satuan
```

Buat file `db/migrations/0004_tambah_kolom_satuan.sql`:

```sql
-- 0004: satuan produk (pcs, box, kg)
ALTER TABLE produk ADD COLUMN satuan VARCHAR(20) NOT NULL DEFAULT 'pcs';
```

Coba di database lokal:

```bash
dotnet run --project src/Inventory.DbMigrator -- --dry-run
```
```bash
dotnet run --project src/Inventory.DbMigrator
```

Lalu perbarui query di `ProdukRepository`, kolom di `ProdukView`, dan test. Kirim dalam
**satu PR** jika kecil, atau pisah jadi PR migrasi dulu, lalu PR kode.

Ingin mengulang database lokal dari nol?

```bash
docker compose down -v
```
```bash
docker compose up -d
```

## Pola perubahan yang aman (expand → contract)

Aplikasi desktop tidak ter-update serentak: setelah rilis, sebagian pengguna masih memakai versi
lama. Jadi skema baru harus tetap bisa dipakai aplikasi lama.

| Ingin | ❌ Langsung | ✅ Bertahap |
|---|---|---|
| Tambah kolom wajib | `ADD COLUMN x NOT NULL` (gagal jika ada data) | `ADD COLUMN x ... NOT NULL DEFAULT ...` |
| Rename kolom | `RENAME COLUMN a TO b` (aplikasi lama rusak) | Rilis 1: tambah `b`, isi dari `a`, aplikasi menulis ke keduanya → Rilis 2: aplikasi hanya pakai `b` → Rilis 3: hapus `a` |
| Hapus kolom | `DROP COLUMN` di rilis yang sama dengan perubahan kode | Hapus dari kode dulu, `DROP` di rilis berikutnya |
| Ubah tipe | `ALTER TYPE` di tabel besar (mengunci tabel) | Kolom baru + salin data bertahap |

## Konflik nomor migrasi

Developer A dan B sama-sama membuat `0004_...sql` di branch masing-masing. A merge duluan.
CI di PR B akan gagal ("Nomor migrasi dobel") setelah B me-rebase. Solusi untuk B:

```bash
git fetch origin
```
```bash
git rebase origin/main
```
```bash
git mv db/migrations/0004_punya_b.sql db/migrations/0005_punya_b.sql
```

File B belum pernah masuk `main`, jadi boleh di-rename.

## Kenapa tidak memakai EF Core Migrations?
Aplikasi ini memakai DataSet/ADO.NET, bukan EF Core. Memasang EF hanya untuk migrasi berarti
membawa ORM besar tanpa memakai fitur utamanya, dan ada dua "sumber kebenaran" (model C# dan
query SQL). File SQL murni lebih mudah di-review semua developer dan DBA.
