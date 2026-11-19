import json, random
random.seed(2103)
TEN = ["SpaceExplorer","MangXaHoi","ScoreAnalyzer","GameRan","QuizToan","TuDienAnh","NhacCu","VuonCay",
       "ThoiTiet","LichHoc","DuaXe","CoCaro","DoVui","NuoiThu","BanDo","ThuVien","DemBuoc","HocTu",
       "XepHinh","MeCung","BongDa","TinhTien","GhiChu","AnhVui"]
def dong(ten, d):
    return ten + " " + " ".join(map(str, d))
def test(rows):
    return f"{len(rows)}\n" + "".join(dong(t, d) + "\n" for t, d in rows)
out = []
# n = 1 hop le / khong hop le
out.append(test([("GameRan", [3,3,3,3,3])]))
out.append(test([("GameRan", [5,5,5,5,2])]))
# tat ca khong hop le
out.append(test([("A1", [1,5,5,5,5]), ("B2", [5,2,5,5,5]), ("C3", [5,5,5,5,1])]))
# bang diem -> chon cai dau
out.append(test([("QuizToan", [4,4,4,4,4]), ("TuDienAnh", [5,5,4,3,3]), ("NhacCu", [3,5,4,4,4])]))
# cai diem cao hon nhung co tieu chi duoi 3
out.append(test([("DuaXe", [5,5,5,5,2]), ("CoCaro", [3,3,3,3,4])]))
# toan 5
out.append(test([("LichHoc", [4,5,5,5,5]), ("ThoiTiet", [5,5,5,5,5]), ("DoVui", [5,5,5,5,5])]))
# cai tot nhat o cuoi
out.append(test([("BanDo", [3,3,3,3,3]), ("ThuVien", [3,4,3,3,3]), ("DemBuoc", [4,4,4,4,5])]))
# 20 dong, chi cai cuoi hop le
rows = [(TEN[i], [random.randint(3,5) for _ in range(4)] + [random.randint(1,2)]) for i in range(19)]
rows.append((TEN[19], [3,3,3,3,3]))
out.append(test(rows))
# 20 dong, khong cai nao hop le
rows = []
for i in range(20):
    d = [random.randint(1,5) for _ in range(5)]
    d[random.randrange(5)] = random.randint(1,2)
    rows.append((TEN[i], d))
out.append(test(rows))
# 20 dong, nhieu cai bang diem cao nhat
rows = []
for i in range(20):
    rows.append((TEN[i], [5,5,5,5,4] if i in (6, 11, 17) else [random.randint(2,5) for _ in range(4)] + [4]))
out.append(test(rows))
# ngau nhien
for k in range(8):
    n = random.choice([2, 4, 6, 10, 15, 20, 20, 7])
    names = random.sample(TEN, n)
    rows = [(nm, [random.randint(1,5) for _ in range(5)]) for nm in names]
    out.append(test(rows))
assert len(set(out)) == len(out)
print(json.dumps(out))
