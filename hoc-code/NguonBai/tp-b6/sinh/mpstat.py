# Sinh test cho mpstat
import json, random
random.seed(2025)
def L(a): return " ".join(map(str, a))
def R(n, lo, hi): return [random.randint(lo, hi) for _ in range(n)]
def D(n, lo, hi): return random.sample(range(lo, hi + 1), n)
T = []

T += ["5\n", "-7\n", "0 0 0\n", "1 2\n", "-1 -2\n", "1 1 1 2\n", "-5 5 -5 5 1\n", "3 -1 4 -1 5 -9 2 6 1\n"]
T.append(L([1000000000]*1000) + "\n")
T.append(L([-1000000000]*999 + [7]) + "\n")
for n in [10, 50, 200, 1000, 1000]:
    T.append(L(R(n, -10**6, 10**6)) + "\n")
print(json.dumps(T))
