#!/usr/bin/env bash
# Đóng gói những thứ KHÔNG có trong git để chuyển sang máy chủ mới (Linux / WSL2):
#   - khoá AI + khoá tích hợp QLĐT (api-keys.json), dữ liệu bài nộp và hỏi đáp (du-lieu/)
#   - cấu hình QLĐT (.env) và bản sao lưu cơ sở dữ liệu QLĐT (pg_dump)
# Dùng (trên máy Mac đang chạy QLĐT):
#   ./trien-khai/dong-goi-tu-mac.sh ["thư mục repo QLĐT"] ["file kết quả .tar.gz"]
# File kết quả chứa mật khẩu và khoá: chép sang máy mới bằng USB/AirDrop/scp, KHÔNG gửi qua chat hay email.
set -euo pipefail

HOC_CODE="$(cd "$(dirname "$0")/.." && pwd)"
QLDT="${1:-$HOME/Documents/Kinh Doanh CodeDream}"
RA="${2:-$HOME/Desktop/codedream-chuyen-may-$(date +%Y%m%d-%H%M).tar.gz}"
APP="$HOC_CODE/src/CodeDream.HocCode"
ENV_QLDT="$QLDT/src/CodeDream.Api/.env"

[ -f "$APP/api-keys.json" ] || { echo "❌ Không thấy $APP/api-keys.json"; exit 1; }
[ -f "$ENV_QLDT" ] || { echo "❌ Không thấy $ENV_QLDT (truyền thư mục repo QLĐT làm tham số thứ nhất)"; exit 1; }

# pg_dump: bản PostgreSQL portable của QLĐT không kèm công cụ này.
PG_DUMP="$(command -v pg_dump || true)"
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

TAM="$(mktemp -d)"; trap 'rm -rf "$TAM"' EXIT
mkdir -p "$TAM/goi/hoc-code" "$TAM/goi/qldt"
cp "$APP/api-keys.json" "$TAM/goi/hoc-code/"
[ -d "$APP/du-lieu" ] && cp -R "$APP/du-lieu" "$TAM/goi/hoc-code/du-lieu"
cp "$ENV_QLDT" "$TAM/goi/qldt/.env"

# Đọc DB_* trong .env của QLĐT (chỉ các dòng DB_) để kết nối.
eval "$(grep -E '^DB_[A-Z_]+=' "$ENV_QLDT" | sed -E 's/^([A-Z_]+)=(.*)$/\1=\2/; s/^/export /')"
echo "→ Sao lưu cơ sở dữ liệu ${DB_NAME:-codedream_qldt} tại ${DB_HOST:-localhost}:${DB_PORT:-5432} ..."
PGPASSWORD="${DB_PASSWORD:-}" "$PG_DUMP" -h "${DB_HOST:-localhost}" -p "${DB_PORT:-5432}" -U "${DB_USER:-postgres}" \
  --no-owner --no-privileges "${DB_NAME:-codedream_qldt}" > "$TAM/goi/qldt/codedream_qldt.sql"

(umask 077; tar -czf "$RA" -C "$TAM" goi)
echo "✅ Đã đóng gói: $RA ($(du -h "$RA" | cut -f1))"
echo "   Chép file này sang máy chủ mới rồi chạy: ./trien-khai/cai-dat-linux.sh --goi <đường dẫn file>"
