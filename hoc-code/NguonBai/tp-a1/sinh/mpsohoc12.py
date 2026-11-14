# Sinh test cho mpsohoc12: in danh sach input (JSON)
import json, random
random.seed(12)
T = [(1,1,1),(10000,1,1),(10000,10000,10000),(1,10000,10000),(150,10,15),(151,10,15),(149,10,15),(300,10,15),(301,10,15),(765,10,15),(10000,3,7)]
while len(T) < 15:
    T.append((random.randint(1, 10000), random.randint(1, 100), random.randint(1, 50)))
print(json.dumps(['%d\n%d\n%d\n' % t for t in T]))
