#!/usr/bin/env bash
# Bir görseli Codex CLI'nin yerleşik görsel aracıyla düz vektör üslubunda, chroma key zeminde üretir.
#   gen.sh <anahtar> <macenta|yesil|mavi|sahne> [referans.png ...]
# Prompt: prompts/<anahtar>.txt + prompts/_stil.txt + vektör kuralları (clevio-mono Asset_Pipeline/Vektör/kurallar)
# Çıktı : kaynak/<anahtar>.duz.source.png · günlük logs/<anahtar>.log
# Sonra : vektor.sh <anahtar> (vtracer ile SVG)
set -u
here="$(cd "$(dirname "$0")" && pwd)"
kural="${KURAL:-/Users/omur/Projects/clevio-mono/CleverKids Obsidian Vault/Asset_Pipeline/Vektör/kurallar}"
key="$1"; zemin="$2"; shift 2
codex="${CODEX:-codex}"
case "$zemin" in
  yesil) ad="chroma green"; hex="#00FF00" ;;
  macenta) ad="magenta"; hex="#FF00FF" ;;
  mavi) ad="blue"; hex="#0000FF" ;;
  sahne) ad=""; hex="" ;;
  *) echo "zemin: yesil | macenta | mavi | sahne" >&2; exit 2 ;;
esac
images=(); refs=""
for ref in "$@"; do images+=(-i "$ref"); refs="$refs $(basename "$ref")"; done
is="$(mktemp -d)"
start=$(date +%s)
{
  echo "Use your built-in image generation tool to create exactly ONE image, then save it as out.png in the current working directory (copy the generated file there). Do not write code, do not edit any other file."
  if [ -n "$refs" ]; then echo; echo "Attached reference image(s):$refs. Use them ONLY as described in the brief."; fi
  echo
  cat "$here/prompts/$key.txt"
  echo
  cat "$here/prompts/_stil.txt"
  if [ "$zemin" = sahne ]; then cat "$kural/duz-sahne.txt"; else sed -e "s/{ZEMIN_ADI}/$ad/g" -e "s/{ZEMIN_HEX}/$hex/g" "$kural/duz-nesne.txt"; fi
  if [ "${GRADYAN:-0}" = 1 ]; then cat "$kural/gradyan.txt"; fi
  if [ -f "$here/prompts/$key.not.txt" ]; then echo; cat "$here/prompts/$key.not.txt"; fi
} | "$codex" exec --skip-git-repo-check -s workspace-write -C "$is" ${images[@]+"${images[@]}"} - > "$here/logs/$key.log" 2>&1
sure=$(( $(date +%s) - start ))
if [ -f "$is/out.png" ]; then
  mv "$is/out.png" "$here/kaynak/$key.duz.source.png"; echo "OK $key ${sure}s"
else
  echo "FAIL $key ${sure}s (logs/$key.log)"
fi
rm -rf "$is"
