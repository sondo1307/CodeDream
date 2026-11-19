import json, random
random.seed(2402)
# Diem toi da gia dinh (de khong ghi ro): 15, 30, 20, 10, 10, 15 (tong 100)
MAX = [15, 30, 20, 10, 10, 15]
cap = [
    [0, 0, 0, 0, 0, 0],            # 0
    [15, 30, 20, 10, 10, 15],      # 100
    [10, 25, 15, 8, 9, 13],        # 80 Gioi
    [15, 30, 20, 10, 10, 0],       # 85 bien Xuat sac
    [12, 27, 16, 8, 9, 12],        # 84 Gioi
    [10, 20, 15, 8, 7, 10],        # 70 bien Gioi
    [10, 20, 15, 7, 7, 10],        # 69 Dat
    [8, 15, 10, 5, 5, 7],          # 50 bien Dat
    [8, 15, 10, 5, 5, 6],          # 49 Can co gang
    [5, 10, 5, 2, 3, 5],           # 30
    [1, 0, 0, 0, 0, 0],
]
seen = {tuple(c) for c in cap} | {(12, 27, 16, 8, 9, 13)}
while len(cap) < 18:
    c = [random.randint(0, m) for m in MAX]
    if tuple(c) not in seen:
        seen.add(tuple(c)); cap.append(c)
print(json.dumps(["".join(f"{v}\n" for v in c) for c in cap]))
