#Requires -RunAsAdministrator
<#
  Cài máy chủ web học code + QLĐT trên Windows 10/11.
  Web và QLĐT chạy thẳng trên Windows (.NET 10); code học sinh chạy trong Docker Desktop (image chấm bài).

  Chuẩn bị: clone hai repo cạnh nhau, ví dụ
    C:\codedream\CodeDream-HocCode       (nhánh them-667-bai-tien-do-giao-dien)
    C:\codedream\Kinh-Doanh-CodeDream    (nhánh chuyen-sang-dotnet)
  Mở PowerShell bằng "Run as administrator" rồi chạy:
    Set-ExecutionPolicy -Scope Process Bypass
    C:\codedream\CodeDream-HocCode\trien-khai\cai-dat-windows.ps1 -Goi C:\duong-dan\codedream-chuyen-may-XXXX.tar.gz
  Chạy lại được nhiều lần (bước nào xong thì bỏ qua). Chỉ thêm -Goi ở lần đầu: lần sau sẽ ghi đè dữ liệu.
#>
param(
  [string]$Goi = "",
  [string]$Qldt = ""
)
# "Continue": Windows PowerShell 5.1 coi dòng stderr của lệnh ngoài là lỗi; script tự kiểm tra $LASTEXITCODE.
$ErrorActionPreference = "Continue"
$HocCode = Split-Path -Parent $PSScriptRoot
if (-not $Qldt) { $Qldt = Join-Path (Split-Path -Parent $HocCode) "Kinh-Doanh-CodeDream" }
$App = Join-Path $HocCode "src\CodeDream.HocCode"
$Api = Join-Path $Qldt "src\CodeDream.Api"
$Docker = "C:\Program Files\Docker\Docker\resources\bin\docker.exe"
$DockerApp = "C:\Program Files\Docker\Docker\Docker Desktop.exe"
$Psql = "C:\Program Files\PostgreSQL\16\bin\psql.exe"
$Tailscale = "C:\Program Files\Tailscale\tailscale.exe"

function Buoc($t) { Write-Host "`n=== $t ===" -ForegroundColor Cyan }
function LamMoiPath { $env:Path = [Environment]::GetEnvironmentVariable("Path", "Machine") + ";" + [Environment]::GetEnvironmentVariable("Path", "User") }
function CaiWinget($id, $them = @()) {
  winget list --id $id -e --accept-source-agreements *> $null
  if ($LASTEXITCODE -eq 0) { Write-Host "✓ $id đã có"; return }
  Write-Host "→ Cài $id"
  winget install --id $id -e --silent --accept-package-agreements --accept-source-agreements @them
  if ($LASTEXITCODE -ne 0) { throw "Cài $id lỗi (mã $LASTEXITCODE)." }
}

if (-not (Test-Path $Api)) { throw "Không thấy repo QLĐT ở $Qldt (dùng -Qldt <thư mục>)." }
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
$TenDb = if ($EnvCu["DB_NAME"]) { $EnvCu["DB_NAME"] } else { "codedream_qldt" }
$NguoiDb = if ($EnvCu["DB_USER"]) { $EnvCu["DB_USER"] } else { "postgres" }

Buoc "2. Cài phần mềm (winget)"
CaiWinget "Git.Git"
CaiWinget "Microsoft.DotNet.SDK.10"
CaiWinget "Docker.DockerDesktop"
CaiWinget "Tailscale.Tailscale"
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

