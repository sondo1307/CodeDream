#!/usr/bin/env bash
# Cài máy chủ web học code + QLĐT trên Ubuntu 22.04/24.04 (máy thật, máy ảo, hoặc WSL2 trên Windows).
#
# Chuẩn bị: clone hai repo cạnh nhau, ví dụ
#   ~/codedream/CodeDream-HocCode        (nhánh có hộp cách ly)
#   ~/codedream/Kinh-Doanh-CodeDream     (QLĐT, nhánh chuyen-sang-dotnet)
# Chạy (người dùng thường có quyền sudo, KHÔNG chạy bằng root):
#   ./trien-khai/cai-dat-linux.sh [--goi codedream-chuyen-may-....tar.gz] [--qldt ../Kinh-Doanh-CodeDream]
# Chạy lại nhiều lần được (bước nào xong rồi thì bỏ qua). Thêm --goi chỉ ở lần đầu: lần sau sẽ ghi đè dữ liệu.
set -euo pipefail

HOC_CODE="$(cd "$(dirname "$0")/.." && pwd)"
QLDT="$(cd "$HOC_CODE/.." && pwd)/Kinh-Doanh-CodeDream"
GOI=""
while [ $# -gt 0 ]; do
  case "$1" in
    --goi) GOI="$(realpath "$2")"; shift 2 ;;
    --qldt) QLDT="$(realpath "$2")"; shift 2 ;;
    *) echo "Không hiểu tham số: $1"; exit 1 ;;
  esac
done
APP="$HOC_CODE/src/CodeDream.HocCode"
API="$QLDT/src/CodeDream.Api"
NGUOI="$(id -un)"
buoc() { echo; echo "=== $* ==="; }

[ "$(id -u)" -ne 0 ] || { echo "❌ Chạy bằng người dùng thường (có sudo), không chạy bằng root."; exit 1; }
[ -d "$API" ] || { echo "❌ Không thấy repo QLĐT ở $QLDT (dùng --qldt <thư mục>)."; exit 1; }
. /etc/os-release
[[ "${ID:-} ${ID_LIKE:-}" == *ubuntu* || "${ID:-} ${ID_LIKE:-}" == *debian* ]] || echo "⚠️  Script viết cho Ubuntu/Debian; hệ khác có thể cần sửa."
LA_WSL=0; grep -qi microsoft /proc/version 2>/dev/null && LA_WSL=1
if [ "$(ps -p 1 -o comm=)" != "systemd" ]; then
  echo "❌ Máy chưa chạy systemd (cần để web tự khởi động và cho Tailscale)."
  [ $LA_WSL = 1 ] && echo "   WSL2: thêm vào /etc/wsl.conf hai dòng  [boot]  và  systemd=true , rồi trong PowerShell chạy  wsl --shutdown  và mở lại Ubuntu."
  exit 1
fi

buoc "1. Cài phần mềm (Docker, PostgreSQL...). Trình biên dịch 7 ngôn ngữ nằm sẵn trong image chấm bài."
sudo apt-get update -y
sudo apt-get install -y git curl ca-certificates python3 docker.io postgresql postgresql-client
[ $LA_WSL = 1 ] || sudo apt-get install -y ufw
sudo systemctl enable --now docker
# Web chạy bằng người dùng này cần gọi được docker (nhóm "docker").
id -nG "$NGUOI" | grep -qw docker || sudo usermod -aG docker "$NGUOI"

buoc "2. Cài .NET 10 SDK (để chạy web và QLĐT)"
if ! dotnet --list-sdks 2>/dev/null | grep -q '^10\.'; then
  curl -fsSL https://dot.net/v1/dotnet-install.sh -o /tmp/dotnet-install.sh
  sudo bash /tmp/dotnet-install.sh --channel 10.0 --install-dir /usr/share/dotnet
  sudo ln -sf /usr/share/dotnet/dotnet /usr/bin/dotnet
fi
dotnet --version

buoc "3. Build image chấm bài (codedream-cham:1) — lần đầu mất 5–10 phút"
sudo docker build -t codedream-cham:1 "$HOC_CODE/trien-khai/docker"
sudo docker volume create codedream-cache >/dev/null

buoc "4. Khôi phục dữ liệu từ máy cũ"
if [ -n "$GOI" ]; then
  TAM="$(mktemp -d)"; trap 'rm -rf "$TAM"' EXIT
  tar -xzf "$GOI" -C "$TAM"
  install -m 600 "$TAM/goi/hoc-code/api-keys.json" "$APP/api-keys.json"
  if [ -d "$TAM/goi/hoc-code/du-lieu" ]; then rm -rf "$APP/du-lieu"; cp -R "$TAM/goi/hoc-code/du-lieu" "$APP/du-lieu"; fi
  install -m 600 "$TAM/goi/qldt/.env" "$API/.env"
  sed -i -E 's/^DB_HOST=.*/DB_HOST=localhost/' "$API/.env"
  eval "$(grep -E '^DB_[A-Z_]+=' "$API/.env" | sed -E 's/^/export /')"
  echo "→ Đặt mật khẩu tài khoản ${DB_USER:-postgres} của PostgreSQL theo .env, tạo và nạp cơ sở dữ liệu"
  [ "${DB_USER:-postgres}" = postgres ] || sudo -u postgres createuser "$DB_USER" 2>/dev/null || true
  echo "ALTER USER \"${DB_USER:-postgres}\" PASSWORD :'mk';" | sudo -u postgres psql -q -v mk="${DB_PASSWORD:-}"
  sudo -u postgres dropdb --if-exists "${DB_NAME:-codedream_qldt}"
  sudo -u postgres createdb -O "${DB_USER:-postgres}" "${DB_NAME:-codedream_qldt}"
  # Bản sao lưu có thể từ pg_dump mới hơn: vài lệnh SET không có ở bản cũ sẽ báo lỗi, bỏ qua được.
  sudo -u postgres psql -q -d "${DB_NAME:-codedream_qldt}" -f "$TAM/goi/qldt/codedream_qldt.sql" 2>&1 | grep -v -i "transaction_timeout" || true
