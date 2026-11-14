# Sinh test cho mpsohoc10: in danh sach input (JSON)
import json, random
random.seed(10)
T = [(1,1,1),(10000,1,10000),(10000,10000,10000),(1,1,10000),(10000,10000,1),(5,5,1),(12,6,3),(7,7,7),(100,4,2)]
while len(T) < 15:
    n = random.randint(1, 10000); d = random.randint(1, 10000)
    divs = [x for x in range(1, 10001) if (n * d) % x == 0]
    T.append((n, random.choice(divs), d))
print(json.dumps(['%d\n%d\n%d\n' % t for t in T]))
