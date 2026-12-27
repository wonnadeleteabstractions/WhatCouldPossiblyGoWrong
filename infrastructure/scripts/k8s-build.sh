#!/usr/bin/env bash
# Builds the images the Kubernetes manifests use (wcpgw/<name>:dev) from the Dockerfiles,
# with the build definitions of infrastructure/docker/docker-compose.services.yaml.
# Pass service names to build only those, e.g.: k8s-build.sh clinical-service clinical-migrations
# Needs GITHUB_USERNAME and GITHUB_TOKEN (read:packages) to restore the Shared packages.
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

require_command docker
require_vars GITHUB_USERNAME GITHUB_TOKEN

# The manifests in infrastructure/kubernetes use this tag; it overrides IMAGE_TAG from the .env file.
export IMAGE_TAG=dev

info "Building images (tag '$IMAGE_TAG')..."
(cd "$DOCKER_DIR" && docker compose -f docker-compose.services.yaml build "$@") || fail "failed to build the images"

info "Images:"
docker image ls --filter "reference=wcpgw/*:$IMAGE_TAG" --format '  {{.Repository}}:{{.Tag}}  {{.Size}}'