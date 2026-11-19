import json, random
random.seed(1901)

# Bỏ các bộ có trung bình rơi đúng vào x.x5 (làm tròn nửa mơ hồ).
def ok(a):
    n, s = len(a), sum(a)
    return (s * 10 % n) * 2 != n

def fmt(a):
    return f"{len(a)}\n" + " ".join(map(str, a)) + "\n"

cap = [[0], [45], [7], [0] * 100, [45] * 100, [0, 45, 45], [1, 2], [10, 11, 11],
       [30, 31, 29, 33, 32, 30], [0, 0, 1], [45, 44, 44], [20, 25, 30]]
pub = {"5\n30 31 29 33 32\n"}
out, seen = [], set(pub)
for a in cap:
    s = fmt(a)
    if ok(a) and s not in seen:
        seen.add(s); out.append(s)
while len(out) < 18:
    n = random.choice([3, 7, 13, 30, 99, 100, random.randint(2, 100)])
    lo = random.randint(0, 30)
    a = [random.randint(lo, min(45, lo + 15)) for _ in range(n)]
    s = fmt(a)
    if ok(a) and s not in seen:
        seen.add(s); out.append(s)
print(json.dumps(out))
