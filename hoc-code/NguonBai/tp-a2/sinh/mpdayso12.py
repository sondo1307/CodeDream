# Sinh test cho mpdayso12: in danh sach input dang JSON
import json
import random
random.seed(44)
B = 10**18
def mk(n, k, dau, d):
    a = dau + (k-1)*d; s = n*(2*dau + (n-1)*d)//2
    assert n+1 != 2*k and 1 <= a <= B and 1 <= s <= B
    return (n, k, a, s)
T = [mk(2,1,1,1), mk(2,2,0,1), mk(4,1,1,2), mk(10,3,5,7), mk(6,6,0,3), mk(2,1,B//2-1,1), mk(10**9,2,0,1), mk(4,4,10**17,10**17//6)]
while len(T) < 15:
    n = random.randint(2, 10**6); k = random.randint(1, n)
    if n+1 == 2*k: continue
    d = random.randint(1, max(1, 2*B//(n*n) // 2)); dmax = (2*B//n - (n-1)*d)//2
    if dmax < 0: continue
    dau = random.randint(0, dmax)
    try: T.append(mk(n, k, dau, d))
    except AssertionError: pass
inputs = ['%d\n%d\n%d\n%d\n' % t for t in T]
print(json.dumps(inputs))
