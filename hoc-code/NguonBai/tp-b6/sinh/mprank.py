# Sinh test cho mprank (cac so phan biet de vi tri xac dinh duy nhat)
import json, random
random.seed(2025)
def L(a): return " ".join(map(str, a))
def R(n, lo, hi): return [random.randint(lo, hi) for _ in range(n)]
def D(n, lo, hi): return random.sample(range(lo, hi + 1), n)
T = []

T += ["5\n5\n", "3 1 2\n1\n", "3 1 2\n3\n", "-1000000000 1000000000\n1000000000\n", "10 -10 0 5 -5\n0\n"]
for n in [5, 10, 20, 50, 100, 300, 600, 1000, 1000, 1000]:
    a = D(n, -10**9, 10**9); T.append(L(a) + "\n" + str(random.choice(a)) + "\n")
print(json.dumps(T))
