import json
# 3 dòng, mỗi dòng một từ (không chứa dấu cách).
bo = [
    ("a", "b", "c"), ("toi", "yeu", "Python"), ("1", "2", "3"),
    ("xin", "chao", "ban"), ("meo", "meo", "meo"), ("cho", "meo", "cho"),
    ("Mot", "Hai", "Ba"), ("hoc", "lap", "trinh"), ("abc", "xyz", "abc"),
    ("x", "yy", "zzz"), ("Robot", "cua", "An"), ("2014", "11", "05"),
    ("sang", "trua", "toi"), ("con_meo", "con-cho", "con.ga"),
    ("bonghoahongdepnhatvuon", "la", "ROBO"), ("A1", "B2", "C3"),
    ("vui", "ve", "qua!"),
]
print(json.dumps(["\n".join(t) + "\n" for t in bo]))
