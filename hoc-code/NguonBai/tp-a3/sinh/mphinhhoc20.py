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
fixed = {0: 5, 1: 10000, 2: 1, 3: 0.01, 4: 2.5, 5: 9999.99}
while True:
    a = fixed[i] if i in fixed else r(0.1, 20 if i < 9 else 10000)
    if (i in fixed or safe(a * math.sqrt(2), 2)) and a > 0: break
print(fmt(a))
