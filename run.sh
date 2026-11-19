#!/usr/bin/env bash
# Cài (nếu thiếu) rồi bật QLĐT + web học code trên macOS/Linux. Ctrl+C để tắt tất cả.
#   ./run.sh                          # CodeDream
#   ./run.sh --thuong-hieu deepcode   # DeepCode
#   ./run.sh --goi <file.tar.gz>      # lần đầu trên máy mới: khôi phục dữ liệu từ máy cũ
exec python3 "$(dirname "$0")/scripts/codedream.py" chay "$@"
