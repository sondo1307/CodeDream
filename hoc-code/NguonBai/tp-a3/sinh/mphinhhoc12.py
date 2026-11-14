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
fixed = {0: (4, 1), 1: (10000, 2500), 2: (10000, 1), 3: (44, 7), 4: (20, 5), 5: (0.4, 0.1)}
while True:
    if i in fixed: a, b = fixed[i]
    else:
        a = r(1, 10 if i < 9 else 10000); b = r(0.01, a / 4)
        if b <= 0 or b > a / 4: continue
    if safe((a / 2 - b) * b, 3) or i in fixed: break
print(fmt(a)); print(fmt(b))
