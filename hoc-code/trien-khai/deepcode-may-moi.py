#!/usr/bin/env python3
"""Lối vào cũ để cài DeepCode trên máy mới. Giờ chỉ gọi lệnh chung của repo CodeDream.

Trước đây DeepCode nằm ở nhánh `deepcode` (hai worktree DeepCode-HocCode/ và DeepCode-QLDT/).
Nay cả hai thương hiệu ở cùng một repo, khác nhau bằng cấu hình, nên script này chỉ chuyển sang:

    python3 scripts/codedream.py cai  --thuong-hieu deepcode     # kiểm tra máy + tạo file cấu hình
    python3 scripts/codedream.py chay --thuong-hieu deepcode     # ... rồi bật cả 3 server (Ctrl+C để tắt)

Chạy (trong thư mục repo, Windows dùng `py` hoặc `python` thay cho `python3`):
    python3 hoc-code/trien-khai/deepcode-may-moi.py            # = cai  --thuong-hieu deepcode
    python3 hoc-code/trien-khai/deepcode-may-moi.py --chay     # = chay --thuong-hieu deepcode
    python3 hoc-code/trien-khai/deepcode-may-moi.py --goi <file.tgz>   # khôi phục gói của dong-goi-tu-mac.sh

Các tham số cũ (--qldt, --db-port, --db-password, --admin-password, --khong-hoi) không còn dùng:
cổng, CSDL và mật khẩu nằm trong qldt/src/CodeDream.Api/.env.deepcode (tạo tự động từ .env.deepcode.example).
"""
import argparse, os, subprocess, sys

GOC = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
LENH_CHUNG = os.path.join(GOC, 'scripts', 'codedream.py')


def main():
    ap = argparse.ArgumentParser(description='Cài DeepCode (QLĐT 4080/4000 + học code 4100): gọi scripts/codedream.py.')
    ap.add_argument('--chay', action='store_true', help='cài xong thì bật cả 3 server')
    ap.add_argument('--goi', help='gói .tar.gz/.tgz tạo bởi hoc-code/trien-khai/dong-goi-tu-mac.sh')
    # Tham số cũ: nhận để lệnh cũ không báo lỗi, nhưng bỏ qua.
    for cu in ('--qldt', '--db-port', '--db-password', '--admin-password'):
        ap.add_argument(cu, help=argparse.SUPPRESS)
    ap.add_argument('--khong-hoi', action='store_true', help=argparse.SUPPRESS)
    a = ap.parse_args()

    bo_qua = [t for t, v in (('--qldt', a.qldt), ('--db-port', a.db_port), ('--db-password', a.db_password),
                             ('--admin-password', a.admin_password), ('--khong-hoi', a.khong_hoi)) if v]
    if bo_qua:
        print(f'  ! Bỏ qua {", ".join(bo_qua)}: nay cấu hình nằm trong qldt/src/CodeDream.Api/.env.deepcode.')
    if not os.path.isfile(LENH_CHUNG):
        print(f'  ✗ Không thấy {LENH_CHUNG}. Script này phải nằm trong repo CodeDream (hoc-code/trien-khai/).')
        sys.exit(1)

    lenh = [sys.executable, LENH_CHUNG, 'chay' if a.chay else 'cai', '--thuong-hieu', 'deepcode']
    if a.goi:
        lenh += ['--goi', os.path.abspath(a.goi)]
    print('→ ' + ' '.join(['python3', os.path.join('scripts', 'codedream.py')] + lenh[2:]))
    try:
        sys.exit(subprocess.call(lenh, cwd=GOC))
    except KeyboardInterrupt:
        sys.exit(130)


if __name__ == '__main__':
    main()
