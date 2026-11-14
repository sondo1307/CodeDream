# Sinh test cho mpavedigit
import json, random
random.seed(176)
T = ['1', '9', '10', '2025', '1000000000000000000', '999999999999999999', '12', '123', '1001', '7777', '1000000']
for _ in range(4):
    T.append(str(random.randint(1, 10**18)))
print(json.dumps([t + "\n" for t in T]))
