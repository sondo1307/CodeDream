# Sinh test cho mpodev
import json, random
random.seed(1)

T = [0, 1, -1, 2, -2, 100000, -100000, 99999, -99999, 9, 10]
while len(T) < 15: T.append(random.randint(-100000, 100000))
print(json.dumps([str(x) + '\n' for x in T]))
