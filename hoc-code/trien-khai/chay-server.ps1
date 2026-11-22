<#
  Bật QLĐT (cổng 8080) và web học code (cổng 3100) chạy nền trên Windows; có dữ liệu DeepCode (qldt .env.deepcode +
  api-keys.deepcode.json) thì bật cả QLĐT DeepCode (4080) và web học code DeepCode (4100). Tác vụ "CodeDream server"
  (do cai-dat-windows.ps1 tạo) tự chạy script này khi đăng nhập Windows. Chạy tay để khởi động lại:
    powershell -ExecutionPolicy Bypass -File C:\codedream\CodeDream\hoc-code\trien-khai\chay-server.ps1
  Thêm -Funnel để web nhận học sinh qua Tailscale Funnel (cai-dat-windows.ps1 -Funnel tự thêm vào tác vụ).
  Thêm -Cloudflare để bật cả Cloudflare Tunnel (cấu hình %USERPROFILE%\.cloudflared\config.yml do cai-dat-windows.ps1 -Cloudflare tạo).
  Log: hoc-code\trien-khai\log\*.log
#>
param([string]$Qldt = "", [switch]$Funnel, [switch]$Cloudflare)
$ErrorActionPreference = "Continue"
$HocCode = Split-Path -Parent $PSScriptRoot
# Repo CodeDream: hoc-code\ và qldt\ nằm cạnh nhau trong cùng thư mục gốc.
if (-not $Qldt) { $Qldt = Join-Path (Split-Path -Parent $HocCode) "qldt" }
$App = Join-Path $HocCode "src\CodeDream.HocCode"
$Api = Join-Path $Qldt "src\CodeDream.Api"
$Docker = "C:\Program Files\Docker\Docker\resources\bin\docker.exe"
$Log = Join-Path $PSScriptRoot "log"
New-Item -ItemType Directory -Force $Log | Out-Null

# Docker Desktop phải chạy để chấm bài (không có thì web vẫn chạy nhưng học sinh không chạy/nộp được).
& $Docker info *> $null
if ($LASTEXITCODE -ne 0) {
  Start-Process "C:\Program Files\Docker\Docker\Docker Desktop.exe"
  for ($i = 0; $i -lt 36; $i++) { Start-Sleep 5; & $Docker info *> $null; if ($LASTEXITCODE -eq 0) { break } }
}

# Dừng bản đang chạy (nếu có) trên các cổng của CodeDream và DeepCode.
foreach ($cong in 8080, 3100, 4080, 4100) {
  Get-NetTCPConnection -LocalPort $cong -State Listen -ErrorAction SilentlyContinue |
    ForEach-Object { Stop-Process -Id $_.OwningProcess -Force -ErrorAction SilentlyContinue }
}
Start-Sleep 2

# QLĐT nhận khoá tích hợp từ api-keys.json của web học code.
try { $env:TICH_HOP_HOC_CODE_KEY = (Get-Content (Join-Path $App "api-keys.json") -Raw | ConvertFrom-Json).Qldt.KhoaTichHop } catch { }

function Bat($thuMuc, $dll, $ten, $thamSo = "") {
  Start-Process "dotnet" -ArgumentList "`"$(Join-Path $thuMuc $dll)`" $thamSo" -WorkingDirectory $thuMuc -WindowStyle Hidden `
    -RedirectStandardOutput (Join-Path $Log "$ten.log") -RedirectStandardError (Join-Path $Log "$ten-loi.log")
}
Bat $Api "bin\Release\net10.0\CodeDream.Api.dll" "qldt"
Start-Sleep 5
# Không có -Funnel thì web tự chặn yêu cầu qua Funnel (appsettings.json: TruyCap:ChoFunnel = false).
$env:TruyCap__ChoFunnel = if ($Funnel) { "true" } else { "false" }
$env:TruyCap__ChoCloudflare = if ($Cloudflare) { "true" } else { "false" }
Bat $App "bin\Release\net10.0\CodeDream.HocCode.dll" "hoc-code"
Write-Host "Đã bật QLĐT (8080) và web học code (3100). Log: $Log"

# DeepCode: QLĐT đọc .env.deepcode (ENV_FILE), web học code chạy với --environment DeepCode (appsettings.DeepCode.json).
# Biến môi trường thật được QLĐT ưu tiên hơn file .env, nên đổi khoá tích hợp sang khoá DeepCode trước khi bật.
$KeyDc = Join-Path $App "api-keys.deepcode.json"
if ((Test-Path (Join-Path $Api ".env.deepcode")) -and (Test-Path $KeyDc)) {
  try { $env:TICH_HOP_HOC_CODE_KEY = (Get-Content $KeyDc -Raw | ConvertFrom-Json).Qldt.KhoaTichHop } catch { Remove-Item Env:TICH_HOP_HOC_CODE_KEY -ErrorAction SilentlyContinue }
  $env:ENV_FILE = ".env.deepcode"
  Bat $Api "bin\Release\net10.0\CodeDream.Api.dll" "qldt-deepcode"
  Remove-Item Env:ENV_FILE
  Start-Sleep 5
  $env:TruyCap__ChoFunnel = "false"   # Funnel chỉ dùng cho web CodeDream (cổng 3100)
  Bat $App "bin\Release\net10.0\CodeDream.HocCode.dll" "hoc-code-deepcode" "--environment DeepCode"
  Write-Host "Đã bật QLĐT DeepCode (4080) và web học code DeepCode (4100)."
}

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
