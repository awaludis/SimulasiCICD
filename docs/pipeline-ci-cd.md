# Pipeline CI/CD

## Gambaran besar

```
 Developer        Pull Request              main                       tag v1.2.0
 ─────────        ────────────              ────                       ──────────
 push branch ──►  CI ──────────► merge ──►  CI ─► Build ─► STAGING      CI ─► Build ─► STAGING ─► ⏸ approval ─► PRODUCTION
                  • aturan migrasi           (exe+migrator)  • migrasi DB                                        • migrasi DB
                  • format                                   • zip staging                                       • GitHub Release (zip)
                  • build Linux+Windows
                  • test + coverage
                  • scan paket rentan
                  CodeQL
                  Judul PR
```

| Workflow | File | Pemicu |
|---|---|---|
| CI | `.github/workflows/ci.yml` | Pull Request ke `main`; dipanggil oleh CD |
| CD | `.github/workflows/cd.yml` | push ke `main`, tag `v*.*.*` |
| CodeQL | `.github/workflows/codeql.yml` | PR, push ke `main`, mingguan |
| Judul PR | `.github/workflows/pr-title.yml` | PR dibuka/diubah |
| Dependabot | `.github/dependabot.yml` | mingguan, membuka PR update paket |

## CI: gerbang kualitas setiap Pull Request

| Job | Runner | Langkah | Kenapa |
|---|---|---|---|
| **Aturan migrasi DB** | Ubuntu | `scripts/cek-migrasi.sh` | File migrasi lama tidak boleh diubah, nama & nomor harus benar |
| **Build, format & test** | Ubuntu | `dotnet format --verify-no-changes` | Gaya kode seragam antar developer (`.editorconfig`) |
| | | `dotnet build -c Release` | Warning dianggap error (`Directory.Build.props`) |
| | | `dotnet test` + coverage | Unit test **dan** integration test ke Postgres sungguhan di Docker. Seluruh migrasi dijalankan dari nol, jadi skrip SQL yang salah ketahuan di sini, bukan di production |
| | | Batas coverage `Inventory.Data` ≥ 80% | Logika data wajib ditest |
| | | `dotnet list package --vulnerable` | Paket NuGet dengan celah keamanan ditolak |
| **Build WinForms** | Windows | `dotnet publish -r win-x64` | WinForms hanya bisa di-build penuh di Windows; hasilnya diunggah untuk dicoba reviewer |
| **CodeQL** | Ubuntu | analisis statis | Mendeteksi pola rentan (SQL injection, dll.) |
| **Judul PR** | Ubuntu | Conventional Commits | Riwayat `main` rapi, catatan rilis otomatis |

Kenapa CI dibagi dua runner? Integration test memakai Testcontainers (Docker **Linux**), yang tidak
tersedia di runner Windows GitHub. WinForms sebaliknya butuh Windows.

## CD: dari main ke production

### 1. Build sekali (`build`)
- Hanya berjalan jika CI hijau (`needs: ci`).
- Untuk tag: memastikan commit tag ada di `main`.
- Menghasilkan 2 artefak: **winforms** (exe self-contained) dan **migrator**.
- Versi diambil otomatis dari tag git oleh **MinVer**:
  - commit di main tanpa tag → `1.1.1-alpha.0.3` (pre-release)
  - tag `v1.2.0` → `1.2.0`

### 2. Staging (`staging`, environment `staging`)
1. `migrator --dry-run`: menampilkan skrip yang akan dijalankan (tercatat di log)
2. `migrator`: menjalankan migrasi ke database Supabase **staging**
3. `migrator --verifikasi`: *smoke test*, memastikan tidak ada skrip tertunda dan tabel bisa dibaca
4. Membuat zip dengan `appsettings.json` → `Lingkungan: Staging`, diunggah sebagai artifact untuk QA

### 3. Production (`production`, hanya untuk tag)
1. **Menunggu persetujuan** reviewer yang ditentukan di environment `production`
2. Migrasi + verifikasi ke database Supabase **production**
3. Zip dengan `Lingkungan: Production` → **GitHub Release** dengan catatan rilis otomatis dari judul PR

### Build once, deploy many
`Inventaris.exe` yang diuji di staging adalah file **yang sama persis** dengan yang dirilis ke
production. Yang berbeda hanya `appsettings.json`. Ini mencegah "di staging jalan, di production tidak"
akibat build ulang.

### Rahasia
- Connection string disimpan sebagai secret `INVENTORY_DB` di **masing-masing environment**
  (staging dan production punya nilai berbeda). Job hanya bisa membaca secret milik environment-nya.
- Repo ini publik, jadi zip rilis **tidak boleh** berisi password. Pengguna mengisinya saat pertama membuka aplikasi.

## Rollback

| Masalah | Tindakan |
|---|---|
| Bug di aplikasi | Pengguna memakai zip rilis sebelumnya dari halaman Releases; perbaikan lewat PR `fix:` lalu tag PATCH |
| Migrasi salah tapi sudah jalan | **Jangan** mengedit file lama. Buat migrasi baru yang memperbaiki (*roll forward*) |
| Migrasi gagal di tengah | DbUp menjalankan setiap skrip dalam transaksi, jadi skrip yang gagal otomatis dibatalkan. Perbaiki lewat PR, lalu jalankan ulang pipeline |

Karena itu perubahan skema sebaiknya **kompatibel ke belakang** (lihat [migrasi-database.md](migrasi-database.md)):
aplikasi versi lama tetap berjalan dengan skema baru.

## Menjalankan ulang / manual
- Tab **Actions** → pilih run → **Re-run failed jobs**
- Workflow **CI** bisa dijalankan manual (`workflow_dispatch`)
