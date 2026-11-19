import json, random
random.seed(1903)

def fmt(a, b):
    return f"{len(a)}\n" + " ".join(map(str, a)) + "\n" + " ".join(map(str, b)) + "\n"

cap = [([20], [20]), ([15], [30]), ([30, 25], [20, 35]),       # 1 tháng, bằng 0, hoà
       ([20, 20, 20], [20, 20, 20]),                            # tất cả bằng 0
       ([10, 20, 30, 40], [15, 25, 35, 45]),                    # hoà toàn bộ
       ([25, 25, 25, 25, 25, 25], [24, 26, 23, 27, 22, 33]),    # lớn nhất ở cuối
       ([30, 10, 28], [10, 30, 29]),                            # A<B và A>B cùng khoảng cách
       ([-5, 0, 3, 10], [12, 8, 9, 15]),                        # có số âm
       ([16, 17, 20, 23, 27, 29, 29, 29, 27, 24, 21, 18],
        [26, 27, 28, 29, 28, 28, 27, 27, 27, 27, 27, 26])]
seen = {"6\n17 19 22 26 30 31\n27 28 29 30 29 28\n"}
out = []
for a, b in cap:
    s = fmt(a, b)
    if s not in seen:
        seen.add(s); out.append(s)
while len(out) < 18:
    n = random.choice([12, 12, random.randint(2, 12)])
    a = [random.randint(5, 40) for _ in range(n)]
    b = [random.randint(5, 40) for _ in range(n)]
    s = fmt(a, b)
    if s not in seen:
        seen.add(s); out.append(s)
print(json.dumps(out))
