#!/usr/bin/env bash
# check-packages.sh - reports and upgrades outdated NuGet packages (MediatR and MassTransit are ignored)
#
# Usage:
#   ./check-packages.sh [options]
#
# Options:
#   -u, --upgrade   Upgrade packages instead of only reporting.
#   -m, --minor     Skip major version bumps.
#   -f, --fail      Exit with code 2 if updates exist (for CI).
#   -p, --path P    Limit to a folder, .sln or .csproj.
#   --no-pause      Do not wait for a key press before exiting.
#   -h, --help      Show this help.
set -euo pipefail

IGNORED_PACKAGES=("MediatR" "MassTransit")

UPGRADE=false
MINOR_ONLY=false
FAIL_ON_UPDATES=false
PAUSE=true
TARGET_PATH=""

pause_on_exit() {
  if $PAUSE && [[ -t 0 ]]; then
    echo
    read -n 1 -s -r -p "Press any key to close..." || true
    echo
  fi
}
trap pause_on_exit EXIT

usage() {
  awk 'NR > 1 { if (/^#/) { sub(/^# ?/, ""); print } else exit }' "$0"
}

while [[ $# -gt 0 ]]; do
  case "$1" in
    -u|--upgrade) UPGRADE=true ;;
    -m|--minor)   MINOR_ONLY=true ;;
    -f|--fail)    FAIL_ON_UPDATES=true ;;
    --no-pause)   PAUSE=false ;;
    -p|--path)
      [[ $# -ge 2 ]] || { echo "Option $1 requires a value." >&2; exit 1; }
      TARGET_PATH="$2"
      shift
      ;;
    -h|--help)    usage; exit 0 ;;
    *)            echo "Unknown option: $1" >&2; exit 1 ;;
  esac
  shift
done

REPO_ROOT="$(git rev-parse --show-toplevel 2>/dev/null || pwd)"

if [[ -n "$TARGET_PATH" ]]; then
  [[ -e "$TARGET_PATH" ]] || { echo "Path '$TARGET_PATH' does not exist." >&2; exit 1; }
  TARGET_PATH="$(realpath "$TARGET_PATH")"
fi

MANIFEST="$(find "$REPO_ROOT" -maxdepth 3 -path '*/.config/dotnet-tools.json' -print -quit)"

if [[ -z "$MANIFEST" ]]; then
  echo "File .config/dotnet-tools.json was not found under $REPO_ROOT." >&2
  exit 1
fi

TOOLS_DIR="$(dirname "$(dirname "$MANIFEST")")"
cd "$TOOLS_DIR"

echo "==> Restoring local dotnet tools ($MANIFEST)"
dotnet tool restore >/dev/null || { echo "dotnet tool restore failed." >&2; exit 1; }

ARGS=()

if [[ -n "$TARGET_PATH" ]]; then
  ARGS+=("$TARGET_PATH")
fi

for package in "${IGNORED_PACKAGES[@]}"; do
  ARGS+=("--exclude" "$package")
done

if $MINOR_ONLY; then
  ARGS+=("--version-lock" "Major")
fi

status=0

if $UPGRADE; then
  if [[ -n "$(git status --porcelain 2>/dev/null)" ]]; then
    echo "Working tree has uncommitted changes."
    read -r -p "Upgrade anyway? [y/N] " answer || answer=""
    [[ "$answer" =~ ^[Yy]$ ]] || { echo "Cancelled."; exit 0; }
  fi

  echo "==> Upgrading packages (ignored: ${IGNORED_PACKAGES[*]})"
  dotnet outdated "${ARGS[@]}" --upgrade || status=$?

  if (( status == 0 )); then
    echo
    echo "Done. Review with 'git diff', then run 'dotnet build' and the tests."
  else
    echo "dotnet outdated finished with exit code $status." >&2
  fi
  exit 0
fi

echo "==> Checking for outdated packages (ignored: ${IGNORED_PACKAGES[*]})"

if $FAIL_ON_UPDATES; then
  ARGS+=("--fail-on-updates")
fi

dotnet outdated "${ARGS[@]}" || status=$?

if $FAIL_ON_UPDATES && (( status == 2 )); then
  exit 2
fi

if (( status != 0 )); then
  echo "dotnet outdated finished with exit code $status." >&2
fi

exit 0