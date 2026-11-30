#!/usr/bin/env bash
# Every CI check, in order; the first failure stops it. CI and the box gate both run: bash eng/ci.sh
set -uo pipefail
cd "$(dirname "${BASH_SOURCE[0]}")/.."
F='-m:3 -nodeReuse:false --disable-build-servers -p:UseSharedCompilation=false'
step() { echo "=== $*"; "$@" || exit 1; }
step dotnet tool restore
step dotnet restore src/Blake2Fast.sln $F
step dotnet build src/Blake2Fast.sln -c Debug --no-restore -warnaserror $F
step dotnet format src/Blake2Fast.sln --no-restore --verify-no-changes
step dotnet build src/Blake2Fast.sln -c Release --no-restore -warnaserror $F
step bash eng/test.sh
step bash eng/regen.sh --check
step bash eng/check-package.sh
echo "CI OK"
