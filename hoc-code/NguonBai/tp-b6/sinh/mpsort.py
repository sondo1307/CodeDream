# Sinh test cho mpsort
import json, random
random.seed(2025)
def L(a): return " ".join(map(str, a))
def R(n, lo, hi): return [random.randint(lo, hi) for _ in range(n)]
def D(n, lo, hi): return random.sample(range(lo, hi + 1), n)
T = []

T += ["5\n3\n", "5\n5\n", "5\n7\n", "1 2 3\n-1000000000\n", "1 2 3\n1000000000\n", "4 4 4 4\n4\n", "-3 -1 -2\n0\n", "0\n0\n"]
for n in [10, 30, 100, 300, 600, 1000, 1000]:
    T.append(L(R(n, -10**9, 10**9)) + "\n" + str(random.randint(-10**9, 10**9)) + "\n")
print(json.dumps(T))
