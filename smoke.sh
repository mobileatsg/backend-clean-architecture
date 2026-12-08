#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
dotnet build BackendCleanArchitecture.slnx -c Release
dotnet test BackendCleanArchitecture.slnx -c Release --no-build
