"""Sinh test/mau-doi-co.json: ảnh ngẫu nhiên nhỏ và kết quả PIL.Image.resize (bicubic / bilinear) để so với src/CodeDream.HocOnline/wwwroot/nhan-dien/tien-xu-ly.mjs.
    cd hoc-online/nhan-dien && .venv/bin/python -I ../nhan-dien-web/test/tao_mau_doi_co.py
"""
import json
import os
import random

from PIL import Image

DIR = os.path.dirname(os.path.abspath(__file__))
r = random.Random(7)
w, h = 41, 29
px = bytes(r.randrange(256) for _ in range(w * h * 3))
img = Image.frombytes('RGB', (w, h), px)
ca = []
for (rw, rh, kieu) in [(16, 16, 'bicubic'), (11, 7, 'bilinear'), (40, 40, 'bilinear'), (150, 80, 'bicubic'), (41, 9, "bicubic")]:
    out = img.resize((rw, rh), Image.BICUBIC if kieu == 'bicubic' else Image.BILINEAR)
    ca.append({'rw': rw, 'rh': rh, 'kieu': kieu, 'ra': list(out.tobytes())})
with open(os.path.join(DIR, 'mau-doi-co.json'), 'w') as f:
    json.dump({'w': w, 'h': h, 'px': list(px), 'ca': ca}, f)
print('test/mau-doi-co.json')
