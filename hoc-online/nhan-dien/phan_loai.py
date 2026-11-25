"""Phân loại ảnh màn hình học sinh: CLIP zero-shot + OCR từ khoá + luật (hoc-online/docs/thiet-ke.md mục 25.3).

(v6) Chỉ còn là CÔNG CỤ ĐÁNH GIÁ NGOẠI TUYẾN (mục 48): lúc học, mô hình chạy trên trình duyệt học sinh
(src/CodeDream.HocOnline/wwwroot/nhan-dien/), máy chủ trung tâm không chạy mô hình nào. Luật ở đây phải khớp quyet-dinh.mjs.

`quyet_dinh` là hàm thuần (không cần mô hình) để thử luật; `BoPhanLoai` nạp mô hình ONNX và phân loại một ảnh JPEG.
Không ghi ảnh ra đĩa, không trả / không log nguyên văn chữ đọc được.
"""
import hashlib
import io
import json
import os
import queue
import re
import time
import unicodedata

THU_MUC = os.path.dirname(os.path.abspath(__file__))
# Bản chuẩn duy nhất (thiet-ke.md mục 41.2): trình duyệt học sinh, máy chủ hoc-online và công cụ đánh giá này cùng đọc.
FILE_CAU_HINH = os.path.normpath(os.path.join(THU_MUC, '..', 'src', 'CodeDream.HocOnline', 'wwwroot', 'nhan-dien', 'cau-hinh.json'))

# Mô hình CLIP (Hugging Face, ghim revision). Mặc định b32 (mục 25.2).
CLIP = {
    'b32': dict(repo='Xenova/clip-vit-base-patch32', rev='6b7c523703ae26e39be4b03774966f8571c7f523', thu_muc='clip-vit-base-patch32',
                file_nhung='nhung-van-ban.json'),
    'b16': dict(repo='Xenova/clip-vit-base-patch16', rev='342fdf2f67aded64d138ff074745fb4a5d2bba5f', thu_muc='clip-vit-base-patch16',
                file_nhung='nhung-van-ban.b16.json'),
}
TEN_OCR = {
    'det': 'ocr/ch_PP-OCRv4_det_infer.onnx',
    'rec': 'ocr/ch_PP-OCRv4_rec_infer.onnx',
    'cls': 'ocr/ch_ppocr_mobile_v2.0_cls_infer.onnx',
}
MEAN = (0.48145466, 0.4578275, 0.40821073)
STD = (0.26862954, 0.26130258, 0.27577711)


def doc_cau_hinh(duong=FILE_CAU_HINH):
    with open(duong, encoding='utf-8') as f:
        ch = json.load(f)
    ch['_duong'] = os.path.abspath(duong)  # để tiến trình con tính vector đọc đúng file cấu hình
    return ch


def ten_clip(clip):
    c = CLIP[clip]
    return f"{c['repo']}@{c['rev'][:7]}"


def bam_cau_mo_ta(cau_hinh, clip):
    """sha256 của câu mô tả + tên mô hình: lệch thì phải tính lại vector câu mô tả."""
    goc = json.dumps({'cauMoTa': cau_hinh['cauMoTa'], 'moHinh': ten_clip(clip)}, ensure_ascii=False, sort_keys=True)
    return hashlib.sha256(goc.encode('utf-8')).hexdigest()


# ---------------------------------------------------------------- chữ

def bo_dau(s):
    s = s.replace('đ', 'd').replace('Đ', 'D')
    return ''.join(c for c in unicodedata.normalize('NFD', s) if unicodedata.category(c) != 'Mn')


def chuan_hoa(s):
    """Chữ thường, bỏ dấu, chỉ giữ [a-z0-9], nối liền ("Liên Quân" → "lienquan")."""
    return re.sub(r'[^a-z0-9]', '', bo_dau(s.lower()))


