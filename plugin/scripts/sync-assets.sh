#!/usr/bin/env bash
# Copia o CSS e o JS do tema Infinity (repositório infinity) para dentro do plugin.
# O repositório infinity continua sendo a fonte da verdade do tema; o plugin só embala.
#
# Uso: scripts/sync-assets.sh [caminho-do-repo-infinity] [ref]
#   caminho: padrão ../infinity
#   ref:     branch, tag ou commit (padrão: o que estiver no working tree)
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
SRC="${1:-$ROOT/../infinity}"
REF="${2:-}"
WEB="$ROOT/Jellyfin.Plugin.Infinity/Web"

[ -d "$SRC/.git" ] || { echo "repositório infinity não encontrado em $SRC" >&2; exit 1; }

TMP=""
if [ -n "$REF" ]; then
  TMP="$(mktemp -d)"
  git -C "$SRC" archive "$REF" css js | tar -x -C "$TMP"
  FROM="$TMP"
else
  FROM="$SRC"
fi

mkdir -p "$WEB/css" "$WEB/js"
cp "$FROM/css/finity-complete.css" "$FROM/css/dashboard.css" "$FROM/css/slideshowpure.css" "$WEB/css/"
cp "$FROM/js/slideshowpure.js" "$FROM/js/clickableSlideshow.js" "$FROM/js/clickableTitles.js" "$WEB/js/"

COMMIT="$(git -C "$SRC" rev-parse --short "${REF:-HEAD}")"
echo "$COMMIT" > "$WEB/INFINITY_COMMIT"
[ -n "$TMP" ] && rm -rf "$TMP"
echo "assets do infinity copiados (commit $COMMIT)"
