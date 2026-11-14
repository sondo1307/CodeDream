# Sinh test cho mpdiv23
import json, random
random.seed(1)

T = [0, 1, 3, -3, 6, -6, 9, 12, 15, 99999, -99999, 100000, -100000, 7, -9]
print(json.dumps([str(x) + '\n' for x in T]))
