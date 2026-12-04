#Requires -RunAsAdministrator
<#
  Cài máy chủ web học code + QLĐT trên Windows 10/11.
  Web và QLĐT chạy thẳng trên Windows (.NET 10); code học sinh chạy trong Docker Desktop (image chấm bài).

  Chuẩn bị: clone repo CodeDream (gồm hoc-code\ và qldt\), ví dụ
    git clone https://github.com/sondo1307/CodeDream.git C:\codedream\CodeDream
  Mở PowerShell bằng "Run as administrator" rồi chạy:
    Set-ExecutionPolicy -Scope Process Bypass
    C:\codedream\CodeDream\hoc-code\trien-khai\cai-dat-windows.ps1 -Goi C:\duong-dan\codedream-chuyen-may-XXXX.tar.gz
  Thêm -Cloudflare để dùng lại Cloudflare Tunnel của máy cũ (khoá tunnel nằm trong gói -Goi, xem dong-goi-tu-mac.sh):
  web học code chạy ở tên miền của trung tâm (vd. https://hoccode.uk), nhanh hơn Funnel. Nhớ tắt tunnel ở máy cũ trước.
  Thêm -Funnel để mở web học code ra Internet qua Tailscale Funnel (https://<máy>.<tailnet>.ts.net): học sinh chỉ cần
  trình duyệt, không cài Tailscale, không cần email. Không có -Funnel thì chỉ máy trong mạng Tailscale vào được.
  Chạy lại được nhiều lần (bước nào xong thì bỏ qua). Chỉ thêm -Goi ở lần đầu: lần sau sẽ ghi đè dữ liệu.
  Tác vụ tự bật CodeDream (3100/8080). Gói có dữ liệu DeepCode thì khoá, dữ liệu, .env.deepcode và CSDL deepcode_qldt
  cũng được khôi phục, và tác vụ bật cả DeepCode (4100/4080). Với -Cloudflare: <tên miền> và codedream.<tên miền> vào
  CodeDream, deepcode.<tên miền> vào DeepCode.
#>
param(
  [string]$Goi = "",
  [string]$Qldt = "",
  [switch]$Funnel,
  [switch]$Cloudflare
)
# "Continue": Windows PowerShell 5.1 coi dòng stderr của lệnh ngoài là lỗi; script tự kiểm tra $LASTEXITCODE.
$ErrorActionPreference = "Continue"
$HocCode = Split-Path -Parent $PSScriptRoot
# Repo CodeDream: hoc-code\ và qldt\ nằm cạnh nhau trong cùng thư mục gốc.
if (-not $Qldt) { $Qldt = Join-Path (Split-Path -Parent $HocCode) "qldt" }
$App = Join-Path $HocCode "src\CodeDream.HocCode"
$Api = Join-Path $Qldt "src\CodeDream.Api"
$Docker = "C:\Program Files\Docker\Docker\resources\bin\docker.exe"
$DockerApp = "C:\Program Files\Docker\Docker\Docker Desktop.exe"
$Psql = "C:\Program Files\PostgreSQL\16\bin\psql.exe"
$Tailscale = "C:\Program Files\Tailscale\tailscale.exe"
# Khoá và cấu hình Cloudflare Tunnel: thư mục mặc định của cloudflared cho người dùng này (tác vụ tự bật chạy bằng người dùng này).
$CfDir = Join-Path $env:USERPROFILE ".cloudflared"

function Buoc($t) { Write-Host "`n=== $t ===" -ForegroundColor Cyan }
function LamMoiPath { $env:Path = [Environment]::GetEnvironmentVariable("Path", "Machine") + ";" + [Environment]::GetEnvironmentVariable("Path", "User") }
function CaiWinget($id, $them = @()) {
  winget list --id $id -e --accept-source-agreements *> $null
  if ($LASTEXITCODE -eq 0) { Write-Host "✓ $id đã có"; return }
  Write-Host "→ Cài $id"
  winget install --id $id -e --silent --accept-package-agreements --accept-source-agreements @them
  if ($LASTEXITCODE -ne 0) { throw "Cài $id lỗi (mã $LASTEXITCODE)." }
}

if (-not (Test-Path $Api)) { throw "Không thấy QLĐT ở $Qldt (repo phải có thư mục qldt\ cạnh hoc-code\, hoặc dùng -Qldt <thư mục>)." }
if (-not (Get-Command winget -ErrorAction SilentlyContinue)) { throw "Cần winget (cài 'App Installer' trong Microsoft Store)." }

Buoc "1. Đọc gói dữ liệu từ máy cũ"
$Tam = $null
$EnvCu = @{}
if ($Goi) {
  $Tam = Join-Path $env:TEMP ("codedream-goi-" + [guid]::NewGuid().ToString("N"))
  New-Item -ItemType Directory $Tam | Out-Null
  tar -xzf $Goi -C $Tam
  if ($LASTEXITCODE -ne 0) { throw "Không giải nén được $Goi" }
  Get-Content (Join-Path $Tam "goi\qldt\.env") | ForEach-Object {
    if ($_ -match '^\s*([A-Z_]+)\s*=\s*(.*)$') { $EnvCu[$Matches[1]] = $Matches[2].Trim().Trim('"') }
  }
}
$EnvHienTai = Join-Path $Api ".env"
if (-not $EnvCu.Count -and (Test-Path $EnvHienTai)) {
  Get-Content $EnvHienTai | ForEach-Object { if ($_ -match '^\s*([A-Z_]+)\s*=\s*(.*)$') { $EnvCu[$Matches[1]] = $Matches[2].Trim().Trim('"') } }
}
# PostgreSQL trên Windows bắt buộc có mật khẩu: máy cũ để trống thì tạo mật khẩu ngẫu nhiên.
$MatKhauDb = $EnvCu["DB_PASSWORD"]
if (-not $MatKhauDb) { $MatKhauDb = -join ((48..57) + (65..90) + (97..122) | Get-Random -Count 24 | ForEach-Object { [char]$_ }) }

Buoc "2. Cài phần mềm (winget)"
CaiWinget "Git.Git"
CaiWinget "Microsoft.DotNet.SDK.10"
CaiWinget "Docker.DockerDesktop"
CaiWinget "Tailscale.Tailscale"
if ($Cloudflare) { CaiWinget "Cloudflare.cloudflared" }
CaiWinget "PostgreSQL.PostgreSQL.16" @("--override", "--mode unattended --unattendedmodeui none --superpassword `"$MatKhauDb`" --serverport 5432")
LamMoiPath

Buoc "3. Docker Desktop và image chấm bài"
& $Docker info *> $null
if ($LASTEXITCODE -ne 0) {
  Start-Process $DockerApp
  Write-Host "→ Đang mở Docker Desktop. Lần đầu: đồng ý điều khoản; nếu Docker báo cần WSL2 hoặc khởi động lại máy thì làm theo rồi chạy lại script."
  for ($i = 0; $i -lt 60; $i++) { Start-Sleep 5; & $Docker info *> $null; if ($LASTEXITCODE -eq 0) { break } }
  if ($LASTEXITCODE -ne 0) { throw "Docker chưa chạy. Mở Docker Desktop cho xong rồi chạy lại script này." }
}
& $Docker build -t codedream-cham:1 (Join-Path $HocCode "trien-khai\docker")
if ($LASTEXITCODE -ne 0) { throw "Build image chấm bài lỗi." }
& $Docker volume create codedream-cache | Out-Null

# Chép một file .env từ gói (sửa máy chủ CSDL thành máy này) rồi tạo và nạp CSDL từ bản sao lưu .sql.
# Ghi UTF-8 không BOM (QLĐT đọc .env từng dòng; BOM làm hỏng tên biến đầu tiên).
function NapDb($envGoi, $envDich, $sql, $tenMacDinh) {
  $e = @{}
  Get-Content $envGoi | ForEach-Object { if ($_ -match '^\s*([A-Z_]+)\s*=\s*(.*)$') { $e[$Matches[1]] = $Matches[2].Trim().Trim('"') } }
  $ten = if ($e["DB_NAME"]) { $e["DB_NAME"] } else { $tenMacDinh }
  $nguoi = if ($e["DB_USER"]) { $e["DB_USER"] } else { "postgres" }
  [IO.File]::WriteAllLines($envDich, [string[]]((Get-Content $envGoi) `
    -replace '^DB_HOST=.*', 'DB_HOST=localhost' -replace '^DB_PORT=.*', 'DB_PORT=5432' -replace '^DB_PASSWORD=.*', "DB_PASSWORD=$MatKhauDb"))
  $env:PGPASSWORD = $MatKhauDb
  if ($nguoi -ne "postgres") { & $Psql -h localhost -U postgres -q -c "DO `$`$BEGIN IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname='$nguoi') THEN CREATE ROLE `"$nguoi`" LOGIN PASSWORD '$MatKhauDb'; END IF; END`$`$;" }
  & $Psql -h localhost -U postgres -q -c "DROP DATABASE IF EXISTS `"$ten`";"
  & $Psql -h localhost -U postgres -q -c "CREATE DATABASE `"$ten`" OWNER `"$nguoi`";"
  if (Test-Path $sql) {
    # Bản sao lưu có thể từ pg_dump mới hơn: vài lệnh SET không có ở bản cũ sẽ báo lỗi, bỏ qua được.
    & $Psql -h localhost -U postgres -q -d $ten -f $sql 2>&1 | Where-Object { "$_" -notmatch "transaction_timeout" }
  }
}

Buoc "4. Khôi phục dữ liệu và cơ sở dữ liệu QLĐT"
if ($Tam) {
  Copy-Item (Join-Path $Tam "goi\hoc-code\api-keys.json") (Join-Path $App "api-keys.json") -Force
  $DuLieu = Join-Path $Tam "goi\hoc-code\du-lieu"
  if (Test-Path $DuLieu) { Remove-Item (Join-Path $App "du-lieu") -Recurse -Force -ErrorAction SilentlyContinue; Copy-Item $DuLieu (Join-Path $App "du-lieu") -Recurse }
  # .env của QLĐT: máy chủ cơ sở dữ liệu là chính máy này (cổng 5432), mật khẩu theo PostgreSQL vừa cài.
  NapDb (Join-Path $Tam "goi\qldt\.env") $EnvHienTai (Join-Path $Tam "goi\qldt\codedream_qldt.sql") "codedream_qldt"
  # Khoá Cloudflare Tunnel (nếu gói có): cert.pem, <tunnel>.json, tunnel.env (TUNNEL_ID, TEN_MIEN).
  $CfGoi = Join-Path $Tam "goi\cloudflared"
  if (Test-Path $CfGoi) { New-Item -ItemType Directory -Force $CfDir | Out-Null; Copy-Item (Join-Path $CfGoi "*") $CfDir -Force }
  # DeepCode (nếu gói có).
  $KeyDc = Join-Path $Tam "goi\hoc-code\api-keys.deepcode.json"
  if (Test-Path $KeyDc) { Copy-Item $KeyDc (Join-Path $App "api-keys.deepcode.json") -Force }
  $DuLieuDc = Join-Path $Tam "goi\hoc-code\du-lieu-deepcode"
  if (Test-Path $DuLieuDc) { Remove-Item (Join-Path $App "du-lieu-deepcode") -Recurse -Force -ErrorAction SilentlyContinue; Copy-Item $DuLieuDc (Join-Path $App "du-lieu-deepcode") -Recurse }
  $EnvDc = Join-Path $Tam "goi\qldt\.env.deepcode"
  if (Test-Path $EnvDc) { NapDb $EnvDc (Join-Path $Api ".env.deepcode") (Join-Path $Tam "goi\qldt\deepcode_qldt.sql") "deepcode_qldt" }
  Remove-Item $Tam -Recurse -Force
} else {
  if (-not (Test-Path (Join-Path $App "api-keys.json"))) { Write-Warning "Chưa có api-keys.json: Robo chạy chế độ thử. Chạy lại với -Goi." }
  if (-not (Test-Path $EnvHienTai)) {
    # JWT_SECRET và mật khẩu admin sinh ngẫu nhiên thay cho ô mẫu <...>.
    $KyTu = (48..57) + (65..90) + (97..122)
    $Jwt = -join (1..64 | ForEach-Object { [char]($KyTu | Get-Random) })
    $MkAdmin = -join (1..12 | ForEach-Object { [char]($KyTu | Get-Random) })
    [IO.File]::WriteAllLines($EnvHienTai, [string[]]((Get-Content (Join-Path $Api ".env.example")) -replace '^DB_PORT=.*', 'DB_PORT=5432' `
      -replace '^DB_PASSWORD=.*', "DB_PASSWORD=$MatKhauDb" -replace '^JWT_SECRET=.*', "JWT_SECRET=$Jwt" -replace '^ADMIN_PASSWORD=.*', "ADMIN_PASSWORD=$MkAdmin"))
    Write-Warning "Đã tạo $EnvHienTai từ mẫu. Đăng nhập QLĐT lần đầu: admin / $MkAdmin"
  }
}

Buoc "5. Biên dịch web học code và QLĐT"
dotnet build $App -c Release -v q --nologo; if ($LASTEXITCODE -ne 0) { throw "Biên dịch web học code lỗi." }
dotnet build $Api -c Release -v q --nologo; if ($LASTEXITCODE -ne 0) { throw "Biên dịch QLĐT lỗi." }

Buoc "6. Tường lửa"
Get-NetFirewallRule -DisplayName "CodeDream *" -ErrorAction SilentlyContinue | Remove-NetFirewallRule
# Web học code: chỉ máy trong mạng Tailscale (100.64.0.0/10). Web cũng tự từ chối máy ngoài Tailscale.
New-NetFirewallRule -DisplayName "CodeDream web hoc code (Tailscale)" -Direction Inbound -Protocol TCP -LocalPort 3100 -RemoteAddress 100.64.0.0/10 -Action Allow | Out-Null
New-NetFirewallRule -DisplayName "CodeDream chan web hoc code ngoai Tailscale" -Direction Inbound -Protocol TCP -LocalPort 3100 -RemoteAddress "0.0.0.0-100.63.255.255", "100.128.0.0-255.255.255.255" -Action Block | Out-Null
# QLĐT và PostgreSQL chỉ dùng trong máy.
New-NetFirewallRule -DisplayName "CodeDream chan QLDT tu ngoai" -Direction Inbound -Protocol TCP -LocalPort 8080 -Action Block | Out-Null
# DeepCode: web học code 4100 (như 3100), QLĐT 4080 chỉ dùng trong máy. Cloudflare Tunnel vào qua 127.0.0.1, không cần mở cổng.
New-NetFirewallRule -DisplayName "CodeDream web hoc code DeepCode (Tailscale)" -Direction Inbound -Protocol TCP -LocalPort 4100 -RemoteAddress 100.64.0.0/10 -Action Allow | Out-Null
New-NetFirewallRule -DisplayName "CodeDream chan web hoc code DeepCode ngoai Tailscale" -Direction Inbound -Protocol TCP -LocalPort 4100 -RemoteAddress "0.0.0.0-100.63.255.255", "100.128.0.0-255.255.255.255" -Action Block | Out-Null
New-NetFirewallRule -DisplayName "CodeDream chan QLDT DeepCode tu ngoai" -Direction Inbound -Protocol TCP -LocalPort 4080 -Action Block | Out-Null
New-NetFirewallRule -DisplayName "CodeDream chan PostgreSQL tu ngoai" -Direction Inbound -Protocol TCP -LocalPort 5432 -Action Block | Out-Null

Buoc "7. Tự bật server khi đăng nhập Windows"
$Chay = Join-Path $PSScriptRoot "chay-server.ps1"
$HanhDong = New-ScheduledTaskAction -Execute "powershell.exe" -Argument "-NoProfile -WindowStyle Hidden -ExecutionPolicy Bypass -File `"$Chay`" -Qldt `"$Qldt`"$(if ($Funnel) { ' -Funnel' })$(if ($Cloudflare) { ' -Cloudflare' })"
$KhiNao = New-ScheduledTaskTrigger -AtLogOn -User $env:USERNAME
$CaiDat = New-ScheduledTaskSettingsSet -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries -ExecutionTimeLimit ([TimeSpan]::Zero)
Register-ScheduledTask -TaskName "CodeDream server" -Action $HanhDong -Trigger $KhiNao -Settings $CaiDat -Force | Out-Null
Write-Host "✓ Đã tạo tác vụ 'CodeDream server' (chạy khi $env:USERNAME đăng nhập)"

Buoc "8. Tailscale"
& $Tailscale status *> $null
if ($LASTEXITCODE -ne 0) {
  Write-Host "→ Trình duyệt sẽ mở trang đăng nhập Tailscale: đăng nhập cùng tài khoản với máy cũ."
  & $Tailscale up
}
$IpTs = (& $Tailscale ip -4 | Select-Object -First 1)
$DiaChi = "http://${IpTs}:3100"
if ($Funnel) {
  Write-Host "→ Bật Funnel. Nếu hiện đường link 'Funnel is not enabled', mở link bằng tài khoản admin Tailscale, bấm đồng ý; script tự chạy tiếp."
  & $Tailscale funnel --bg 3100
  if ($LASTEXITCODE -ne 0) { throw "Bật Funnel lỗi (mã $LASTEXITCODE)." }
  $DiaChiFunnel = "https://" + ((& $Tailscale status --json | Out-String | ConvertFrom-Json).Self.DNSName.TrimEnd('.'))
  $DiaChi = $DiaChiFunnel
} else {
  # Lần trước có bật Funnel thì tắt đi (web cũng tự chặn Funnel khi không có -Funnel).
  & $Tailscale funnel reset *> $null
}

if ($Cloudflare) {
  Buoc "8b. Cloudflare Tunnel"
  $TunnelEnv = Join-Path $CfDir "tunnel.env"
  if (-not (Test-Path $TunnelEnv)) { throw "Không thấy $TunnelEnv. Chạy lại với -Goi <gói từ máy cũ có Cloudflare Tunnel> (xem README, mục Cloudflare Tunnel)." }
  $Tn = @{}
  Get-Content $TunnelEnv | ForEach-Object { if ($_ -match '^\s*([A-Z_]+)=(.*)$') { $Tn[$Matches[1]] = $Matches[2].Trim() } }
  $TunnelId = $Tn["TUNNEL_ID"]; $TenMien = $Tn["TEN_MIEN"]
  $KhoaTunnel = Join-Path $CfDir "$TunnelId.json"
  if (-not (Test-Path $KhoaTunnel)) { throw "Thiếu file khoá tunnel $KhoaTunnel." }
  # config.yml (ghi UTF-8 không BOM): <tên miền> và codedream.<tên miền> -> web CodeDream (3100),
  # deepcode.<tên miền> -> web DeepCode (4100). Bản ghi DNS của hai tên con đã tạo sẵn trên Cloudflare (xem README).
  $CoDeepCode = (Test-Path (Join-Path $Api ".env.deepcode")) -and (Test-Path (Join-Path $App "api-keys.deepcode.json"))
  $DongCauHinh = @("tunnel: $TunnelId", "credentials-file: $KhoaTunnel", "ingress:",
    "  - hostname: $TenMien", "    service: http://127.0.0.1:3100",
    "  - hostname: codedream.$TenMien", "    service: http://127.0.0.1:3100")
  if ($CoDeepCode) { $DongCauHinh += @("  - hostname: deepcode.$TenMien", "    service: http://127.0.0.1:4100") }
  # Lớp học online (hoc-online/README.md "Cách đang dùng"): web lớp học 3300, tín hiệu LiveKit 7880 (đường hầm SSH tới VPS).
  $DongCauHinh += @("  - hostname: online.$TenMien", "    service: http://127.0.0.1:3300",
    "  - hostname: livekit.$TenMien", "    service: http://127.0.0.1:7880")
  # Web QLĐT CodeDream: qldt.<tên miền> -> web 3000, riêng /api/ -> API 8080 (web gọi API trên cùng tên miền, xem CodeDream.Web/Program.cs).
  $DongCauHinh += @("  - hostname: qldt.$TenMien", "    path: ^/api/", "    service: http://127.0.0.1:8080",
    "  - hostname: qldt.$TenMien", "    service: http://127.0.0.1:3000")
  $DongCauHinh += "  - service: http_status:404"
  [IO.File]::WriteAllLines((Join-Path $CfDir "config.yml"), [string[]]$DongCauHinh)
  Write-Host "✓ Tunnel $TunnelId -> https://$TenMien, https://codedream.$TenMien$(if ($CoDeepCode) { ", https://deepcode.$TenMien (DeepCode)" })"
}

Buoc "9. Bật server và kiểm tra"
# Bật qua tác vụ (quyền thường, như khi đăng nhập), không bật thẳng trong cửa sổ admin:
# server chạy quyền admin thì sau này chay-server.ps1 chạy thường không tắt được để khởi động lại.
foreach ($cong in 8080, 3100, 4080, 4100) {
  Get-NetTCPConnection -LocalPort $cong -State Listen -ErrorAction SilentlyContinue |
    ForEach-Object { Stop-Process -Id $_.OwningProcess -Force -ErrorAction SilentlyContinue }
}
Start-ScheduledTask -TaskName "CodeDream server"
Start-Sleep 20
try { $r = Invoke-WebRequest "http://${IpTs}:3100/dang-nhap.html" -UseBasicParsing -TimeoutSec 15; Write-Host "Web qua Tailscale: HTTP $($r.StatusCode)" }
catch { Write-Warning "Chưa vào được web qua Tailscale: $_  (xem log trong $HocCode\trien-khai\log)" }
if ($Cloudflare) {
  $DiaChi = "https://codedream.$TenMien"
  $CanThu = @("https://$TenMien", $DiaChi)
  if ($CoDeepCode) { $CanThu += "https://deepcode.$TenMien" }
  foreach ($u in $CanThu) {
    try { $r = Invoke-WebRequest "$u/dang-nhap.html" -UseBasicParsing -TimeoutSec 30; Write-Host "$u : HTTP $($r.StatusCode)" }
    catch { Write-Warning "Chưa vào được $u : $_  (tunnel mới nối cần 1-2 phút; xem trien-khai\log\cloudflared-loi.log, hoc-code*-loi.log)" }
  }
}
if ($Funnel) {
  try { $r = Invoke-WebRequest "$DiaChiFunnel/dang-nhap.html" -UseBasicParsing -TimeoutSec 30; Write-Host "Web qua Funnel (Internet): HTTP $($r.StatusCode)" }
  catch { Write-Warning "Chưa vào được qua Funnel: $_  (đợi 1-2 phút rồi thử lại $DiaChiFunnel)" }
}

Write-Host ""
Write-Host "Kiểm tra hộp cách ly Docker (đọc trộm file, mạng, fork bomb, ngốn RAM phải bị chặn):"
Write-Host "  cd $HocCode; `$env:CAN_DOCKER='1'; dotnet test --filter HopDocker"
Write-Host ""
Write-Host "✅ Xong. Địa chỉ cho học sinh: $DiaChi" -ForegroundColor Green
if ($Cloudflare -and $CoDeepCode) { Write-Host "   Học sinh DeepCode: https://deepcode.$TenMien" -ForegroundColor Green }
if ($Cloudflare -and $Funnel) { Write-Host "   Địa chỉ dự phòng (Funnel, chậm hơn): $DiaChiFunnel" }
if ($Funnel -or $Cloudflare) { Write-Host "   Học sinh mở bằng trình duyệt bất kỳ, đăng nhập bằng tài khoản QLĐT. Web mở cho cả Internet: đặt mật khẩu khó đoán." }
else { Write-Host "   Nhớ Share máy này cho học sinh trong login.tailscale.com/admin/machines." }
Write-Host "   Để máy không ngủ khi cắm sạc: Settings > System > Power > Screen and sleep > When plugged in: Never."
