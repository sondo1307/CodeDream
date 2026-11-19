import json
# Tên: không quá 20 ký tự, không dấu. Không có dấu cách ở đầu/cuối.
ten = [
    "An", "B", "Lan", "Hoa", "Nam", "Khoa", "Tuan", "Linh",
    "Minh Anh", "Bao Ngoc", "Duc Huy", "Nguyen Van An",
    "Tran Thi Mai Phuong",        # 19 ký tự
    "Le Hoang Minh Khang",        # 19 ký tự
    "Nguyen Thi Thu Trang",       # 20 ký tự
    "ABCDEFGHIJKLMNOPQRST",       # 20 ký tự, viết hoa
    "robo", "Tom123",
]
for t in ten:
    assert 1 <= len(t) <= 20 and t.isascii() and t == t.strip()
print(json.dumps([t + "\n" for t in ten]))
