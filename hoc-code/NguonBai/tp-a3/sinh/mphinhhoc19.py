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
fixed = {0: (3.6, 0.4, 0.2, 45, 30), 1: (1, 1, 1, 1, 1), 2: (5, 0.8, 0.5, 120, 50), 3: (10, 1, 0.3, 75, 40), 4: (6, 0.5, 0.6, 1, 10000), 5: (100, 0.25, 1, 10000, 1)}
while True:
    if i in fixed: a, k, b, x, y = fixed[i]
    else:
        a = r(1, 20 if i < 9 else 100, 1); k = r(0.1, 1, 2); b = r(0.2, 1, 2)
        x = random.randint(1, 200 if i < 9 else 10000); y = random.randint(1, 100 if i < 9 else 10000)
        if k <= 0 or b <= 0: continue
    s = a * a * k
    t = s / (b * b) * x + s * y
    if i in fixed or abs((t - int(t)) - 0.5) > 1e-3: break
print(fmt(a)); print(fmt(k)); print(fmt(b)); print(x); print(y)
