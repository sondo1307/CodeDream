import json, random
random.seed(206)

# Mỗi điểm có tối đa 1 chữ số thập phân. Chỉ giữ bộ mà 2*Toán+Văn+Anh có chữ số
# phần mười chẵn, để điểm TB có tối đa 2 chữ số thập phân -> làm tròn không mơ hồ.
def ok(t, v, a):
    N = round((2 * t + v + a) * 10)
    return N % 2 == 0

def fmt(x):
    return str(int(x)) if x == int(x) else f"{x:.1f}"

cap = [(0, 0, 0), (10, 10, 10), (10, 0, 0), (0, 10, 10), (0, 0, 10), (9, 8, 6),
       (7.5, 8.5, 9.0), (5.5, 6.3, 7.1), (9.8, 9.6, 10), (3.2, 4.6, 5.0), (1, 2, 4)]
cap = [c for c in cap if ok(*c)]
seen = {tuple(fmt(x) for x in c) for c in cap}
seen.add(("8", "7", "9"))
while len(cap) < 18:
    c = tuple(random.randint(0, 100) / 10 for _ in range(3))
    k = tuple(fmt(x) for x in c)
    if ok(*c) and k not in seen:
        seen.add(k); cap.append(c)
print(json.dumps(["".join(fmt(x) + "\n" for x in c) for c in cap]))
