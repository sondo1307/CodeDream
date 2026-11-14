import random, sys
i = int(sys.argv[1]); random.seed(1000 + i)
K = 2
def r():
    c = random.random()
    if c < 0.3: return str(random.randint(1, 100))
    if c < 0.6: return '%.2f' % random.uniform(0.01, 100)
    if c < 0.8: return '%.1f' % random.uniform(0.1, 10000)
    return '%.3f' % random.uniform(0.001, 10000)
FIX = [['2', '1'], ['10000', '9999'], ['10000', '0.01'], ['20', '5'], ['0.02', '0.01'], ['7.5', '2.5']]
from decimal import Decimal as D, getcontext
getcontext().prec = 60
def notie(v):
    # tránh giá trị đúng nằm chính giữa hai cách làm tròn (dễ lệch giữa các cách tính)
    a = [D(x) for x in v]
    for t in [2*(2*a[0]-a[1]),a[0]*(a[0]-a[1])]:
        s = t * 10 ** 4
        if s == s.to_integral_value() and int(s) % 10 == 5: return False
    return True
def ok(v):
    return v[1] < v[0]
while True:
    v = FIX[i] if i < len(FIX) else [r() for _ in range(K)]
    if i < len(FIX) or (ok([float(x) for x in v]) and notie(v)): break
for x in v: print(x)
