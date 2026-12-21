## Ringkasan
<!-- Apa yang diubah dan kenapa? Tautkan issue: "Closes #123" -->

## Jenis perubahan
- [ ] `feat` fitur baru
- [ ] `fix` perbaikan bug
- [ ] `db` perubahan skema/data database (ada file baru di `db/migrations/`)
- [ ] `refactor` / `test` / `docs` / `ci` / `chore`

## Cara menguji
<!-- Langkah untuk reviewer. Build WinForms dari PR ini tersedia di tab Actions > artifact "inventaris-pr-N". -->
1.
2.

## Checklist
- [ ] Judul PR mengikuti Conventional Commits (contoh: `feat: tambah pencarian produk`)
- [ ] Test ditambahkan/diperbarui untuk logika yang berubah
- [ ] Jika ada migrasi: file **baru** dengan nomor berikutnya, tidak mengubah file lama
- [ ] Jika ada migrasi: aman untuk data yang sudah ada di production (tidak menghapus data tanpa rencana)
- [ ] Tidak ada password/connection string asli di dalam commit
- [ ] Dokumentasi diperbarui bila perlu

## Screenshot (jika mengubah tampilan)
