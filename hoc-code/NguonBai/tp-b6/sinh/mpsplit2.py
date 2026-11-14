# Sinh test cho mpsplit2
import json, random
random.seed(2025)
def L(a): return " ".join(map(str, a))
def R(n, lo, hi): return [random.randint(lo, hi) for _ in range(n)]
def D(n, lo, hi): return random.sample(range(lo, hi + 1), n)
T = []

T += ["7\n1\n", "1 2\n1\n", "1 2\n2\n", "1 2 3 4 5\n1\n", "1 2 3 4 5\n5\n", "1 2 3 4 5\n3\n", "-1000000000 0 1000000000\n2\n"]
for n in [10, 30, 100, 300, 600, 1000, 1000, 1000]:
    T.append(L(R(n, -10**9, 10**9)) + "\n" + str(random.randint(1, n)) + "\n")
print(json.dumps(T))
