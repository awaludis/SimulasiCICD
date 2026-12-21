#!/usr/bin/env bash
# Membuat zip rilis dari hasil publish yang SAMA, hanya appsettings.json yang dibedakan.
# Zip TIDAK berisi password database (repository publik!). Saat pertama dijalankan,
# aplikasi meminta connection string dan menyimpannya di appsettings.Local.json pengguna.
#
# Pemakaian: scripts/paket-rilis.sh <folder-publish> <Staging|Production> <versi>
set -euo pipefail

SUMBER="$1"; LINGKUNGAN="$2"; VERSI="$3"
KERJA="$(mktemp -d)"
cp -r "$SUMBER"/. "$KERJA"/

cat > "$KERJA/appsettings.json" <<JSON
{
  "Lingkungan": "$LINGKUNGAN",
  "ConnectionStrings": {
    "Inventory": ""
  }
}
JSON

mkdir -p dist
nama="Inventaris-${VERSI}-$(echo "$LINGKUNGAN" | tr '[:upper:]' '[:lower:]')-win-x64.zip"
(cd "$KERJA" && zip -qr "$OLDPWD/dist/$nama" .)
echo "Dibuat: dist/$nama"
