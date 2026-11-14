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
fixed = {0: (4, 4), 1: (5000, 10000), 2: (20, 30), 3: (2, 10000), 4: (40, 40), 5: (8, 12)}
while True:
    if i in fixed: a, b = fixed[i]
    else:
        a = r(1, 10 if i < 9 else 5000); b = r(a, 20 if i < 9 else 10000)
        if b < a: continue
    w = a / 4
    if i in fixed or safe((b / 2 - w) * w, 3): break
print(fmt(a)); print(fmt(b))
