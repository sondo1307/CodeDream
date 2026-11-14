# Sinh test cho mplistcmp
import json, random
random.seed(2025)
def L(a): return " ".join(map(str, a))
def R(n, lo, hi): return [random.randint(lo, hi) for _ in range(n)]
def D(n, lo, hi): return random.sample(range(lo, hi + 1), n)
T = []

T += ["1\n1\n1\n", "1\n1\n-1\n", "3\n1 1 2\n1 2 2\n", "3\n1 2 2\n2 1 2\n", "2\n100000 -100000\n-100000 100000\n", "3\n0 0 0\n0 0 0\n", "3\n3 3 3\n3 3 4\n"]
for i, n in enumerate([5, 20, 100, 500, 1000, 1000, 1000, 1000]):
    a = R(n, -10, 10) if i % 2 else R(n, -10**5, 10**5)
    b = a[:]; random.shuffle(b)
    if i in (1, 4, 6): b[random.randrange(n)] += 1
    T.append(str(n) + "\n" + L(a) + "\n" + L(b) + "\n")
print(json.dumps(T))
