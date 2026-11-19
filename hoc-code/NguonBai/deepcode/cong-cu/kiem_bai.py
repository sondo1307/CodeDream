"""Kiểm một bài DeepCode: sinh test, chạy lời giải sách, so với lời giải độc lập.

Cách dùng (chạy từ thư mục gốc repo):
    python3 NguonBai/deepcode/cong-cu/kiem_bai.py dc01loichao [dc01hoten ...]
    python3 NguonBai/deepcode/cong-cu/kiem_bai.py --buoi 3

- sinh/<id>.py      in ra JSON: danh sách chuỗi đầu vào (mỗi chuỗi là một test).
- loigiai/<id>.py   lời giải tham khảo (theo sách, Phụ lục A) → tạo đáp án.
- doc-lap/<id>.py   lời giải viết độc lập chỉ từ đề bài (không xem lời giải sách).

Báo lỗi khi: sinh lỗi/không đủ test, lời giải sách lỗi hoặc quá 2 giây, sai ví dụ trong đề,
hai lời giải cho kết quả khác nhau (so theo token như bộ chấm, hoặc theo số thực nếu --so-thuc).
"""
import json, os, subprocess, sys

GOC = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
PY = sys.executable


def chay(file, dau_vao, giay=2):
    r = subprocess.run([PY, '-I', file], input=dau_vao, capture_output=True, text=True, timeout=giay)
    if r.returncode != 0:
        raise RuntimeError(r.stderr.strip().splitlines()[-1] if r.stderr.strip() else f'mã thoát {r.returncode}')
    return r.stdout


def khop(a, b, so_thuc=False):
    x, y = a.split(), b.split()
    if len(x) != len(y):
        return False
    for p, q in zip(x, y):
        if p == q:
            continue
        if not so_thuc:
            return False
        try:
            fp, fq = float(p), float(q)
        except ValueError:
            return False
        if abs(fp - fq) > 1e-6 * max(1.0, abs(fq)):
            return False
    return True


def lay_de():
    return {d['id']: d for d in json.load(open(os.path.join(GOC, 'de-sach.json'), encoding='utf-8'))}


def kiem(id_, de, so_thuc=False, in_chi_tiet=True):
    loi = []
    lg = os.path.join(GOC, 'loigiai', id_ + '.py')
    sinh = os.path.join(GOC, 'sinh', id_ + '.py')
    dl = os.path.join(GOC, 'doc-lap', id_ + '.py')
    for t in de['tests']:
        try:
            ra = chay(lg, t['dauVao'])
            if not khop(ra, t['mongDoi'], so_thuc):
                loi.append(f'lời giải sách sai ví dụ trong đề: {t["dauVao"]!r}')
        except Exception as e:
            loi.append(f'lời giải sách lỗi ở ví dụ: {e}')
    if not os.path.exists(sinh):
        return loi + ['thiếu sinh/' + id_ + '.py'], 0
    try:
        r = subprocess.run([PY, '-I', sinh], capture_output=True, text=True, timeout=60, cwd=GOC)
        dau_vao = json.loads(r.stdout)
        assert isinstance(dau_vao, list) and all(isinstance(s, str) for s in dau_vao)
    except Exception as e:
        return loi + [f'sinh lỗi: {e}'], 0
    if len(dau_vao) < 10:
        loi.append(f'chỉ có {len(dau_vao)} test (cần ≥ 10)')
    if len(set(dau_vao)) != len(dau_vao):
        loi.append('có test trùng nhau')
    co_dl = os.path.exists(dl)
    for k, s in enumerate(dau_vao):
        if not s.endswith('\n'):
            loi.append(f'test {k}: đầu vào không kết thúc bằng xuống dòng')
        try:
            a = chay(lg, s)
        except Exception as e:
            loi.append(f'test {k}: lời giải sách lỗi: {e} | vào={s[:80]!r}')
            continue
        if not a.strip():
            loi.append(f'test {k}: lời giải sách không in gì | vào={s[:80]!r}')
        if co_dl:
            try:
                b = chay(dl, s)
            except Exception as e:
                loi.append(f'test {k}: lời giải độc lập lỗi: {e} | vào={s[:80]!r}')
                continue
            if not khop(a, b, so_thuc):
                loi.append(f'test {k}: KHÁC NHAU | vào={s[:120]!r} | sách={a[:120]!r} | độc lập={b[:120]!r}')
    if not co_dl:
        loi.append('chưa có doc-lap/' + id_ + '.py')
    return loi, len(dau_vao)


def main():
    args = sys.argv[1:]
    so_thuc = '--so-thuc' in args
    args = [a for a in args if a != '--so-thuc']
    de = lay_de()
    if args[:1] == ['--buoi']:
        b = int(args[1])
        ids = [i for i, d in de.items() if d['buoi'] == b]
    else:
        ids = args
    tong_loi = 0
    for i in ids:
        loi, n = kiem(i, de[i], so_thuc)
        tong_loi += len(loi)
        print(f'{"OK " if not loi else "LỖI"} {i}: {n} test')
        for l in loi[:15]:
            print('    -', l)
        if len(loi) > 15:
            print(f'    ... và {len(loi) - 15} lỗi nữa')
    sys.exit(1 if tong_loi else 0)


if __name__ == '__main__':
    main()
