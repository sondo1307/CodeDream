# Sinh test cho mpspec1
import json, random
random.seed(177)
T = ['1', '12', '13', '9', '10', '11', '1000000000000000000', '999999999999999999', '999999999999999998', '18', '19', '111111111111111111', '123456789']
for _ in range(2):
    T.append(str(random.randint(1, 10**18)))
print(json.dumps([t + "\n" for t in T]))
