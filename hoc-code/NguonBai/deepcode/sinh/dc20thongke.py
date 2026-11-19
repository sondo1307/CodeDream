import json, random
random.seed(2001)
# Tránh trung bình có phần thập phân thứ 3 đúng bằng 5 (làm tròn mơ hồ).
def ok(a):
    s, n = sum(a), len(a)
    return not ((200 * s) % n == 0 and (100 * s) % n != 0)
cases = [[0], [10], [5], [0, 10], [7, 7, 7, 7], [0] * 100, [10] * 100,
         [1, 2], [10, 0, 10, 0, 9], [3, 4, 4]]
cases.append([i % 11 for i in range(100)])
while len(cases) < 18:
    n = random.choice([random.randint(2, 15), random.randint(50, 100)])
    a = [random.randint(0, 10) for _ in range(n)]
    if ok(a) and a not in cases and a != [9, 7, 10, 6, 8]:
        cases.append(a)
assert all(ok(a) for a in cases)
print(json.dumps([" ".join(map(str, a)) + "\n" for a in cases]))
