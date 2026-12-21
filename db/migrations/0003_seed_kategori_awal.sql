-- 0003: data awal (seed) kategori
-- Contoh migrasi data, bukan hanya skema.

INSERT INTO kategori (nama, deskripsi) VALUES
    ('Elektronik', 'Perangkat dan aksesoris elektronik'),
    ('Alat Tulis', 'Perlengkapan kantor dan alat tulis'),
    ('Makanan',    'Makanan dan minuman kemasan')
ON CONFLICT (nama) DO NOTHING;
