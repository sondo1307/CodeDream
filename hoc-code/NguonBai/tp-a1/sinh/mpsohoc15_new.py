# Sinh test cho mpsohoc15_new: in danh sach input (JSON)
import json, random
random.seed(15)
T = [(1,1),(1000,1),(1000,1000),(1000,500),(32,4),(7,7),(999,3),(1000,8)]
while len(T) < 15:
    x = random.randint(1, 1000)
    T.append((x, random.choice([d for d in range(1, x + 1) if x % d == 0])))
print(json.dumps(['%d\n%d\n' % t for t in T]))
