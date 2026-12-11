#!/usr/bin/env bash
# Düz ustayı (kaynak/<anahtar>.duz.source.png) clevio-mono'nun vektör hattıyla SVG'ye çevirir.
#   vektor.sh <anahtar> [vektor.py ek ayarları]   →  vektor/<anahtar>.svg · .onizleme.png · .olcum.json
set -eu
here="$(cd "$(dirname "$0")" && pwd)"
arac="${ARAC:-/Users/omur/Projects/clevio-mono/CleverKids Obsidian Vault/Asset_Pipeline/Vektör/arac}"
key="$1"; shift
~/.cache/clevio-vektor/bin/python -I "$arac/vektor.py" "$here/kaynak/$key.duz.source.png" "$here/vektor" --tag "$key" "$@"
