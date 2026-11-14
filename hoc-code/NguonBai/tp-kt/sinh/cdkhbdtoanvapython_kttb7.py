import random
random.seed(107)
# sinh cấp số cộng nguyên (u1, d), rồi tính S và h
base = [(10, 7, 6, 14, 26), (1, 5, 0, 1, 2), (2, 0, 0, 1, 2), (5, -3, 2, 1, 5), (20, 10, -4, 3, 17),
        (50, 100, 7, 1, 50), (3, -20, -5, 2, 3), (2, 1, 1, 1, 2)]
cases = []
for n, u1, d, i, j in base:
    cases.append((n, n * u1 + n * (n - 1) // 2 * d, i, j, (j - i) * d))
while len(cases) < 15:
    n = random.randint(2, 50)
    u1 = random.randint(-50, 50)
    d = random.randint(-20, 20)
    i = random.randint(1, n - 1)
    j = random.randint(i + 1, n)
    cases.append((n, n * u1 + n * (n - 1) // 2 * d, i, j, (j - i) * d))
for c in cases:
    print("\n".join(map(str, c)) + "\n", end="\0")
