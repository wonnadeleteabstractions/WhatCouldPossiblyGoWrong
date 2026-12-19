#!/usr/bin/env bash
# Packs every Shared project and pushes the packages to GitHub Packages.
# Usage: GITHUB_TOKEN=<PAT with write:packages> ./publish-packages.sh [--pack-only]
set -euo pipefail

SHARED_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
OUT_DIR="$SHARED_DIR/../artifacts/packages"
VERSION="$(tr -d '[:space:]' < "$SHARED_DIR/version.txt")"

echo "Packing Shared $VERSION -> $OUT_DIR"
rm -f "$OUT_DIR"/WhatCouldPossiblyGoWrong.Shared.*."$VERSION".nupkg
dotnet pack "$SHARED_DIR/Shared.slnx" -c Release -o "$OUT_DIR" -nologo

if [[ "${1:-}" == "--pack-only" ]]; then
  exit 0
fi

: "${GITHUB_TOKEN:?Set GITHUB_TOKEN to a GitHub PAT with write:packages}"

cd "$SHARED_DIR" # so the "github" source in services/nuget.config is found
dotnet nuget push "$OUT_DIR/WhatCouldPossiblyGoWrong.Shared.*.$VERSION.nupkg" \
  --source github \
  --api-key "$GITHUB_TOKEN" \
  --skip-duplicate

echo "Published Shared $VERSION. Bump SharedPackagesVersion in services/Directory.Packages.props to consume it."
