# Sinh test cho mplist11
import json, random
random.seed(2025)
def L(a): return " ".join(map(str, a))
def R(n, lo, hi): return [random.randint(lo, hi) for _ in range(n)]
def D(n, lo, hi): return random.sample(range(lo, hi + 1), n)
T = []

T.append("7\n1\n")
T.append("-1000000000\n1\n")
T.append("1 2 3\n3\n")
T.append("5 -3 8\n1\n")
T.append(L([4]*6) + "\n4\n")
T.append("1000000000 -1000000000\n2\n")
for n in [5, 10, 20, 50, 100, 300, 600, 1000, 1000]:
    a = R(n, -10**9, 10**9); T.append(L(a) + "\n" + str(random.randint(1, n)) + "\n")
print(json.dumps(T))
