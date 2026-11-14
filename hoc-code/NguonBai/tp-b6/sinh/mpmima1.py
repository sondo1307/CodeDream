# Sinh test cho mpmima1: in danh sach input (moi phan tu la mot input)
import json, random
random.seed(206)
def L(a): return " ".join(map(str, a))
T = []
def add(a): T.append(str(len(a)) + "\n" + L(a))
add([1, 5, 10, 7, 1, 10, 3, 8, 9, 1])
add([5])
add([3, 3, 3, 3])
add([-1000000000, 1000000000])
add([2, 1])
add([-5, -5, -1, -1, -1])
add([0, 0, 1, 0])
add([7, 1, 7, 1, 7, 1])
for k in [10, 30, 100, 300, 600, 1000, 1000]:
    add([random.randint(-20, 20) for _ in range(k)])
print(json.dumps([t if t.endswith("\n") else t + "\n" for t in T]))
