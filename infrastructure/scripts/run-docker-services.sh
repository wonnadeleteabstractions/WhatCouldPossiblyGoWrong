#!/usr/bin/env bash
# Builds and starts every service in containers (start the infrastructure first: run-docker-infra.sh).
# Needs GITHUB_USERNAME and GITHUB_TOKEN (read:packages) to restore the Shared packages.
# Compose files live in: infrastructure/docker/
set -euo pipefail

# Keeps the window open on success and on failure: reads the key from the console itself (/dev/tty),
# so it also waits when stdin is not a terminal (started from Explorer or an IDE). Without a console it returns at once.
pause_on_exit() {
    local status=$?

    echo
    if (( status == 0 )); then
        info "Finished successfully."
    else
        printf 'Failed with exit code %s.\n' "$status" >&2
    fi

    { read -n 1 -s -r -p "Press any key to exit..." < /dev/tty; } 2>/dev/null || true
    echo
    return "$status"
}
trap pause_on_exit EXIT

# shellcheck source=lib/common.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib/common.sh"

require_vars GITHUB_USERNAME GITHUB_TOKEN
compose_up docker-compose.services.yaml services --build