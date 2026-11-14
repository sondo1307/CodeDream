import random, sys
i = int(sys.argv[1]); random.seed(1000 + i)
def r(lo, hi, nd=2):
    return round(random.uniform(lo, hi), random.randint(0, nd))
def fmt(x):
    s = repr(float(x))
    return s[:-2] if s.endswith('.0') else s
def safe(v, d):
    t = v * 10**d
    return abs((t - int(t)) - 0.5) > 1e-6
fixed = {0: (24, 3), 1: (10000, 10000), 2: (10000, 2), 3: (1, 1.5), 4: (7, 2), 5: (0.5, 4)}
while True:
    if i in fixed: a, k = fixed[i]
    else:
        a = r(1, 100 if i < 9 else 10000); k = r(1.1, 10 if i < 9 else 10000)
    if i in fixed or (safe(2 * (a + a / k), 2) and safe(2 * a, 2)): break
print(fmt(a)); print(fmt(k))
