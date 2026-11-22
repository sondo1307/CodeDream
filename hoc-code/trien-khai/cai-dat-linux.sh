#!/usr/bin/env bash
# Cài máy chủ web học code + QLĐT trên Ubuntu 22.04/24.04 (máy thật, máy ảo, hoặc WSL2 trên Windows).
#
# Chuẩn bị: clone repo CodeDream (gồm hoc-code/ và qldt/), ví dụ
#   git clone https://github.com/sondo1307/CodeDream.git ~/codedream/CodeDream
# Chạy (người dùng thường có quyền sudo, KHÔNG chạy bằng root), trong thư mục repo:
#   ./hoc-code/trien-khai/cai-dat-linux.sh [--goi codedream-chuyen-may-....tar.gz] [--qldt <thư mục qldt khác>] [--funnel] [--cloudflare]
# --cloudflare: dùng lại Cloudflare Tunnel của máy cũ (khoá tunnel nằm trong gói --goi, xem dong-goi-tu-mac.sh): web học code
#   chạy ở tên miền của trung tâm (vd. https://hoccode.uk), nhanh hơn Funnel. Nhớ tắt tunnel ở máy cũ trước.
# --funnel: mở web học code ra Internet qua Tailscale Funnel (địa chỉ https://<máy>.<tailnet>.ts.net), học sinh chỉ cần
#   trình duyệt, không cài Tailscale, không cần email. Không có --funnel thì chỉ máy trong mạng Tailscale vào được.
# Chạy lại nhiều lần được (bước nào xong rồi thì bỏ qua). Thêm --goi chỉ ở lần đầu: lần sau sẽ ghi đè dữ liệu.
# Dịch vụ tự khởi động cho CodeDream (3100/8080). Gói có dữ liệu DeepCode thì khoá, dữ liệu, .env.deepcode và CSDL
# deepcode_qldt cũng được khôi phục, và có thêm dịch vụ DeepCode (4100/4080). Với --cloudflare: <tên miền> và
# codedream.<tên miền> vào CodeDream, deepcode.<tên miền> vào DeepCode.
set -euo pipefail

HOC_CODE="$(cd "$(dirname "$0")/.." && pwd)"
QLDT="$(cd "$HOC_CODE/.." && pwd)/qldt"
GOI=""
FUNNEL=0
CLOUDFLARE=0
CF_DIR=/etc/cloudflared   # khoá và cấu hình Cloudflare Tunnel (chỉ root đọc được)
while [ $# -gt 0 ]; do
  case "$1" in
    --goi) GOI="$(realpath "$2")"; shift 2 ;;
    --qldt) QLDT="$(realpath "$2")"; shift 2 ;;
    --funnel) FUNNEL=1; shift ;;
    --cloudflare) CLOUDFLARE=1; shift ;;
    *) echo "Không hiểu tham số: $1"; exit 1 ;;
  esac
done
APP="$HOC_CODE/src/CodeDream.HocCode"
API="$QLDT/src/CodeDream.Api"
NGUOI="$(id -un)"
buoc() { echo; echo "=== $* ==="; }

[ "$(id -u)" -ne 0 ] || { echo "❌ Chạy bằng người dùng thường (có sudo), không chạy bằng root."; exit 1; }
[ -d "$API" ] || { echo "❌ Không thấy QLĐT ở $QLDT (repo phải có thư mục qldt/ cạnh hoc-code/, hoặc dùng --qldt <thư mục>)."; exit 1; }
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
if [ $CLOUDFLARE = 1 ] && ! command -v cloudflared >/dev/null; then
  # Kho apt chính thức của Cloudflare.
  sudo install -d -m 755 /usr/share/keyrings
  curl -fsSL https://pkg.cloudflare.com/cloudflare-main.gpg | sudo tee /usr/share/keyrings/cloudflare-main.gpg >/dev/null
  echo "deb [signed-by=/usr/share/keyrings/cloudflare-main.gpg] https://pkg.cloudflare.com/cloudflared any main" \
    | sudo tee /etc/apt/sources.list.d/cloudflared.list >/dev/null
  sudo apt-get update -y && sudo apt-get install -y cloudflared