def _tim_theo_dong(dong, bang):
    """{nhan: [chữ thấy được]}: so trên từng dòng OCR đã chuẩn hoá riêng (bỏ khoảng trắng trong dòng), không ghép cuối dòng này
    với đầu dòng sau ("…ms" + "Team…" không thành "steam")."""
    ds_dong = [chuan_hoa(d) for d in dong]
    thay = {}
    for nhan, ds in bang.items():
        tim = [k for k in ds if k and any(chuan_hoa(k) in d for d in ds_dong)]
        if tim:
            thay[nhan] = tim
    return thay


def tim_tu_khoa(dong, cau_hinh):
    """{nhan: [từ khoá thấy được]} trên từng dòng OCR đã chuẩn hoá."""
    return _tim_theo_dong(dong, cau_hinh['tuKhoa'])


def dem_tu_ma(dong, cau_hinh):
    """Số từ khoá lập trình (def, import, cout…) trên chữ thường còn khoảng trắng."""
    chu = bo_dau('\n'.join(dong).lower())
    return len(re.findall(cau_hinh['tuMa'], chu))


# ---------------------------------------------------------------- luật hợp nhất (hàm thuần)

def tim_giao_dien(dong, cau_hinh):
    """{nhan: [chữ giao diện thấy được]} của các trang của trung tâm (web học code, lớp online). Chữ này nằm trong thân trang
    (nút, tiêu đề mục), không nằm trên thanh tab, nên phân biệt "đang mở trang" với "có tab trang ở thanh tab"."""
    return _tim_theo_dong(dong, cau_hinh.get('giaoDien') or {})


