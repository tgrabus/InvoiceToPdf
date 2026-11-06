#!/bin/bash
set -Eeuo pipefail

browser_pid=
worker_pid=
profile=$(mktemp -d)

cleanup() {
    trap - EXIT TERM INT
    # Allow the host to cancel work and dispose Playwright before stopping Chromium.
    (sleep 35; kill -KILL ${worker_pid:-} ${browser_pid:-} 2>/dev/null || true) &
    watchdog_pid=$!
    if [[ -n "$worker_pid" ]]; then
        kill -TERM "$worker_pid" 2>/dev/null || true
        wait "$worker_pid" 2>/dev/null || true
    fi
    if [[ -n "$browser_pid" ]]; then
        kill -TERM "$browser_pid" 2>/dev/null || true
        wait "$browser_pid" 2>/dev/null || true
    fi
    kill "$watchdog_pid" 2>/dev/null || true
    wait "$watchdog_pid" 2>/dev/null || true
    rm -rf "$profile"
}
trap cleanup EXIT
trap 'exit 0' TERM INT

# CDP stays on this container's loopback interface and is never published.
cdp_endpoint=http://127.0.0.1:9222
chromium=(/ms-playwright/chromium-*/chrome-linux*/chrome)
# The target ACA environment cannot enable the Chromium sandbox (see S15 plan).
"${chromium[0]}" --headless --no-sandbox \
    --remote-debugging-address=127.0.0.1 --remote-debugging-port=9222 \
    --user-data-dir="$profile" --no-first-run --no-default-browser-check \
    --disable-background-networking --disable-component-update \
    --disable-sync --disable-extensions about:blank &
browser_pid=$!

ready=false
for ((attempt = 0; attempt < 100; attempt++)); do
    kill -0 "$browser_pid" 2>/dev/null || { echo 'Chromium exited before CDP became ready.' >&2; exit 1; }
    if curl --silent --fail --noproxy '*' --max-time 1 "$cdp_endpoint/json/version" >/dev/null; then
        ready=true
        break
    fi
    sleep 0.1
done
[[ "$ready" == true ]] || { echo 'Chromium CDP readiness timed out.' >&2; exit 1; }

dotnet /app/HtmlToPdf.Renderer.dll &
worker_pid=$!

# Either process exiting stops the container; a browser crash must not leave an idle renderer.
set +e
wait -n "$browser_pid" "$worker_pid"
status=$?
set -e
exit "$status"
