#!/usr/bin/env python3
"""Gagalkan build jika line coverage sebuah assembly di bawah batas minimal.

Pemakaian: cek-coverage.py <file.cobertura.xml> <nama-assembly> <batas-persen>
"""
import sys
import xml.etree.ElementTree as ET

berkas, assembly, batas = sys.argv[1], sys.argv[2], float(sys.argv[3])
root = ET.parse(berkas).getroot()
paket = next((p for p in root.iter("package") if p.get("name") == assembly), None)
if paket is None:
    print(f"::error::Assembly {assembly} tidak ditemukan di laporan coverage")
    sys.exit(1)

line = float(paket.get("line-rate", 0)) * 100
branch = float(paket.get("branch-rate", 0)) * 100
print(f"{assembly}: line {line:.1f}% | branch {branch:.1f}% | batas minimal line {batas:.0f}%")
if line < batas:
    print(f"::error::Coverage {assembly} {line:.1f}% di bawah batas {batas:.0f}%. Tambahkan test.")
    sys.exit(1)
