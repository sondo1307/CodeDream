#!/usr/bin/env bash
# Đóng gói những thứ KHÔNG có trong git để chuyển sang máy chủ mới (Linux / WSL2 / Windows):
#   - khoá AI + khoá tích hợp QLĐT (api-keys.json, api-keys.deepcode.json),
#     dữ liệu bài nộp và hỏi đáp (du-lieu/, du-lieu-deepcode/)
#   - cấu hình QLĐT (qldt/src/CodeDream.Api/.env, .env.deepcode) và bản sao lưu cơ sở dữ liệu QLĐT (pg_dump)
#   - khoá Cloudflare Tunnel (~/.cloudflared: cert.pem + file khoá của tunnel trong config.yml), nếu máy này có tunnel:
#     máy mới dùng lại đúng tunnel đó nên tên miền (vd. hoccode.uk) không phải cấu hình lại
# Thương hiệu nào chưa có file thì bỏ qua. Bắt buộc phải có ít nhất bộ CodeDream (api-keys.json + .env).
# Dùng (trên máy Mac đang chạy QLĐT, trong repo CodeDream):
#   ./hoc-code/trien-khai/dong-goi-tu-mac.sh ["file kết quả .tar.gz"] [--cu "thư mục chứa các repo cũ"]
# --cu: máy còn dùng bố cục cũ (CodeDream-HocCode/, CodeDream-QLDT/, DeepCode-HocCode/, DeepCode-QLDT/ cạnh nhau)
#   thì file nào chưa có ở repo mới sẽ lấy từ đó. Mặc định: thư mục chứa repo này.
# Cơ sở dữ liệu: nếu .env trỏ vào PostgreSQL của compose.yaml (localhost, DB_PORT = PG_PORT trong .env gốc)
#   thì dùng "docker compose exec postgres pg_dump"; ngược lại (PostgreSQL portable, Homebrew...) dùng pg_dump trên máy.
# File kết quả chứa mật khẩu và khoá: chép sang máy mới bằng USB/AirDrop/scp, KHÔNG gửi qua chat hay email.
set -euo pipefail

HOC_CODE="$(cd "$(dirname "$0")/.." && pwd)"
GOC="$(cd "$HOC_CODE/.." && pwd)"
APP="$HOC_CODE/src/CodeDream.HocCode"
API="$GOC/qldt/src/CodeDream.Api"
CU="$(cd "$GOC/.." && pwd)"
RA=""
while [ $# -gt 0 ]; do
  case "$1" in
    --cu) CU="$(cd "$2" && pwd)"; shift 2 ;;
    -*) echo "Không hiểu tham số: $1"; exit 1 ;;
    *) RA="$1"; shift ;;
  esac
done
RA="${RA:-$HOME/Desktop/codedream-chuyen-may-$(date +%Y%m%d-%H%M).tar.gz}"

# Tìm một file/thư mục: ở repo mới trước, không có thì ở bố cục cũ. In ra đường dẫn, không thấy thì in rỗng.
tim() {
  local moi="$1" cu
  shift
  if [ -e "$moi" ]; then echo "$moi"; return; fi
  for cu in "$@"; do [ -e "$cu" ] && { echo "$cu"; return; }; done
  echo ""
}

KEY_CD="$(tim "$APP/api-keys.json" "$CU/CodeDream-HocCode/src/CodeDream.HocCode/api-keys.json")"
DL_CD="$(tim "$APP/du-lieu" "$CU/CodeDream-HocCode/src/CodeDream.HocCode/du-lieu")"
ENV_CD="$(tim "$API/.env" "$CU/CodeDream-QLDT/src/CodeDream.Api/.env")"
KEY_DC="$(tim "$APP/api-keys.deepcode.json" "$CU/DeepCode-HocCode/src/CodeDream.HocCode/api-keys.deepcode.json")"
DL_DC="$(tim "$APP/du-lieu-deepcode" "$CU/DeepCode-HocCode/src/CodeDream.HocCode/du-lieu-deepcode")"
ENV_DC="$(tim "$API/.env.deepcode" "$CU/DeepCode-QLDT/src/CodeDream.Api/.env")"

[ -n "$KEY_CD" ] || { echo "❌ Không thấy $APP/api-keys.json"; exit 1; }
[ -n "$ENV_CD" ] || { echo "❌ Không thấy $API/.env (máy dùng bố cục cũ thì thêm --cu <thư mục chứa CodeDream-QLDT>)"; exit 1; }

