import json, random
random.seed(1305)
MAU = ["Do", "Cam", "Vang", "Xanh", "Lam", "Cham", "Tim", "Hong", "Den", "Trang", "Xam", "Nau",
       "XanhLa", "XanhDuong", "Be", "Kem", "Bac", "Vangdong", "Ngoc", "Reu", "Tia", "Lucbinh"]
cases = [
    (["Do"], 1, 0), (["Do"], 10000, 10**9), (["Do", "Xanh"], 1, 0), (["Do", "Xanh"], 1, 1),
    (["Do", "Xanh"], 1, 10**9), (["Do", "Cam", "Vang"], 1000, 999), (["Do", "Cam", "Vang"], 1000, 1000),
    (["Do", "Cam", "Vang"], 1000, 3000), (["Do", "Cam", "Vang"], 1000, 2999),
    (["Do", "Cam", "Vang", "Xanh"], 1000, 0), (MAU[:20], 10000, 10**9), (MAU[:20], 1, 19), (MAU[:20], 1, 20),
    (["Hong", "Tim"], 7, 10**9 - 1),
]
while len(cases) < 19:
    n = random.randint(1, 20)
    cases.append((random.sample(MAU, n), random.randint(1, 10000), random.randint(0, 10**9)))
print(json.dumps([f"{' '.join(c)}\n{k}\n{t}\n" for c, k, t in cases]))
