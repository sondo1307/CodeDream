"""Tải + kiểm tra sha256 mô hình cho CÔNG CỤ ĐÁNH GIÁ NGOẠI TUYẾN (CLIP + OCR, Python), rồi tính sẵn vector câu mô tả CLIP
(hoc-online/docs/thiet-ke.md mục 25.2, 48). Không dùng lúc học: thư viện + mô hình cho trình duyệt học sinh (onnxruntime-web, MobileCLIP,
MediaPipe) tải bằng `node hoc-online/nhan-dien-web/tai-mo-hinh.mjs` (script duy nhất, mục 42).

Chạy (cwd = hoc-online/nhan-dien, trong .venv):
    .venv/bin/python -I tai_mo_hinh.py --mo-hinh mo-hinh [--clip b32|b16]
    .venv/bin/python -I tai_mo_hinh.py --mo-hinh mo-hinh --chi-van-ban     # chỉ tính lại vector câu mô tả
Chạy lại bao nhiêu lần cũng được: file đã có đúng cỡ + sha256 (ghi ở mo-hinh/kiem-tra.json) thì không tải lại.
Nguồn chỉ gồm: Hugging Face (Xenova, ghim revision), PyPI (wheel rapidocr_onnxruntime 1.4.4). Thiếu mạng / lỗi tải / sai sha256 → thoát mã 2.
"""
import argparse
import hashlib
import json
import os
import shutil
import subprocess
import sys
import tempfile
import zipfile

THU_MUC = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, THU_MUC)  # -I bỏ thư mục script khỏi sys.path; thêm lại đúng thư mục này (không phải cwd)
import phan_loai  # noqa: E402

# (đường dẫn trong mo-hinh/, file trong repo HF, cỡ, sha256)
FILE_CLIP = {
    'b32': [
        ('clip-vit-base-patch32/onnx/vision_model.onnx', 'onnx/vision_model.onnx', 351685709,
         'fd6e1402a588279d1723c7534d4bcba5bc0b14b47dfab0e46f8c47b8270d7d40'),
        ('clip-vit-base-patch32/onnx/text_model.onnx', 'onnx/text_model.onnx', 254058553,
         '3f6571f5bad13a97c469c1622e1cfc4d9aef78b79fdbfcff804ca357bfada8cc'),
        ('clip-vit-base-patch32/tokenizer.json', 'tokenizer.json', 2224119,
         'f7f3b7af117d467b58374797691a6438d3e6b9e9cef800dfd5dced7f697a90cd'),
        ('clip-vit-base-patch32/preprocessor_config.json', 'preprocessor_config.json', 520,
         '6f638fb9401a6d6296feff533ee7efe657b787c49f954f82f5906b36ef2a1b1f'),
    ],
    'b16': [
        ('clip-vit-base-patch16/onnx/vision_model.onnx', 'onnx/vision_model.onnx', 345060583,
         'b5170b47c0ecc667c9af5b42ed460c341377706d1466d177798c65fe49ea1e6b'),
        ('clip-vit-base-patch16/onnx/text_model.onnx', 'onnx/text_model.onnx', 254058553,
         '19f40c7988af119fc50dabfe8015da8595c0372000e2c1f1a6289e35930577aa'),
        ('clip-vit-base-patch16/tokenizer.json', 'tokenizer.json', 2224081,
         '72ed5c96db5729294468543e4bc75fce14ca63f58e37300290189ba1c1e52b85'),
    ],
}
WHEEL_OCR = 'rapidocr_onnxruntime==1.4.4'
FILE_OCR = [  # (đường dẫn trong mo-hinh/, file trong wheel, cỡ, sha256)
    ('ocr/ch_PP-OCRv4_det_infer.onnx', 'rapidocr_onnxruntime/models/ch_PP-OCRv4_det_infer.onnx', 4745517,
     'd2a7720d45a54257208b1e13e36a8479894cb74155a5efe29462512d42f49da9'),
    ('ocr/ch_PP-OCRv4_rec_infer.onnx', 'rapidocr_onnxruntime/models/ch_PP-OCRv4_rec_infer.onnx', 10857958,
     '48fc40f24f6d2a207a2b1091d3437eb3cc3eb6b676dc3ef9c37384005483683b'),
    ('ocr/ch_ppocr_mobile_v2.0_cls_infer.onnx', 'rapidocr_onnxruntime/models/ch_ppocr_mobile_v2.0_cls_infer.onnx', 585532,
     'e47acedf663230f8863ff1ab0e64dd2d82b838fceb5957146dab185a89d6215c'),
]


class LoiTai(Exception):
    pass


