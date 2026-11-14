# Sinh test cho mpsohoc9: in danh sach input (JSON)
import json, random
random.seed(9)
T = [1, 2, 3, 6, 23, 46, 69, 137, 138, 139, 276, 500, 999, 1000, random.randint(4, 900)]
print(json.dumps([str(n) + '\n' for n in T]))
