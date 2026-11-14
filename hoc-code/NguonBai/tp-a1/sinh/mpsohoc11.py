# Sinh test cho mpsohoc11: in danh sach input (JSON)
import json, random
random.seed(11)
T = [(1,1,1,1),(10000,10000,1,1),(10000,10000,10000,10000),(1,1,10000,10000),(20,30,10,10),(21,31,10,10),(19,29,10,10),(9999,10000,100,3),(72,56,10,6),(5,7,6,8)]
while len(T) < 15:
    T.append(tuple(random.randint(1, 10000) for _ in range(2)) + tuple(random.randint(1, 200) for _ in range(2)))
print(json.dumps(['%d\n%d\n%d\n%d\n' % t for t in T]))
