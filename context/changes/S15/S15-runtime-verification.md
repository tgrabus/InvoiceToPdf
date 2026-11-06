# S15 runtime verification

Local evidence, 2026-11-04, Docker Desktop 29.9.2 (Linux containers), synthetic input only. Not ACA evidence; no performance or ACA security claim is made. Commands: [runtime guide](../../../docs/s15-renderer-runtime.md).

## Versions

| Item | Value |
| --- | --- |
| Base runtime | `mcr.microsoft.com/dotnet/aspnet:10.0-noble`, ASP.NET Core / .NET 10.0.14 |
| Playwright for .NET | 1.64.1 |
| Chromium (installed by Playwright CLI at image build) | `chromium-1248` |
| Fonts | `fonts-noto-core` |

## Results

| Check | Result |
| --- | --- |
| Both images build (`s15-renderer`, `s15-worker`) | Pass. |
| Renderer `POST /internal/render` inside container | `200 application/pdf`; output starts `%PDF`, one `/Type /Page`. Wrong media type `text/plain` returns `415`. |
| `GET /health/ready` | `200`. |
| Worker image is browser-free | `/ms-playwright` and `/app/.playwright` absent. |
| Renderer runtime identity | `uid=1654(app)`, non-root. |
| Mounts | None (`[]`). |
| Environment | Only .NET/Playwright/container variables; no storage, credential or auth variables. |
| Published ports | `8080/tcp` declared, none published to host. |
| CDP | `/proc/net/tcp`: `9222` listens on `127.0.0.1` only. |
| Browser crash (SIGKILL Chromium) | Entry point exits and the container stops (exit 137). |
| Graceful stop (`docker stop`) | Stopped in 0.6 s, exit code 0. |
| Raw TCP probes from renderer on an `--internal` Docker network | `1.1.1.1:443` and `169.254.169.254:80`: "Network is unreachable". |

## Limits of the evidence

- The isolation probe used a Docker `--internal` network only. The plan's external namespace firewall (IPv4/IPv6, DNS, LAN, worker/storage deny with loopback, established replies and worker-initiated ingress allowed) was **not** built or run. AC-04 network isolation is therefore not proven; only credential/mount/identity separation and a no-egress network were checked.
- The full Aspire AppHost flow (API, worker, Azurite, renderer container) was **not** run manually. Worker-to-renderer behavior is covered by TestServer contract and workflow tests; actual container-to-container worker calls were not exercised. The AppHost project compiles.
- Chromium runs without the sandbox (see guide). ACA controls remain unprovisioned and unverified.
- Container logs show Chromium D-Bus errors; they do not affect rendering.
