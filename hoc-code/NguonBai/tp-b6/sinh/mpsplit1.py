# Sinh test cho mpsplit1
import json, random
random.seed(2025)
def L(a): return " ".join(map(str, a))
def R(n, lo, hi): return [random.randint(lo, hi) for _ in range(n)]
def D(n, lo, hi): return random.sample(range(lo, hi + 1), n)
T = []

T += ["7\n", "1 2\n", "-1000000000 1000000000\n", "0 0 0\n", "1 2 3 2 1\n", "5 -4 3 -2 1 0\n"]
for n in [10, 30, 100, 300, 600, 1000, 1000, 1000, 1000]:
    T.append(L(R(n, -10**9, 10**9)) + "\n")
print(json.dumps(T))
