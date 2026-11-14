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
import math
fixed = {0: (2.12, 3.0), 1: (10000, 10000), 2: (1, 1), 3: (3, 4), 4: (10000, 0.01), 5: (6, 8)}
while True:
    if i in fixed: a, b = fixed[i]
    else:
        a = r(0.1, 20 if i < 9 else 10000); b = r(0.1, 20 if i < 9 else 10000)
    if (i in fixed or safe(math.sqrt(a * a + b * b), 5)) and a > 0 and b > 0: break
print(fmt(a)); print(fmt(b))
