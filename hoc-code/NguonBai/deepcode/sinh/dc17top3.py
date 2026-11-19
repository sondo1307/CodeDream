import json, random
random.seed(1702)
tests = []
def add(a):
    assert 1 <= len(a) <= 100 and all(0 <= v <= 10**6 for v in a)
    s = f"{len(a)}\n{' '.join(map(str, a))}\n"
    if s not in tests and s != "6\n60 120 90 30 150 90\n":
        tests.append(s)
add([0])
add([1000000])
add([5, 9])
add([7, 7])
add([3, 1, 2])
add([0, 0, 0])
add([10, 10, 10, 10, 5])
add([100, 50, 100, 50, 100])
add([1, 2, 3, 4, 5, 6, 7, 8, 9, 10])
add([1000000, 999999, 1000000, 0, 999998])
add([0] * 100)
add(list(range(100)))
add([random.randint(0, 10**6) for _ in range(100)])
add([random.randint(0, 20) for _ in range(100)])
while len(tests) < 18:
    add([random.randint(0, 1000) for _ in range(random.randint(1, 30))])
print(json.dumps(tests))
