#!/usr/bin/env bash
# Build lại CSS giao diện từ các class Tailwind trong file .razor.
# Chạy khi thêm class Tailwind mới. Cần Node.js (npx tự tải @tailwindcss/cli).
set -euo pipefail
cd "$(dirname "$0")/../src/CodeDream.Ui"
npx --yes @tailwindcss/cli@4 -i Styles/app.css -o wwwroot/app.css --minify
