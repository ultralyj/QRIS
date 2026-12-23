#!/bin/bash
# Run from a closed editor. Set UNITY_CLI to use another installation.
set -eu -o pipefail
source "$(dirname "$0")/env.sh"
if [[ -z "${UNITY_CLI:-}" && -f "$HOME/.unity/env" ]]; then source "$HOME/.unity/env"; fi
CLI="${UNITY_CLI:-unity}"
mkdir -p .work/evidence Builds
"$CLI" run "$ROOT" --timeout 900 --no-tail --log-file "$ROOT/.work/evidence/prepare.log" --format json \
  -- -executeMethod Qris.Editor.Project.Prepare
"$CLI" build "$ROOT" --target StandaloneOSX --output "$ROOT/Builds/QRIS.app" \
  --no-tail --timeout 1200 --log-file "$ROOT/.work/evidence/build.log" \
  --provenance-path "$ROOT/.work/evidence/unity-build.provenance.json" --format json
test -x Builds/QRIS.app/Contents/MacOS/QRIS
# Keep provenance for older CLI builds outside the signed bundle, too.
if [ -f Builds/QRIS.app/unity-build.provenance.json ]; then
  mv -f Builds/QRIS.app/unity-build.provenance.json .work/evidence/unity-build.provenance.json
fi
codesign --verify --deep --strict --verbose=2 Builds/QRIS.app
du -sh Builds/QRIS.app