def quyet_dinh(xs_clip, chu_ocr, cau_hinh):
    """Hợp nhất xác suất CLIP và chữ OCR thành nhãn cuối theo luật L0–L4 (mục 25.3).

    xs_clip: {nhan: xác suất} đủ các nhãn; chu_ocr: danh sách dòng chữ OCR, hoặc None khi không chạy OCR.
    Trả {nhan, doTinCay, luat, clip: {nhan, doTinCay}, ocr: {tuKhoa, soDong, soTuMa}} (chưa có doTre, kichThuoc).
    """
    ng = cau_hinh['nguong']
    choi = set(cau_hinh['choi'])
    dong = list(chu_ocr or [])
    tk = tim_tu_khoa(dong, cau_hinh) if dong else {}
    gd = tim_giao_dien(dong, cau_hinh) if dong else {}
    so_tu_ma = dem_tu_ma(dong, cau_hinh) if dong else 0
    top = max(xs_clip, key=lambda k: xs_clip[k])
    p_top = float(xs_clip[top])

    nhan, luat = None, None
    # L0 giao diện trung tâm: ≥ giaoDienSoTu chữ giao diện của một trang trung tâm (thương hiệu tính là 1 chữ cho web học code)
    # → nhãn đó, bất kể CLIP. Trang web học code có khung chat "Robo trợ giảng" nên CLIP hay nhầm thành mạng xã hội.
    for k, tim in gd.items():
        if len(tim) + (1 if k == 'hoc-code' and tk.get('hoc-code') else 0) >= ng['giaoDienSoTu']:
            nhan, luat = k, 'giao-dien'
            break
    # L1 thương hiệu: chữ thương hiệu (có thể chỉ là tab ở thanh tab) và CLIP không thấy chơi rõ (nhãn chơi < l1ChoiToiDa).
    if nhan is None and tk.get('hoc-code') and (top not in choi or p_top < ng['l1ChoiToiDa']):
        nhan, luat = 'hoc-code', 'thuong-hieu'
    # L2 từ khoá chơi: cần CLIP đồng ý một phần (nhãn đó cao nhất hoặc ≥ l2XacSuatToiThieu) và không có bằng chứng code mạnh.
    # Từ khoá "yếu" (chữ chung chung như "Nhập tin nhắn") chỉ tính khi có thêm một từ khoá mạnh cùng nhãn.
    # Thấy chữ giao diện của trang lớp online (dù chỉ 1 chữ) thì bỏ L2: khung chat của lớp chứa tin nhắn của bạn khác
    # ("chơi Liên Quân không?") và ô nhập tin, không phải học sinh đang chơi.
    yeu = set(cau_hinh.get('tuKhoaYeu') or [])
    if nhan is None and not gd.get('tai-lieu'):
        code_manh = so_tu_ma >= ng['codeManhSoTuMa'] or xs_clip.get('code', 0) >= ng['codeManhClip']
        ung_vien = [k for k in cau_hinh['choi'] if any(t not in yeu for t in tk.get(k, [])) and
                    (k == top or xs_clip.get(k, 0) >= ng['l2XacSuatToiThieu'])]
        if ung_vien and not code_manh:
            nhan, luat = max(ung_vien, key=lambda k: xs_clip.get(k, 0)), 'tu-khoa'
    # L3 code theo chữ.
    if nhan is None and so_tu_ma >= ng['l3SoTuMa'] and top not in choi:
        nhan, luat = 'code', 'tu-ma'
    # L4 CLIP.
    if nhan is None:
        if p_top < ng['clipYeu']:
            nhan, luat = 'khac', 'clip-yeu'
        else:
            nhan, luat = top, 'clip'

    do_tin_cay = float(xs_clip.get(nhan, 0))
    if luat in ('giao-dien', 'thuong-hieu', 'tu-ma') or (luat == 'tu-khoa' and top in choi):
        do_tin_cay = max(do_tin_cay, ng['doTinCayLuat'])
    elif luat == 'tu-khoa':
        # Chỉ có từ khoá, CLIP không thấy chơi (nhãn cao nhất là học / khác): giữ nhãn nhưng độ tin cậy dưới NguongChoi
        # (0,6) của hoc-online → không góp vào cảnh báo. Màn hình nền có biểu tượng Zalo / Roblox, bài báo có "Facebook"…
        do_tin_cay = max(do_tin_cay, ng['l2DoTinCayChiTuKhoa'])
    if nhan in choi and gd.get('tai-lieu'):
        # Có chữ giao diện trang lớp online (chưa đủ 2 chữ cho L0: cửa sổ hẹp, chỉ khung chat…): CLIP hay thấy khung video + chat
        # là mạng xã hội. Giữ nhãn, hạ độ tin cậy dưới ngưỡng cảnh báo.
        do_tin_cay = min(do_tin_cay, ng['l2DoTinCayChiTuKhoa'])
    # Từ khoá của nhãn cuối đứng trước (máy chủ lấy tối đa 2 từ cho lý do cảnh báo), rồi từ khoá khác, rồi chữ giao diện.
    tu_khoa = list(tk.get(nhan, []))
    for k in cau_hinh['tuKhoa']:
        tu_khoa += [t for t in tk.get(k, []) if t not in tu_khoa]
    for k in gd:
        tu_khoa += [t for t in gd[k] if t not in tu_khoa]
    return {
        'nhan': nhan, 'doTinCay': round(do_tin_cay, 4), 'luat': luat,
        'clip': {'nhan': top, 'doTinCay': round(p_top, 4)},
        'ocr': {'tuKhoa': tu_khoa, 'soDong': len(dong), 'soTuMa': so_tu_ma},
    }


# ---------------------------------------------------------------- mô hình

class LoiAnh(Exception):
    """Ảnh không phải JPEG / không giải được / quá lớn (số điểm ảnh)."""


# Ảnh học sinh gửi đã thu về rộng 960; chặn ảnh "bom giải nén" (JPEG nhỏ nhưng kích thước khổng lồ) trước khi giải.
CANH_TOI_DA = 4096
DIEM_ANH_TOI_DA = 16_000_000


