#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
PORT="${PORT:-43147}"
for app in HarborDesk.Portal HarborDesk.Inventory HarborDesk.Orders HarborDesk.Support HarborDesk.Shipping HarborDesk.Vendors HarborDesk.Crew HarborDesk.Reports; do
  mkdir -p "$ROOT/src/$app/Content" "$ROOT/src/$app/bin"
  cp "$ROOT/shared/harbor.css" "$ROOT/src/$app/Content/harbor.css"
done
exec xsp4 --address 127.0.0.1 --port "$PORT" --nonstop \
  --applications "/:$ROOT/src/HarborDesk.Portal,/inventory:$ROOT/src/HarborDesk.Inventory,/orders:$ROOT/src/HarborDesk.Orders,/support:$ROOT/src/HarborDesk.Support,/shipping:$ROOT/src/HarborDesk.Shipping,/vendors:$ROOT/src/HarborDesk.Vendors,/crew:$ROOT/src/HarborDesk.Crew,/reports:$ROOT/src/HarborDesk.Reports"