fi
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
# Nạp một bộ (file .env + bản sao lưu .sql) vào PostgreSQL của máy này (cổng 5432).
# Chạy trong subshell để biến DB_ của hai thương hiệu không lẫn vào nhau.
nap_db() (
  env_file="$1"; sql="$2"; mac_dinh="$3"
  sed -i -E 's/^DB_HOST=.*/DB_HOST=localhost/; s/^DB_PORT=.*/DB_PORT=5432/' "$env_file"
  eval "$(grep -E '^DB_[A-Z_]+=' "$env_file" | sed -E 's/^/export /')"
  echo "→ Đặt mật khẩu tài khoản ${DB_USER:-postgres} của PostgreSQL theo $(basename "$env_file"), tạo và nạp ${DB_NAME:-$mac_dinh}"
  [ "${DB_USER:-postgres}" = postgres ] || sudo -u postgres createuser "$DB_USER" 2>/dev/null || true
  echo "ALTER USER \"${DB_USER:-postgres}\" PASSWORD :'mk';" | sudo -u postgres psql -q -v mk="${DB_PASSWORD:-}"
  sudo -u postgres dropdb --if-exists "${DB_NAME:-$mac_dinh}"
  sudo -u postgres createdb -O "${DB_USER:-postgres}" "${DB_NAME:-$mac_dinh}"
  # Bản sao lưu có thể từ pg_dump mới hơn: vài lệnh SET không có ở bản cũ sẽ báo lỗi, bỏ qua được.
  # Đưa file qua stdin: người dùng postgres không đọc được thư mục tạm (quyền 700) của người cài.
  sudo -u postgres psql -q -d "${DB_NAME:-$mac_dinh}" < "$sql" 2>&1 | grep -v -i "transaction_timeout" || true
)
if [ -n "$GOI" ]; then
  TAM="$(mktemp -d)"; trap 'rm -rf "$TAM"' EXIT
  tar -xzf "$GOI" -C "$TAM"
  install -m 600 "$TAM/goi/hoc-code/api-keys.json" "$APP/api-keys.json"
  if [ -d "$TAM/goi/hoc-code/du-lieu" ]; then rm -rf "$APP/du-lieu"; cp -R "$TAM/goi/hoc-code/du-lieu" "$APP/du-lieu"; fi
  install -m 600 "$TAM/goi/qldt/.env" "$API/.env"
  nap_db "$API/.env" "$TAM/goi/qldt/codedream_qldt.sql" codedream_qldt
  # Khoá Cloudflare Tunnel (nếu gói có): cert.pem, <tunnel>.json, tunnel.env (TUNNEL_ID, TEN_MIEN).
  if [ -d "$TAM/goi/cloudflared" ]; then
    sudo install -d -m 700 "$CF_DIR"
    for f in "$TAM"/goi/cloudflared/*; do sudo install -m 600 "$f" "$CF_DIR/"; done
  fi
  # DeepCode (nếu gói có).
  if [ -f "$TAM/goi/hoc-code/api-keys.deepcode.json" ]; then install -m 600 "$TAM/goi/hoc-code/api-keys.deepcode.json" "$APP/api-keys.deepcode.json"; fi
  if [ -d "$TAM/goi/hoc-code/du-lieu-deepcode" ]; then rm -rf "$APP/du-lieu-deepcode"; cp -R "$TAM/goi/hoc-code/du-lieu-deepcode" "$APP/du-lieu-deepcode"; fi
  if [ -f "$TAM/goi/qldt/.env.deepcode" ]; then
    install -m 600 "$TAM/goi/qldt/.env.deepcode" "$API/.env.deepcode"
    if [ -f "$TAM/goi/qldt/deepcode_qldt.sql" ]; then nap_db "$API/.env.deepcode" "$TAM/goi/qldt/deepcode_qldt.sql" deepcode_qldt; fi
  fi
else
  [ -f "$APP/api-keys.json" ] || echo "⚠️  Chưa có $APP/api-keys.json: Robo chạy chế độ thử và QLĐT không nhận tích hợp. Chạy lại với --goi."
  if [ ! -f "$API/.env" ]; then
    # Mẫu trỏ PostgreSQL của compose (5433); máy chủ này dùng PostgreSQL cài bằng apt (5432).
    # JWT_SECRET và mật khẩu admin sinh ngẫu nhiên thay cho ô mẫu <...>.
    MK_ADMIN="$(python3 -c 'import secrets;print(secrets.token_hex(6))')"
    JWT="$(python3 -c 'import secrets;print(secrets.token_hex(32))')"
    sed -E "s/^DB_PORT=.*/DB_PORT=5432/; s/^JWT_SECRET=.*/JWT_SECRET=$JWT/; s/^ADMIN_PASSWORD=.*/ADMIN_PASSWORD=$MK_ADMIN/" \
      "$API/.env.example" > "$API/.env"
    chmod 600 "$API/.env"
    echo "⚠️  Đã tạo $API/.env từ mẫu: sửa DB_PASSWORD theo PostgreSQL của máy này. Đăng nhập QLĐT lần đầu: admin / $MK_ADMIN"
  fi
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
Environment=TruyCap__ChoFunnel=$([ $FUNNEL = 1 ] && echo true || echo false)
Environment=TruyCap__ChoCloudflare=$([ $CLOUDFLARE = 1 ] && echo true || echo false)
ExecStart=/usr/bin/dotnet $APP/bin/Release/net10.0/CodeDream.HocCode.dll
Restart=always
RestartSec=5

