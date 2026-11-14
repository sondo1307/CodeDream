# Sinh test cho mpdayso9: in danh sach input dang JSON
import json
import random
random.seed(41)
B = 10**9
T = [(1,1,1,1,1,1),(10,2,4,6,3,7),(B,B,B,B,1,B),(B,1,1,1,1,1),(B,B,B,B,B,B),(5,3,2,5,2,2),(2,1,1,2,1,2),(100,7,3,50,1,100)]
while len(T) < 15:
    n = random.randint(1, B); k = random.randint(1, n); k1 = random.randint(1, n); k2 = random.randint(k1, n)
    T.append((n, random.randint(1,B), random.randint(1,B), k, k1, k2))
inputs = ['\n'.join(map(str, t)) + '\n' for t in T]
print(json.dumps(inputs))