class BoPhanLoai:
    def __init__(self, thu_muc_mo_hinh, cau_hinh=None, clip='b32', luong=4, so_ocr=2, ocr=True):
        import numpy as np
        import onnxruntime as ort
        self.np = np
        self.cau_hinh = cau_hinh or doc_cau_hinh()
        self.clip = clip
        self.thu_muc = thu_muc_mo_hinh
        c = CLIP[clip]
        so = ort.SessionOptions()
        so.intra_op_num_threads = luong
        so.enable_cpu_mem_arena = False
        self.vision = ort.InferenceSession(os.path.join(thu_muc_mo_hinh, c['thu_muc'], 'onnx', 'vision_model.onnx'), so,
                                           providers=['CPUExecutionProvider'])
        self.ten_vao = self.vision.get_inputs()[0].name
        self.ten_ra = [o.name for o in self.vision.get_outputs()]
        nhung = doc_nhung(thu_muc_mo_hinh, self.cau_hinh, clip)
        self.nhan = list(self.cau_hinh['nhan'])
        self.T = np.array([nhung['nhan'][k] for k in self.nhan], dtype=np.float32)
        self.ocr_pool = queue.Queue()
        self.co_ocr = ocr
        if ocr:
            for _ in range(max(1, so_ocr)):
                self.ocr_pool.put(tao_ocr(thu_muc_mo_hinh, luong))

    # --- bước 1: giải ảnh
    def giai(self, jpeg):
        from PIL import Image
        if not jpeg or jpeg[:3] != b'\xff\xd8\xff':
            raise LoiAnh('Không phải JPEG')
        rong = self.cau_hinh['anh']['rongToiDa']
        try:
            img = Image.open(io.BytesIO(jpeg))
            w, h = img.size
        except Exception as e:  # Pillow ném nhiều kiểu lỗi khác nhau
            raise LoiAnh(f'Không giải được ảnh: {type(e).__name__}') from None
        if w > CANH_TOI_DA or h > CANH_TOI_DA or w * h > DIEM_ANH_TOI_DA:
            raise LoiAnh(f'Ảnh quá lớn ({w}×{h}, tối đa {CANH_TOI_DA} px mỗi cạnh)')
        try:
            if w > rong:  # libjpeg giải ở tỉ lệ nhỏ hơn (1/2, 1/4…) nhưng vẫn ≥ rong, đỡ RAM
                img.draft('RGB', (rong, max(1, h * rong // w)))
            img.load()
            img = img.convert('RGB')
        except Exception as e:
            raise LoiAnh(f'Không giải được ảnh: {type(e).__name__}') from None
        if img.width > rong:
            img = img.resize((rong, max(1, round(img.height * rong / img.width))), Image.BICUBIC)
        return img

    # --- bước 2: CLIP
    def xac_suat_clip(self, img):
        from PIL import Image
        np = self.np
        k = self.cau_hinh['anh']['kichThuocClip']
        a = np.asarray(img.resize((k, k), Image.BICUBIC), dtype=np.float32) / 255.0
        a = (a - np.array(MEAN, np.float32)) / np.array(STD, np.float32)
        out = self.vision.run(None, {self.ten_vao: a.transpose(2, 0, 1)[None]})
        o = dict(zip(self.ten_ra, out))
        e = o.get('image_embeds', out[0])[0]
        e = e / np.linalg.norm(e)
        lg = self.cau_hinh['anh']['nhietDo'] * (self.T @ e)
        p = np.exp(lg - lg.max())
        p /= p.sum()
        return {n: float(v) for n, v in zip(self.nhan, p)}

    # --- bước 3: OCR
    def doc_chu(self, img):
        np = self.np
        rong = self.cau_hinh['anh']['rongOcr']
        if img.width > rong:
            from PIL import Image
            img = img.resize((rong, max(1, round(img.height * rong / img.width))), Image.BICUBIC)
        eng = self.ocr_pool.get()
        try:
            # RapidOCR coi mảng numpy 3 kênh là BGR (chỉ tự đổi RGB→BGR khi nhận ảnh PIL / đường dẫn / bytes): đổi kênh ở đây.
            r = eng(np.ascontiguousarray(np.asarray(img)[:, :, ::-1]))
        finally:
            self.ocr_pool.put(eng)
        return [t for t in (getattr(r, 'txts', None) or []) if t]

    def phan_loai_anh(self, img, ocr=True):
        t0 = time.perf_counter()
        xs = self.xac_suat_clip(img)
        t1 = time.perf_counter()
        chu = self.doc_chu(img) if (ocr and self.co_ocr) else None
        t2 = time.perf_counter()
        kq = quyet_dinh(xs, chu, self.cau_hinh)
        kq['xacSuat'] = {k: round(v, 4) for k, v in xs.items()}
        kq['doTre'] = {'clipMs': round((t1 - t0) * 1000), 'ocrMs': round((t2 - t1) * 1000), 'tongMs': round((t2 - t0) * 1000)}
        kq['kichThuoc'] = [img.width, img.height]
        return kq

    def phan_loai(self, jpeg, ocr=True):
        t0 = time.perf_counter()
        img = self.giai(jpeg)
        kq = self.phan_loai_anh(img, ocr)
        kq['doTre']['tongMs'] = round((time.perf_counter() - t0) * 1000)
        thu_tu = ['nhan', 'doTinCay', 'luat', 'xacSuat', 'clip', 'ocr', 'doTre', 'kichThuoc']
        return {k: kq[k] for k in thu_tu}


def tao_ocr(thu_muc_mo_hinh, luong=4):
    """RapidOCR với mô hình PP-OCRv4 tại chỗ (không để thư viện tự tải từ mạng)."""
    from rapidocr import RapidOCR, OCRVersion
    for k, ten in TEN_OCR.items():
        if not os.path.exists(os.path.join(thu_muc_mo_hinh, ten)):
            raise FileNotFoundError(f'Thiếu mô hình OCR {ten} (chạy tai_mo_hinh.py)')
    return RapidOCR(params={
        'Det.model_path': os.path.join(thu_muc_mo_hinh, TEN_OCR['det']),
        'Rec.model_path': os.path.join(thu_muc_mo_hinh, TEN_OCR['rec']),
        'Cls.model_path': os.path.join(thu_muc_mo_hinh, TEN_OCR['cls']),
        'Global.use_cls': False,
        'Global.log_level': 'error',
        'Det.ocr_version': OCRVersion.PPOCRV4, 'Rec.ocr_version': OCRVersion.PPOCRV4,
        'EngineConfig.onnxruntime.intra_op_num_threads': luong,
        'EngineConfig.onnxruntime.enable_cpu_mem_arena': False,
    })


def doc_nhung(thu_muc_mo_hinh, cau_hinh, clip):
    """Đọc vector câu mô tả; lệch bam (vừa sửa câu mô tả) thì tính lại trong tiến trình con rồi đọc lại."""
    duong = os.path.join(thu_muc_mo_hinh, CLIP[clip]['file_nhung'])
    bam = bam_cau_mo_ta(cau_hinh, clip)
    try:
        with open(duong, encoding='utf-8') as f:
            d = json.load(f)
        if d.get('bam') == bam and all(k in d.get('nhan', {}) for k in cau_hinh['nhan']):
            return d
    except (OSError, ValueError):
        pass
    import subprocess
    import sys
    lenh = [sys.executable, '-I', os.path.join(THU_MUC, 'tai_mo_hinh.py'), '--mo-hinh', thu_muc_mo_hinh, '--chi-van-ban',
            '--clip', clip]
    if cau_hinh.get('_duong'):
        lenh += ['--cau-hinh', cau_hinh['_duong']]
    r = subprocess.run(lenh, capture_output=True, text=True)
    if r.returncode != 0:
        raise RuntimeError(f'Tính vector câu mô tả lỗi: {r.stderr.strip()[-400:]}')
    with open(duong, encoding='utf-8') as f:
        d = json.load(f)
    if d.get('bam') != bam:
        raise RuntimeError('Vector câu mô tả vẫn lệch cấu hình sau khi tính lại')
    return d

