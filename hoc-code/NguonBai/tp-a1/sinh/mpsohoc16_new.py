# Sinh test cho mpsohoc16_new: in danh sach input (JSON)
import json, random
random.seed(16)
T = [(-100,1,1),(-100,100,100),(100,100,100),(1,1,1),(-28,4,10),(-40,4,10),(-41,4,10),(0,5,5),(-100,1,99),(50,3,7)]
while len(T) < 15:
    T.append((random.randint(-100, 100), random.randint(1, 100), random.randint(1, 100)))
print(json.dumps(['%d\n%d\n%d\n' % t for t in T]))
