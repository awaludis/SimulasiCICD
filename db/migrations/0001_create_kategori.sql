-- 0001: tabel kategori produk
-- ATURAN: file migrasi yang sudah masuk ke main TIDAK BOLEH diubah.
-- Perubahan skema berikutnya = file baru dengan nomor berikutnya.

CREATE TABLE kategori (
    id           INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nama         VARCHAR(100) NOT NULL,
    deskripsi    TEXT NULL,
    dibuat_pada  TIMESTAMPTZ NOT NULL DEFAULT now(),
    CONSTRAINT uq_kategori_nama UNIQUE (nama)
);

-- Supabase membuka schema "public" lewat REST API (PostgREST).
-- RLS tanpa policy = tabel tertutup untuk API publik.
-- Aplikasi WinForms memakai user pemilik tabel, jadi tetap bisa akses.
ALTER TABLE kategori ENABLE ROW LEVEL SECURITY;
