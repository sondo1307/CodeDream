import json
# Dòng 1: họ, dòng 2: tên; mỗi dòng không quá 20 ký tự, không dấu.
cap = [
    ("Tran", "Binh"), ("Le", "Hoa"), ("Pham", "Minh"), ("Hoang", "Lan"),
    ("Vu", "Khoa"), ("Dang", "Thu"), ("Bui", "Nam"), ("Do", "Y"),
    ("Ngo", "Tuan"), ("Ly", "Mai"),
    ("Nguyen Van", "An"), ("Tran Thi", "Ngoc Anh"),
    ("Nguyen Hoang", "Bao Chau"),
    ("Truong", "Le"),
    ("Ho", "Thi Thanh Huong"),
    ("Nguyen Thi Phuong Ha", "Thuy Duong Kim Ngan"),   # 20 và 19 ký tự
    ("ABCDEFGHIJKLMNOPQRST", "Z"),                     # 20 ký tự
]
for h, t in cap:
    for s in (h, t):
        assert 1 <= len(s) <= 20 and s.isascii() and s == s.strip()
print(json.dumps([h + "\n" + t + "\n" for h, t in cap]))
