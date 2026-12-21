# Alur Kerja Tim

## 1. Strategi branching: trunk-based development

```
main  ──●────●────●────●────●────●──►   (selalu bisa dirilis)
         \  /      \  /      \  /
          ●●        ●●        ●●         feature/12-cari-produk, fix/15-stok-negatif, ...
                         ▲
                     tag v1.1.0  → rilis ke production
```

- **`main`** adalah satu-satunya branch permanen dan harus **selalu dalam kondisi bisa dirilis**.
- Setiap pekerjaan dikerjakan di **branch pendek** dari `main`, lalu kembali lewat **Pull Request**.
- Tidak ada branch `develop` atau `release`. Rilis = memberi **tag** `vX.Y.Z` pada commit di `main`.

### Penamaan branch

| Awalan | Untuk | Contoh |
|---|---|---|
| `feature/` | fitur baru | `feature/12-filter-kategori` |
| `fix/` | perbaikan bug | `fix/15-harga-desimal` |
| `db/` | perubahan skema database | `db/18-kolom-satuan` |
| `docs/`, `ci/`, `chore/` | dokumentasi, pipeline, perawatan | `ci/cache-nuget` |

### Kenapa branch harus pendek?
Semakin lama branch hidup, semakin jauh ia tertinggal dari `main` dan semakin besar konflik
saat di-merge. Jika fitur besar, pecah menjadi beberapa PR kecil yang masing-masing aman di-merge
(misalnya PR 1: migrasi kolom baru, PR 2: logika data, PR 3: tampilan).

## 2. Siklus kerja harian developer

```bash
git switch main
```
```bash
git pull
```
```bash
git switch -c feature/12-filter-kategori
```

Kerjakan perubahan, lalu commit kecil-kecil:

```bash
git commit -m "feat: tambah filter kategori di tab produk"
```

Sebelum push, sinkronkan dengan `main` terbaru (rebase lebih rapi daripada merge):

```bash
git fetch origin
```
```bash
git rebase origin/main
```
```bash
dotnet format
```
```bash
dotnet test
```
```bash
git push -u origin feature/12-filter-kategori
```

Lalu buka Pull Request di GitHub. Template PR akan muncul otomatis.

## 3. Conventional Commits

Format: `<jenis>: <ringkasan singkat dalam huruf kecil>`

| Jenis | Arti | Dampak versi (SemVer) |
|---|---|---|
| `feat` | fitur baru | MINOR (1.**2**.0) |
| `fix` | perbaikan bug | PATCH (1.2.**1**) |
| `db` | perubahan skema/data | biasanya MINOR |
| `feat!` / `BREAKING CHANGE:` | perubahan tidak kompatibel | MAJOR (**2**.0.0) |
| `docs`, `test`, `refactor`, `ci`, `chore`, `perf` | lain-lain | tidak memicu rilis |

Karena PR di-merge dengan **Squash and merge**, **judul PR** menjadi pesan commit di `main`.
Workflow `Judul PR` mengecek formatnya.

## 4. Pull Request & code review

**Penulis PR:**
- PR kecil (idealnya < 400 baris berubah). PR kecil di-review lebih cepat dan lebih teliti.
- Isi template: apa, kenapa, cara menguji.
- Pastikan semua check hijau. Kalau merah, buka tab *Checks* untuk melihat penyebabnya.
- Build WinForms dari PR tersedia sebagai artifact `inventaris-pr-<nomor>`, jadi reviewer bisa mencoba tanpa build sendiri.

**Reviewer:**
- Fokus pada: kebenaran logika, aturan bisnis, keamanan (SQL injection, rahasia di kode),
  migrasi database (aman untuk data yang sudah ada?), keterbacaan.
- Gunakan *Request changes* untuk hal yang wajib diperbaiki, *Comment* untuk saran.
- CODEOWNERS otomatis meminta review dari pemilik area (misalnya `db/migrations/`).

**Syarat merge (diatur oleh branch protection):**
1. Semua status check wajib hijau
2. Minimal 1 approval, dan approval dari Code Owner untuk area sensitif
3. Branch up-to-date dengan `main`
4. Semua percakapan review sudah *resolved*

## 5. Pembagian kerja agar jarang konflik

Struktur proyek sengaja dipisah supaya beberapa developer bisa bekerja paralel:

| Area | File | Tips |
|---|---|---|
| Aturan bisnis | `Inventory.Data/Validasi.cs` | mudah di-unit test, tanpa database |
| Query & simpan | `Inventory.Data/*Repository.cs` | setiap tabel satu file |
| Tampilan | `Inventory.WinForms/*View.cs` | setiap layar satu UserControl |
| Skema | `db/migrations/*.sql` | satu perubahan = satu file baru |

**Hati-hati dengan file `*.Designer.cs`.** File ini dibuat oleh designer Visual Studio dan sangat
sering bentrok jika dua orang mengubah form yang sama. Koordinasikan: satu form = satu orang
dalam satu waktu.

## 6. Rilis

Dilakukan oleh lead/maintainer ketika `main` siap dirilis:

```bash
git switch main
```
```bash
git pull
```
```bash
git tag -a v1.1.0 -m "Rilis 1.1.0"
```
```bash
git push origin v1.1.0
```

Tag memicu pipeline CD → staging → **menunggu approval** → production → GitHub Release.
Detail di [pipeline-ci-cd.md](pipeline-ci-cd.md).

### Hotfix
Pada trunk-based, hotfix juga lewat PR biasa ke `main` (`fix: ...`), lalu tag versi PATCH (`v1.1.1`).
Jika `main` sudah berisi fitur yang belum siap dirilis, buat branch `release/v1.1.x` dari tag
`v1.1.0`, cherry-pick commit perbaikannya, lalu beri tag `v1.1.1` dari branch tersebut. Langkah
ini membutuhkan penyesuaian aturan "tag harus dari main" di `cd.yml`.
