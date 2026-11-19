import json
cap = [
    "update", "UPDATE", "Sua", "fix", "Test", "  tEsT  ",
    "Them nut", "Sua loi",
    "Them nut A", "Them nut AB",
    "Them chuc nang xuat bao cao diem thi cho ca lop 6A",
    "Them chuc nang xuat bao cao diem thi cho ca lop 6A1",
    "Them chuc nang xuat bao cao diem thi cho ca lop 6A va 6B cua truong",
    "sua loi khi nhap diem am",
    "   Them kiem tra du lieu dau vao   ",
    "fixed loi tinh trung binh",
    "Update README cho du an Capstone",
    "1 them tinh nang moi",
    "them nut",
    "Testing chuc nang tim kiem",
]
cap = list(dict.fromkeys(cap))
print(json.dumps([c + "\n" for c in cap]))
