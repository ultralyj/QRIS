#!/bin/bash
# Source from anywhere inside a checkout.
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT"
if [ -x "$ROOT/.work/sdk/dotnet" ]; then
  export DOTNET_ROOT="$ROOT/.work/sdk"
  export PATH="$DOTNET_ROOT:$PATH"
fi
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
export NUGET_PACKAGES="$ROOT/.work/cache/nuget"
mkdir -p .work/bin
