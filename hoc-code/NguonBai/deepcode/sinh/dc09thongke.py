import json, random
random.seed(906)

def ok(ds):
    # tránh trung bình có đúng 3 chữ số thập phân tận cùng 5 (làm tròn mơ hồ)
    s, n = sum(ds), len(ds)
    if (s * 1000) % n == 0 and abs(s * 1000 // n) % 10 == 5:
        return False
    return True

cap = [[7], [0], [10], [5, 5, 5, 5], [0, 10], [1, 2], [10, 9, 9], [3, 1, 2, 2, 1],
       [0, 0, 0, 1], [10] * 100, [100, 0, 50, 75], [6, 9, 8, 7, 10, 5, 4]]
pub = [[8, 9, 6, 10, 7], [5, 7, 8]]
for n, hi in [(3, 10), (6, 10), (11, 10), (25, 10), (60, 10), (100, 10), (100, 100), (40, 100)]:
    while True:
        ds = [random.randint(0, hi) for _ in range(n)]
        if ok(ds) and ds not in cap:
            break
    cap.append(ds)
assert all(ok(c) for c in cap) and not any(c in pub for c in cap)
print(json.dumps([" ".join(map(str, c)) + "\n" for c in cap]))
