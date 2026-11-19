import json
ca = [
    ("hoc sinh", "xem diem cua minh", "biet minh hoc tot mon nao"),
    ("giao vien", "nhap diem nhanh", "tiet kiem thoi gian"),
    ("a", "b", "c"),
    ("phi hanh gia", "ban tia laser", "pha huy thien thach"),
    ("nguoi choi moi", "doc huong dan choi", "hieu cach dieu khien tau"),
    ("ban nho", "nghe nhac nen", "thay vui hon"),
    ("phu huynh", "xem thoi gian con choi game", "nhac con nghi ngoi"),
    ("nguoi choi", "luu diem cao nhat", "khoe voi ban be"),
    ("thu thu", "tim sach theo ten", "tim sach nhanh hon"),
    ("hoc sinh lop 6", "lam bai tap 10 phut moi ngay", "nho bai lau hon"),
    ("nguoi choi " * 4 + "nhi", "x" * 50, "y" * 50),
    ("abcdefghijklmnopqrstuvwxyzabcdefghijklmnopqrstuvwx", "choi lai level 3 sau khi thua 2 lan lien tiep nha", "khong phai bat dau lai tu level 1 mot lan nua nhe"),
    ("ban lop truong", "diem danh ca lop", "bao cao cho co giao"),
    ("nguoi choi", "tam dung game", "di uong nuoc"),
    ("hoc sinh", "doi mau giao dien", "de nhin hon vao ban dem"),
    ("nguoi choi", "chon muc do kho", "choi vua suc"),
]
out = []
for u, a, b in ca:
    for s in (u, a, b):
        assert 1 <= len(s) <= 50 and s == s.strip() and s.isascii()
    out.append(f"{u}\n{a}\n{b}\n")
assert len(set(out)) == len(out)
print(json.dumps(out))
