# Sinh test cho mpdayso11: in danh sach input dang JSON
import json
import random
random.seed(43)
B = 10**18
T = [(1,1,1,1),(10,4,17,3),(B,1,B,B),(B,B,B,1),(B,1,1,1),(1,1,B,B),(2,2,5,5),(3,2,10,4),(7,7,100,10),(B,B//2,B,1)]
while len(T) < 15:
    n = random.randint(1, B); k = random.randint(1, n); d = random.randint(1, B // k)
    a = random.randint((k-1)*d, B) if (k-1)*d >= 1 else random.randint(1, B)
    T.append((n, k, max(a,1), d))
inputs = ['%d\n%d\n%d\n%d\n' % t for t in T]
print(json.dumps(inputs))
