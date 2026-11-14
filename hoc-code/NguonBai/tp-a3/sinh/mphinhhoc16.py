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
fixed = {0: (8, 2, 1.5), 1: (10000, 10000, 10000), 2: (1, 1, 0.5), 3: (10, 1, 1), 4: (100, 3.5, 2.25), 5: (2, 2, 3)}
while True:
    if i in fixed: a, k, d = fixed[i]
    else:
        a = r(1, 50 if i < 9 else 10000); k = r(1, 5 if i < 9 else 10000); d = r(0.5, 5 if i < 9 else 10000)
    v = 2 * (a + a * k) - 2 * d
    if i in fixed or (v > 0 and safe(v, 2)): break
print(fmt(a)); print(fmt(k)); print(fmt(d))
