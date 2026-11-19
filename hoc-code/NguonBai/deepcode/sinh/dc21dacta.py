import json, random
random.seed(2104)
REQ = ["TEN", "VAN DE", "NGUOI DUNG", "MUC TIEU", "PHAM VI", "KIEM THU"]
EXTRA = ["GHI CHU", "THANH VIEN", "THOI GIAN", "Y TUONG"]
ND = ["Space Explorer", "hoc sinh hay quen bai tap", "hoc sinh 10-13 tuoi", "ban duoc tau vu tru",
      "5 chuc nang MVP", "choi thu 3 lan", "nhom 4 ban", "2 tuan", "game vui ve", "nhac viec moi ngay"]
def dong(k, v):
    return f"{k}: {v}" if v else f"{k}:"
def test(rows):
    return f"{len(rows)}\n" + "".join(dong(k, v) + "\n" for k, v in rows)
out = []
out.append("0\n")
full = [(k, random.choice(ND)) for k in REQ]
out.append(test(full))
out.append(test(list(reversed(full))))
out.append(test([(k, "") for k in REQ]))
out.append(test([("KIEM THU", "choi thu 3 lan")]))
out.append(test([("TEN", "Space Explorer"), ("VAN DE", "   "), ("PHAM VI", "5 chuc nang MVP")]))
out.append(test(full[:5]))
out.append(test(full[1:]))
out.append(test(full + [(k, random.choice(ND)) for k in EXTRA]))
out.append(test([("GHI CHU", "chua viet gi"), ("THANH VIEN", "Lan, Minh")]))
out.append(test([("MUC TIEU", "  hoc vui  "), ("TEN", "Do Vui"), ("KIEM THU", ""), ("NGUOI DUNG", "ban lop 6")]))
# random
for _ in range(7):
    keys = REQ + EXTRA
    ks = random.sample(keys, random.randint(1, len(keys)))
    rows = [(k, random.choice(ND) if random.random() < 0.7 else "") for k in ks]
    out.append(test(rows))
assert len(set(out)) == len(out)
for t in out:
    for line in t.splitlines()[1:]:
        assert line.count(":") == 1
print(json.dumps(out))
