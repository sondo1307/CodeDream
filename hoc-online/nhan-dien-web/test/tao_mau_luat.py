"""Sinh bộ ca thử cho bản JS của luật (src/CodeDream.HocOnline/wwwroot/nhan-dien/quyet-dinh.mjs) từ hàm Python gốc `phan_loai.quyet_dinh` → test/mau-luat.json.

Chạy (cwd = hoc-online/nhan-dien, không cần mô hình):
    .venv/bin/python -I ../nhan-dien-web/test/tao_mau_luat.py
Ca thử ngẫu nhiên (hạt cố định) trộn từ khoá chơi / học / chữ giao diện / từ mã / chữ có dấu / dòng bị dính chữ, cộng các ca biên.
"""
import json
import os
import random
import sys

DIR = os.path.dirname(os.path.abspath(__file__))
NHAN_DIEN = os.path.join(DIR, '..', '..', 'nhan-dien')
sys.path.insert(0, NHAN_DIEN)
import phan_loai  # noqa: E402


def main():
    ch = phan_loai.doc_cau_hinh()  # wwwroot/nhan-dien/cau-hinh.json
    r = random.Random(20261125)
    kho = []
    for ds in ch['tuKhoa'].values():
        kho += ds
    for ds in ch['giaoDien'].values():
        kho += ds
    co_dau = ['Đề bài', 'Bài nộp', 'Liên Quân Mobile', 'Đang hoạt động', 'Nhập tin nhắn...', 'Giơ tay', 'Rời lớp', 'Đoạn chat',
              'Lượt xem', 'Bài viết liên quan', 'khoá học STEAM', 'Python threads', '12 ms', 'Team đỏ', 'Hỏi Robo', 'CodeDream',
              'Visual Studio Code', 'Gửi cả lớp', 'Mong đợi', 'Đầu vào', 'GARENA', 'You Tube', 'YouTube']
    ma = ['def tinh(a, b):', 'import math', 'return a + b', 'class A:', 'print(x)', '#include <iostream>', 'int main() {',
          'cout << x;', 'const x = 1;', 'let y = 2', 'console.log(y)', 'elif x:', 'public static void main', 'printf("%d")',
          'definition', 'imports', '中文def中文', 'é def ç']
    rac = ['Trang chủ', 'Xin chào', 'Bài 7', '14:32', 'Tìm kiếm', 'Cài đặt', 'abc', 'Thông báo', 'Hôm nay']
    ca = []
    for i in range(600):
        nhan = ch['nhan']
        w = [r.random() ** r.choice([1, 3, 8]) for _ in nhan]
        if r.random() < 0.15:
            w[r.randrange(len(w))] += r.choice([0.5, 2, 10])
        s = sum(w)
        xs = {k: v / s for k, v in zip(nhan, w)}
        so_dong = r.choice([0, 0, 1, 2, 3, 5, 8, 12])
        dong = []
        for _ in range(so_dong):
            loai = r.random()
            if loai < 0.3:
                dong.append(r.choice(kho) if r.random() < 0.5 else r.choice(kho).upper())
            elif loai < 0.5:
                dong.append(r.choice(co_dau))
            elif loai < 0.75:
                dong.append(' '.join(r.choice(ma) for _ in range(r.randint(1, 4))))
            else:
                dong.append(' '.join(r.choice(rac) for _ in range(r.randint(1, 3))) + ' ' + (r.choice(kho) if r.random() < 0.2 else ''))
        chu = None if (so_dong == 0 and r.random() < 0.5) else dong
        ca.append({'xs': xs, 'chu': chu, 'ky_vong': phan_loai.quyet_dinh(xs, chu, ch)})
    with open(os.path.join(DIR, 'mau-luat.json'), 'w', encoding='utf-8') as f:
        json.dump(ca, f, ensure_ascii=False)
    print(f'{len(ca)} ca → test/mau-luat.json')


if __name__ == '__main__':
    main()