[Install]
WantedBy=multi-user.target
EOF
sudo systemctl daemon-reload
sudo systemctl enable --now postgresql codedream-qldt codedream-hoc-code
sudo systemctl restart codedream-qldt codedream-hoc-code

# DeepCode (có .env.deepcode và api-keys.deepcode.json): QLĐT 4080 đọc .env.deepcode (ENV_FILE),
# web học code 4100 chạy với --environment DeepCode (appsettings.DeepCode.json). Funnel chỉ dùng cho CodeDream.
CO_DEEPCODE=0
if [ -f "$API/.env.deepcode" ] && [ -f "$APP/api-keys.deepcode.json" ]; then
  CO_DEEPCODE=1
  KHOA_DC="$(python3 -c 'import json,sys;print(json.load(open(sys.argv[1]))["Qldt"]["KhoaTichHop"])' "$APP/api-keys.deepcode.json" 2>/dev/null || true)"
  echo "TICH_HOP_HOC_CODE_KEY=$KHOA_DC" | sudo tee /etc/codedream/qldt-deepcode.env >/dev/null
  sudo chmod 600 /etc/codedream/qldt-deepcode.env
  sudo tee /etc/systemd/system/codedream-qldt-deepcode.service >/dev/null <<EOF
[Unit]
Description=DeepCode QLDT API
After=network-online.target postgresql.service
Wants=network-online.target

[Service]
User=$NGUOI
WorkingDirectory=$API
Environment=ENV_FILE=.env.deepcode
EnvironmentFile=/etc/codedream/qldt-deepcode.env
ExecStart=/usr/bin/dotnet $API/bin/Release/net10.0/CodeDream.Api.dll
Restart=always
RestartSec=5

[Install]
WantedBy=multi-user.target
EOF
  sudo tee /etc/systemd/system/codedream-hoc-code-deepcode.service >/dev/null <<EOF
[Unit]
Description=DeepCode web học code
After=network-online.target codedream-qldt-deepcode.service
Wants=network-online.target

[Service]
User=$NGUOI
WorkingDirectory=$APP
Environment=TruyCap__ChoFunnel=false
Environment=TruyCap__ChoCloudflare=$([ $CLOUDFLARE = 1 ] && echo true || echo false)
ExecStart=/usr/bin/dotnet $APP/bin/Release/net10.0/CodeDream.HocCode.dll --environment DeepCode
Restart=always
RestartSec=5

[Install]
WantedBy=multi-user.target
EOF
  sudo systemctl daemon-reload
  sudo systemctl enable --now codedream-qldt-deepcode codedream-hoc-code-deepcode
  sudo systemctl restart codedream-qldt-deepcode codedream-hoc-code-deepcode
fi

if [ $CLOUDFLARE = 1 ]; then
  buoc "6b. Cloudflare Tunnel"
  sudo test -f "$CF_DIR/tunnel.env" || { echo "❌ Không thấy $CF_DIR/tunnel.env. Chạy lại với --goi <gói từ máy cũ có Cloudflare Tunnel> (xem README)."; exit 1; }
  TUNNEL_ID="$(sudo sed -n 's/^TUNNEL_ID=//p' "$CF_DIR/tunnel.env")"
  TEN_MIEN="$(sudo sed -n 's/^TEN_MIEN=//p' "$CF_DIR/tunnel.env")"
  sudo test -f "$CF_DIR/$TUNNEL_ID.json" || { echo "❌ Thiếu file khoá tunnel $CF_DIR/$TUNNEL_ID.json"; exit 1; }
  # <tên miền> và codedream.<tên miền> -> CodeDream (3100), deepcode.<tên miền> -> DeepCode (4100).
  # Bản ghi DNS của hai tên con đã tạo sẵn trên Cloudflare (xem README).
  DONG_DC=""
  [ $CO_DEEPCODE = 1 ] && DONG_DC="  - hostname: deepcode.$TEN_MIEN
    service: http://127.0.0.1:4100
"
  sudo tee "$CF_DIR/config.yml" >/dev/null <<EOF
tunnel: $TUNNEL_ID
credentials-file: $CF_DIR/$TUNNEL_ID.json
ingress:
  - hostname: $TEN_MIEN
    service: http://127.0.0.1:3100
  - hostname: codedream.$TEN_MIEN
    service: http://127.0.0.1:3100
${DONG_DC}  - service: http_status:404
EOF
  sudo chmod 600 "$CF_DIR/config.yml"
  sudo tee /etc/systemd/system/codedream-tunnel.service >/dev/null <<EOF
