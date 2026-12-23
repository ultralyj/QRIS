#!/bin/bash
# Proof writes first, middle and last frames of each shot. Record also
# needs ffmpeg in PATH. Both use the game's Unity mesh and shaders.
set -eu -o pipefail
source "$(dirname "$0")/env.sh"
if [[ -z "${UNITY_CLI:-}" && -f "$HOME/.unity/env" ]]; then source "$HOME/.unity/env"; fi
CLI="${UNITY_CLI:-unity}"
action=Proof
if [[ "${1:-}" == "record" ]]; then
  action=Record
  QRIS_FFMPEG="$(command -v ffmpeg)"
  export QRIS_FFMPEG
fi
mkdir -p .work/film
"$CLI" run "$ROOT" --timeout 1200 --no-tail --log-file "$ROOT/.work/film/$action.log" --format json \
  -- -executeMethod "Qris.Editor.Director.$action"
