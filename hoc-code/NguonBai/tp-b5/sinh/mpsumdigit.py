# Sinh test cho mpsumdigit
import json, random
random.seed(175)
T = ['1', '9', '10', '2025', '1000000000000000000', '999999999999999999', '123456789', '505050', '99', '100']
for _ in range(5):
    T.append(str(random.randint(1, 10**18)))
print(json.dumps([t + "\n" for t in T]))
