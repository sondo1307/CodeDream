# Sinh test cho mpdiv35
import json, random
random.seed(1)

T = [0, 1, 3, 5, 15, -3, -5, -7, 100000, -100000, 99999, 99998, 8, 9, -1]
print(json.dumps([str(x) + '\n' for x in T]))
