# Sinh test cho mpticket
import json, random
random.seed(1)

T = [1, 2, 5, 6, 7, 15, 30, 59, 60, 61, 62, 100, 119, 120, 45]
print(json.dumps([str(x) + '\n' for x in T]))
