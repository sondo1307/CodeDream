"""Đánh giá bộ phân loại màn hình trên bộ mẫu danh-gia/mau/{nhan}/*.jpg (hoc-online/docs/thiet-ke.md mục 31).

Chạy (cwd = hoc-online/nhan-dien):
    .venv/bin/python -I danh-gia/danh_gia.py [--clip b32|b16] [--khong-ocr] [--cau-hinh cau-hinh.json] [--loi] [--khong-l0-lop]
Gọi phan_loai trực tiếp (không qua HTTP). In và ghi danh-gia/ket-qua/{thời điểm}.json: độ chính xác, precision / recall
từng nhãn, ma trận nhầm lẫn, trung vị / p95 độ trễ. "Báo oan" = nhãn chơi (game / video / mạng xã hội) với doTinCay ≥ 0,6
trên ảnh thật ra là học / khác — đây là số quan trọng nhất (thà bỏ sót còn hơn báo oan).
"""
import argparse
import glob
import json
import os
import sys
import time
from datetime import datetime

DIR = os.path.dirname(os.path.abspath(__file__))
GOC = os.path.dirname(DIR)
sys.path.insert(0, GOC)
import phan_loai  # noqa: E402

NGUONG_CHOI = 0.6  # NguongChoi của hoc-online (mục 29): ảnh chơi dưới ngưỡng này không tính vào cảnh báo


