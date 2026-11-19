"""Dựng kho bài cho web DeepCode: src/CodeDream.HocCode/DataDeepCode/.

    python3 NguonBai/deepcode/cong-cu/tao_data.py

Kho gồm 24 chương "DeepCode · Buổi NN. …" (id dc-b01 … dc-b24), mỗi chương:
  1. 6 bài Coding của sách "Python cùng DeepCode" (đề + ví dụ từ de-sach.json, test ẩn = sinh/ + loigiai/,
     gợi ý soạn sẵn = goi-y/, cách soạn: cong-cu/HUONG_DAN_GOI_Y.md),
  2. các bài luyện thêm lấy từ kho bài DCCD (giữ đề, test ẩn, gợi ý soạn sẵn, chương trình kiểm tra).
Số thứ tự bài đánh liên tục 1..N theo danh sách mới (soBaiDau của chương + thuTu trong chương);
không dùng số thứ tự hay mã bài cũ của DCCD.

Viết lại toàn bộ thư mục DataDeepCode mỗi lần chạy. In ra danh-sach.json (số bài → id) cho file bài tập về nhà.
"""
import gzip, json, os, re, shutil, subprocess, sys

GOC_REPO = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..', '..'))
NB = os.path.join(GOC_REPO, 'NguonBai', 'deepcode')
DATA_DCCD = os.path.join(GOC_REPO, 'src', 'CodeDream.HocCode', 'Data')
RA = os.path.join(GOC_REPO, 'src', 'CodeDream.HocCode', 'DataDeepCode')
PY = sys.executable

TEN_BUOI = {
    1: 'Xin chào thế giới Python & thiết lập môi trường VS Code',
    2: 'Kiểu dữ liệu số học & toán tử – Máy tính bỏ túi thông minh',
    3: 'Cấu trúc rẽ nhánh if – elif – else & toán tử so sánh',
    4: 'Vòng lặp for & hàm range() thần thánh',
    5: 'Vòng lặp while & kiểm soát lặp với break, continue',
    6: 'Đồ án Module 1: Trợ lý ảo Mini Chatbot CLI',
    7: 'Danh sách (List) & các phương thức thao tác',
    8: 'Từ điển (Dictionary) – cấu trúc dữ liệu siêu tốc',
    9: 'Hàm (Functions) & tái sử dụng mã nguồn',
    10: 'Đọc & ghi tệp văn bản (File I/O)',
    11: 'Xử lý ngoại lệ (try – except)',
    12: 'Đồ án Module 2: Phần mềm quản lý tài chính học đường',
    13: 'Khởi tạo cửa sổ đồ họa Pygame & Game Loop',
    14: 'Vẽ hình học & bắt sự kiện bàn phím',
    15: 'Sprites, hoạt ảnh & xử lý va chạm',
    16: 'Nhạc nền, hiệu ứng âm thanh & phông chữ điểm số',
    17: 'Menu bắt đầu, Pause & bảng xếp hạng',
    18: 'Đồ án Module 3: Hoàn thiện game Pygame',
    19: 'Nhập môn khoa học dữ liệu – vẽ biểu đồ với Matplotlib',
    20: 'Phân tích dữ liệu thực tế & tìm kiếm xu hướng',
    21: 'Khởi động đồ án Capstone: ý tưởng & kiến trúc',
    22: 'Lập trình tính năng cốt lõi cho đồ án Capstone',
    23: 'Kiểm thử lỗi, tối ưu code & GitHub',
    24: 'Tốt nghiệp – thuyết trình Capstone & ôn tập tổng hợp',
}

# Bài luyện thêm lấy từ kho DCCD (id bài trong src/CodeDream.HocCode/Data), theo thứ tự hiện trên web.
KTA = [f'cdkhbdtoanvapython_ktgkb{i}' for i in range(1, 6)]
KTB = [f'cdkhbdtoanvapython_ktckb{i}' for i in range(1, 6)]
KTA2 = ['cdkhbdtoanvapython_ktgkb1_2', 'cdkhbdtoanvapython_ktgkb2_2', 'cdkhbdtoanvapython_ktgkb3_2',
        'cdkhbdtoanvapython_ktgkb4_2', 'cdkhbdmnp_ktgkb5_2']
