#!/usr/bin/env bash
# Quản lý PostgreSQL portable cho dự án Code Dream QLĐT.
# Dùng: ./scripts/db.sh {start|stop|status}
# (Database 'codedream_qldt' được backend tự tạo khi khởi động.)
set -euo pipefail

PGBIN="$HOME/.codedream-pg/pgsql/bin"
PGDATA="$HOME/.codedream-pg/data"
PGLOG="$HOME/.codedream-pg/server.log"
PGPORT="${DB_PORT:-5432}"

if [ ! -x "$PGBIN/pg_ctl" ]; then
  echo "❌ Chưa cài PostgreSQL portable tại $PGBIN" >&2
  echo "   Xem hướng dẫn trong backend/README.md mục 'Cài lại PostgreSQL portable'." >&2
  exit 1
fi

case "${1:-}" in
  start)
    if "$PGBIN/pg_ctl" -D "$PGDATA" status >/dev/null 2>&1; then
      echo "ℹ️  PostgreSQL đang chạy sẵn tại localhost:$PGPORT."
    else
      "$PGBIN/pg_ctl" -D "$PGDATA" -l "$PGLOG" -o "-p $PGPORT" start
      echo "✅ PostgreSQL đã khởi động tại localhost:$PGPORT."
    fi
    ;;
  stop)
    "$PGBIN/pg_ctl" -D "$PGDATA" stop
    ;;
  status)
    "$PGBIN/pg_ctl" -D "$PGDATA" status || true
    ;;
  *)
    echo "Dùng: $0 {start|stop|status}"
    exit 1
    ;;
esac
