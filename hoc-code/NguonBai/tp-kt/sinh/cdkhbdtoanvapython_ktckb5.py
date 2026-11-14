import json, random
random.seed(5)
def mk(a, x, y):
    n = len(a)
    return "%d\n" % n + "".join(" ".join(map(str, r)) + "\n" for r in a) + "%d %d\n" % (x, y)
T = []
T.append(mk([[0,1],[0,0]], 1, 1))
T.append(mk([[0,1],[1,1]], 1, 1))
T.append(mk([[1,1,1],[1,0,1],[1,1,1]], 2, 2))
T.append(mk([[0,0,0],[0,0,0],[0,0,1]], 1, 1))
T.append(mk([[1,0,0],[0,0,0],[0,0,0]], 3, 3))
T.append(mk([[0,1,0],[1,0,1],[0,1,0]], 2, 2))
T.append(mk([[0,0,0,0],[0,0,0,0],[0,0,0,0],[0,0,0,1]], 1, 4))
T.append(mk([[0,1,1,1],[1,1,1,1],[0,0,0,1],[1,0,0,0]], 1, 4))
T.append(mk([[1,0],[0,0]], 1, 1))
T.append(mk([[1,0,0,0,1,0],[1,1,0,1,0,0],[1,0,0,0,0,0],[0,1,1,1,0,0],[1,1,0,0,0,0],[0,0,0,0,0,0]], 1, 3))
T.append(mk([[0,0,0,0,1],[0,0,0,0,0],[0,0,0,0,0],[0,1,0,0,0],[0,0,0,0,0]], 3, 3))
while len(T) < 15:
    n = random.randint(3, 10)
    p = random.choice([0.1, 0.3, 0.5])
    a = [[1 if random.random() < p else 0 for _ in range(n)] for _ in range(n)]
    x, y = random.randint(1, n), random.randint(1, n)
    if random.random() < 0.6:
        a[x-1][y-1] = 0
    if sum(map(sum, a)) == 0:
        continue
    T.append(mk(a, x, y))
print(json.dumps(T))
