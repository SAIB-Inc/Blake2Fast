#!/usr/bin/env bash
# Runs Blake.Test in the four SIMD modes; builds nothing, so build first. Each TRX goes to out/trx/<mode>.
set -uo pipefail
cd "$(dirname "${BASH_SOURCE[0]}")/.."
failed=0
for m in default: avx512:DOTNET_EnableAVX512=0 avx2:DOTNET_EnableAVX2=0 scalar:DOTNET_EnableHWIntrinsic=0; do
  echo "=== ${m%%:*}"
  env ${m#*:} dotnet test --project tests/Blake.Test -c Release --no-build --no-restore --report-xunit-trx --report-xunit-trx-filename blake-test.trx --results-directory "$PWD/out/trx/${m%%:*}" || failed=1
done
exit "$failed"
