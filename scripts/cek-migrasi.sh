#!/usr/bin/env bash
# Aturan migrasi database yang dicek di setiap Pull Request:
#   1. File migrasi yang SUDAH ADA di branch tujuan tidak boleh diubah/dihapus/di-rename
#      (karena mungkin sudah dijalankan di staging/production).
#   2. Nama file harus berpola NNNN_deskripsi_huruf_kecil.sql
#   3. Nomor urut tidak boleh dobel (dua developer membuat 0004 bersamaan = konflik).
#
# Pemakaian: scripts/cek-migrasi.sh <ref-branch-tujuan>   (contoh: origin/main)
set -euo pipefail

BASE="${1:-origin/main}"
DIR="db/migrations"
gagal=0

echo "Membandingkan $DIR dengan $BASE ..."

# 1. Hanya boleh MENAMBAH file (status A). M=modified, D=deleted, R=renamed => ditolak.
while IFS=$'\t' read -r status file rest; do
  [[ -z "${status:-}" ]] && continue
  if [[ "$status" != "A" ]]; then
    echo "::error file=$file::Migrasi yang sudah ada tidak boleh diubah (status: $status). Buat file migrasi BARU."
    gagal=1
  fi
done < <(git diff --name-status --no-renames "$BASE"...HEAD -- "$DIR" || true)

# 2. Pola nama file
for f in "$DIR"/*.sql; do
  nama="$(basename "$f")"
  if [[ ! "$nama" =~ ^[0-9]{4}_[a-z0-9_]+\.sql$ ]]; then
    echo "::error file=$f::Nama file migrasi harus berpola NNNN_deskripsi.sql (huruf kecil), contoh 0004_tambah_kolom_satuan.sql"
    gagal=1
  fi
done

# 3. Nomor urut unik
dobel="$(ls "$DIR"/*.sql | xargs -n1 basename | cut -c1-4 | sort | uniq -d)"
if [[ -n "$dobel" ]]; then
  echo "::error::Nomor migrasi dobel: $dobel. Ganti nomor file Anda ke nomor berikutnya yang belum dipakai (rebase dulu dari main)."
  gagal=1
fi

if [[ $gagal -eq 0 ]]; then
  echo "OK: aturan migrasi terpenuhi."
fi
exit $gagal
