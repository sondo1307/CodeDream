# Sinh test cho mpdayso10: in danh sach input dang JSON
import json
import random
random.seed(42)
B = 10**18
T = [(1,1,1),(2,1,1),(13,32,21),(B,B,B),(B-1,B,1),(1,B,B),(3,2,2),(10,5,6),(999999999999999999,123,456)]
while len(T) < 15:
    T.append(tuple(random.randint(1, B) for _ in range(3)))
inputs = ['%d\n%d\n%d\n' % t for t in T]
print(json.dumps(inputs))
