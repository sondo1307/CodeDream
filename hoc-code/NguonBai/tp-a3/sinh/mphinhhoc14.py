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
fixed = {0: (2, 1, 1), 1: (10000, 10000, 10000), 2: (500, 2, 3), 3: (10000, 1, 10000), 4: (10000, 10000, 1), 5: (100, 3, 7)}
while True:
    if i in fixed: x, a, b = fixed[i]
    else:
        x = r(1, 100 if i < 9 else 10000); a = r(1, 10 if i < 9 else 10000); b = r(1, 10 if i < 9 else 10000)
    d = x / 2 / (1 + a / b)
    if i in fixed or safe(d * d * a / b, 3): break
print(fmt(x)); print(fmt(a)); print(fmt(b))