KTB2 = [f'cdkhbdtoanvapython_ktckb{i}_2' for i in range(1, 6)]
LUYEN_THEM = {
    1: 'mprepch pnstr4 mprepstr', 2: 'pnio1 pnio4 pnexp pnmod1 pngetnum1 mphour mpsohoc8',
    3: 'mpcomp1 mpodev mpticket mpleap mpcal mptri1 mpclassify',
    4: 'mpprmn1 mppreven mpsumn mpfactor1 pndiv pnprime1 pndtri',
    5: 'pnnum1 mpsumdigit pnnum4 mpgcd pnconum pnbinary pnlist11',
    6: 'pncap mpcntword mpwordx mpnormalize mpcountch1 mpstrpalin',
    7: 'mplist1 mplist10 mpsplit1 mpsplit2 mplistfunc mpsort pntriplemax',
    8: 'pnfreq1 pncntchr cpbtanso1 cpbtanso2 pnfindstr cpbteencode cpbcitystate',
    9: 'mpfuncfactor mpfuncpernum pnprime2 pnspec2 pnclassify pnsprime',
    10: 'pnlist1 pnhistory pnbreaking pnrank pnmima4', 11: 'pnbool1 pnlist8 mplist6 pnpassword',
    12: 'mplist3 pnmima3 pnpiggy pntax', 13: 'mphinhhoc2 mphinhhoc3 mphinhhoc20 pncross pndtable1',
    14: 'pndrecte pndrhom pndx pndhexagon pnrposez1', 15: 'pnrposez2 pnrposez3 pnghez mphinhhoc15 pnsqins',
    16: 'pnscore pnlight mpupdlist pngame', 17: 'pnsort2 mprank mptriplemax pnbook cpbstack',
    18: 'pnmt1 mpmt3 pnmaxele pnquery2 pncsquare', 19: 'mpstat pnarrmima mpsum2list pnmima5 pnlineup',
    20: 'pnfreq3 pnhiq pnsort1 cpbmedian mpsplit4', 21: ' '.join(KTA), 22: ' '.join(KTB),
    23: 'mptri2 pnmonth2 pnweek1 pnpage pnmaxmul', 24: ' '.join(KTA2 + KTB2),
}

# Khái niệm học sinh chưa học tới buổi đó: Robo không dùng khi gợi ý.
CHUA_HOC = ['phép toán số học', 'câu lệnh if/else', 'vòng lặp for/while', 'list', 'dictionary', 'hàm tự viết (def)', 'class']
def chua_day(buoi):
    if buoi == 1: return CHUA_HOC
    if buoi == 2: return CHUA_HOC[1:]
    if buoi == 3: return CHUA_HOC[2:]
    if buoi in (4, 5, 6): return CHUA_HOC[3:]
    if buoi == 7: return CHUA_HOC[4:]
    if buoi == 8: return CHUA_HOC[5:]
    if buoi <= 17: return CHUA_HOC[6:]
    return []


GIU_HOA = {'ucln': 'UCLN', 'bcnn': 'BCNN', 'rgb': 'RGB', 'keydown': 'KEYDOWN', 'capstone': 'Capstone',
           'space invader': 'Space Invader', 'user story': 'User story', 'teen code': 'teen code'}
def ten_dep(t):
    s = t.lower()
    for k, v in GIU_HOA.items():
        s = s.replace(k, v)
    s = re.sub(r'đến n$', 'đến N', s)
    return s[0].upper() + s[1:]


def mo_ta_ngan(md):
    dau = md.split('\n\n')[0].replace('\n', ' ')
    m = re.match(r'(.+?[.!?])(\s|$)', dau)
    return (m.group(1) if m else dau)[:200]


def tao_test_an(id_):
    r = subprocess.run([PY, '-I', os.path.join(NB, 'sinh', id_ + '.py')], capture_output=True, text=True, timeout=120, cwd=NB)
    if r.returncode != 0:
        raise SystemExit(f'sinh/{id_}.py lỗi: {r.stderr}')
    kq = []
    for s in json.loads(r.stdout):
        o = subprocess.run([PY, '-I', os.path.join(NB, 'loigiai', id_ + '.py')], input=s, capture_output=True, text=True, timeout=10)
        if o.returncode != 0:
            raise SystemExit(f'loigiai/{id_}.py lỗi với {s!r}: {o.stderr}')
        kq.append({'dauVao': s, 'mongDoi': o.stdout})
    return kq


def tim_bai_dccd():
    """id bài DCCD → (thư mục chương, tên file bài)."""
    kq = {}
    for c in sorted(os.listdir(os.path.join(DATA_DCCD, 'chuong'))):
        th = os.path.join(DATA_DCCD, 'chuong', c, 'bai')
        if not os.path.isdir(th): continue
        for f in os.listdir(th):
            b = json.load(open(os.path.join(th, f), encoding='utf-8'))
            kq[b['id']] = (os.path.join(DATA_DCCD, 'chuong', c), f)
    return kq