def sha256_file(duong):
    h = hashlib.sha256()
    with open(duong, 'rb') as f:
        for k in iter(lambda: f.read(1 << 20), b''):
            h.update(k)
    return h.hexdigest()


class KiemTra:
    """mo-hinh/kiem-tra.json {tep: sha256}: file có đúng cỡ và sha256 đã ghi thì coi là đủ, không băm lại."""

    def __init__(self, thu_muc):
        self.duong = os.path.join(thu_muc, 'kiem-tra.json')
        try:
            with open(self.duong, encoding='utf-8') as f:
                self.d = json.load(f)
        except (OSError, ValueError):
            self.d = {}

    def du(self, goc, ten, co, sha):
        duong = os.path.join(goc, ten)
        if not os.path.isfile(duong) or os.path.getsize(duong) != co:
            return False
        if self.d.get(ten) == sha:
            return True
        if sha256_file(duong) == sha:
            self.d[ten] = sha
            return True
        return False

    def ghi(self, ten, sha):
        self.d[ten] = sha
        os.makedirs(os.path.dirname(self.duong), exist_ok=True)
        tam = self.duong + '.tam'
        with open(tam, 'w', encoding='utf-8') as f:
            json.dump(self.d, f, indent=2, sort_keys=True)
        os.replace(tam, self.duong)


def dat_file(nguon, dich, co, sha):
    """Kiểm cỡ + sha256 rồi chuyển file vào chỗ (thay nguyên tử)."""
    if os.path.getsize(nguon) != co:
        raise LoiTai(f'{os.path.basename(dich)}: cỡ {os.path.getsize(nguon)} khác {co}')
    s = sha256_file(nguon)
    if s != sha:
        raise LoiTai(f'{os.path.basename(dich)}: sha256 {s} khác {sha}')
    os.makedirs(os.path.dirname(dich), exist_ok=True)
    shutil.move(nguon, dich + '.tam')
    os.replace(dich + '.tam', dich)


def tai_clip(thu_muc, clip, kt):
    c = phan_loai.CLIP[clip]
    can = [x for x in FILE_CLIP[clip] if not kt.du(thu_muc, x[0], x[2], x[3])]
    if not can:
        print(f'  ✓ CLIP {clip} đã đủ')
        return
    os.environ.setdefault('HF_HUB_DISABLE_TELEMETRY', '1')
    try:
        from huggingface_hub import hf_hub_download
    except ImportError:
        raise LoiTai('Thiếu huggingface_hub (pip install -r requirements.txt)') from None
    with tempfile.TemporaryDirectory(dir=thu_muc) as tam:
        for ten, file_hf, co, sha in can:
            print(f'  … tải {c["repo"]}/{file_hf} ({co / 1e6:.0f} MB)', flush=True)
            try:
                p = hf_hub_download(c['repo'], file_hf, revision=c['rev'], local_dir=tam)
            except Exception as e:  # lỗi mạng của huggingface_hub có nhiều kiểu
                raise LoiTai(f'Tải {c["repo"]}/{file_hf} lỗi: {type(e).__name__}: {e}') from None
            dat_file(p, os.path.join(thu_muc, ten), co, sha)
            kt.ghi(ten, sha)
    print(f'  ✓ CLIP {clip} ({c["repo"]}@{c["rev"][:7]})')


def tai_ocr(thu_muc, kt):
    can = [x for x in FILE_OCR if not kt.du(thu_muc, x[0], x[2], x[3])]
    if not can:
        print('  ✓ OCR PP-OCRv4 đã đủ')
        return
    with tempfile.TemporaryDirectory(dir=thu_muc) as tam:
        print(f'  … tải wheel {WHEEL_OCR} từ PyPI (chỉ lấy 3 file .onnx)', flush=True)
        r = subprocess.run([sys.executable, '-m', 'pip', 'download', WHEEL_OCR, '--no-deps', '--only-binary=:all:',
                            '--python-version', '3.12', '--disable-pip-version-check', '-q', '-d', tam],
                           capture_output=True, text=True)
        whl = [f for f in os.listdir(tam) if f.endswith('.whl')]
        if r.returncode != 0 or not whl:
            raise LoiTai(f'pip download {WHEEL_OCR} lỗi: {(r.stderr or r.stdout).strip()[-300:]}')
        with zipfile.ZipFile(os.path.join(tam, whl[0])) as z:
            for ten, trong_whl, co, sha in can:
                dich_tam = os.path.join(tam, os.path.basename(ten))
                with z.open(trong_whl) as nguon, open(dich_tam, 'wb') as f:
                    shutil.copyfileobj(nguon, f)
                dat_file(dich_tam, os.path.join(thu_muc, ten), co, sha)
                kt.ghi(ten, sha)
    print('  ✓ OCR PP-OCRv4 (từ wheel PyPI rapidocr_onnxruntime 1.4.4)')


