# Panduan Kontribusi

Ringkasan aturan main. Penjelasan lengkap ada di [docs/alur-kerja-tim.md](docs/alur-kerja-tim.md).

1. **Jangan push langsung ke `main`.** Buat branch dari `main` yang terbaru:
   `feature/<no-issue>-deskripsi`, `fix/<no-issue>-deskripsi`, atau `db/<no-issue>-deskripsi`.
2. **Branch berumur pendek** (idealnya ≤ 2 hari). Pecah pekerjaan besar menjadi beberapa PR kecil.
3. **Commit & judul PR** memakai [Conventional Commits](https://www.conventionalcommits.org/):
   `feat: ...`, `fix: ...`, `db: ...`, `docs: ...`, `test: ...`, `refactor: ...`, `ci: ...`, `chore: ...`
4. Sebelum membuka PR, jalankan di lokal:
   ```bash
   dotnet format
   ```
   ```bash
   dotnet test
   ```
5. **PR wajib**: CI hijau + minimal 1 approval. Merge dengan **Squash and merge**.
6. **Migrasi database**: selalu file baru `db/migrations/NNNN_deskripsi.sql`. File lama tidak boleh diubah.
   Baca [docs/migrasi-database.md](docs/migrasi-database.md).
7. **Rahasia** (password, connection string Supabase) tidak boleh di-commit. Simpan di
   `appsettings.Local.json` (sudah di-.gitignore) atau GitHub Secrets.
