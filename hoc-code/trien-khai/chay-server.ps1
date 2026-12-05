<#
  Bật MỘT thương hiệu chạy nền trên Windows (thương hiệu kia bị tắt):
    codedream: web QLĐT 3000, API QLĐT 8080, web học code 3100 (codedream.hoccode.uk)
    deepcode:  web QLĐT 4000, API QLĐT 4080, web học code 4100 (deepcode.hoccode.uk; cần qldt .env.deepcode + api-keys.deepcode.json)
  Chọn bằng -ThuongHieu codedream|deepcode. Lựa chọn được ghi vào trien-khai\thuong-hieu.txt; lần chạy sau không có
  -ThuongHieu (như tác vụ "CodeDream server" khi đăng nhập Windows) bật lại đúng thương hiệu đó. Mặc định codedream.
  Đổi thương hiệu (chạy thường, không cần admin):
    powershell -ExecutionPolicy Bypass -File C:\codedream\CodeDream\hoc-code\trien-khai\chay-server.ps1 -ThuongHieu deepcode -Cloudflare
  Thêm -Funnel để web CodeDream nhận học sinh qua Tailscale Funnel (cai-dat-windows.ps1 -Funnel tự thêm vào tác vụ).
  Thêm -Cloudflare để bật cả Cloudflare Tunnel (cấu hình %USERPROFILE%\.cloudflared\config.yml do cai-dat-windows.ps1 -Cloudflare tạo).
  Log: hoc-code\trien-khai\log\*.log
#>
param([string]$Qldt = "", [switch]$Funnel, [switch]$Cloudflare, [ValidateSet("", "codedream", "deepcode")][string]$ThuongHieu = "")
$ErrorActionPreference = "Continue"
$HocCode = Split-Path -Parent $PSScriptRoot
# Repo CodeDream: hoc-code\ và qldt\ nằm cạnh nhau trong cùng thư mục gốc.
if (-not $Qldt) { $Qldt = Join-Path (Split-Path -Parent $HocCode) "qldt" }
$App = Join-Path $HocCode "src\CodeDream.HocCode"
$Api = Join-Path $Qldt "src\CodeDream.Api"
$Web = Join-Path $Qldt "src\CodeDream.Web"
$Docker = "C:\Program Files\Docker\Docker\resources\bin\docker.exe"
$Log = Join-Path $PSScriptRoot "log"
New-Item -ItemType Directory -Force $Log | Out-Null

# Thương hiệu: tham số -ThuongHieu (ghi lại), không có thì đọc lựa chọn lần trước, mặc định codedream.
$FileThuongHieu = Join-Path $PSScriptRoot "thuong-hieu.txt"
if ($ThuongHieu) { [IO.File]::WriteAllText($FileThuongHieu, $ThuongHieu) }
elseif (Test-Path $FileThuongHieu) { $ThuongHieu = (Get-Content $FileThuongHieu -Raw).Trim().ToLower() }
if ($ThuongHieu -notin "codedream", "deepcode") { $ThuongHieu = "codedream" }
$KeyDc = Join-Path $App "api-keys.deepcode.json"
if ($ThuongHieu -eq "deepcode" -and -not ((Test-Path (Join-Path $Api ".env.deepcode")) -and (Test-Path $KeyDc))) {
  Write-Warning "Chưa có dữ liệu DeepCode (qldt .env.deepcode, api-keys.deepcode.json): không bật được DeepCode."; exit 1
}

# Docker Desktop phải chạy để chấm bài (không có thì web vẫn chạy nhưng học sinh không chạy/nộp được).
& $Docker info *> $null
if ($LASTEXITCODE -ne 0) {
  Start-Process "C:\Program Files\Docker\Docker\Docker Desktop.exe"
  for ($i = 0; $i -lt 36; $i++) { Start-Sleep 5; & $Docker info *> $null; if ($LASTEXITCODE -eq 0) { break } }
}

# Dừng bản đang chạy (nếu có) trên mọi cổng của cả hai thương hiệu: web QLĐT, API QLĐT, web học code.
foreach ($cong in 3000, 8080, 3100, 3300, 4000, 4080, 4100, 4300) {
  Get-NetTCPConnection -LocalPort $cong -State Listen -ErrorAction SilentlyContinue |
    ForEach-Object { Stop-Process -Id $_.OwningProcess -Force -ErrorAction SilentlyContinue }
}
Start-Sleep 2

function Bat($thuMuc, $dll, $ten, $thamSo = "") {
  Start-Process "dotnet" -ArgumentList "`"$(Join-Path $thuMuc $dll)`" $thamSo" -WorkingDirectory $thuMuc -WindowStyle Hidden `
    -RedirectStandardOutput (Join-Path $Log "$ten.log") -RedirectStandardError (Join-Path $Log "$ten-loi.log")
}

