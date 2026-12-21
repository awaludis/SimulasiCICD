# Setup GitHub & Supabase (sekali jalan, oleh pemilik repo)

Pipeline sudah ada di repository, tetapi beberapa pengaturan hanya bisa dilakukan lewat
halaman Settings GitHub dan dashboard Supabase.

## 1. Supabase: dua database

1. Buat akun di [supabase.com](https://supabase.com), lalu buat **dua project**:
   `inventaris-staging` dan `inventaris-production` (paket gratis mengizinkan 2 project aktif).
   Catat password database masing-masing.
2. Di setiap project klik **Connect** → pilih **Session pooler** → tab **.NET**.
   Salin connection string-nya, ganti `[YOUR-PASSWORD]`, dan tambahkan `;SSL Mode=Require`. Contoh:
   ```
   User Id=postgres.abcdefghijk;Password=RAHASIA;Server=aws-0-ap-southeast-1.pooler.supabase.com;Port=5432;Database=postgres;SSL Mode=Require
   ```
   > Gunakan **Session pooler**, bukan *Direct connection*. Koneksi direct hanya IPv6 dan
   > sering gagal dari runner GitHub Actions atau jaringan kantor.
3. Project gratis akan *pause* jika tidak dipakai 7 hari. Aktifkan lagi dari dashboard bila perlu.

Tabel dibuat oleh pipeline (migrasi), tidak perlu dibuat manual. Tabel diberi RLS tanpa policy
sehingga tertutup dari REST API publik Supabase; aplikasi memakai user `postgres` pemilik tabel.

## 2. GitHub: pengaturan merge

**Settings → General → Pull Requests**
- ✅ Allow squash merging → *Default commit message*: **Pull request title**
- ❌ Allow merge commits, ❌ Allow rebase merging
- ✅ Automatically delete head branches

## 3. GitHub: environments & secrets

**Settings → Environments → New environment**

| Environment | Secret `INVENTORY_DB` | Deployment branches and tags | Proteksi |
|---|---|---|---|
| `staging` | connection string Supabase **staging** | branch `main`, tag `v*` | – |
| `production` | connection string Supabase **production** | tag `v*` saja | ✅ **Required reviewers** (pilih lead/QA), ✅ Prevent self-review |

Sebelum `INVENTORY_DB` di staging diisi, job staging tetap hijau tetapi memberi peringatan
"migrasi dilewati". Production akan gagal jika secret kosong.

## 4. GitHub: proteksi branch `main`

**Settings → Rules → Rulesets → New branch ruleset**
- Target: branch default (`main`), Enforcement: **Active**
- ✅ Restrict deletions, ✅ Block force pushes
- ✅ **Require a pull request before merging**
  - Required approvals: **1**
  - ✅ Dismiss stale approvals when new commits are pushed
  - ✅ Require review from Code Owners
  - ✅ Require conversation resolution before merging
- ✅ **Require status checks to pass**, ✅ Require branches to be up to date. Tambahkan:
  - `Aturan migrasi DB`
  - `Build, format & test (Linux)`
  - `Build WinForms (Windows)`
  - `Analisis C#`
  - `Conventional Commits`

  (Nama check baru muncul di daftar setelah workflow pernah berjalan sekali; buka satu PR dulu.)

> **Belajar sendirian?** GitHub tidak mengizinkan meng-approve PR milik sendiri. Undang satu
> teman sebagai collaborator, atau sementara set *Required approvals* = 0 (status check tetap wajib).

**Tag ruleset** (opsional tapi disarankan): *New tag ruleset* → target `v*` →
✅ Restrict creations/updates/deletions, dengan bypass hanya untuk maintainer. Dengan begitu hanya
maintainer yang bisa memicu rilis production.

## 5. GitHub: keamanan

**Settings → Advanced Security** (atau *Code security*)
- ✅ Dependabot alerts, ✅ Dependabot security updates
- ✅ Secret scanning, ✅ **Push protection** (menolak push yang berisi password/token)
- CodeQL sudah dijalankan oleh workflow `codeql.yml`

**Settings → Actions → General → Workflow permissions**: *Read repository contents* (default aman;
workflow yang butuh izin lebih sudah memintanya sendiri).

## 6. CODEOWNERS
Edit `.github/CODEOWNERS`, ganti username dengan anggota/tim Anda.

## 7. Uji coba pertama
1. Buat branch, ubah sesuatu kecil, buka PR → lihat CI berjalan.
2. Merge → tab Actions → workflow **CD** → job *Deploy STAGING* → cek tabel di Supabase staging
   (Table Editor).
3. Buat tag `v0.1.0` → CD menunggu approval → setujui → cek halaman **Releases**.
