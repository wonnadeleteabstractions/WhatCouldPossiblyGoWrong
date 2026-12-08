#!/usr/bin/env bash
# clean-dotnet.sh - removes temporary files and build artifacts of .NET projects
#
# Usage:
#   ./clean-dotnet.sh [path] [options]
#
# Options:
#   --dry-run    Only list what would be deleted.
#   --deep       Also remove .vs, BenchmarkDotNet.Artifacts and *.user.
#   -y, --yes    Do not ask for confirmation.
#   --no-pause   Do not wait for a key press before exiting.
#   -h, --help   Show this help.
set -euo pipefail

ROOT="."
DRY_RUN=0
DEEP=0
ASSUME_YES=0
PAUSE=1

pause_on_exit() {
  if (( PAUSE )) && [[ -t 0 ]]; then
    echo
    read -n 1 -s -r -p "Press any key to close..."
    echo
  fi
}
trap pause_on_exit EXIT

usage() {
  awk 'NR > 1 { if (/^#/) { sub(/^# ?/, ""); print } else exit }' "$0"
}

for arg in "$@"; do
  case "$arg" in
    --dry-run)  DRY_RUN=1 ;;
    --deep)     DEEP=1 ;;
    --yes|-y)   ASSUME_YES=1 ;;
    --no-pause) PAUSE=0 ;;
    -h|--help)  usage; exit 0 ;;
    -*)         echo "Unknown option: $arg" >&2; exit 1 ;;
    *)          ROOT="$arg" ;;
  esac
done

[[ -d "$ROOT" ]] || { echo "Directory not found: $ROOT" >&2; exit 1; }
ROOT="$(cd "$ROOT" && pwd)"

TARGETS=()

has_project() {
  local d="$1"
  compgen -G "$d/*.csproj"  >/dev/null || \
  compgen -G "$d/*.fsproj"  >/dev/null || \
  compgen -G "$d/*.vbproj"  >/dev/null || \
  compgen -G "$d/*.vcxproj" >/dev/null
}

while IFS= read -r -d '' dir; do
  if has_project "$(dirname "$dir")"; then
    TARGETS+=("$dir")
  fi
done < <(find "$ROOT" \( -name .git -o -name node_modules \) -prune -o \
              -type d \( -name bin -o -name obj \) -print0 -prune)

while IFS= read -r -d '' dir; do
  TARGETS+=("$dir")
done < <(find "$ROOT" \( -name .git -o -name node_modules \) -prune -o \
              -type d -name TestResults -print0 -prune)

if [[ -d "$ROOT/artifacts" ]]; then
  TARGETS+=("$ROOT/artifacts")
fi

if (( DEEP )); then
  while IFS= read -r -d '' p; do
    TARGETS+=("$p")
  done < <(find "$ROOT" \( -name .git -o -name node_modules \) -prune -o \
                \( -type d \( -name .vs -o -name BenchmarkDotNet.Artifacts \) -o \
                   -type f -name '*.user' \) -print0)
fi

if (( ${#TARGETS[@]} == 0 )); then
  echo "Nothing to clean."
  exit 0
fi

echo "Found ${#TARGETS[@]} item(s):"
total_kb=0
for t in "${TARGETS[@]}"; do
  kb=$(du -sk "$t" 2>/dev/null | cut -f1)
  total_kb=$(( total_kb + kb ))
  printf '  %8s KB  %s\n' "$kb" "${t#"$ROOT"/}"
done
printf 'Total: ~%d MB\n' $(( total_kb / 1024 ))

if (( DRY_RUN )); then
  echo "[dry-run] Nothing was deleted."
  exit 0
fi

if (( ! ASSUME_YES )); then
  read -r -p "Delete? [y/N] " answer
  [[ "$answer" =~ ^[Yy]$ ]] || { echo "Cancelled."; exit 0; }
fi

for t in "${TARGETS[@]}"; do
  rm -rf -- "$t"
done

echo "Done. Freed ~$(( total_kb / 1024 )) MB."