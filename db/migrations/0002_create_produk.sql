-- 0002: tabel produk

CREATE TABLE produk (
    id           INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    sku          VARCHAR(50)  NOT NULL,
    nama         VARCHAR(150) NOT NULL,
    kategori_id  INTEGER      NOT NULL REFERENCES kategori (id) ON DELETE RESTRICT,
    harga        NUMERIC(18,2) NOT NULL DEFAULT 0,
    stok         INTEGER      NOT NULL DEFAULT 0,
    dibuat_pada  TIMESTAMPTZ  NOT NULL DEFAULT now(),
    diubah_pada  TIMESTAMPTZ  NOT NULL DEFAULT now(),
    CONSTRAINT uq_produk_sku UNIQUE (sku),
    CONSTRAINT ck_produk_harga CHECK (harga >= 0),
    CONSTRAINT ck_produk_stok  CHECK (stok >= 0)
);

CREATE INDEX ix_produk_kategori_id ON produk (kategori_id);

ALTER TABLE produk ENABLE ROW LEVEL SECURITY;
