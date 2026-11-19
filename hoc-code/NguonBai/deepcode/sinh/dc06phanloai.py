import json
vals = [
    "Xin chao ban", "HELLO bot oi", "hello, toi muon hoc python",
    "xin chao, game python hay khong", "Choi GAME gi vui", "Hoc python co kho khong",
    "Toi muon hoc LAP TRINH", "Python la gi", "Bai tap hom nay kho qua",
    "Lam BAI TAP toan the nao", "Em di hoc luc may gio", "Game nay hoc duoc gi",
    "Lap trinh game bang Python", "Hom nay troi mua", "xinchao",
    "Toi thich hoc sinh hoc", "lap trinh co vui khong", "a",
    "Ban thich gi nhat",
]
print(json.dumps([v + "\n" for v in vals]))