def main():
    de = json.load(open(os.path.join(NB, 'de-sach.json'), encoding='utf-8'))
    so_sanh = json.load(open(os.path.join(NB, 'so-sanh.json'), encoding='utf-8')) if os.path.exists(os.path.join(NB, 'so-sanh.json')) else {}
    dccd = tim_bai_dccd()
    mau = json.load(open(os.path.join(DATA_DCCD, 'chuong', 'newbie-c1', 'chuong.json'), encoding='utf-8'))
    da_dung = set()
    if os.path.isdir(RA):
        shutil.rmtree(RA)
    os.makedirs(os.path.join(RA, 'chuong'))
    shutil.copy(os.path.join(DATA_DCCD, 'goi-y-chung.json'), os.path.join(RA, 'goi-y-chung.json'))
    danh_sach, so = [], 0
    for buoi in range(1, 25):
        cid = f'dc-b{buoi:02d}'
        thu = os.path.join(RA, 'chuong', cid)
        for d in ('bai', 'test-an'):
            os.makedirs(os.path.join(thu, d))
        json.dump({
            'id': cid, 'ten': f'DeepCode · Buổi {buoi:02d}. {TEN_BUOI[buoi]}', 'thuTu': buoi, 'soBaiDau': so + 1,
            'nhomTuoi': 'cap2', 'codeMau': mau['codeMau'], 'khaiNiemChuaDay': chua_day(buoi), 'bacGoiYToiDa': 3,
        }, open(os.path.join(thu, 'chuong.json'), 'w', encoding='utf-8'), ensure_ascii=False, indent=2)
        so_luong, tt = {}, 0
        # 1. Bài trong sách
        for d in sorted((x for x in de if x['buoi'] == buoi), key=lambda x: x['soSach']):
            tt += 1
            an = tao_test_an(d['id'])
            bai = {'id': d['id'], 'tieuDe': ten_dep(d['tieuDe']), 'moTaNgan': mo_ta_ngan(d['deBai']), 'nhomTuoi': '',
                   'deBai': d['deBai'], 'codeMau': {}, 'tests': d['tests'], 'bacGoiYToiDa': 0, 'khaiNiemChuaDay': [],
                   'thuTu': tt, 'doKho': d['doKho'], 'maGoc': d['maGoc'], 'soSanh': so_sanh.get(d['id'], 'token')}
            json.dump(bai, open(os.path.join(thu, 'bai', d['id'] + '.json'), 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
            with gzip.open(os.path.join(thu, 'test-an', d['id'] + '.json.gz'), 'wt', encoding='utf-8') as g:
                json.dump(an, g, ensure_ascii=False)
            so_luong[d['id']] = len(an)
            if os.path.exists(os.path.join(NB, 'goi-y', d['id'] + '.json')):
                os.makedirs(os.path.join(thu, 'goi-y'), exist_ok=True)
                shutil.copy(os.path.join(NB, 'goi-y', d['id'] + '.json'), os.path.join(thu, 'goi-y', d['id'] + '.json'))
            if os.path.exists(os.path.join(NB, 'kiem-tra', d['id'] + '.py')):
                os.makedirs(os.path.join(thu, 'kiem-tra'), exist_ok=True)
                shutil.copy(os.path.join(NB, 'kiem-tra', d['id'] + '.py'), os.path.join(thu, 'kiem-tra', d['id'] + '.py'))
            so += 1
            danh_sach.append({'so': so, 'buoi': buoi, 'id': d['id'], 'tieuDe': bai['tieuDe'], 'nguon': 'sach', 'soSach': d['soSach']})
        # 2. Bài luyện thêm từ kho DCCD
        for k, id_ in enumerate(LUYEN_THEM[buoi].split(), 1):
            if id_ in da_dung:
                raise SystemExit(f'Bài {id_} bị giao hai lần')
            da_dung.add(id_)
            tt += 1
            ch, f = dccd[id_]
            bai = json.load(open(os.path.join(ch, 'bai', f), encoding='utf-8'))
            bai['thuTu'] = tt
            bai['maGoc'] = f'DC{buoi:02d}LT{k}'   # mã mới theo buổi; không lộ mã bài cũ
            json.dump(bai, open(os.path.join(thu, 'bai', f), 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
            for con, ten in (('test-an', f + '.gz'), ('test-an', f), ('goi-y', f), ('kiem-tra', id_ + '.py')):
                nguon = os.path.join(ch, con, ten)
                if os.path.exists(nguon):
                    os.makedirs(os.path.join(thu, con), exist_ok=True)
                    shutil.copy(nguon, os.path.join(thu, con, ten))
            sl = json.load(open(os.path.join(ch, 'test-an', '_so-luong.json'))) if os.path.exists(os.path.join(ch, 'test-an', '_so-luong.json')) else {}
            if id_ in sl:
                so_luong[id_] = sl[id_]
            so += 1
            danh_sach.append({'so': so, 'buoi': buoi, 'id': id_, 'tieuDe': bai['tieuDe'], 'nguon': 'dccd'})
        json.dump(dict(sorted(so_luong.items())), open(os.path.join(thu, 'test-an', '_so-luong.json'), 'w'), indent=0)
    json.dump(danh_sach, open(os.path.join(NB, 'danh-sach.json'), 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    print(f'{so} bài trong 24 buổi → {RA}')


if __name__ == '__main__':
    main()
