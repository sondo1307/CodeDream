import json, random
random.seed(702)
# Bỏ các bộ có trung bình đúng bằng x.x5 (hoà khi làm tròn) để đáp án không mơ hồ.
def ok(a):
    s, n = sum(a), len(a)
    return not ((20 * s) % n == 0 and ((20 * s) // n) % 2 == 1)
cap = [[0], [10], [7], [0] * 50, [10] * 50, [0, 10], [10, 9], [1, 2, 2],
       [10, 10, 9], [5, 6, 7, 8, 9, 10], [0, 0, 1], list(range(11)), [3, 3, 4]]
while len(cap) < 19:
    n = random.choice([random.randint(2, 10), random.randint(30, 50)])
    cap.append([random.randint(0, 10) for _ in range(n)])
out, seen = [], {"8 7 9 10\n"}
for c in cap:
    s = " ".join(map(str, c)) + "\n"
    if ok(c) and s not in seen:
        seen.add(s); out.append(s)
print(json.dumps(out))
