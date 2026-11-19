import json, random
random.seed(2105)
TEN = ["DieuKhien","VatCan","VaCham","TinhDiem","ChoiLai","Menu","AmThanh","NenSao","BanLaser","ThienThach",
       "DiemCao","TamDung","HuongDan","CapDo","HieuUng","LuuGame","NhanVat","BanDo","Mang","ThoiGian",
       "VuKhi","KhienBaoVe","Boss","QuaTang","ManHinhCho","KetThuc","ChonTau","TocDo","PhaoHoa","CaiDat"]
def test(T, items):
    assert 1 <= T <= 300 and 1 <= len(items) <= 30
    for _, m in items:
        assert 1 <= m <= T
    return f"{T} {len(items)}\n" + "".join(f"{a} {m}\n" for a, m in items)
out = []
out.append(test(1, [("Menu", 1)]))
out.append(test(300, [("Menu", 300)]))
out.append(test(1, [(TEN[i], 1) for i in range(30)]))
out.append(test(300, [(TEN[i], 10) for i in range(30)]))
out.append(test(100, [("A", 50), ("B", 50), ("C", 50), ("D", 50)]))
out.append(test(100, [("A", 51), ("B", 50), ("C", 49), ("D", 1)]))
out.append(test(60, [("A", 60), ("B", 60), ("C", 60)]))
out.append(test(90, [("DieuKhien", 30), ("VatCan", 90), ("VaCham", 30), ("TinhDiem", 30), ("ChoiLai", 30)]))
out.append(test(300, [(TEN[i], 300 if i % 2 else 1) for i in range(30)]))
out.append(test(45, [("Menu", 20), ("AmThanh", 25), ("NenSao", 1)]))
for k in range(8):
    T = random.choice([30, 45, 90, 120, 150, 200, 250, 300])
    n = random.randint(5, 30)
    items = [(TEN[i], random.randint(1, T)) for i in range(n)]
    out.append(test(T, items))
assert len(set(out)) == len(out)
print(json.dumps(out))