def phan_vi(a, q):
    a = sorted(a)
    if not a:
        return 0
    k = min(len(a) - 1, max(0, round(q * (len(a) - 1))))
    return a[k]


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--clip', choices=list(phan_loai.CLIP), default='b32')
    ap.add_argument('--khong-ocr', action='store_true')
    ap.add_argument('--cau-hinh', default=phan_loai.FILE_CAU_HINH)
    ap.add_argument('--mau', default=os.path.join(DIR, 'mau'))
    ap.add_argument('--mo-hinh', default=os.path.join(GOC, 'mo-hinh'))
    ap.add_argument('--luong', type=int, default=4)
    ap.add_argument('--loi', action='store_true', help='in mọi ảnh sai (mặc định chỉ in ảnh báo oan và mẫu bẫy)')
    ap.add_argument('--khong-ghi', action='store_true')
    ap.add_argument('--khong-l0-lop', action='store_true',
                    help='bỏ chữ giao diện trang lớp online (giaoDien.tai-lieu, rút ra từ bộ kiểm tra) để đo bộ kiểm tra khi không có luật này')
    a = ap.parse_args()

    ch = phan_loai.doc_cau_hinh(a.cau_hinh)
    if a.khong_l0_lop:
        ch.get('giaoDien', {}).pop('tai-lieu', None)
    NHAN, CHOI = ch['nhan'], set(ch['choi'])
    t0 = time.time()
    bo = phan_loai.BoPhanLoai(a.mo_hinh, ch, clip=a.clip, luong=a.luong, so_ocr=1, ocr=not a.khong_ocr)
    t_nap = time.time() - t0
    files = sorted(glob.glob(os.path.join(a.mau, '*', '*.jpg')))
    if not files:
        sys.exit('Chưa có mẫu: node danh-gia/tao-mau.mjs')
    ds = []
    bo.phan_loai(open(files[0], 'rb').read(), ocr=not a.khong_ocr)  # khởi động (lần đầu chậm hơn)
    for f in files:
        dung = os.path.basename(os.path.dirname(f))
        if dung not in NHAN:
            continue
        with open(f, 'rb') as fh:
            kq = bo.phan_loai(fh.read(), ocr=not a.khong_ocr)
        ds.append({'tep': os.path.relpath(f, a.mau), 'dung': dung, 'ai': kq['nhan'], 'doTinCay': kq['doTinCay'], 'luat': kq['luat'],
                   'clip': kq['clip'], 'tuKhoa': kq['ocr']['tuKhoa'], 'soTuMa': kq['ocr']['soTuMa'], 'doTre': kq['doTre'],
                   'bay': os.path.basename(f).startswith('bay-')})

    # Ma trận nhầm lẫn [đúng][ai]
    mt = {d: {p: 0 for p in NHAN} for d in NHAN}
    for r in ds:
        mt[r['dung']][r['ai']] += 1
    tung_nhan = {}
    for n in NHAN:
        tp = mt[n][n]
        du_doan = sum(mt[d][n] for d in NHAN)
        thuc = sum(mt[n].values())
        tung_nhan[n] = {'precision': round(tp / du_doan, 3) if du_doan else None, 'recall': round(tp / thuc, 3) if thuc else None,
                        'soMau': thuc, 'soDuDoan': du_doan}
    dung = sum(mt[n][n] for n in NHAN)
    # Mức "học / chơi / khác" (cái hoc-online thật sự dùng)
    nhom = lambda n: 'choi' if n in CHOI else ('khac' if n == 'khac' else 'hoc')  # noqa: E731
    dung_nhom = sum(1 for r in ds if nhom(r['dung']) == nhom(r['ai']))
    canh_bao = [r for r in ds if r['ai'] in CHOI and r['doTinCay'] >= NGUONG_CHOI]
    bao_oan = [r for r in canh_bao if r['dung'] not in CHOI]
    choi_that = [r for r in ds if r['dung'] in CHOI]
    bat_duoc = [r for r in choi_that if r['ai'] in CHOI and r['doTinCay'] >= NGUONG_CHOI]
    tre = {k: [r['doTre'][k] for r in ds] for k in ('clipMs', 'ocrMs', 'tongMs')}

    def tom_tat(nhom_ds):
        """Số tóm tắt cho một phần bộ mẫu (phát triển / kiểm tra)."""
        if not nhom_ds:
            return None
        cb = [r for r in nhom_ds if r['ai'] in CHOI and r['doTinCay'] >= NGUONG_CHOI]
        oan = [r for r in cb if r['dung'] not in CHOI]
        that = [r for r in nhom_ds if r['dung'] in CHOI]
        bat = [r for r in that if r['ai'] in CHOI and r['doTinCay'] >= NGUONG_CHOI]
        prec = {}
        for n in sorted(CHOI):
            du = [r for r in nhom_ds if r['ai'] == n and r['doTinCay'] >= NGUONG_CHOI]
            prec[n] = round(sum(r['dung'] == n for r in du) / len(du), 3) if du else None
        return {'soMau': len(nhom_ds), 'doChinhXac': round(sum(r['dung'] == r['ai'] for r in nhom_ds) / len(nhom_ds), 3),
                'doChinhXacNhom': round(sum(nhom(r['dung']) == nhom(r['ai']) for r in nhom_ds) / len(nhom_ds), 3),
                'precisionCanhBao': round(1 - len(oan) / len(cb), 3) if cb else None,
                'recallCanhBao': round(len(bat) / len(that), 3) if that else None, 'soCanhBao': len(cb), 'soBaoOan': len(oan),
                'precisionChoiTungNhan': prec}
    la_kt = lambda r: os.path.basename(r['tep']).startswith('kt-')  # noqa: E731
    ket_qua = {
        'luc': datetime.now().isoformat(timespec='seconds'), 'clip': phan_loai.ten_clip(a.clip), 'ocr': not a.khong_ocr,
        'cauHinh': os.path.relpath(a.cau_hinh, GOC), 'khongL0Lop': a.khong_l0_lop, 'soMau': len(ds), 'napGiay': round(t_nap, 2),
        'doChinhXac': round(dung / len(ds), 3), 'doChinhXacNhom': round(dung_nhom / len(ds), 3),
        'choi': {'precisionCanhBao': round(1 - len(bao_oan) / len(canh_bao), 3) if canh_bao else None,
                 'recallCanhBao': round(len(bat_duoc) / len(choi_that), 3) if choi_that else None,
                 'soCanhBao': len(canh_bao), 'soBaoOan': len(bao_oan)},
        'tungNhan': tung_nhan, 'maTran': mt,
        'boPhatTrien': tom_tat([r for r in ds if not la_kt(r)]), 'boKiemTra': tom_tat([r for r in ds if la_kt(r)]),
        'doTre': {k: {'trungVi': phan_vi(v, 0.5), 'p95': phan_vi(v, 0.95), 'toiDa': max(v)} for k, v in tre.items()},
        'mauBay': [{k: r[k] for k in ('tep', 'ai', 'luat', 'tuKhoa')} for r in ds if r['bay']],
        'chiTiet': ds,
    }

    print(f'\n== {ket_qua["clip"]}, OCR {"bật" if ket_qua["ocr"] else "tắt"}, {len(ds)} mẫu, nạp {t_nap:.1f} s')
    print(f'Độ chính xác 7 nhãn: {ket_qua["doChinhXac"]:.3f}   theo nhóm học/chơi/khác: {ket_qua["doChinhXacNhom"]:.3f}')
    c = ket_qua['choi']
    print(f'Cảnh báo chơi (nhãn chơi, tin ≥ {NGUONG_CHOI}): precision {c["precisionCanhBao"]}  recall {c["recallCanhBao"]}'
          f'  ({c["soCanhBao"]} ảnh, báo oan {c["soBaoOan"]})')
    for ten, k in (('Bộ phát triển (đã dùng để chỉnh)', 'boPhatTrien'), ('Bộ kiểm tra kt-* (chưa thấy lúc chỉnh)', 'boKiemTra')):
        t = ket_qua[k]
        if t:
            print(f'  {ten}: {t["soMau"]} mẫu, đúng 7 nhãn {t["doChinhXac"]:.3f}, nhóm {t["doChinhXacNhom"]:.3f}, cảnh báo chơi precision '
                  f'{t["precisionCanhBao"]} recall {t["recallCanhBao"]} ({t["soCanhBao"]} ảnh, báo oan {t["soBaoOan"]}), '
                  f'precision từng nhãn chơi {t["precisionChoiTungNhan"]}')
    print(f'\n{"nhãn":12s} {"prec":>6s} {"recall":>6s} {"mẫu":>4s} {"đoán":>4s}')
    for n in NHAN:
        t = tung_nhan[n]
        f = lambda x: '   -  ' if x is None else f'{x:6.3f}'  # noqa: E731
        print(f'{n:12s} {f(t["precision"])} {f(t["recall"])} {t["soMau"]:4d} {t["soDuDoan"]:4d}')
    print('\nMa trận nhầm lẫn (hàng = đúng, cột = AI):')
    viet = {'code': 'code', 'hoc-code': 'hocc', 'tai-lieu': 'tl', 'game': 'game', 'video': 'vid', 'mang-xa-hoi': 'mxh', 'khac': 'khac'}
    print(' ' * 12 + ''.join(f'{viet[n]:>6s}' for n in NHAN))
    for d in NHAN:
        print(f'{d:12s}' + ''.join(f'{mt[d][p]:6d}' for p in NHAN))
    print('\nĐộ trễ (ms): ' + ', '.join(f'{k} trung vị {v["trungVi"]} p95 {v["p95"]}' for k, v in ket_qua['doTre'].items()))
    for r in ds:
        sai = r['dung'] != r['ai']
        if (a.loi and sai) or r in bao_oan or r['bay']:
            dau = 'BÁO OAN' if r in bao_oan else ('sai' if sai else 'đúng')
            print(f'  [{dau:7s}] {r["tep"]:45s} → {r["ai"]:11s} {r["doTinCay"]:.2f} {r["luat"]:11s} clip={r["clip"]["nhan"]}'
                  f' {r["clip"]["doTinCay"]:.2f} tu={",".join(r["tuKhoa"][:4])} ma={r["soTuMa"]}')
    if not a.khong_ghi:
        thu = os.path.join(DIR, 'ket-qua')
        os.makedirs(thu, exist_ok=True)
        duong = os.path.join(thu, f'{datetime.now():%Y%m%d-%H%M%S}-{a.clip}{"-khong-ocr" if a.khong_ocr else ""}'
                                 f'{"-khong-l0-lop" if a.khong_l0_lop else ""}.json')
        with open(duong, 'w', encoding='utf-8') as fh:
            json.dump(ket_qua, fh, ensure_ascii=False, indent=1)
        print(f'\nĐã ghi {os.path.relpath(duong, GOC)}')


if __name__ == '__main__':
    main()
