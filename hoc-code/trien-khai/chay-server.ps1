<#
  Bật QLĐT (cổng 8080) và web học code (cổng 3100) chạy nền trên Windows. Tác vụ "CodeDream server"
  (do cai-dat-windows.ps1 tạo) tự chạy script này khi đăng nhập Windows. Chạy tay để khởi động lại:
    powershell -ExecutionPolicy Bypass -File C:\codedream\CodeDream\hoc-code\trien-khai\chay-server.ps1
  Log: hoc-code\trien-khai\log\*.log
#>
param([string]$Qldt = "")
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

# Dừng bản đang chạy (nếu có) trên hai cổng.
foreach ($cong in 8080, 3100) {
  Get-NetTCPConnection -LocalPort $cong -State Listen -ErrorAction SilentlyContinue |
    ForEach-Object { Stop-Process -Id $_.OwningProcess -Force -ErrorAction SilentlyContinue }
}
Start-Sleep 2

# QLĐT nhận khoá tích hợp từ api-keys.json của web học code.
try { $env:TICH_HOP_HOC_CODE_KEY = (Get-Content (Join-Path $App "api-keys.json") -Raw | ConvertFrom-Json).Qldt.KhoaTichHop } catch { }

function Bat($thuMuc, $dll, $ten) {
  Start-Process "dotnet" -ArgumentList "`"$(Join-Path $thuMuc $dll)`"" -WorkingDirectory $thuMuc -WindowStyle Hidden `
    -RedirectStandardOutput (Join-Path $Log "$ten.log") -RedirectStandardError (Join-Path $Log "$ten-loi.log")
}
Bat $Api "bin\Release\net10.0\CodeDream.Api.dll" "qldt"
Start-Sleep 5
Bat $App "bin\Release\net10.0\CodeDream.HocCode.dll" "hoc-code"
Write-Host "Đã bật QLĐT (8080) và web học code (3100). Log: $Log"
