#!/usr/bin/env bash

set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"

export DOTNET_ROOT="$ROOT/.dotnet"
export DOTNET_CLI_HOME="$ROOT/.dotnet-home"
export NUGET_PACKAGES="$ROOT/.nuget/packages"
export DOTNET_CLI_TELEMETRY_OPTOUT=1

exec "$DOTNET_ROOT/dotnet" "$@"