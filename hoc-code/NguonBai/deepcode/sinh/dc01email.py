import json
# Tên người dùng và tên miền, không chứa dấu cách.
cap = [
    ("an", "gmail.com"), ("lan2014", "yahoo.com"), ("b", "c.vn"),
    ("hoa.nguyen", "school.edu.vn"), ("tuan_anh", "deepcode.vn"),
    ("Minh", "Gmail.com"), ("robo123", "robo.ai"),
    ("nguyenthimaiphuong2013", "truongthcs.hanoi.edu.vn"),
    ("khoa-le", "mail.vn"), ("123", "abc.com"),
    ("deepcode", "deepcode.vn"), ("x.y.z", "a.b.c.d"),
    ("ngoc.anh.6a1", "outlook.com"), ("thaygiao", "localhost"),
    ("bao_chau2012", "hotmail.com"), ("mailcuaem", "vnn.vn"),
]
out = [u + "\n" + d + "\n" for u, d in cap]
for s in out:
    assert " " not in s and "@" not in s
print(json.dumps(out))
