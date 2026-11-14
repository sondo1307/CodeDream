import json, random
random.seed(52)
def mk(a):
    return "%d\n" % len(a) + "".join(" ".join(map(str, r)) + "\n" for r in a)
T = []
for n in [1, 2, 3, 4, 5, 6, 7, 8, 10]:
    T.append(mk([[i * n + j + 1 for j in range(n)] for i in range(n)]))
for n in [3, 4, 5, 9, 12, 15]:
    T.append(mk([[random.randint(-100, 100) for _ in range(n)] for _ in range(n)]))
print(json.dumps(T))
