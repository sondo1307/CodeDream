# Sinh test cho mpdayso8: in danh sach input dang JSON
import json
import random
random.seed(40)
def mk(n, d, a):
    h = (n-1)*d; s = n*(2*a + h)//2
    return (n, s, h)
T = [mk(2,1,0), mk(2,1,1), mk(5,8,2), mk(5,5,7), mk(2, 10**9 - 1, 0), mk(44721,1,0), mk(10,1,10**8-5), mk(1000,1000,0), mk(3,1,333333332), mk(2,499999999,1)]
while len(T) < 15:
    n = random.randint(2, 3000); d = random.randint(1, 300); h=(n-1)*d
    amax = (2*10**9//n - h)//2
    if amax < 0: continue
    T.append(mk(n, d, random.randint(0, amax)))
for t in T:
    assert all(1 <= v <= 10**9 for t2 in [t] for v in t2), t
inputs = ['%d\n%d\n%d\n' % t for t in T]
print(json.dumps(inputs))
