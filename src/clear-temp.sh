#!/usr/bin/env bash
# clean-dotnet.sh - removes temporary files and build artifacts of .NET projects
#
# Usage:
#   ./clean-dotnet.sh [path] [--dry-run] [--deep] [--yes] [--no-pause]
set -euo pipefail

ROOT="."
DRY_RUN=0
DEEP=0
ASSUME_YES=0
PAUSE=1

# Wait for a key press before the script exits (on any exit path)
pause_on_exit() {
  if (( PAUSE )) && [[ -t 0 ]]; then
    echo
    read -n 1 -s -r -p "Press any key to close..."
    echo
  fi
}
trap pause_on_exit EXIT

for arg in "$@"; do
  case "$arg" in
    --dry-run) DRY_RUN=1 ;;
    --deep)    DEEP=1 ;;
    --yes|-y)  ASSUME_YES=1 ;;
    --no-pause) PAUSE=0 ;;
    -h|--help) sed -n '2,12p' "$0" | sed 's/^# \{0,1\}//'; exit 0 ;;
    -*)        echo "Unknown option: $arg" >&2; exit 1 ;;
    *)         ROOT="$arg" ;;
  esac
done

[[ -d "$ROOT" ]] || { echo "Directory not found: $ROOT" >&2; exit 1; }
ROOT="$(cd "$ROOT" && pwd)"

TARGETS=()

# Does the directory contain a project file? (protects unrelated bin/obj folders)
has_project() {
  local d="$1"
  compgen -G "$d/*.csproj"  >/dev/null || \
  compgen -G "$d/*.fsproj"  >/dev/null || \
  compgen -G "$d/*.vbproj"  >/dev/null || \
  compgen -G "$d/*.vcxproj" >/dev/null
}

# 1) bin/ and obj/ next to a project file
while IFS= read -r -d '' dir; do
  if has_project "$(dirname "$dir")"; then
    TARGETS+=("$dir")
  fi
done < <(find "$ROOT" \( -name .git -o -name node_modules \) -prune -o \
              -type d \( -name bin -o -name obj \) -print0 -prune)

# 2) TestResults (anywhere)
while IFS= read -r -d '' dir; do
  TARGETS+=("$dir")
done < <(find "$ROOT" \( -name .git -o -name node_modules \) -prune -o \
              -type d -name TestResults -print0 -prune)

# 3) artifacts/
if [[ -d "$ROOT/artifacts" ]]; then
  TARGETS+=("$ROOT/artifacts")
fi

# 4) Deep clean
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