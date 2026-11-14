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
fixed = {0: (5, 4, 3, 2.5), 1: (10000, 10000, 10000, 10000), 2: (1, 1, 1, 1), 3: (6, 4, 3, 8.75), 4: (3.2, 3.2, 2.8, 1.6), 5: (12, 8, 4, 10)}
while True:
    if i in fixed: a, b, c, d = fixed[i]
    else:
        a = r(1, 20 if i < 9 else 10000); b = r(1, 20 if i < 9 else 10000); c = r(1, 5 if i < 9 else 10000); d = r(0.5, 10 if i < 9 else 10000)
    v = 2 * (2 * (a + b) * c - d)
    if i in fixed or (v > 0 and safe(v, 3)): break
print(fmt(a)); print(fmt(b)); print(fmt(c)); print(fmt(d))
