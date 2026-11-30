#!/usr/bin/env bash
# Regenerates the T4 outputs (*.g.cs). With --check it writes nothing and fails if any is stale.
set -euo pipefail
cd "$(dirname "${BASH_SOURCE[0]}")/../src/Blake2Fast"
T=$(mktemp -d)
trap 'rm -rf "$T"' EXIT
stale=0
while IFS= read -r tt; do
  (cd "$(dirname "$tt")" && DOTNET_ROLL_FORWARD=Major dotnet t4 -o "$T/out" "$(basename "$tt")")
  g=${tt%.tt}.g.cs
  if [ "${1:-}" != --check ]; then
    cp "$T/out.g.cs" "$g"
  elif ! cmp -s "$T/out.g.cs" "$g"; then
    echo "stale: src/Blake2Fast/${g#./}"
    stale=1
  fi
done < <(find . -name '*.tt' | sort)
exit "$stale"