# Cổng PostgreSQL của compose.yaml (đọc từ .env ở thư mục gốc repo, mặc định 5433).
PG_PORT_COMPOSE="$(sed -nE 's/^PG_PORT=["]?([0-9]+)["]?.*$/\1/p' "$GOC/.env" 2>/dev/null | tail -1 || true)"
PG_PORT_COMPOSE="${PG_PORT_COMPOSE:-5433}"

# pg_dump trên máy: bản PostgreSQL portable của QLĐT không kèm công cụ này. Chỉ tìm khi cần.
PG_DUMP=""
tim_pg_dump() {
  [ -n "$PG_DUMP" ] && return 0
  PG_DUMP="$(command -v pg_dump || true)"
  local p
  for p in /opt/homebrew/opt/libpq/bin/pg_dump /opt/homebrew/opt/postgresql@*/bin/pg_dump /usr/local/opt/libpq/bin/pg_dump \
           /Applications/Postgres.app/Contents/Versions/latest/bin/pg_dump; do
    [ -z "$PG_DUMP" ] && [ -x "$p" ] && PG_DUMP="$p"
  done
  if [ -z "$PG_DUMP" ]; then
    echo "❌ Cần pg_dump để sao lưu cơ sở dữ liệu QLĐT. Cài một lần:"
    echo "     sudo chown -R \"$USER\" /opt/homebrew/var/homebrew   # nếu Homebrew báo lỗi quyền"
    echo "     brew install libpq"
    exit 1
  fi
}

# Sao lưu cơ sở dữ liệu theo các dòng DB_ của một file .env
# (chạy trong subshell để biến DB_ của hai thương hiệu không lẫn vào nhau).
sao_luu_db() (
  env_file="$1"; ra="$2"; mac_dinh="$3"
  eval "$(grep -E '^DB_[A-Z_]+=' "$env_file" | sed -E 's/^/export /')"
  host="${DB_HOST:-localhost}"; port="${DB_PORT:-5432}"; nguoi="${DB_USER:-postgres}"; ten="${DB_NAME:-$mac_dinh}"
  if { [ "$host" = localhost ] || [ "$host" = 127.0.0.1 ]; } && [ "$port" = "$PG_PORT_COMPOSE" ] \
     && [ -f "$GOC/compose.yaml" ] && command -v docker >/dev/null; then
    echo "→ Sao lưu $ten từ PostgreSQL của compose (cổng $port) ..."
    # Kết nối qua socket trong container: không cần mật khẩu, không lộ mật khẩu trên dòng lệnh.
    docker compose -f "$GOC/compose.yaml" --project-directory "$GOC" exec -T postgres \
      pg_dump -U "$nguoi" --no-owner --no-privileges "$ten" > "$ra"
  else
    tim_pg_dump
    echo "→ Sao lưu $ten tại $host:$port ..."
    PGPASSWORD="${DB_PASSWORD:-}" "$PG_DUMP" -h "$host" -p "$port" -U "$nguoi" \
      --no-owner --no-privileges "$ten" > "$ra"
  fi
)

TAM="$(mktemp -d)"; trap 'rm -rf "$TAM"' EXIT
mkdir -p "$TAM/goi/hoc-code" "$TAM/goi/qldt"

echo "→ CodeDream: $KEY_CD, $ENV_CD"
cp "$KEY_CD" "$TAM/goi/hoc-code/api-keys.json"
if [ -n "$DL_CD" ]; then cp -R "$DL_CD" "$TAM/goi/hoc-code/du-lieu"; fi
cp "$ENV_CD" "$TAM/goi/qldt/.env"
sao_luu_db "$ENV_CD" "$TAM/goi/qldt/codedream_qldt.sql" codedream_qldt

if [ -n "$ENV_DC" ] || [ -n "$KEY_DC" ]; then
  echo "→ DeepCode: ${KEY_DC:-(không có api-keys.deepcode.json)}, ${ENV_DC:-(không có .env.deepcode)}"
  if [ -n "$KEY_DC" ]; then cp "$KEY_DC" "$TAM/goi/hoc-code/api-keys.deepcode.json"; fi
  if [ -n "$DL_DC" ]; then cp -R "$DL_DC" "$TAM/goi/hoc-code/du-lieu-deepcode"; fi
  if [ -n "$ENV_DC" ]; then
    cp "$ENV_DC" "$TAM/goi/qldt/.env.deepcode"
    sao_luu_db "$ENV_DC" "$TAM/goi/qldt/deepcode_qldt.sql" deepcode_qldt
  fi
fi

# Cloudflare Tunnel: tunnel, tên miền và file khoá lấy từ ~/.cloudflared/config.yml.
CF="$HOME/.cloudflared"
if [ -f "$CF/config.yml" ]; then
  TUNNEL_ID="$(sed -nE 's/^tunnel:[[:space:]]*([0-9a-f-]+).*/\1/p' "$CF/config.yml" | head -1)"
  TEN_MIEN="$(sed -nE 's/^[[:space:]]*-[[:space:]]*hostname:[[:space:]]*([^[:space:]]+).*/\1/p' "$CF/config.yml" | head -1)"
  if [ -n "$TUNNEL_ID" ] && [ -f "$CF/$TUNNEL_ID.json" ]; then
    echo "→ Cloudflare Tunnel: $TUNNEL_ID ($TEN_MIEN)"
    mkdir -p "$TAM/goi/cloudflared"
    cp "$CF/$TUNNEL_ID.json" "$TAM/goi/cloudflared/"
    if [ -f "$CF/cert.pem" ]; then cp "$CF/cert.pem" "$TAM/goi/cloudflared/"; fi
    printf 'TUNNEL_ID=%s\nTEN_MIEN=%s\n' "$TUNNEL_ID" "$TEN_MIEN" > "$TAM/goi/cloudflared/tunnel.env"
    echo "   Nhớ tắt tunnel trên máy này trước khi bật ở máy mới (một tunnel chỉ chạy ở một máy)."
  fi
fi

(umask 077; tar -czf "$RA" -C "$TAM" goi)
echo "✅ Đã đóng gói: $RA ($(du -h "$RA" | cut -f1))"
echo "   Chép file này sang máy mới rồi chạy (trong thư mục repo CodeDream):"
echo "     ./hoc-code/trien-khai/cai-dat-linux.sh --goi <file> --cloudflare      (máy chủ Linux / WSL2)"
echo "     .\\hoc-code\\trien-khai\\cai-dat-windows.ps1 -Goi <file> -Cloudflare   (máy chủ Windows, PowerShell admin)"
echo "     ./run.sh --goi <file>                                     (máy làm việc, chạy thử)"
