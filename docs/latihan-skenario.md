# Latihan Skenario

Latihan ini mensimulasikan kejadian yang umum di tim pengembangan aplikasi bisnis. Paling seru
dikerjakan berdua atau bertiga (Developer A, Developer B, Lead).

---

### Latihan 1: Fitur pertama lewat PR
**Tujuan:** merasakan siklus branch → PR → CI → review → merge → staging.

1. Buat issue "Tampilkan total nilai stok (harga × stok) di status bar tab Produk".
2. Branch `feature/<no>-total-nilai-stok`, implementasikan, tambah unit test bila ada logika baru.
3. Buka PR berjudul `feat: tampilkan total nilai stok`. Amati check yang berjalan.
4. Reviewer mengunduh artifact `inventaris-pr-<no>`, mencoba, lalu approve.
5. Squash and merge → amati workflow CD sampai staging.

### Latihan 2: CI menolak kode
1. Di branch baru, ubah `Validasi.Produk` sehingga harga negatif diperbolehkan.
2. Push & buka PR → job test **merah**. Baca log: test mana yang gagal dan kenapa.
3. Coba juga: hapus satu spasi indentasi → `dotnet format` gagal; tambahkan variabel tak terpakai → build gagal.

### Latihan 3: Konflik nomor migrasi
1. Developer A: `db/..-satuan` membuat `0004_tambah_kolom_satuan.sql`.
2. Developer B (paralel): `db/..-barcode` membuat `0004_tambah_kolom_barcode.sql`.
3. A merge duluan. B rebase dari `main` → CI B gagal "Nomor migrasi dobel".
4. B me-rename ke `0005_...` (lihat [migrasi-database.md](migrasi-database.md)).

### Latihan 4: Mengubah migrasi lama (dilarang)
1. Edit `0002_create_produk.sql` (misalnya ubah panjang `nama`).
2. Buka PR → job **Aturan migrasi DB** gagal. Perbaiki dengan cara yang benar: migrasi baru
   `ALTER TABLE produk ALTER COLUMN nama TYPE VARCHAR(200);`.

### Latihan 5: Dua pengguna mengubah data yang sama
1. Jalankan aplikasi dua kali (dua jendela), keduanya membuka tab Produk.
2. Jendela 1 ubah stok produk X → Simpan. Jendela 2 ubah stok produk X juga → Simpan.
3. Jendela 2 mendapat pesan "sudah diubah oleh pengguna lain". Ini *optimistic concurrency*
   (`WHERE diubah_pada = @diubah_pada_asli`) yang juga dibuktikan oleh integration test.

### Latihan 6: Rilis ke production
1. Lead membuat tag `v1.0.0` dari `main` dan push tag.
2. CD: staging → **menunggu approval**. Reviewer production menyetujui di tab Actions.
3. Cek halaman **Releases**: ada zip dan catatan rilis otomatis dari judul PR.
4. Unduh zip, jalankan, isi connection string production → judul jendela tanpa label lingkungan.

### Latihan 7: Hotfix
1. Temukan "bug" di production (misalnya pesan salah ketik).
2. PR `fix: perbaiki pesan ...` → merge → tag `v1.0.1`.
3. Bandingkan catatan rilis v1.0.0 dan v1.0.1.

### Latihan 8: Dependabot
Saat Dependabot membuka PR update paket, perlakukan seperti PR developer: CI harus hijau,
baca changelog paket, lalu merge. Kalau CI merah, artinya update tersebut merusak sesuatu.

### Latihan 9: Rahasia bocor
1. Coba commit file berisi connection string Supabase asli (di branch latihan, **jangan push**
   jika push protection belum aktif).
2. Dengan *secret scanning push protection* aktif, GitHub menolak push tersebut.
3. Diskusikan: jika password terlanjur ter-push, yang harus dilakukan adalah **ganti password
   di Supabase** dan update secret GitHub. Menghapus commit saja tidak cukup.
