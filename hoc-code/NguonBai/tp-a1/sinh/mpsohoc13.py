# Sinh test cho mpsohoc13: in danh sach input (JSON)
import json, random
random.seed(13)
T = [(1,1,1),(1000,1000,1000),(1000,999,998),(1000,2,1),(40,7,3),(41,7,3),(39,7,3),(20,5,4),(30,4,1),(5,10,20),(1000,1000,1),(11,7,3)]
while len(T) < 15:
    n = random.randint(2, 1000); a = random.randint(2, 1000); b = random.randint(1, a - 1)
    T.append((n, a, b))
print(json.dumps(['%d\n%d\n%d\n' % t for t in T]))
