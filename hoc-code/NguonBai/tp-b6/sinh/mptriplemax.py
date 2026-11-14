# Sinh test cho mptriplemax (it nhat 3 so, phan biet)
import json, random
random.seed(2025)
def L(a): return " ".join(map(str, a))
def R(n, lo, hi): return [random.randint(lo, hi) for _ in range(n)]
def D(n, lo, hi): return random.sample(range(lo, hi + 1), n)
T = []

T += ["1 2 3\n", "3 2 1\n", "-100000 0 100000\n", "-1 -2 -3 -4\n", "4 1 3 2\n", "100000 99999 99998 -100000\n"]
for n in [5, 10, 50, 100, 500, 1000, 1000, 1000, 1000]:
    T.append(L(D(n, -10**5, 10**5)) + "\n")
print(json.dumps(T))
