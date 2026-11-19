import json, random
random.seed(1906)

TP = ["HaNoi", "HCM", "DaNang", "Hue", "CanTho", "HaiPhong", "DaLat", "SaPa", "NhaTrang", "VungTau"]

# Bỏ bộ có trung bình rơi đúng vào x.x5 (làm tròn nửa mơ hồ).
def ok(a):
    n, s = len(a), sum(a)
    return (s * 10 % n) * 2 != n

def fmt(c1, a, c2, b):
    return f"{len(a)}\n{c1}\n" + " ".join(map(str, a)) + f"\n{c2}\n" + " ".join(map(str, b)) + "\n"

cap = [("HaNoi", [20], "HCM", [28]), ("A", [25], "B", [25]), ("DaLat", [30], "SaPa", [10]),
       ("Hue", [20, 21, 22], "DaNang", [20, 21, 22]),              # giống hệt nhau
       ("X", [30, 10, 20], "Y", [10, 20, 30]),                       # TB bằng, khác thứ tự
       ("SaPa", [-2, 0, 3, 8, 12, 15], "DaLat", [16, 17, 18, 19, 19, 18]),
       ("HaNoi", [16, 17, 20, 23, 27, 29, 29, 29, 27, 24, 21, 18],
        "HCM", [26, 27, 28, 29, 28, 28, 27, 27, 27, 27, 27, 26]),
       ("CanTho", [30, 31, 32, 33], "HaiPhong", [20, 21, 22, 23]),  # TP1 nóng hơn mọi tháng
       ("NhaTrang", [24, 25, 26], "VungTau", [27, 26, 25])]
seen = {"6\nHaNoi\n17 19 22 26 30 31\nHCM\n27 28 29 30 29 28\n", "3\nA\n20 22 24\nB\n24 22 20\n"}
out = []
for c1, a, c2, b in cap:
    s = fmt(c1, a, c2, b)
    if ok(a) and ok(b) and s not in seen:
        seen.add(s); out.append(s)
while len(out) < 18:
    n = random.choice([12, 12, random.randint(2, 12)])
    c1, c2 = random.sample(TP, 2)
    a = [random.randint(12, 35) for _ in range(n)]
    b = [random.randint(12, 35) for _ in range(n)]
    s = fmt(c1, a, c2, b)
    if ok(a) and ok(b) and s not in seen:
        seen.add(s); out.append(s)
print(json.dumps(out))
