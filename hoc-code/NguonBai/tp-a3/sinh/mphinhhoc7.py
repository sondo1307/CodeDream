import random, sys
i = int(sys.argv[1]); random.seed(1000 + i)
K = 3
def r():
    c = random.random()
    if c < 0.3: return str(random.randint(1, 100))
    if c < 0.6: return '%.2f' % random.uniform(0.01, 100)
    if c < 0.8: return '%.1f' % random.uniform(0.1, 10000)
    return '%.3f' % random.uniform(0.001, 10000)
FIX = [['1', '1', '1'], ['10000', '10000', '10000'], ['3', '4', '5'], ['10000', '10000', '1'], ['5', '5', '8'], ['0.5', '0.5', '0.7'], ['6', '8', '10']]
from decimal import Decimal as D, getcontext
getcontext().prec = 60
def notie(v):
    # tránh giá trị (gần) nằm chính giữa hai cách làm tròn 2 chữ số
    a, b, c = [D(x) for x in v]
    for t in [a + b + c, ((a+b+c)*(-a+b+c)*(a-b+c)*(a+b-c) / 16).sqrt()]:
        fr = t * 100 - int(t * 100)
        if abs(fr - D('0.5')) < D('1e-6'): return False
    return True
def ok(v):
    a,b,c=v
    return a+b>c+0.5 and a+c>b+0.5 and b+c>a+0.5
while True:
    v = FIX[i] if i < len(FIX) else [r() for _ in range(K)]
    if i < len(FIX) or (ok([float(x) for x in v]) and notie(v)): break
for x in v: print(x)