Buoc "4. Khôi phục dữ liệu và cơ sở dữ liệu QLĐT"
if ($Tam) {
  Copy-Item (Join-Path $Tam "goi\hoc-code\api-keys.json") (Join-Path $App "api-keys.json") -Force
  $DuLieu = Join-Path $Tam "goi\hoc-code\du-lieu"
  if (Test-Path $DuLieu) { Remove-Item (Join-Path $App "du-lieu") -Recurse -Force -ErrorAction SilentlyContinue; Copy-Item $DuLieu (Join-Path $App "du-lieu") -Recurse }
  # .env của QLĐT: máy chủ cơ sở dữ liệu là chính máy này, mật khẩu theo PostgreSQL vừa cài.
  # Ghi UTF-8 không BOM (QLĐT đọc .env từng dòng; BOM làm hỏng tên biến đầu tiên).
  [IO.File]::WriteAllLines($EnvHienTai, [string[]]((Get-Content (Join-Path $Tam "goi\qldt\.env")) `
    -replace '^DB_HOST=.*', 'DB_HOST=localhost' -replace '^DB_PASSWORD=.*', "DB_PASSWORD=$MatKhauDb"))
  $env:PGPASSWORD = $MatKhauDb
  if ($NguoiDb -ne "postgres") { & $Psql -h localhost -U postgres -q -c "DO `$`$BEGIN IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname='$NguoiDb') THEN CREATE ROLE `"$NguoiDb`" LOGIN PASSWORD '$MatKhauDb'; END IF; END`$`$;" }
  & $Psql -h localhost -U postgres -q -c "DROP DATABASE IF EXISTS `"$TenDb`";"
  & $Psql -h localhost -U postgres -q -c "CREATE DATABASE `"$TenDb`" OWNER `"$NguoiDb`";"
  # Bản sao lưu có thể từ pg_dump mới hơn: vài lệnh SET không có ở bản cũ sẽ báo lỗi, bỏ qua được.
  & $Psql -h localhost -U postgres -q -d $TenDb -f (Join-Path $Tam "goi\qldt\codedream_qldt.sql") 2>&1 | Where-Object { "$_" -notmatch "transaction_timeout" }
  Remove-Item $Tam -Recurse -Force
} else {
  if (-not (Test-Path (Join-Path $App "api-keys.json"))) { Write-Warning "Chưa có api-keys.json: Robo chạy chế độ thử. Chạy lại với -Goi." }
  if (-not (Test-Path $EnvHienTai)) {
    [IO.File]::WriteAllLines($EnvHienTai, [string[]]((Get-Content (Join-Path $Api ".env.example")) -replace '^DB_PASSWORD=.*', "DB_PASSWORD=$MatKhauDb"))
    Write-Warning "Đã tạo $EnvHienTai từ mẫu: sửa JWT_SECRET và ADMIN_PASSWORD."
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
New-NetFirewallRule -DisplayName "CodeDream chan PostgreSQL tu ngoai" -Direction Inbound -Protocol TCP -LocalPort 5432 -Action Block | Out-Null

Buoc "7. Tự bật server khi đăng nhập Windows"
$Chay = Join-Path $PSScriptRoot "chay-server.ps1"
$HanhDong = New-ScheduledTaskAction -Execute "powershell.exe" -Argument "-NoProfile -WindowStyle Hidden -ExecutionPolicy Bypass -File `"$Chay`" -Qldt `"$Qldt`""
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

Buoc "9. Bật server và kiểm tra"
# Bật qua tác vụ (quyền thường, như khi đăng nhập), không bật thẳng trong cửa sổ admin:
# server chạy quyền admin thì sau này chay-server.ps1 chạy thường không tắt được để khởi động lại.
foreach ($cong in 8080, 3100) {
  Get-NetTCPConnection -LocalPort $cong -State Listen -ErrorAction SilentlyContinue |
    ForEach-Object { Stop-Process -Id $_.OwningProcess -Force -ErrorAction SilentlyContinue }
}
Start-ScheduledTask -TaskName "CodeDream server"
Start-Sleep 20
try { $r = Invoke-WebRequest "http://${IpTs}:3100/dang-nhap.html" -UseBasicParsing -TimeoutSec 15; Write-Host "Web qua Tailscale: HTTP $($r.StatusCode)" }
catch { Write-Warning "Chưa vào được web qua Tailscale: $_  (xem log trong $HocCode\trien-khai\log)" }

Write-Host ""
Write-Host "Kiểm tra hộp cách ly Docker (đọc trộm file, mạng, fork bomb, ngốn RAM phải bị chặn):"
Write-Host "  cd $HocCode; `$env:CAN_DOCKER='1'; dotnet test --filter HopDocker"
Write-Host ""
Write-Host "✅ Xong. Địa chỉ cho học sinh: http://${IpTs}:3100" -ForegroundColor Green
Write-Host "   Nhớ Share máy này cho học sinh trong login.tailscale.com/admin/machines."
Write-Host "   Để máy không ngủ khi cắm sạc: Settings > System > Power > Screen and sleep > When plugged in: Never."