def tinh_van_ban(thu_muc, cau_hinh, clip):
    """Vector câu mô tả mỗi nhãn = trung bình vector các câu (đã chuẩn hoá) rồi chuẩn hoá lại → nhung-van-ban*.json."""
    import numpy as np
    import onnxruntime as ort
    from tokenizers import Tokenizer
    c = phan_loai.CLIP[clip]
    tk = Tokenizer.from_file(os.path.join(thu_muc, c['thu_muc'], 'tokenizer.json'))
    so = ort.SessionOptions()
    so.enable_cpu_mem_arena = False
    st = ort.InferenceSession(os.path.join(thu_muc, c['thu_muc'], 'onnx', 'text_model.onnx'), so, providers=['CPUExecutionProvider'])
    ten_vao = [i.name for i in st.get_inputs()]
    ten_ra = [o.name for o in st.get_outputs()]
    kq = {}
    for nhan in cau_hinh['nhan']:
        cau = cau_hinh['cauMoTa'][nhan]
        ids = np.full((len(cau), 77), 49407, dtype=np.int64)  # đệm bằng <|endoftext|>
        mask = np.zeros((len(cau), 77), dtype=np.int64)
        for i, t in enumerate(cau):
            e = tk.encode(t).ids[:77]
            ids[i, :len(e)] = e
            mask[i, :len(e)] = 1
        feed = {'input_ids': ids}
        if 'attention_mask' in ten_vao:
            feed['attention_mask'] = mask
        out = dict(zip(ten_ra, st.run(None, feed)))
        e = out.get('text_embeds', next(iter(out.values())))
        e = e / np.linalg.norm(e, axis=1, keepdims=True)
        m = e.mean(0)
        kq[nhan] = [round(float(x), 6) for x in m / np.linalg.norm(m)]
    duong = os.path.join(thu_muc, c['file_nhung'])
    with open(duong + '.tam', 'w', encoding='utf-8') as f:
        json.dump({'moHinh': phan_loai.ten_clip(clip), 'bam': phan_loai.bam_cau_mo_ta(cau_hinh, clip), 'nhan': kq}, f)
    os.replace(duong + '.tam', duong)
    print(f'  ✓ Vector câu mô tả ({sum(len(v) for v in cau_hinh["cauMoTa"].values())} câu, {clip}) → {duong}')


def main():
    ap = argparse.ArgumentParser(description='Tải mô hình giám sát AI (idempotent) và tính vector câu mô tả.')
    ap.add_argument('--mo-hinh', default=os.path.join(THU_MUC, 'mo-hinh'))
    ap.add_argument('--clip', choices=list(phan_loai.CLIP), default='b32')
    ap.add_argument('--cau-hinh', default=phan_loai.FILE_CAU_HINH)
    ap.add_argument('--chi-van-ban', action='store_true', help='chỉ tính lại vector câu mô tả (mô hình đã có)')
    ap.add_argument('--bo-ocr', action='store_true', help='không tải mô hình OCR')
    a = ap.parse_args()
    thu_muc = os.path.abspath(a.mo_hinh)
    os.makedirs(thu_muc, exist_ok=True)
    cau_hinh = phan_loai.doc_cau_hinh(a.cau_hinh)
    try:
        if not a.chi_van_ban:
            kt = KiemTra(thu_muc)
            tai_clip(thu_muc, a.clip, kt)
            if not a.bo_ocr:
                tai_ocr(thu_muc, kt)
        nhung = os.path.join(thu_muc, phan_loai.CLIP[a.clip]['file_nhung'])
        try:
            with open(nhung, encoding='utf-8') as f:
                dung_bam = json.load(f).get('bam') == phan_loai.bam_cau_mo_ta(cau_hinh, a.clip)
        except (OSError, ValueError):
            dung_bam = False
        if a.chi_van_ban or not dung_bam:
            tinh_van_ban(thu_muc, cau_hinh, a.clip)
        else:
            print('  ✓ Vector câu mô tả đã khớp cau-hinh.json')
    except LoiTai as e:
        print(f'  ✗ {e}', file=sys.stderr)
        sys.exit(2)
    except FileNotFoundError as e:
        print(f'  ✗ Thiếu file mô hình: {e}', file=sys.stderr)
        sys.exit(2)


if __name__ == '__main__':
    main()
