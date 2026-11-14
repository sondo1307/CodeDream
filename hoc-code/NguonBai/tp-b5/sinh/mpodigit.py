# Sinh test cho mpodigit
import json, random
random.seed(174)
T = ['1', '2', '9', '10', '13579', '24680', '1000000000000000000', '999999999999999999', '111111111111111111', '864202468', '38465']
for _ in range(4):
    T.append(str(random.randint(1, 10**18)))
print(json.dumps([t + "\n" for t in T]))