[Unit]
Description=CodeDream Cloudflare Tunnel ($TEN_MIEN)
After=network-online.target codedream-hoc-code.service
Wants=network-online.target

[Service]
ExecStart=$(command -v cloudflared) tunnel --no-autoupdate --config $CF_DIR/config.yml run
Restart=always
RestartSec=5

[Install]
WantedBy=multi-user.target
EOF
  sudo systemctl daemon-reload
  sudo systemctl enable --now codedream-tunnel
  sudo systemctl restart codedream-tunnel
else
  # Lần trước có bật tunnel thì tắt đi (web cũng tự chặn Cloudflare khi không có --cloudflare).
  sudo systemctl disable --now codedream-tunnel >/dev/null 2>&1 || true
fi

buoc "7. Tailscale"
if ! command -v tailscale >/dev/null; then curl -fsSL https://tailscale.com/install.sh | sh; fi
if ! tailscale status >/dev/null 2>&1; then
  echo "→ Mở đường link hiện ra bên dưới để đăng nhập Tailscale (cùng tài khoản với máy cũ)."
  sudo tailscale up
fi
IP_TS="$(tailscale ip -4 | head -1)"
DIA_CHI="http://$IP_TS:3100"
if [ $FUNNEL = 1 ]; then
  echo "→ Bật Funnel. Nếu hiện đường link \"Funnel is not enabled\", mở link bằng tài khoản admin Tailscale, bấm đồng ý; script tự chạy tiếp."
  sudo tailscale funnel --bg 3100
  DIA_CHI_FUNNEL="https://$(tailscale status --json | python3 -c 'import json,sys;print(json.load(sys.stdin)["Self"]["DNSName"].rstrip("."))')"
else
  # Lần trước có bật Funnel thì tắt đi (web cũng tự chặn Funnel khi không có --funnel).
  sudo tailscale funnel reset >/dev/null 2>&1 || true
fi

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
[ $FUNNEL = 1 ] && { curl -s -m 30 -o /dev/null -w "Web qua Funnel (Internet): HTTP %{http_code}\n" "$DIA_CHI_FUNNEL/dang-nhap.html" || echo "Chưa vào được qua Funnel, đợi 1-2 phút rồi thử lại $DIA_CHI_FUNNEL"; }
[ $CO_DEEPCODE = 1 ] && { systemctl is-active codedream-qldt-deepcode codedream-hoc-code-deepcode || true; }
if [ $CLOUDFLARE = 1 ]; then
  systemctl is-active codedream-tunnel || true
  CAN_THU="https://$TEN_MIEN https://codedream.$TEN_MIEN"
  [ $CO_DEEPCODE = 1 ] && CAN_THU="$CAN_THU https://deepcode.$TEN_MIEN"
  for u in $CAN_THU; do
    curl -s -m 30 -o /dev/null -w "$u : HTTP %{http_code}\n" "$u/dang-nhap.html" \
      || echo "Chưa vào được $u (tunnel mới nối cần 1-2 phút; xem journalctl -u codedream-tunnel)"
  done
fi
echo
echo "Kiểm tra hộp cách ly Docker (đọc trộm file, mạng, fork bomb, ngốn RAM phải bị chặn):"
echo "  cd $HOC_CODE && CAN_DOCKER=1 sg docker -c \"dotnet test --filter HopDocker\""
echo
[ $FUNNEL = 1 ] && DIA_CHI="$DIA_CHI_FUNNEL"
[ $CLOUDFLARE = 1 ] && DIA_CHI="https://codedream.$TEN_MIEN"
echo "✅ Xong. Địa chỉ cho học sinh: $DIA_CHI"
[ $CLOUDFLARE = 1 ] && [ $CO_DEEPCODE = 1 ] && echo "   Học sinh DeepCode: https://deepcode.$TEN_MIEN"
[ $FUNNEL = 1 ] && [ $CLOUDFLARE = 1 ] && echo "   Địa chỉ dự phòng (Funnel, chậm hơn): $DIA_CHI_FUNNEL"
if [ $FUNNEL = 1 ] || [ $CLOUDFLARE = 1 ]; then
  echo "   Học sinh mở bằng trình duyệt bất kỳ, đăng nhập bằng tài khoản QLĐT. Web mở cho cả Internet: đặt mật khẩu khó đoán."
else
  echo "   Nhớ Share máy này cho học sinh trong login.tailscale.com/admin/machines (địa chỉ khác máy cũ)."
fi
[ $LA_WSL = 1 ] && echo "   WSL2: để Ubuntu không tự tắt khi đóng cửa sổ, thêm vào %UserProfile%\\.wslconfig:  [wsl2]  vmIdleTimeout=-1"
echo "   Xem log: journalctl -u codedream-hoc-code -f"