if ($ThuongHieu -eq "deepcode") {
  # QLĐT đọc .env.deepcode (ENV_FILE), web học code chạy với --environment DeepCode (appsettings.DeepCode.json).
  # Biến môi trường thật được QLĐT ưu tiên hơn file .env, nên dùng khoá tích hợp của DeepCode.
  $KeyHoc = $KeyDc; $FileEnv = ".env.deepcode"; $ThamSoHoc = "--environment DeepCode"; $Hau = "-deepcode"
  $CongWeb = 4000; $CongApi = 4080; $CongHoc = 4100; $MoiTruongWeb = "DeepCode"
  $ChoFunnel = $false   # Funnel chỉ trỏ vào cổng 3100 (CodeDream)
} else {
  $KeyHoc = Join-Path $App "api-keys.json"; $FileEnv = ".env"; $ThamSoHoc = ""; $Hau = ""
  $CongWeb = 3000; $CongApi = 8080; $CongHoc = 3100; $MoiTruongWeb = "Development"
  $ChoFunnel = [bool]$Funnel
}

try { $env:TICH_HOP_HOC_CODE_KEY = (Get-Content $KeyHoc -Raw | ConvertFrom-Json).Qldt.KhoaTichHop } catch { Remove-Item Env:TICH_HOP_HOC_CODE_KEY -ErrorAction SilentlyContinue }
$env:ENV_FILE = $FileEnv
Bat $Api "bin\Release\net10.0\CodeDream.Api.dll" "qldt$Hau"
Remove-Item Env:ENV_FILE
Start-Sleep 5
# Không cho Funnel thì web tự chặn yêu cầu qua Funnel (appsettings.json: TruyCap:ChoFunnel = false).
$env:TruyCap__ChoFunnel = if ($ChoFunnel) { "true" } else { "false" }
$env:TruyCap__ChoCloudflare = if ($Cloudflare) { "true" } else { "false" }
Bat $App "bin\Release\net10.0\CodeDream.HocCode.dll" "hoc-code$Hau" $ThamSoHoc
# Web QLĐT (Blazor) chạy như run.sh: máy chủ dev gửi môi trường qua header Blazor-Environment -> wwwroot/appsettings.<môi trường>.json.
# Đã build Release thì chạy luôn bản đó (--no-build, bật trong vài giây như các web khác); chưa có thì dotnet run tự build (chậm 2-3 phút).
$env:ASPNETCORE_ENVIRONMENT = $MoiTruongWeb
$ChayWeb = if (Test-Path (Join-Path $Web "bin\Release\net10.0\CodeDream.Web.dll")) { "run -c Release --no-build" } else { "run" }
Start-Process "dotnet" -ArgumentList "$ChayWeb --project `"$Web`" --no-launch-profile -- --urls http://localhost:$CongWeb" -WorkingDirectory $Web -WindowStyle Hidden `
  -RedirectStandardOutput (Join-Path $Log "qldt-web$Hau.log") -RedirectStandardError (Join-Path $Log "qldt-web$Hau-loi.log")
Remove-Item Env:ASPNETCORE_ENVIRONMENT
Write-Host "Đã bật $ThuongHieu`: web QLĐT $CongWeb, API QLĐT $CongApi, web học code $CongHoc. Log: $Log"

# Lớp học online (CodeDream 3300, DeepCode 4300): chỉ bật khi máy đã có bi-mat.json (khoá QLĐT + LiveKit) và đã build Release.
# LiveKit chạy trên VPS; máy này giữ đường hầm SSH (docker compose -p hoc-online-vps -f hoc-online\livekit\compose.vps.yaml up -d).
$Online = Join-Path (Split-Path -Parent $HocCode) "hoc-online\src\CodeDream.HocOnline"
$BiMat = Join-Path $Online $(if ($ThuongHieu -eq "deepcode") { "bi-mat.DeepCode.json" } else { "bi-mat.json" })
$DllOnline = "bin\Release\net10.0\CodeDream.HocOnline.dll"
if ((Test-Path $BiMat) -and (Test-Path (Join-Path $Online $DllOnline))) {
  Bat $Online $DllOnline "hoc-online$Hau" $(if ($ThuongHieu -eq "deepcode") { "--environment DeepCode" } else { "" })
  Write-Host "Đã bật lớp học online ($(if ($ThuongHieu -eq 'deepcode') { 4300 } else { 3300 }))."
} else { Write-Host "Chưa bật lớp học online: thiếu $BiMat hoặc chưa build Release." }

# Cloudflare Tunnel: tên miền của trung tâm -> web học code (CodeDream 3100, DeepCode 4100). Tắt bản cũ rồi bật lại.
if ($Cloudflare) {
  $Cf = (Get-Command cloudflared -ErrorAction SilentlyContinue).Source
  if (-not $Cf) { $Cf = @("C:\Program Files (x86)\cloudflared\cloudflared.exe", "C:\Program Files\cloudflared\cloudflared.exe") | Where-Object { Test-Path $_ } | Select-Object -First 1 }
  if (-not $Cf) { Write-Warning "Không thấy cloudflared. Chạy cai-dat-windows.ps1 -Cloudflare."; exit 1 }
  Get-Process cloudflared -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
  $CauHinh = Join-Path $env:USERPROFILE ".cloudflared\config.yml"
  Start-Process $Cf -ArgumentList "tunnel --no-autoupdate --config `"$CauHinh`" run" -WindowStyle Hidden `
    -RedirectStandardOutput (Join-Path $Log "cloudflared.log") -RedirectStandardError (Join-Path $Log "cloudflared-loi.log")
  Write-Host "Đã bật Cloudflare Tunnel ($CauHinh)."
}