else
  [ -f "$APP/api-keys.json" ] || echo "⚠️  Chưa có $APP/api-keys.json: Robo chạy chế độ thử và QLĐT không nhận tích hợp. Chạy lại với --goi."
  [ -f "$API/.env" ] || { cp "$API/.env.example" "$API/.env"; chmod 600 "$API/.env"; echo "⚠️  Đã tạo $API/.env từ mẫu: sửa DB_PASSWORD, JWT_SECRET, ADMIN_PASSWORD."; }
fi

buoc "5. Biên dịch web học code và QLĐT"
dotnet build "$APP" -c Release -v q --nologo
dotnet build "$API" -c Release -v q --nologo

buoc "6. Tạo dịch vụ tự khởi động (systemd)"
KHOA="$(python3 -c 'import json,sys;print(json.load(open(sys.argv[1]))["Qldt"]["KhoaTichHop"])' "$APP/api-keys.json" 2>/dev/null || true)"
sudo install -d -m 700 /etc/codedream
# Khoá tích hợp chỉ root đọc được (systemd nạp lúc khởi động dịch vụ), code học sinh không thấy.
echo "TICH_HOP_HOC_CODE_KEY=$KHOA" | sudo tee /etc/codedream/qldt.env >/dev/null
sudo chmod 600 /etc/codedream/qldt.env
sudo tee /etc/systemd/system/codedream-qldt.service >/dev/null <<EOF
[Unit]
Description=CodeDream QLDT API
After=network-online.target postgresql.service
Wants=network-online.target

[Service]
User=$NGUOI
WorkingDirectory=$API
EnvironmentFile=/etc/codedream/qldt.env
ExecStart=/usr/bin/dotnet $API/bin/Release/net10.0/CodeDream.Api.dll
Restart=always
RestartSec=5

[Install]
WantedBy=multi-user.target
EOF
sudo tee /etc/systemd/system/codedream-hoc-code.service >/dev/null <<EOF
[Unit]
Description=CodeDream web học code
After=network-online.target codedream-qldt.service
Wants=network-online.target

[Service]
User=$NGUOI
WorkingDirectory=$APP
ExecStart=/usr/bin/dotnet $APP/bin/Release/net10.0/CodeDream.HocCode.dll
Restart=always
RestartSec=5

[Install]
WantedBy=multi-user.target
EOF
sudo systemctl daemon-reload
sudo systemctl enable --now postgresql codedream-qldt codedream-hoc-code
sudo systemctl restart codedream-qldt codedream-hoc-code

buoc "7. Tailscale"
if ! command -v tailscale >/dev/null; then curl -fsSL https://tailscale.com/install.sh | sh; fi
if ! tailscale status >/dev/null 2>&1; then
  echo "→ Mở đường link hiện ra bên dưới để đăng nhập Tailscale (cùng tài khoản với máy cũ)."
  sudo tailscale up
fi
IP_TS="$(tailscale ip -4 | head -1)"

buoc "8. Tường lửa"
if [ $LA_WSL = 1 ]; then
  echo "WSL2: Windows quản lý tường lửa. Web học code tự từ chối mọi máy ngoài mạng Tailscale."
else
  sudo ufw default deny incoming
  sudo ufw default allow outgoing
  sudo ufw allow OpenSSH
  sudo ufw allow in on tailscale0 to any port 3100 proto tcp   # chỉ web học code, chỉ qua Tailscale
  sudo ufw --force enable
fi

buoc "9. Kiểm tra"
sleep 5
systemctl is-active codedream-qldt codedream-hoc-code postgresql || true
curl -s -o /dev/null -w "Web qua Tailscale: HTTP %{http_code}\n" "http://$IP_TS:3100/dang-nhap.html" || true
echo
echo "Kiểm tra hộp cách ly Docker (đọc trộm file, mạng, fork bomb, ngốn RAM phải bị chặn):"
echo "  cd $HOC_CODE && CAN_DOCKER=1 sg docker -c \"dotnet test --filter HopDocker\""
echo
echo "✅ Xong. Địa chỉ cho học sinh: http://$IP_TS:3100"
echo "   Nhớ Share máy này cho học sinh trong login.tailscale.com/admin/machines (địa chỉ khác máy cũ)."
[ $LA_WSL = 1 ] && echo "   WSL2: để Ubuntu không tự tắt khi đóng cửa sổ, thêm vào %UserProfile%\\.wslconfig:  [wsl2]  vmIdleTimeout=-1"
echo "   Xem log: journalctl -u codedream-hoc-code -f"
