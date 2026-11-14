# Sinh test cho mplistfunc (n chan de vi tri "giua" khong mo ho)
import json, random
random.seed(2025)
def L(a): return " ".join(map(str, a))
def R(n, lo, hi): return [random.randint(lo, hi) for _ in range(n)]
def D(n, lo, hi): return random.sample(range(lo, hi + 1), n)
T = []

def mk(a): return str(len(a)) + "\n" + "\n".join(map(str, a)) + "\n"
T.append(mk([5, 3]))
T.append(mk([-1, -1]))
T.append(mk([15, 2025]))
T.append(mk([0, 0, 0, 0]))
T.append(mk([1, 2, 3, 4, 5, 6]))
T.append(mk([10**9, -10**9, 10**9, -10**9]))
T.append(mk([9, 8, 7, 6, 5, 4, 3, 2]))
for n in [10, 20, 50, 100, 300, 600, 1000, 1000]:
    T.append(mk(R(n, -10**9, 10**9)))
print(json.dumps(T))
