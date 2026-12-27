#!/usr/bin/env bash
# Deploys the services to the current kubectl context (Docker Desktop Kubernetes), namespace wcpgw.
# Build the images first (k8s-build.sh) and start the infrastructure (run-docker-infra.sh): the pods use
# Postgres, Redis, RabbitMQ, Keycloak, MinIO, Papercut and Seq on the host through host.docker.internal.
# Runs the migration jobs, then applies the apps and restarts them to pick up freshly built images.
# Optional: ENV_FILE=<path> (default infrastructure/docker/.env) for the Postgres credentials.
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

K8S_DIR="$REPO_ROOT/infrastructure/kubernetes"
NAMESPACE=wcpgw
MIGRATIONS_SELECTOR=app.kubernetes.io/component=migrations
TIMEOUT=300s

require_command kubectl
load_env_file "${ENV_FILE:-$DEFAULT_ENV_FILE}"
require_vars POSTGRES_USER POSTGRES_PASSWORD

context="$(kubectl config current-context)" || fail "no current kubectl context"
info "Deploying to context '$context', namespace '$NAMESPACE'..."

kubectl apply -f "$K8S_DIR/namespace.yaml" -f "$K8S_DIR/common-config.yaml" || fail "failed to apply the namespace and config"

connection_string() {
    printf 'Host=host.docker.internal;Port=5432;Database=%s;Username=%s;Password=%s;Include Error Detail=true' \
        "$1" "$POSTGRES_USER" "$POSTGRES_PASSWORD"
}

# Kept out of the manifests: the connection strings hold the Postgres password from the .env file.
kubectl create secret generic wcpgw-connection-strings --namespace "$NAMESPACE" \
    --from-literal=ConnectionStrings__BlobServiceDb="$(connection_string blob_service)" \
    --from-literal=ConnectionStrings__ClinicalServiceDb="$(connection_string clinical_service)" \
    --from-literal=ConnectionStrings__IdentityServiceDb="$(connection_string identity_service)" \
    --from-literal=ConnectionStrings__NotificationServiceDb="$(connection_string notification_service)" \
    --from-literal=ConnectionStrings__RegistryServiceDb="$(connection_string registry_service)" \
    --from-literal=ConnectionStrings__ReportServiceDb="$(connection_string report_service)" \
    --dry-run=client -o yaml | kubectl apply -f - || fail "failed to apply the connection strings secret"

info "Running migrations..."
# Jobs cannot be updated in place: remove the previous run first.
kubectl delete job --namespace "$NAMESPACE" -l "$MIGRATIONS_SELECTOR" --ignore-not-found
kubectl apply -k "$K8S_DIR/migrations" || fail "failed to apply the migration jobs"

if ! kubectl wait job --namespace "$NAMESPACE" -l "$MIGRATIONS_SELECTOR" --for=condition=complete --timeout="$TIMEOUT"; then
    kubectl logs --namespace "$NAMESPACE" -l "$MIGRATIONS_SELECTOR" --prefix --tail=30 || true
    fail "migrations did not complete"
fi

info "Deploying the services..."
kubectl apply -k "$K8S_DIR" || fail "failed to apply the services"

# The images keep the 'dev' tag, so a restart is what picks up a new k8s-build.sh.
kubectl rollout restart deployment --namespace "$NAMESPACE"

for deployment in $(kubectl get deployments --namespace "$NAMESPACE" -o name); do
    kubectl rollout status --namespace "$NAMESPACE" "$deployment" --timeout="$TIMEOUT" || fail "$deployment did not become ready"
done

info "Done. Gateway: http://localhost:5000"