# Sinh test cho mpsohoc14: in danh sach input (JSON)
import json, random
random.seed(14)
T = [(1,1,1,1),(10000,10000,10000,10000),(10000,1,10000,1),(1,10000,1,10000),(100,20,5,30),(100,50,0+1,51),(50,20,10,40),(10000,1,1,1),(1,1,10000,1)]
while len(T) < 15:
    T.append(tuple(random.randint(1, 10000) for _ in range(4)))
print(json.dumps(['%d\n%d\n%d\n%d\n' % t for t in T]))
