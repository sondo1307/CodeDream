import random
random.seed(101)
# điểm có 1 chữ số thập phân; bỏ các bộ làm trung bình rơi đúng vào ...5 ở chữ số thứ 3
fixed = [(5, 0, 0, 0), (10, 10, 10, 10.0), (8.5, 7, 9, 8), (0.5, 0, 0, 0), (6, 6, 6, 6), (9.5, 9.5, 9.5, 9.5)]
cases = []
for t in fixed:
    s10 = round((t[0] - 0.5 + t[1] + t[2] + t[3]) * 10)
    if s10 % 2 == 0:
        cases.append(t)
while len(cases) < 15:
    a = random.randint(5, 100) / 10
    b, c, d = (random.randint(0, 100) / 10 for _ in range(3))
    s10 = round((a - 0.5 + b + c + d) * 10)
    if s10 % 2 == 0:
        cases.append((a, b, c, d))
for t in cases:
    print("\n".join(("%g" % v) for v in t) + "\n", end="\0")
