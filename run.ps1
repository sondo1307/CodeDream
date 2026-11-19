<#
  Cài (nếu thiếu) rồi bật QLĐT + web học code trên Windows. Ctrl+C để tắt tất cả.
    .\run.ps1                          # CodeDream
    .\run.ps1 --thuong-hieu deepcode   # DeepCode
    .\run.ps1 --goi <file.tar.gz>      # lần đầu trên máy mới: khôi phục dữ liệu từ máy cũ
  PowerShell chặn script lạ thì chạy: powershell -ExecutionPolicy Bypass -File .\run.ps1
#>
$script = Join-Path $PSScriptRoot "scripts\codedream.py"
if (Get-Command py -ErrorAction SilentlyContinue) {
  & py -3 $script chay @args
} elseif ((Get-Command python -ErrorAction SilentlyContinue) -and (& python --version 2>$null)) {
  & python $script chay @args
} else {
  Write-Host "Chưa có Python 3. Cài: winget install Python.Python.3.12  (rồi mở cửa sổ PowerShell mới)"
  exit 1
}
exit $LASTEXITCODE
