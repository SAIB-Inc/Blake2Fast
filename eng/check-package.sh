#!/usr/bin/env bash
# Package check. With no argument it packs into out/check and checks that package; with a .nupkg path it
# checks that file and its sibling .snupkg and packs nothing. Prints OK or FAIL per check, runs them all.
set -uo pipefail
export LC_ALL=C
ARG=${1:+$(realpath "$1")}
cd "$(dirname "${BASH_SOURCE[0]}")/.."
failed=0
T=$(mktemp -d)
trap 'rm -rf "$T"' EXIT
if [ -z "$ARG" ]; then
  rm -rf out/check
  dotnet pack src/Blake2Fast/Blake2Fast.csproj -c Release -warnaserror -p:VersionSuffix=check.${GITHUB_RUN_NUMBER:-0} -p:ContinuousIntegrationBuild=true -o out/check || { echo "FAIL pack"; exit 1; }
  ARG=$(ls "$PWD"/out/check/*.nupkg)
fi
N=$ARG S=${ARG%.nupkg}.snupkg V=${ARG##*/}
V=${V#SAIB.Blake2Fast.} V=${V%.nupkg}
X=$(unzip -p "$N" SAIB.Blake2Fast.nuspec 2>/dev/null)
K=$(grep -oE 'public key token `[0-9a-f]{16}`' readme.md | grep -oE '[0-9a-f]{16}')
B=(_rels/.rels '[Content_Types].xml' SAIB.Blake2Fast.nuspec 'package/services/metadata/core-properties/*.psmdcp')
entries() { unzip -Z1 "$1" 2>/dev/null | sed -E 's#^(package/services/metadata/core-properties/)[^/]+\.psmdcp$#\1*.psmdcp#' | sort | paste -sd,; }
want() { printf '%s\n' "${B[@]}" "$@" | sort | paste -sd,; }
c_id() { grep -qF '<id>SAIB.Blake2Fast</id>' <<<"$X"; }
c_version() { grep -qF "<version>$V</version>" <<<"$X"; }
c_license() { grep -qF '<license type="expression">MIT</license>' <<<"$X" && unzip -p "$N" license 2>/dev/null | cmp -s - license; }
c_readme() { unzip -p "$N" readme.md 2>/dev/null | cmp -s - src/Blake2Fast/readme.md; }
c_repository() { grep -qE '<repository type="git" url="https://github.com/SAIB-Inc/Blake2Fast"[^>]* commit="[0-9a-f]{40}"' <<<"$X"; }
c_icon() { ! grep -qF '<icon>' <<<"$X"; }
c_files() { [ "$(entries "$N")" = "$(want lib/net11.0/SAIB.Blake2Fast.dll lib/net11.0/SAIB.Blake2Fast.xml license readme.md)" ]; }
c_snupkg() { [ "$(entries "$S")" = "$(want lib/net11.0/SAIB.Blake2Fast.pdb)" ]; }
c_trimmable() { [ "$(unzip -p "$N" lib/net11.0/SAIB.Blake2Fast.dll 2>/dev/null | grep -ac IsTrimmable)" -gt 0 ]; }
c_token() { [ "$(grep -c . <<<"$K")" = 1 ] && [ "$K" != deebe556222e40dc ]; }
c_pdbcheck() {
  unzip -q -d "$T" "$N" lib/net11.0/SAIB.Blake2Fast.dll 2>/dev/null && unzip -q -d "$T" "$S" lib/net11.0/SAIB.Blake2Fast.pdb 2>/dev/null \
    && dotnet run eng/pdbcheck.cs -- "$T/lib/net11.0/SAIB.Blake2Fast.dll" "$T/lib/net11.0/SAIB.Blake2Fast.pdb" "$K"
}
for c in id version license readme repository icon files snupkg trimmable token pdbcheck; do
  if "c_$c"; then echo "OK $c"; else echo "FAIL $c"; failed=1; fi
done
if [ "$failed" = 0 ]; then echo "PACKAGE OK: ${N##*/}"; else echo "PACKAGE FAIL: ${N##*/}"; fi
exit "$failed"
