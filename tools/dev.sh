#!/bin/bash
set -eu
source "$(dirname "$0")/env.sh"
if [[ ! -f .work/bin/libPaper.dylib || Native/Host.mm -nt .work/bin/libPaper.dylib ]]; then bash tools/host.sh; fi
mkdir -p .work/Resources .work/tests
ln -sfn "$ROOT/Assets/Resources/Paintings" .work/Resources/Paintings
ln -sfn "$ROOT/Assets/Resources/Glyphs.txt" .work/Resources/Glyphs.txt
ln -sfn "$ROOT/Assets/Resources/Sounds" .work/Resources/Sounds
ln -sfn "$ROOT/Native/Paper.metal" .work/Resources/Paper.metal
dotnet build Native/QRIS.csproj -o .work/bin -c Release --nologo --verbosity quiet >&2
exec .work/bin/QRIS "$@"
