"""Tính sẵn vector câu mô tả (wwwroot/nhan-dien/cau-hinh.json → cauMoTa) cho mô hình ảnh chạy trên trình duyệt → nhan-dien-web/nhung/<ten>.json;
mô hình đang dùng thật (mobileclip-s0) ghi thẳng vào src/CodeDream.HocOnline/wwwroot/nhan-dien/nhung-mobileclip-s0.json (mục 41.2).

Học sinh KHÔNG tải mô hình chữ: chỉ tải file JSON này (~40 KB). Chạy lại sau khi sửa câu mô tả (trường `bam` lệch thì trình duyệt
báo "vector câu mô tả cũ"). Cần mô hình chữ trong nhan-dien-web/mo-hinh-thu/ (`node tai-mo-hinh.mjs --thu`) và venv của nhan-dien:
    cd hoc-online/nhan-dien && .venv/bin/python -I ../nhan-dien-web/cong-cu/nhung_van_ban.py [--chi mobileclip-s0,...]
clip-b32 lấy lại từ nhan-dien/mo-hinh/nhung-van-ban.json (sidecar đã tính bằng text_model fp32).
"""
import argparse
import hashlib
import json
import os
import sys

DIR = os.path.dirname(os.path.abspath(__file__))
WEB = os.path.dirname(DIR)
NHAN_DIEN = os.path.join(WEB, '..', 'nhan-dien')
WWW_NHAN_DIEN = os.path.join(WEB, '..', 'src', 'CodeDream.HocOnline', 'wwwroot', 'nhan-dien')
CHINH = 'mobileclip-s0'  # mô hình học sinh tải: vector nằm cạnh cau-hinh.json trong wwwroot/nhan-dien/
THU = os.path.join(WEB, 'mo-hinh-thu')
TOKENIZER = os.path.join(NHAN_DIEN, 'mo-hinh', 'clip-vit-base-patch32', 'tokenizer.json')  # cùng bộ BPE CLIP cho mọi mô hình dưới đây

MO_HINH = {
    # ten: (file mô hình chữ, tên ghi trong JSON, id đệm). MobileCLIP (open_clip) phải đệm bằng 0: bộ mã hoá chữ của S0 trộn token bằng
    # tích chập (RepMixer, không có mặt nạ nhân quả) nên đệm bằng <|endoftext|> làm mọi câu gần như trùng nhau (cos ≈ 0,99) — đây là lý
    # do spike giai đoạn 1 thấy xác suất phẳng ~0,17. CLIP của HF (b32, TinyCLIP) có mặt nạ nhân quả: đệm gì cũng được.
    'mobileclip-s0': ('mobileclip-s0/text_model.onnx', 'Xenova/mobileclip_s0@757d59c', 0),
    'mobileclip-s1': ('mobileclip-s1/text_model.onnx', 'Xenova/mobileclip_s1@48c0a9f', 0),
    'tinyclip-8m': ('tinyclip-8m/model.onnx', 'onnx-community/TinyCLIP-ViT-8M-16-Text-3M-YFCC15M-ONNX@9463a9c', 49407),
}


def bam(cau_mo_ta, mo_hinh):
    goc = json.dumps({'cauMoTa': cau_mo_ta, 'moHinh': mo_hinh}, ensure_ascii=False, sort_keys=True)
    return hashlib.sha256(goc.encode('utf-8')).hexdigest()


def tinh(ten, ch):
    import numpy as np
    import onnxruntime as ort
    from tokenizers import Tokenizer
    file, mo_hinh, dem = MO_HINH[ten]
    tk = Tokenizer.from_file(TOKENIZER)
    so = ort.SessionOptions()
    so.enable_cpu_mem_arena = False
    st = ort.InferenceSession(os.path.join(THU, file), so, providers=['CPUExecutionProvider'])
    vao = {i.name: i for i in st.get_inputs()}
    ten_ra = [o.name for o in st.get_outputs()]
    kq = {}
    for nhan in ch['nhan']:
        cau = ch['cauMoTa'][nhan]
        ids = np.full((len(cau), 77), dem, dtype=np.int64)
        mask = np.zeros((len(cau), 77), dtype=np.int64)
        for i, t in enumerate(cau):
            e = tk.encode(t).ids[:77]
            ids[i, :len(e)] = e
            mask[i, :len(e)] = 1
        feed = {'input_ids': ids}
        if 'attention_mask' in vao:
            feed['attention_mask'] = mask
        if 'pixel_values' in vao:  # mô hình CLIP đủ: ảnh giả, chỉ lấy text_embeds
            feed['pixel_values'] = np.zeros((1, 3, 224, 224), dtype=np.float32)
        out = dict(zip(ten_ra, st.run(None, feed)))
        e = out['text_embeds']
        e = e / np.linalg.norm(e, axis=1, keepdims=True)
        m = e.mean(0)
        kq[nhan] = [round(float(x), 6) for x in m / np.linalg.norm(m)]
    return {'moHinh': mo_hinh, 'bam': bam(ch['cauMoTa'], mo_hinh), 'nhan': kq}


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--chi', help='chỉ tính các mô hình này (phẩy)')
    a = ap.parse_args()
    with open(os.path.join(WWW_NHAN_DIEN, 'cau-hinh.json'), encoding='utf-8') as f:
        ch = json.load(f)
    ra = os.path.join(WEB, 'nhung')
    os.makedirs(ra, exist_ok=True)
    chi = a.chi.split(',') if a.chi else None
    # clip-b32: dùng lại vector sidecar đã tính (cùng câu mô tả, cùng text_model fp32)
    if not chi or 'clip-b32' in chi:
        with open(os.path.join(NHAN_DIEN, 'mo-hinh', 'nhung-van-ban.json'), encoding='utf-8') as f:
            d = json.load(f)
        d['bam'] = bam(ch['cauMoTa'], d['moHinh'])
        with open(os.path.join(ra, 'clip-b32.json'), 'w', encoding='utf-8') as f:
            json.dump(d, f)
        print('clip-b32 ← nhan-dien/mo-hinh/nhung-van-ban.json')
    for ten in MO_HINH:
        if chi and ten not in chi:
            continue
        if not os.path.exists(os.path.join(THU, MO_HINH[ten][0])):
            print(f'{ten}: thiếu mô hình chữ (node tai-mo-hinh.mjs --thu) — bỏ qua', file=sys.stderr)
            continue
        d = tinh(ten, ch)
        dich = os.path.join(WWW_NHAN_DIEN, f'nhung-{ten}.json') if ten == CHINH else os.path.join(ra, f'{ten}.json')
        with open(dich, 'w', encoding='utf-8') as f:
            json.dump(d, f)
        print(f'{ten} → {os.path.relpath(dich)}')


if __name__ == '__main__':
    main()
