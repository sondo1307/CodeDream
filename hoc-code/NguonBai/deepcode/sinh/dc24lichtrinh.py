import json, random
random.seed(2405)
TEN = ["An", "Binh", "Chi", "Dung", "Giang", "Ha", "Hung", "Khoa", "Lan", "Linh", "Minh",
       "Nam", "Ngoc", "Phuc", "Quan", "Son", "Tam", "Thao", "Trang", "Vy", "Minh Anh", "Bao Ngoc"]
def tao(h, m, n, ten=None):
    assert h * 60 + m + 9 * n - 2 <= 1439
    ten = ten or [random.choice(TEN) for _ in range(n)]
    return f"{h:02d}:{m:02d}\n{n}\n" + "".join(t + "\n" for t in ten)
cap = [
    tao(0, 0, 1, ["An"]),
    tao(23, 52, 1, ["Vy"]),            # ket thuc 23:59
    tao(0, 0, 20),
    tao(20, 59, 20),                   # 1259+178=1437 -> ket thuc 23:57
    tao(21, 1, 20),                    # ket thuc 23:59
    tao(9, 53, 2, ["Lan", "Nam"]),     # qua gio 10:00
    tao(9, 58, 3),
    tao(11, 50, 5),
    tao(7, 5, 4, ["Minh Anh", "Bao Ngoc", "Son", "Ha"]),
    tao(13, 0, 10),
    tao(23, 40, 2),                    # 23:40-23:47, 23:49-23:56
    tao(12, 0, 1, ["Khoa"]),
    tao(8, 30, 6),
    tao(18, 45, 15),
]
while len(cap) < 18:
    n = random.randint(1, 20)
    s = random.randint(0, 1441 - 9 * n)
    t = tao(s // 60, s % 60, n)
    if t not in cap:
        cap.append(t)
print(json.dumps(cap))
