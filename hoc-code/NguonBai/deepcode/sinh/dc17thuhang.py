import json, random
random.seed(1704)
tests = []
pub = ["5\n120 90 60 150 30\n100\n", "6\n50 60 70 80 90 100\n10\n"]
def add(a, s):
    assert 1 <= len(a) <= 1000 and all(v >= 0 for v in a) and s >= 0
    t = f"{len(a)}\n{' '.join(map(str, a))}\n{s}\n"
    if t not in tests and t not in pub:
        tests.append(t)
add([0], 0)
add([5], 10)
add([10], 5)
add([7], 7)
add([10, 20, 30, 40], 0)              # hạng 5, vào top 5 (biên)
add([10, 20, 30, 40, 50], 0)          # hạng 6 (biên)
add([10, 20, 30, 40, 50], 10)         # bằng điểm không tính
add([100, 100, 100, 100, 100, 100], 100)
add([100, 100, 100, 100, 100, 100], 99)
add([3, 1, 4, 1, 5, 9, 2, 6], 4)
add([random.randint(0, 1000) for _ in range(1000)], 995)
add([random.randint(0, 1000) for _ in range(1000)], 0)
add([random.randint(0, 10**6) for _ in range(1000)], 10**6)
add([0] * 1000, 0)
while len(tests) < 18:
    a = [random.randint(0, 200) for _ in range(random.randint(1, 30))]
    add(a, random.randint(0, 200))
print(json.dumps(tests))
