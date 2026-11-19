import json, random
random.seed(2201)

# Tránh trung bình có dạng chính xác .xx5 (làm tròn nửa mơ hồ giữa các cách làm tròn).
def ok(vals):
    if not vals:
        return True
    s, n = sum(vals), len(vals)
    if (s * 1000) % n == 0 and (s * 1000 // n) % 10 == 5:
        return False
    return True

def fmt(vals):
    if not vals:
        return "0\n"
    return f"{len(vals)}\n" + " ".join(map(str, vals)) + "\n"

cases = [[5], [0], [1000], [0, 0, 0], [1000] * 100, [0] * 100, [1, 2],
         [1, 2, 2], [10, 20, 30, 40], [0, 1000], [7, 7, 7, 7, 7],
         [1, 1, 2], [999, 1000, 1000], [3, 4]]
out, seen = [], {"4\n8 9 7 10\n", "0\n"}
for c in cases:
    s = fmt(c)
    if ok(c) and s not in seen:
        seen.add(s); out.append(s)
while len(out) < 19:
    n = random.choice([random.randint(1, 10), random.randint(11, 100), 100])
    hi = random.choice([10, 100, 1000])
    c = [random.randint(0, hi) for _ in range(n)]
    s = fmt(c)
    if ok(c) and s not in seen:
        seen.add(s); out.append(s)
print(json.dumps(out))
